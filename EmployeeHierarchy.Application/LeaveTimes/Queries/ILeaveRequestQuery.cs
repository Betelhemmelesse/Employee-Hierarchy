using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using ERP.EmployeeHierarchy.Application.Queries.Models;

namespace ERP.EmployeeHierarchy.Application.LeaveTimes.Queries
{
    public interface ILeaveRequestQuery
    {
        Task<LeaveRequestQueryModel> GetLeaveRequestAsync(Guid id);
        
        Task<CollectionDtoModel<LeaveRequestSummary>> GetLeaveRequestsAsync(CollectionQuery query);
    }
}