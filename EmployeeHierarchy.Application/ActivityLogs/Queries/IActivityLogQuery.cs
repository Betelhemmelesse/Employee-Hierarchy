using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using EmployeeHierarchy.Application.ActivityLogs.Queries.Models;

namespace EmployeeHierarchy.Application.ActivityLogs.Queries
{
    public interface IActivityLogQuery
    {
        Task<ActivityLogQueryModel> GetActivityLogAsync(string id);
        Task<CollectionDtoModel<ActivityLogSummary>> GetRecentActivitiesAsync(CollectionQuery query);
    }
}
