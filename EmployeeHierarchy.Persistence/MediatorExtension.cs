using System;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using Perago.SharedKernel.Abstraction.Domain;
using EmployeeHierarchy.Persistence.Context;
using EmployeeHierarchyContext = EmployeeHierarchy.Persistence.Context.EmployeeHierarchy;

namespace EmployeeHierarchy.Persistence
{
    static class MediatorExtension
    {
        public static async Task DispatchDomainEventsAsync(this IMediator mediator, EmployeeHierarchyContext ctx)
        {
            var domainEntities = ctx.ChangeTracker
                .Entries<Entity<Guid>>() // TODO: Entities of Guid id only?
                .Where(x => x.Entity.DomainEvents != null && x.Entity.DomainEvents.Any());

            var domainEvents = domainEntities
                .SelectMany(x => x.Entity.DomainEvents)
                .ToList();

            domainEntities.ToList()
                .ForEach(entity => entity.Entity.ClearDomainEvents());

            var tasks = domainEvents
                .Select(async (domainEvent) => {
                    await mediator.Publish(domainEvent);
                });

            await Task.WhenAll(tasks);
        }
    }
}
