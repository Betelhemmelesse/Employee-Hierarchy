using System;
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
    public class CancelLeaveRequestCommandHandler
        : IRequestHandler<CancelLeaveRequestCommand, int>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IIdentityService _identityService;

        public CancelLeaveRequestCommandHandler(
            ILeaveRequestRepository leaveRequestRepository,
            IIdentityService identityService)
        {
            _leaveRequestRepository = leaveRequestRepository ?? throw new ArgumentNullException(nameof(leaveRequestRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        }

        public async Task<int> Handle(CancelLeaveRequestCommand message, CancellationToken cancellationToken)
        {
            var model = await _leaveRequestRepository.GetAsync(message.LeaveRequestId);
            if (model == null)
                return 0;

            if (model.Status is "Cancelled" or "Approved" or "Rejected")
                return 0;

            model.SetStatus("Cancelled");
            model.SetLastModifiedDate(DateTime.UtcNow);
            message.CapturedEntity = new
            {
                model.Id,
                model.PositionId,
                model.EmployeeName,
                model.PositionName,
                model.DepartmentId,
                model.DepartmentName,
                model.LeaveType,
                model.Reason,
                model.Status,
                model.Timestamp,
                model.Comments
            };

            _leaveRequestRepository.Update(model);

            return await _leaveRequestRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
        }
    }

    public class CancelLeaveRequestCommand : IRequest<int>, IAuditableCommand
    {
        public Guid LeaveRequestId { get; set; }

        public object? CapturedEntity { get; set; }

        public Guid ObjectId => LeaveRequestId;
        public string ObjectType => "LeaveRequest";
        public string Action => "Cancel";
    }
}
