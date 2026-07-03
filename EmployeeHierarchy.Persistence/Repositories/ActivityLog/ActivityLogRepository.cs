using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Perago.SharedKernel.Abstraction.Domain;
using EmployeeHierarchy.Domain.ActivityLog;
using ActivityLogEntity = EmployeeHierarchy.Domain.ActivityLog.ActivityLog;
using EmployeeHierarchy.Persistence.Context;
using EmployeeHierarchyContext = EmployeeHierarchy.Persistence.Context.EmployeeHierarchy;

namespace EmployeeHierarchy.Persistence.Repositories.ActivityLog
{
    public class ActivityLogRepository : IActivityLogRepository
    {
        private readonly EmployeeHierarchyContext _context;

        public IUnitOfWork UnitOfWork
        {
            get { return _context; }
        }

        public ActivityLogRepository(EmployeeHierarchyContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public ActivityLogEntity Add(ActivityLogEntity activityLog)
        {
            return _context.ActivityLogs.Add(activityLog).Entity;
        }

        public async Task<ActivityLogEntity> GetAsync(Guid id)
        {
            var activityLog = await _context.ActivityLogs.FindAsync(id);

            return activityLog;
        }

        public void Update(ActivityLogEntity activityLog)
        {
            _context.Entry(activityLog).State = EntityState.Modified;
        }

        public async void Delete(Guid id)
        {
            _context.Remove(_context.ActivityLogs.FindAsync(id).Result);
        }
    }
}