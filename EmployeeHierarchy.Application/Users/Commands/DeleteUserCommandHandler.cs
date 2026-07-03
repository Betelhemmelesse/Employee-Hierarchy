using System;
using System.Threading;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Application.Services;
using EmployeeHierarchy.Application.Common;
using MediatR;
using EmployeeHierarchy.Application.Users.Queries.Models;
using EmployeeHierarchy.Domain.Users;

namespace EmployeeHierarchy.Application.Users.Commands
{
    public class DeleteUserCommandHandler
        : IRequestHandler<DeleteUserCommand, int>
    {
        private readonly IUserRepository _userRepository;
        private readonly IIdentityService _identityService;
        private readonly IMediator _mediator;

        public DeleteUserCommandHandler(IMediator mediator,
            IUserRepository userRepository,
            IIdentityService identityService)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<int> Handle(DeleteUserCommand message, CancellationToken cancellationToken)
        {
            // TODO: Add Integration event to notify others

            var model = await _userRepository.GetAsync(message.Id);
            if (model == null)
                return 0;

            message.CapturedEntity = new
            {
                model.Id,
                model.Username,
                model.Email,
                model.Role,
                model.CreatedAt
            };

            _userRepository.Delete(message.Id);

            var result = await _userRepository.UnitOfWork.SaveEntitiesAsync(_identityService.GetUserIdentity());
            return result;
        }
    }

    /// <summary>
    /// Delete User Command Model
    /// </summary>
    public class DeleteUserCommand : IRequest<int>, IAuditableCommand
    {
        public Guid Id { get; set; }

        public object? CapturedEntity { get; set; }

        public Guid ObjectId => Id;
        public string ObjectType => "User";
        public string Action => "Delete";
    }
}
