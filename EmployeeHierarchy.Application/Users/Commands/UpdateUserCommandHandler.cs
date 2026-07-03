using System;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using EmployeeHierarchy.Application.Users.Queries.Models;
using EmployeeHierarchy.Application.Common;
using Perago.SharedKernel.Abstraction.Application.Services;
using MediatR;
using Newtonsoft.Json.Linq;
using EmployeeHierarchy.Domain.Users;

namespace EmployeeHierarchy.Application.Users.Commands
{
    public class UpdateUserCommandHandler
        : IRequestHandler<UpdateUserCommand, UserQueryModel>
    {
        private readonly IUserRepository _userRepository;
        private readonly IIdentityService _identityService;
        private readonly IMediator _mediator;

        public UpdateUserCommandHandler(IMediator mediator,
            IUserRepository userRepository,
            IIdentityService identityService)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<UserQueryModel> Handle(UpdateUserCommand message, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _userRepository.GetAsync(message.Id);
                if (model == null)
                    return null;

                model.SetUsername(message.Username);
                model.SetEmail(message.Email);
                model.SetRole(message.Role);

                _userRepository.Update(model);

                var result = await _userRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
                if (result == 0)
                    return null;

                var userQueryModel = new UserQueryModel
                {
                    Id = model.Id,
                    Username = model.Username,
                    Email = model.Email,
                    Role = model.Role,
                    CreatedAt = model.CreatedAt,
                    PasswordHash = model.PasswordHash,
                    AdditionalData = model.AdditionalData ?? new JObject(),
                    Token = null
                };

                message.CapturedEntity = new
                {
                    userQueryModel.Id,
                    userQueryModel.Username,
                    userQueryModel.Email,
                    userQueryModel.Role,
                    userQueryModel.CreatedAt
                };

                return userQueryModel;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating the user.", ex);
            }
        }
    }

    public class UpdateUserCommand : IRequest<UserQueryModel>, IAuditableCommand
    {
        [JsonIgnore]
        public Guid Id { get; set; }

        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public object? CapturedEntity { get; set; }

        public Guid ObjectId => Id;
        public string ObjectType => "User";
        public string Action => "Update";
    }
}
