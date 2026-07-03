using EmployeeHierarchy.Api.Controllers;
using EmployeeHierarchy.Application.Users.Commands;
using EmployeeHierarchy.Application.Users.Queries;
using EmployeeHierarchy.Application.Users.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using Perago.SharedKernel.Abstraction.Application.Services;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace EmployeeHierarchy.Api.Controllers.Users
{
    [AllowAnonymous]
    public class UsersController : BaseController
    {
        private readonly IUserQuery _userQueries;
        private readonly IIdentityService _identityService;
        private readonly IConfiguration _configuration;

        public UsersController(IUserQuery userQueries, IIdentityService identityService, IConfiguration configuration)
        {
            _userQueries = userQueries ?? throw new ArgumentNullException(nameof(userQueries));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        [HttpPost("register")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            try
            {
                var commandResult = await Mediator.Send(command);

                return commandResult != null ? Ok(commandResult) : (IActionResult)BadRequest();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserCommand command)
        {
            try
            {
                command.Id = id;
                var commandResult = await Mediator.Send(command);

                return commandResult != null ? Ok(commandResult) : (IActionResult)BadRequest();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            try
            {
                var command = new DeleteUserCommand { Id = id };
                var commandResult = await Mediator.Send(command);

                return commandResult > 0 ? Ok() : (IActionResult)BadRequest();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(UserQueryModel), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> GetUser(Guid id)
        {
            try
            {
                var result = await _userQueries.GetUserAsync(id);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [HttpGet]
        [ProducesResponseType(typeof(CollectionDtoModel<UserSummary>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetUsers([FromQuery()] CollectionQuery query)
        {
            try
            {
                var result = await _userQueries.GetUsersAsync(query);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}
