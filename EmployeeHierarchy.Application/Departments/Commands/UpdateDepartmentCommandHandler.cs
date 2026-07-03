using System;
using System.Threading;
using System.Threading.Tasks;
using EmployeeHierarchy.Application.Departments.Queries.Models;
using EmployeeHierarchy.Application.Common;
using EmployeeHierarchy.Domain.Departments;
using MediatR;
using Newtonsoft.Json.Linq;
using Perago.SharedKernel.Abstraction.Application.Services;

namespace EmployeeHierarchy.Application.Departments.Commands
{
    public class UpdateDepartmentCommandHandler
        : IRequestHandler<UpdateDepartmentCommand, DepartmentQueryModel>
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IIdentityService _identityService;
        private readonly IMediator _mediator;

        public UpdateDepartmentCommandHandler(
            IMediator mediator,
            IDepartmentRepository departmentRepository,
            IIdentityService identityService)
        {
            _departmentRepository = departmentRepository ?? throw new ArgumentNullException(nameof(departmentRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<DepartmentQueryModel> Handle(UpdateDepartmentCommand message, CancellationToken cancellationToken)
        {
            var model = await _departmentRepository.GetByIdAsync(message.Id);
            if (model == null)
                return null;

            model.SetName(message.Name);

            var result = await _departmentRepository.UnitOfWork
                .SaveEntitiesAsync(_identityService.GetUserIdentity());

            if (result == 0)
                return null;

            var departmentQueryModel = new DepartmentQueryModel
            {
                Id = model.Id,
                Name = model.Name,
                CreatedAt = model.CreatedAt,
                PositionCount = model.Positions?.Count ?? 0,
                AdditionalData = new JObject()
            };

            message.CapturedEntity = new
            {
                departmentQueryModel.Id,
                departmentQueryModel.Name,
                departmentQueryModel.CreatedAt,
                departmentQueryModel.PositionCount
            };

            return departmentQueryModel;
        }
    }

    public class UpdateDepartmentCommand : IRequest<DepartmentQueryModel>, IAuditableCommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public object? CapturedEntity { get; set; }

        public Guid ObjectId => Id;
        public string ObjectType => "Department";
        public string Action => "Update";
    }
}
