using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EmployeeHierarchy.Application.Users.Queries.Models;
using EmployeeHierarchy.Application.Common;
using Perago.SharedKernel.Abstraction.Application.Services;
using MediatR;
using Newtonsoft.Json.Linq;
using EmployeeHierarchy.Domain.Users;
using BCrypt.Net;

namespace EmployeeHierarchy.Application.Users.Commands
{
    public class RegisterCommandHandler
        : IRequestHandler<RegisterCommand, UserQueryModel>
    {
        private readonly IUserRepository _userRepository;
        private readonly IIdentityService _identityService;
        private readonly IMediator _mediator;

        public RegisterCommandHandler(IMediator mediator,
            IUserRepository userRepository,
            IIdentityService identityService)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<UserQueryModel> Handle(RegisterCommand message, CancellationToken cancellationToken)
        {
            // TODO: Add Integration events to notify others

            // Check if username already exists
            var existingUsers = await _userRepository.GetAllAsync();
            var existingUserByUsername = existingUsers.FirstOrDefault(u => u.Username == message.Username);
            if (existingUserByUsername != null)
                throw new Exception("Username already exists");

            // Check if email already exists
            var existingUserByEmail = existingUsers.FirstOrDefault(u => u.Email == message.Email);
            if (existingUserByEmail != null)
                throw new Exception("Email is already in use");

            bool isFirstUser = true; // TODO: Implement proper check
            string assignedRole = isFirstUser ? "Admin" : "User";

            var model = new User(message.Username, message.Email, BCrypt.Net.BCrypt.HashPassword(message.Password), assignedRole);

            _userRepository.Add(model);

            var result = await _userRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
            if (result == 0)
                return null;

            var userQueryModel = new UserQueryModel
            {
                Id = model.Id,
                Username = message.Username,
                Email = message.Email,
                Role = assignedRole,
                CreatedAt = model.CreatedAt,
                PasswordHash = model.PasswordHash,
                AdditionalData = new JObject()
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
    }

    public class RegisterCommand : IRequest<UserQueryModel>, IAuditableCommand
    {
        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
        public object? CapturedEntity { get; set; }

        public Guid ObjectId => Guid.Empty;
        public string ObjectType => "User";
        public string Action => "Create";
    }
}
