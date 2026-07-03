using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.EmployeeHierarchy.Domain.LeaveTimes;

namespace ERP.EmployeeHierarchy.Application.LeaveTimes
{

    internal static class LeaveApprovalActions
    {
        public static async Task<(LeaveRequest LeaveRequest, LeaveApproval Approval)> ResolveAsync(
            ILeaveRequestRepository repository,
            Guid approverPositionId,
            Guid routeId,
            CancellationToken cancellationToken)
        {
            if (approverPositionId == Guid.Empty)
                throw new InvalidOperationException("Approver position id is required.");

            var viaApprovalRow = await repository.GetByApprovalIdAsync(routeId);
            if (viaApprovalRow != null)
            {
                var approval = viaApprovalRow.Approvals.FirstOrDefault(a => a.Id == routeId);
                if (approval == null)
                    throw new InvalidOperationException("Approval data is inconsistent.");

                if (approval.ApproverId != approverPositionId)
                    throw new InvalidOperationException(
                        "This approval step is not assigned to the approver position you provided.");

                return (viaApprovalRow, approval);
            }

            var viaLeaveRequest = await repository.GetAsync(routeId);
            if (viaLeaveRequest == null)
                throw new KeyNotFoundException(
                    "No leave request or approval row exists for this route id. Use leave_requests.id or leave_approvals.id.");

            var pendingForPosition = viaLeaveRequest.Approvals
                .Where(a => a.ApproverId == approverPositionId && a.Status == "Pending")
                .OrderBy(a => a.ApprovalLevel)
                .FirstOrDefault();

            if (pendingForPosition == null)
                throw new InvalidOperationException(
                    "No pending approval for this leave request matches the approver position you provided.");

            return (viaLeaveRequest, pendingForPosition);
        }

        public static void EnsureLeaveRequestAllowsApprovalActions(LeaveRequest leaveRequest)
        {
            if (leaveRequest.Status == "Cancelled")
                throw new InvalidOperationException("Cancelled leave requests cannot be approved or rejected.");

            if (leaveRequest.Status is "Approved" or "Rejected")
                throw new InvalidOperationException("This leave request is already fully approved or rejected.");
        }
    }
}
