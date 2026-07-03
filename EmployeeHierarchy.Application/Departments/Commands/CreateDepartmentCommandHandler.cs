using System;
using System.Threading;
using System.Threading.Tasks;
using EmployeeHierarchy.Application.Departments.Queries.Models;
using EmployeeHierarchy.Application.Common;
using Perago.SharedKernel.Abstraction.Application.Services;
using MediatR;
using Newtonsoft.Json.Linq;
using EmployeeHierarchy.Domain.Departments;

namespace EmployeeHierarchy.Application.Departments.Commands
{
    public class CreateDepartmentCommandHandler
        : IRequestHandler<CreateDepartmentCommand, DepartmentQueryModel>
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IIdentityService _identityService;
        private readonly IMediator _mediator;

        public CreateDepartmentCommandHandler(IMediator mediator,
            IDepartmentRepository departmentRepository,
            IIdentityService identityService)
        {
            _departmentRepository = departmentRepository ?? throw new ArgumentNullException(nameof(departmentRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<DepartmentQueryModel> Handle(CreateDepartmentCommand message, CancellationToken cancellationToken)
        {
            // TODO: Add Integration events to notify others

            var model = new Department(message.Name);

            _departmentRepository.Add(model);

            var result = await _departmentRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
            if (result == 0)
                return null;

            var departmentQueryModel = new DepartmentQueryModel
            {
                Id = model.Id,
                Name = message.Name,
                CreatedAt = model.CreatedAt,
                PositionCount = 0,
                Description = new JObject()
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

    public class CreateDepartmentCommand : IRequest<DepartmentQueryModel>, IAuditableCommand
    {
        public string Name { get; set; } = string.Empty;
        public object? CapturedEntity { get; set; }

        public Guid ObjectId => Guid.Empty;
        public string ObjectType => "Department";
        public string Action => "Create";
    }
}
