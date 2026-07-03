using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using ERP.EmployeeHierarchy.Application.Queries.Models;

namespace ERP.EmployeeHierarchy.Application.LeaveTimes.Queries
{
    public interface ILeaveApprovalQuery
    { 
        Task<LeaveApprovalQueryModel> GetLeaveApprovalAsync(Guid id);
        
        Task<CollectionDtoModel<LeaveApprovalSummary>> GetLeaveApprovalsAsync(CollectionQuery query);
    }
}