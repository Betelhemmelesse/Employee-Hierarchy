using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Newtonsoft.Json;
using Perago.SharedKernel.Abstraction.Application.Services;
using EmployeeHierarchy.Application.Common;
using ERP.EmployeeHierarchy.Application.Queries.Models;
using ERP.EmployeeHierarchy.Domain.LeaveTimes;

namespace ERP.EmployeeHierarchy.Application.LeaveTimes.Commands
{
    public class AddLeaveApprovalCommandHandler
        : IRequestHandler<AddLeaveApprovalCommand, int>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IIdentityService _identityService;

        public AddLeaveApprovalCommandHandler(
            ILeaveRequestRepository leaveRequestRepository,
            IIdentityService identityService)
        {
            _leaveRequestRepository = leaveRequestRepository ?? throw new ArgumentNullException(nameof(leaveRequestRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        }

        public async Task<int> Handle(AddLeaveApprovalCommand message, CancellationToken cancellationToken)
        {
            var leaveRequest = await _leaveRequestRepository.GetAsync(message.LeaveRequestId);
            if (leaveRequest == null)
                return 0;

            if (leaveRequest.Status != "Pending")
                throw new InvalidOperationException("Additional approvals can only be added while the leave request is Pending.");

            if (leaveRequest.Approvals.Any(a => a.ApprovalLevel == message.ApprovalLevel))
                throw new InvalidOperationException($"An approval with level {message.ApprovalLevel} already exists for this leave request.");

            leaveRequest.AddApproval(
                message.LeaveRequestId,
                message.ApproverId,
                message.ApproverName,
                message.ApprovalLevel);
            var approval = leaveRequest.Approvals.LastOrDefault(a => a.ApprovalLevel == message.ApprovalLevel);
            message.CapturedEntity = approval == null
                ? null
                : new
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

            _leaveRequestRepository.Update(leaveRequest);

            return await _leaveRequestRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
        }
    }

    public class AddLeaveApprovalCommand : IRequest<int>, IAuditableCommand
    {
        public Guid LeaveRequestId { get; set; }

        // Approver's position id (<c>positions.id</c>).
        public Guid ApproverId { get; set; }

        public string ApproverName { get; set; } = string.Empty;
        public int ApprovalLevel { get; set; }

        // Set by API from JWT role (controller is also protected with Authorize(Roles = Admin)).
        [JsonIgnore]
        public bool CallerIsAdmin { get; set; }

        [JsonIgnore]
        public object? CapturedEntity { get; set; }

        public Guid ObjectId => LeaveRequestId;
        public string ObjectType => "LeaveApproval";
        public string Action => "Create";
    }
}
