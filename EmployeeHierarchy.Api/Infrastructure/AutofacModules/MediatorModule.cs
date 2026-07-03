using System.Linq;
using System.Reflection;
using Autofac;  // Autofac is a dependency injection container for .NET.
using FluentValidation; // FluentValidation is a validation library for .NET.
using MediatR;
using EmployeeHierarchy.Api.Infrastructure.Behaviors; // Behaviors are the business logic of the application.
using EmployeeHierarchy.Application.Users.Commands;

namespace EmployeeHierarchy.Api.Infrastructure.AutofacModules
{
    public class MediatorModule : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterAssemblyTypes(typeof(IMediator).GetTypeInfo().Assembly)
                .AsImplementedInterfaces();

            // Scan the whole Application assembly where Resources/* handlers live.
            var applicationAssembly = typeof(RegisterCommand).GetTypeInfo().Assembly;
            builder.RegisterAssemblyTypes(applicationAssembly)
                .AsClosedTypesOf(typeof(IRequestHandler<,>));

            var apiAssembly = typeof(MediatorModule).GetTypeInfo().Assembly;
            builder.RegisterAssemblyTypes(apiAssembly)
                .AsClosedTypesOf(typeof(IRequestHandler<,>));

            // Register DomainEventHandler classes (they implement INotificationHandler<>) in assembly holding Domain Events
            builder.RegisterAssemblyTypes(applicationAssembly)
                .AsClosedTypesOf(typeof(INotificationHandler<>));

            // Register Command's Validators (Validators based on FluentValidation library)
            builder
                .RegisterAssemblyTypes(applicationAssembly)
                .Where(t => t.IsClosedTypeOf(typeof(IValidator<>)))
                .AsImplementedInterfaces();
// MediatR needs a service factory delegate to resolve handler dependencies. This connects MediatR resolution to Autofac’s container.
            builder.Register<ServiceFactory>(context =>
            {
                var componentContext = context.Resolve<IComponentContext>();
                return t => { object o; return componentContext.TryResolve(t, out o) ? o : null; };
            });

            builder.RegisterGeneric(typeof(LoggingBehavior<,>)).As(typeof(IPipelineBehavior<,>));
            // TODO: Add every context's validator and transaction behaviours 
            builder.RegisterGeneric(typeof(UserValidatorBehavior<,>)).As(typeof(IPipelineBehavior<,>));
            // ActivityLogBehavior is registered before UserTransactionBehaviour so it sits outside the
            // command transaction in MediatR's pipeline (first registered = outermost). After next() returns,
            // UserTransactionBehaviour has already committed the domain write; we then persist the audit row separately.
            builder.RegisterGeneric(typeof(ActivityLogBehavior<,>)).As(typeof(IPipelineBehavior<,>));
            builder.RegisterGeneric(typeof(UserTransactionBehaviour<,>)).As(typeof(IPipelineBehavior<,>));

        }
    }
}
