using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Threading.Tasks;
using System.Text;

namespace EmployeeHierarchy.Persistence.Security;

public class IntrospectionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _config;

    public IntrospectionMiddleware(RequestDelegate next, IConfiguration config)
    {
        _next = next;
        _config = config;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower();
        // You cannot ask for a "Secret Token" when someone is just trying to register or log in for the first time.
        if (path != null && (path.Contains("register") || path.Contains("login") || path.Contains("rehash-immudb-once")))
        {
            await _next(context);
            return;
        }

        var authHeader = context.Request.Headers["Authorization"].ToString();
        
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
        {
            context.Response.StatusCode = 401;
            return;
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();

        try
        {
            var jwtKey = _config["JwtSettings:Key"] ?? throw new InvalidOperationException("JwtSettings:Key is missing.");
            var issuer = _config["JwtSettings:Issuer"] ?? string.Empty;
            var audience = _config["JwtSettings:Audience"] ?? string.Empty;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(jwtKey);

            var parameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = !string.IsNullOrWhiteSpace(issuer),
                ValidIssuer = issuer,
                ValidateAudience = !string.IsNullOrWhiteSpace(audience),
                ValidAudience = audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            var principal = tokenHandler.ValidateToken(token, parameters, out _);
            context.User = principal;
            await _next(context);
        }
        // If token validation fails, reject the request.
        catch
        {
            context.Response.StatusCode = 401;
        }
    }
}
