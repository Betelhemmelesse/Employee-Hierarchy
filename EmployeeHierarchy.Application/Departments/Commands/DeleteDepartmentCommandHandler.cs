using System;
using System.Threading;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Application.Services;
using EmployeeHierarchy.Application.Departments.Queries.Models;
using EmployeeHierarchy.Application.Common;
using MediatR;
using EmployeeHierarchy.Domain.Departments;

namespace EmployeeHierarchy.Application.Departments.Commands
{
    public class DeleteDepartmentCommandHandler
        : IRequestHandler<DeleteDepartmentCommand, int>
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IIdentityService _identityService;
        private readonly IMediator _mediator;

        public DeleteDepartmentCommandHandler(IMediator mediator,
            IDepartmentRepository departmentRepository,
            IIdentityService identityService)
        {
            _departmentRepository = departmentRepository ?? throw new ArgumentNullException(nameof(departmentRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<int> Handle(DeleteDepartmentCommand message, CancellationToken cancellationToken)
        {
            // TODO: Add Integration event to notify others

            var model = await _departmentRepository.GetAsync(message.Id);
            if (model == null)
                return 0;

            message.CapturedEntity = new
            {
                model.Id,
                model.Name,
                model.CreatedAt,
                PositionCount = model.Positions?.Count ?? 0
            };

            _departmentRepository.Delete(message.Id);

            var result = await _departmentRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
            return result;
        }
    }

    /// <summary>
    /// Delete Department Command Model
    /// </summary>
    public class DeleteDepartmentCommand : IRequest<int>, IAuditableCommand
    {
        public Guid Id { get; set; }

        public object? CapturedEntity { get; set; }

        public Guid ObjectId => Id;
        public string ObjectType => "Department";
        public string Action => "Delete";
    }
}
