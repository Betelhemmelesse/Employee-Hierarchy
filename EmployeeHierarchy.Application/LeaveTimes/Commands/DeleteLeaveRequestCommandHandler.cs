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
    public class DeleteLeaveRequestCommandHandler
        : IRequestHandler<DeleteLeaveRequestCommand, int>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly IIdentityService _identityService;

        public DeleteLeaveRequestCommandHandler(
            ILeaveRequestRepository leaveRequestRepository,
            IIdentityService identityService)
        {
            _leaveRequestRepository = leaveRequestRepository ?? throw new ArgumentNullException(nameof(leaveRequestRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
        }

        public async Task<int> Handle(DeleteLeaveRequestCommand message, CancellationToken cancellationToken)
        {
            var model = await _leaveRequestRepository.GetAsync(message.Id);
            if (model == null)
                return 0;

            var isCreator = message.ActingPositionId is { } ap && ap != Guid.Empty && model.PositionId == ap;
            if (!isCreator && !message.CallerIsAdmin)
                throw new UnauthorizedAccessException("Only the owning position (X-Position-Id) or an Admin can delete this leave request.");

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

            await _leaveRequestRepository.Delete(message.Id);

            return await _leaveRequestRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
        }
    }

    public class DeleteLeaveRequestCommand : IRequest<int>, IAuditableCommand
    {
        public Guid Id { get; set; }

        [JsonIgnore]
        public Guid? ActingPositionId { get; set; }

        [JsonIgnore]
        public bool CallerIsAdmin { get; set; }

        public object? CapturedEntity { get; set; }

        public Guid ObjectId => Id;
        public string ObjectType => "LeaveRequest";
        public string Action => "Delete";
    }
}
