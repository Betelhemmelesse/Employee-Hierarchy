using EmployeeHierarchy.Application.Users.Commands;
using EmployeeHierarchy.Persistence.Context;
using EmployeeHierarchyContext = EmployeeHierarchy.Persistence.Context.EmployeeHierarchy;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Data;
using Npgsql;
using MediatR;
using System.Reflection;
using MassTransit;
using EmployeeHierarchy.Persistence.Security;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using EmployeeHierarchy.Api.Infrastructure.AutofacModules;
using EmployeeHierarchy.Application.Dapper;
using EmployeeHierarchy.Application.Common;
using EmployeeHierarchy.Api.Infrastructure.Services;
using Dapper;
using Perago.SharedKernel.Abstraction.Application.Services;
using Perago.SharedKernel.Abstraction.Application.Query.Postgres;
using Perago.SharedKernel.Abstraction.Application.Query.Postgress;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
NpgsqlConnection.GlobalTypeMapper.EnableDynamicJson();
var builder = WebApplication.CreateBuilder(args);

var defaultConnectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing connection string 'DefaultConnection'.");

var npgsqlDataSourceBuilder = new NpgsqlDataSourceBuilder(defaultConnectionString);
npgsqlDataSourceBuilder.EnableDynamicJson();
var npgsqlDataSource = npgsqlDataSourceBuilder.Build();

// GLOBAL DAPPER REGISTRATION - Add JSON type handlers for PostgreSQL
DapperJsonTypeHandlers.EnsureRegistered();

builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IIdentityService, IdentityService>();
// RabbitMQ Configuration
var rabbitSettings = builder.Configuration.GetSection("RabbitMq");
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitSettings["Host"], "/", h =>
        {
            h.Username(rabbitSettings["Username"] ?? "");
            h.Password(rabbitSettings["Password"] ?? "");
        });
        cfg.ConfigureEndpoints(context);
    });
});

// Configure Autofac
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder.RegisterModule(new MediatorModule());
    containerBuilder.RegisterModule(new EmployeeHierarchyApplicationModule(defaultConnectionString));
    containerBuilder.RegisterType<ImmuDbConnectionHolder>().SingleInstance();
    containerBuilder.RegisterType<ImmuAuditService>().As<IImmuAuditService>().SingleInstance();
});

builder.Services.AddMediatR(typeof(RegisterCommandHandler).Assembly);

builder.Services.AddSingleton(npgsqlDataSource);
builder.Services.AddDbContext<EmployeeHierarchyContext>(options =>
    options.UseNpgsql(npgsqlDataSource));

builder.Services.AddScoped<IDbConnection>(provider =>
    provider.GetRequiredService<NpgsqlDataSource>().CreateConnection());

// Authentication 
var jwtKey = builder.Configuration["JwtSettings:Key"];
var keyBytes = Encoding.UTF8.GetBytes(jwtKey!);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

            ValidateIssuer = true, // Set to true now that we fixed the handler
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"] ?? "",

            ValidateAudience = true, // Set to true to match Registration
            ValidAudience = builder.Configuration["JwtSettings:Audience"] ?? "",

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero // Immediate expiration check
        };
    });

builder.Services
    .AddControllers()
    .AddNewtonsoftJson()
    .ConfigureApplicationPartManager(manager =>
    {
        manager.ApplicationParts.Clear();
        manager.ApplicationParts.Add(new AssemblyPart(typeof(Program).Assembly));
    });

// Swagger UI often sends application/json-patch+json; Newtonsoft only registered application/json by default.
builder.Services.Configure<Microsoft.AspNetCore.Mvc.MvcOptions>(options =>
{
    const string jsonPatch = "application/json-patch+json";
    foreach (var formatter in options.InputFormatters)
    {
        if (formatter is NewtonsoftJsonInputFormatter jsonInput
            && !jsonInput.SupportedMediaTypes.Contains(jsonPatch))
            jsonInput.SupportedMediaTypes.Add(jsonPatch);
    }
});

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Employee Hierarchy API",
        Version = "v1",
        Description = "Built with .NET 9 and Swagger"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter your JWT Token",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

var app = builder.Build();

var immuHolder = app.Services.GetRequiredService<ImmuDbConnectionHolder>();
await immuHolder.ConnectAsync(app.Configuration, app.Services.GetRequiredService<ILogger<ImmuDbConnectionHolder>>());

// using (var scope = app.Services.CreateScope())
// {
//     var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//     db.Database.EnsureCreated();
// }

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Employee Hierarchy API v1");
    });
}

app.UseCors("AllowAll");

// This checks the Registration App before allowing the request
app.UseMiddleware<IntrospectionMiddleware>();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run("http://localhost:5000");
