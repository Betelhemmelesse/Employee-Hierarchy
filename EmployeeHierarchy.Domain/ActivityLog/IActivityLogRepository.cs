using System;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Domain;

namespace EmployeeHierarchy.Domain.ActivityLog
{
    //This is just the RepositoryContracts or Interface defined at the Domain Layer as requisite for each Aggregate
    public interface IActivityLogRepository : IRepository<ActivityLog>
    {
        ActivityLog Add(ActivityLog activityLog);

        void Update(ActivityLog activityLog);

        void Delete(Guid id);

        Task<ActivityLog> GetAsync(Guid id);
    }
}