using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EmployeeHierarchy.Application.Positions.Queries.Models;
using EmployeeHierarchy.Application.Common;
using Perago.SharedKernel.Abstraction.Application.Services;
using MediatR;
using Newtonsoft.Json.Linq;
using Microsoft.EntityFrameworkCore;
using EmployeeHierarchy.Domain.Departments;
using EmployeeHierarchy.Domain.Positions;

namespace EmployeeHierarchy.Application.Positions.Commands
{
    public class CreatePositionCommandHandler
        : IRequestHandler<CreatePositionCommand, PositionQueryModel>
    {
        private readonly IPositionRepository _positionRepository;
        private readonly IIdentityService _identityService;
        private readonly IMediator _mediator;

        public CreatePositionCommandHandler(IMediator mediator,
            IPositionRepository positionRepository,
            IIdentityService identityService)
        {
            _positionRepository = positionRepository ?? throw new ArgumentNullException(nameof(positionRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<PositionQueryModel> Handle(CreatePositionCommand message, CancellationToken cancellationToken)
        {
            // TODO: Add Integration events to notify others
            var dbContext = _positionRepository.UnitOfWork as DbContext
                ?? throw new InvalidOperationException("Unit of work must be a DbContext.");

            var department = await dbContext.Set<Department>()
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == message.DepartmentId, cancellationToken);
            if (department == null)
                throw new Exception("Department not found.");

            var departmentName = department.Name ?? string.Empty;
            var parentName = string.Empty;

            if (message.ParentId.HasValue)
            {
                var parent = await dbContext.Set<Position>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == message.ParentId.Value, cancellationToken);

                if (parent == null)
                    throw new Exception("Parent position not found.");

                parentName = parent.Name ?? string.Empty;
            }

            // Rule: Only one root allowed? (Optional, usually true for Hierarchy)
            if (message.ParentId == null)
            {
                var existingPositions = await dbContext.Set<Position>().ToListAsync(cancellationToken);
                if (existingPositions.Any(p => p.ParentId == null))
                    throw new Exception("A Root position (CEO) already exists.");
            }

            var model = new Position(
                message.Name,
                message.EmployeeName,
                message.Description ?? string.Empty,
                departmentName,
                parentName,
                message.DepartmentId,
                message.ParentId);

            _positionRepository.Add(model);

            var result = await _positionRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
            if (result == 0)
                return null;

            var positionQueryModel = new PositionQueryModel
            {
                Id = model.Id,
                Name = message.Name,
                EmployeeName = message.EmployeeName,
                Description = model.Description,
                DepartmentId = message.DepartmentId,
                DepartmentName = departmentName,
                ParentId = message.ParentId,
                ParentName = model.ParentName,
                CreatedAt = model.CreatedAt,
                Children = new List<PositionQueryModel>(),
                AdditionalData = new JObject()
            };

            message.CapturedEntity = new
            {
                positionQueryModel.Id,
                positionQueryModel.Name,
                positionQueryModel.EmployeeName,
                positionQueryModel.Description,
                positionQueryModel.DepartmentId,
                positionQueryModel.DepartmentName,
                positionQueryModel.ParentId,
                positionQueryModel.ParentName,
                positionQueryModel.CreatedAt
            };

            return positionQueryModel;
        }
    }

    public class CreatePositionCommand : IRequest<PositionQueryModel>, IAuditableCommand
    {
        public string Name { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Guid DepartmentId { get; set; }
        public Guid? ParentId { get; set; }
        public object? CapturedEntity { get; set; }

        public Guid ObjectId => Guid.Empty;
        public string ObjectType => "Position";
        public string Action => "Create";
    }
}
