using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using EmployeeHierarchy.Application.Positions.Queries.Models;
using EmployeeHierarchy.Application.Common;
using Perago.SharedKernel.Abstraction.Application.Services;
using MediatR;
using Newtonsoft.Json.Linq;
using EmployeeHierarchy.Domain.Positions;

namespace EmployeeHierarchy.Application.Positions.Commands
{
    public class UpdatePositionCommandHandler
        : IRequestHandler<UpdatePositionCommand, PositionQueryModel>
    {
        private readonly IPositionRepository _positionRepository;
        private readonly IIdentityService _identityService;
        private readonly IMediator _mediator;

        public UpdatePositionCommandHandler(IMediator mediator,
            IPositionRepository positionRepository,
            IIdentityService identityService)
        {
            _positionRepository = positionRepository ?? throw new ArgumentNullException(nameof(positionRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<PositionQueryModel> Handle(UpdatePositionCommand message, CancellationToken cancellationToken)
        {
            var model = await _positionRepository.GetAsync(message.Id);
            if (model == null)
                return null;

            model.DepartmentId = message.DepartmentId;
            model.ParentId = message.ParentId;
            model.SetName(message.Name);
            model.SetEmployeeName(message.EmployeeName);
            model.SetDescription(message.Description);
            model.SetDepartmentName(message.DepartmentName);
            model.SetParentName(message.ParentName);

            _positionRepository.Update(model);

            var result = await _positionRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
            if (result == 0)
                return null;

            var positionQueryModel = new PositionQueryModel
            {
                Id = model.Id,
                Name = model.Name,
                EmployeeName = model.EmployeeName,
                Description = model.Description,
                DepartmentId = model.DepartmentId,
                DepartmentName = model.DepartmentName,
                ParentId = model.ParentId,
                ParentName = model.ParentName,
                CreatedAt = model.CreatedAt,
                Children = model.Children?.Select(c => new PositionQueryModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    EmployeeName = c.EmployeeName,
                    DepartmentId = c.DepartmentId,
                    ParentId = c.ParentId,
                    CreatedAt = c.CreatedAt
                }).ToList() ?? new List<PositionQueryModel>(),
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

    public class UpdatePositionCommand : IRequest<PositionQueryModel>, IAuditableCommand
    {
        [JsonIgnore]
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public Guid? ParentId { get; set; }
        public string ParentName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public object? CapturedEntity { get; set; }

        public Guid ObjectId => Id;
        public string ObjectType => "Position";
        public string Action => "Update";
    }
}
