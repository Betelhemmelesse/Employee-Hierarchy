using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Newtonsoft.Json;
using Perago.SharedKernel.Abstraction.Application.Services;
using EmployeeHierarchy.Application.Common;
using ERP.EmployeeHierarchy.Application.LeaveTimes;
using ERP.EmployeeHierarchy.Application.Queries.Models;
using ERP.EmployeeHierarchy.Domain.LeaveTimes;

namespace ERP.EmployeeHierarchy.Application.LeaveTimes.Commands
{
    public class ApproveLeaveApprovalCommandHandler
        : IRequestHandler<ApproveLeaveApprovalCommand, int>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IIdentityService _identityService;

        public ApproveLeaveApprovalCommandHandler(
            ILeaveRequestRepository leaveRequestRepository,
            IIdentityService identityService)
        {
            _leaveRequestRepository = leaveRequestRepository ?? throw new ArgumentNullException(nameof(leaveRequestRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        }

        public async Task<int> Handle(ApproveLeaveApprovalCommand message, CancellationToken cancellationToken)
        {
            if (message.ApprovalId == null || message.ApprovalId == Guid.Empty)
                throw new InvalidOperationException("approvalId (approver position id) is required.");

            var (leaveRequest, approval) = await LeaveApprovalActions.ResolveAsync(
                _leaveRequestRepository,
                message.ApprovalId.Value,
                message.LeaveRequestOrApprovalRowId,
                cancellationToken);

            LeaveApprovalActions.EnsureLeaveRequestAllowsApprovalActions(leaveRequest);

            if (approval.Status != "Pending")
                throw new InvalidOperationException("This approval has already been acted on.");

            approval.SetStatus("Approved");
            approval.SetActionDate(DateTime.UtcNow);
            approval.SetComments(message.Comments ?? string.Empty);
            message.CapturedEntity = new
            {
                approval.Id,
                approval.LeaveRequestId,
                approval.ApproverId,
                approval.ApproverName,
                approval.Status,
                approval.Comments,
                approval.ApprovalLevel,
                approval.ActionDate,
                approval.Timestamp
            };

            leaveRequest.RecalculateOverallStatusFromApprovals();
            leaveRequest.SetLastModifiedDate(DateTime.UtcNow);

            _leaveRequestRepository.Update(leaveRequest);

            return await _leaveRequestRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
        }
    }


    public class ApproveLeaveApprovalCommand : IRequest<int>, IAuditableCommand
    {
        [JsonIgnore]
        public Guid LeaveRequestOrApprovalRowId { get; set; }

        /// <summary>Alias for approver position id (what clients send).</summary>
        [JsonProperty("approvalId")]
        public Guid? ApprovalId { get; set; }

        public string Comments { get; set; } = string.Empty;

        [JsonIgnore]
        public object? CapturedEntity { get; set; }

        public Guid ObjectId => LeaveRequestOrApprovalRowId != Guid.Empty
            ? LeaveRequestOrApprovalRowId
            : ApprovalId ?? Guid.Empty;
        public string ObjectType => "LeaveApproval";
        public string Action => "Approve";
    }
}
