using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Newtonsoft.Json.Linq;
using Perago.SharedKernel.Abstraction.Application.Services;
using EmployeeHierarchy.Application.Common;
using ERP.EmployeeHierarchy.Application.Queries.Models;
using ERP.EmployeeHierarchy.Domain.LeaveTimes;
using EmployeeHierarchy.Domain.Positions;
using Newtonsoft.Json;

namespace ERP.EmployeeHierarchy.Application.LeaveTimes.Commands
{
    public class UpdateLeaveRequestCommandHandler
        : IRequestHandler<UpdateLeaveRequestCommand, LeaveRequestQueryModel>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IPositionRepository _positionRepository;
        private readonly IIdentityService _identityService;
        private readonly IMediator _mediator;

        public UpdateLeaveRequestCommandHandler(
            IMediator mediator,
            ILeaveRequestRepository leaveRequestRepository,
            IPositionRepository positionRepository,
            IIdentityService identityService)
        {
            _leaveRequestRepository = leaveRequestRepository ?? throw new ArgumentNullException(nameof(leaveRequestRepository));
            _positionRepository = positionRepository ?? throw new ArgumentNullException(nameof(positionRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<LeaveRequestQueryModel> Handle(UpdateLeaveRequestCommand message, CancellationToken cancellationToken)
        {
            var model = await _leaveRequestRepository.GetAsync(message.Id);
            if (model == null)
                return null;

            if (model.Status != "Pending")
                throw new InvalidOperationException("Only leave requests in Pending status can be updated.");

            model.SetPositionId(message.PositionId);
            model.SetEmployeeName(message.EmployeeName);
            model.SetPositionName(message.PositionName);
            model.SetDepartmentId(message.DepartmentId);
            model.SetDepartmentName(message.DepartmentName);
            model.SetLeaveType(message.LeaveType);
            model.SetReason(message.Reason);
            model.SetComments(message.Comments);
            model.SetLastModifiedDate(DateTime.UtcNow);

            var duration = new LeaveDuration(message.StartDate, message.EndDate);
            model.SetDuration(duration);

            _leaveRequestRepository.Update(model);

            var result = await _leaveRequestRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
            if (result == 0)
                return null;

            var reloaded = await _leaveRequestRepository.GetAsync(message.Id);

            var approverName = string.Empty;
            var position = await _positionRepository.GetAsync(message.PositionId);
            if (position?.ParentId != null)
            {
                var parent = await _positionRepository.GetAsync(position.ParentId.Value);
                approverName = parent?.EmployeeName ?? string.Empty;
            }

            var leaveRequestQueryModel = new LeaveRequestQueryModel
            {
                Id = reloaded.Id,
                PositionId = reloaded.PositionId,
                EmployeeName = reloaded.EmployeeName,
                PositionName = reloaded.PositionName,
                DepartmentId = reloaded.DepartmentId,
                DepartmentName = reloaded.DepartmentName,
                LeaveType = reloaded.LeaveType,
                Reason = reloaded.Reason,
                Duration = JObject.FromObject(new
                {
                    startDate = duration.StartDate,
                    endDate = duration.EndDate,
                    totalDays = duration.TotalDays
                }),
                Status = reloaded.Status,
                Timestamp = reloaded.Timestamp,
                LastModifiedDate = reloaded.LastModifiedDate,
                Comments = reloaded.Comments,
                ApproverName = approverName,
                Approvals = reloaded.Approvals.Select(a => new LeaveApprovalListItem
                {
                    Id = a.Id,
                    LeaveRequestId = a.LeaveRequestId,
                    ApproverId = a.ApproverId,
                    ApproverName = a.ApproverName,
                    Status = a.Status,
                    Comments = a.Comments,
                    ApprovalLevel = a.ApprovalLevel,
                    ActionDate = a.ActionDate,
                    Timestamp = a.Timestamp
                }).ToList()
            };

            message.CapturedEntity = new
            {
                leaveRequestQueryModel.Id,
                leaveRequestQueryModel.PositionId,
                leaveRequestQueryModel.EmployeeName,
                leaveRequestQueryModel.PositionName,
                leaveRequestQueryModel.DepartmentId,
                leaveRequestQueryModel.DepartmentName,
                leaveRequestQueryModel.LeaveType,
                leaveRequestQueryModel.Reason,
                leaveRequestQueryModel.Status,
                leaveRequestQueryModel.Timestamp,
                leaveRequestQueryModel.LastModifiedDate,
                leaveRequestQueryModel.Comments
            };

            return leaveRequestQueryModel;
        }
    }

    public class UpdateLeaveRequestCommand : IRequest<LeaveRequestQueryModel>, IAuditableCommand
    {
        public Guid Id { get; set; }
        public Guid PositionId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string PositionName { get; set; } = string.Empty;
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string LeaveType { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Comments { get; set; } = string.Empty;
        public object? CapturedEntity { get; set; }

        public Guid ObjectId => Id;
        public string ObjectType => "LeaveRequest";
        public string Action => "Update";
    }
}
