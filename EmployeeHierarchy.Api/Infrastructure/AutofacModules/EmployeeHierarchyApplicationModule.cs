using Autofac;
using EmployeeHierarchy.Application.Users.Commands;
using EmployeeHierarchy.Application.Users.Queries;
using EmployeeHierarchy.Application.Departments.Commands;
using EmployeeHierarchy.Application.Departments.Queries;
using EmployeeHierarchy.Application.Positions.Commands;
using EmployeeHierarchy.Application.Positions.Queries;
using EmployeeHierarchy.Application.ActivityLogs.Queries;
using EmployeeHierarchy.Application.Common;
using ERP.EmployeeHierarchy.Application.LeaveTimes.Queries;
using ERP.EmployeeHierarchy.Application.LeaveTimes.Commands;
using EmployeeHierarchy.Domain.Users;
using EmployeeHierarchy.Domain.Departments;
using EmployeeHierarchy.Domain.Positions;
using ERP.EmployeeHierarchy.Domain.LeaveTimes;
using EmployeeHierarchy.Persistence.Repositories.Users;
using EmployeeHierarchy.Persistence.Repositories.Departments;
using EmployeeHierarchy.Persistence.Repositories.Positions;
using EmployeeHierarchy.Persistence.Repositories.LeaveTimes;
using EmployeeHierarchy.Persistence.Repositories.ActivityLog;
using EmployeeHierarchy.Persistence.Context;
using EmployeeHierarchy.Domain.ActivityLog;
using EmployeeHierarchyContext = EmployeeHierarchy.Persistence.Context.EmployeeHierarchy;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Perago.SharedKernel.Abstraction.Application.Requests;
using System;
using System.Reflection;

namespace EmployeeHierarchy.Api.Infrastructure.AutofacModules
{
    public class EmployeeHierarchyApplicationModule : Autofac.Module
    {
        public string QueriesConnectionString { get; } // Connection string for the database.used for query

        public EmployeeHierarchyApplicationModule(string qconstr)
        {
            QueriesConnectionString = qconstr;
        }

        protected override void Load(ContainerBuilder builder)
        {
            RegisterTypes(builder);

            builder.Register(c =>
            {
                var config = c.Resolve<Microsoft.Extensions.Configuration.IConfiguration>();
                var mediator = c.Resolve<IMediator>();

                var options = new DbContextOptionsBuilder<EmployeeHierarchyContext>();

                options.UseNpgsql(QueriesConnectionString,
                    npgsqlOptionsAction: pgOptions =>
                    {
                        pgOptions.MigrationsAssembly(typeof(EmployeeHierarchyContext).GetTypeInfo().Assembly.GetName().Name);
                        pgOptions.EnableRetryOnFailure(maxRetryCount: 10, maxRetryDelay: TimeSpan.FromSeconds(30), errorCodesToAdd: null);
                    });

                return new EmployeeHierarchyContext(options.Options, mediator);
            }).InstancePerLifetimeScope();

            // Register all command handlers
            builder.RegisterAssemblyTypes(typeof(RegisterCommandHandler).GetTypeInfo().Assembly)
                .AsClosedTypesOf(typeof(IRequestHandler<,>));
        }

        private void RegisterTypes(ContainerBuilder builder)
        {
            // *** User Query Registration ***
            builder.Register(c => new UserQueryPG(QueriesConnectionString))
                .As<IUserQuery>()
                .InstancePerLifetimeScope();

            // *** Department Query Registration ***
            builder.Register(c => new DepartmentQueryPG(QueriesConnectionString))
                .As<IDepartmentQuery>()
                .InstancePerLifetimeScope();

            // *** Position Query Registration ***
            builder.Register(c => new PositionQueryPG(QueriesConnectionString))
                .As<IPositionQuery>()
                .InstancePerLifetimeScope();

            // *** ActivityLog Query Registration ***
            builder.Register(c => new ActivityLogQueryPG(
                    QueriesConnectionString,
                    c.Resolve<IImmuAuditService>()))
                .As<IActivityLogQuery>()
                .InstancePerLifetimeScope();

            builder.RegisterType<ActivityLogContentBuilder>()
                .As<IActivityLogContentBuilder>()
                .InstancePerLifetimeScope();

            // *** LeaveRequest Query Registration ***
            builder.Register(c => new LeaveRequestQueryPG(QueriesConnectionString))
                .As<ILeaveRequestQuery>()
                .InstancePerLifetimeScope();

            // *** LeaveApproval Query Registration ***
            builder.Register(c => new LeaveApprovalQueryPG(QueriesConnectionString))
                .As<ILeaveApprovalQuery>()
                .InstancePerLifetimeScope();

            // *** User Repository Registration ***
            builder.RegisterType<UserRepository>()
                .As<IUserRepository>()
                .InstancePerLifetimeScope();

            // *** Department Repository Registration ***
            builder.RegisterType<DepartmentRepository>()
                .As<IDepartmentRepository>()
                .InstancePerLifetimeScope();

            // *** Position Repository Registration ***
            builder.RegisterType<PositionRepository>()
                .As<IPositionRepository>()
                .InstancePerLifetimeScope();

            // *** LeaveRequest Repository Registration ***
            builder.RegisterType<LeaveRequestRepository>()
                .As<ILeaveRequestRepository>()
                .InstancePerLifetimeScope();

            // *** ActivityLog Repository Registration ***
            builder.RegisterType<ActivityLogRepository>()
                .As<IActivityLogRepository>()
                .InstancePerLifetimeScope();
        }
    }
}