using System;
using System.Threading;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Application.Services;
using EmployeeHierarchy.Application.Common;
using MediatR;
using EmployeeHierarchy.Application.Positions.Queries.Models;
using EmployeeHierarchy.Domain.Positions;

namespace EmployeeHierarchy.Application.Positions.Commands
{
    public class DeletePositionCommandHandler
        : IRequestHandler<DeletePositionCommand, int>
    {
        private readonly IPositionRepository _positionRepository;
        private readonly IIdentityService _identityService;
        private readonly IMediator _mediator;

        public DeletePositionCommandHandler(IMediator mediator,
            IPositionRepository positionRepository,
            IIdentityService identityService)
        {
            _positionRepository = positionRepository ?? throw new ArgumentNullException(nameof(positionRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<int> Handle(DeletePositionCommand message, CancellationToken cancellationToken)
        {
            // TODO: Add Integration event to notify others

            var model = await _positionRepository.GetAsync(message.Id);
            if (model == null)
                return 0;

            message.CapturedEntity = new
            {
                model.Id,
                model.Name,
                model.EmployeeName,
                model.Description,
                model.DepartmentId,
                model.DepartmentName,
                model.ParentId,
                model.ParentName,
                model.CreatedAt
            };

            _positionRepository.Delete(message.Id);

            var result = await _positionRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
            return result;
        }
    }

    /// <summary>
    /// Delete Position Command Model
    /// </summary>
    public class DeletePositionCommand : IRequest<int>, IAuditableCommand
    {
        public Guid Id { get; set; }

        public object? CapturedEntity { get; set; }

        public Guid ObjectId => Id;
        public string ObjectType => "Position";
        public string Action => "Delete";
    }
}
