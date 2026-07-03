using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Newtonsoft.Json.Linq;
using Perago.SharedKernel.Abstraction.Application.Services;
using EmployeeHierarchy.Application.Common;
using ERP.EmployeeHierarchy.Application.Queries.Models;
using ERP.EmployeeHierarchy.Domain.LeaveTimes;
using EmployeeHierarchy.Domain.Positions;

namespace ERP.EmployeeHierarchy.Application.LeaveTimes.Commands
{
    public class CreateLeaveRequestCommandHandler
        : IRequestHandler<CreateLeaveRequestCommand, LeaveRequestQueryModel>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IPositionRepository _positionRepository;
        private readonly IIdentityService _identityService;
        private readonly IMediator _mediator;

        public CreateLeaveRequestCommandHandler(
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

        public async Task<LeaveRequestQueryModel> Handle(CreateLeaveRequestCommand message, CancellationToken cancellationToken)
        {
            var duration = new LeaveDuration(message.StartDate, message.EndDate);

            var model = new LeaveRequest(
                message.PositionId,
                message.EmployeeName,
                message.PositionName,
                message.DepartmentId,
                message.DepartmentName,
                message.LeaveType,
                message.Reason,
                duration);

            model.SetComments(message.Comments);

            // Level 1: immediate parent position approves (ApproverId = parent position id)
            var position = await _positionRepository.GetAsync(message.PositionId);
            if (position?.ParentId != null)
            {
                var parent = await _positionRepository.GetAsync(position.ParentId.Value);
                if (parent != null)
                {
                    var approverLabel = !string.IsNullOrWhiteSpace(parent.EmployeeName)
                        ? parent.EmployeeName.Trim()
                        : parent.Name;
                    model.AddApproval(model.Id, parent.Id, approverLabel, 1);
                }
            }

            _leaveRequestRepository.Add(model);

            var result = await _leaveRequestRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
            if (result == 0)
                return null;

            var leaveRequestQueryModel = BuildResponse(model, duration);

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
                leaveRequestQueryModel.Comments
            };

            return leaveRequestQueryModel;
        }

        private static LeaveRequestQueryModel BuildResponse(LeaveRequest model, LeaveDuration duration)
        {
            var list = new System.Collections.Generic.List<LeaveApprovalListItem>();
            foreach (var a in model.Approvals)
            {
                list.Add(new LeaveApprovalListItem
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
                });
            }

            return new LeaveRequestQueryModel
            {
                Id = model.Id,
                PositionId = model.PositionId,
                EmployeeName = model.EmployeeName,
                PositionName = model.PositionName,
                DepartmentId = model.DepartmentId,
                DepartmentName = model.DepartmentName,
                LeaveType = model.LeaveType,
                Reason = model.Reason,
                Duration = JObject.FromObject(new
                {
                    startDate = duration.StartDate,
                    endDate = duration.EndDate,
                    totalDays = duration.TotalDays
                }),
                Status = model.Status,
                Timestamp = model.Timestamp,
                Comments = model.Comments,
                ApproverName = list.FirstOrDefault(a => a.ApprovalLevel == 1)?.ApproverName ?? string.Empty,
                Approvals = list
            };
        }
    }

    public class CreateLeaveRequestCommand : IRequest<LeaveRequestQueryModel>, IAuditableCommand
    {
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

        public Guid ObjectId => Guid.Empty;
        public string ObjectType => "LeaveRequest";
        public string Action => "Create";
    }
}
