using System;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Domain;
using System.Collections.Generic;

namespace ERP.EmployeeHierarchy.Domain.LeaveTimes
{
    // This is the Repository Contract defined at the Domain Layer as requisite for the Aggregate
    public interface ILeaveRequestRepository : IRepository<LeaveRequest>
    {
        LeaveRequest Add(LeaveRequest leaveRequest);

        void Update(LeaveRequest leaveRequest);

        Task<bool> Delete(Guid id);

        Task<LeaveRequest?> GetAsync(Guid id);

        // Load leave request (with approvals) that owns this approval row.
        Task<LeaveRequest?> GetByApprovalIdAsync(Guid approvalId);

        Task<List<LeaveRequest>> GetByPositionAsync(Guid positionId);
        
        Task<List<LeaveRequest>> GetByStatusAsync(string status);
    }
}