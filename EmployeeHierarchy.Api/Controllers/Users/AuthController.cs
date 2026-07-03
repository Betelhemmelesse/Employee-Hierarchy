using EmployeeHierarchy.Api.Controllers;
using EmployeeHierarchy.Application.Users.Commands;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeHierarchy.Api.Controllers.Users
{
    public class AuthController : BaseController
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command)
        {
            try
            {
                await Mediator.Send(command);
                return Ok(new { message = "User registered successfully" });
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            try
            {
                var response = await Mediator.Send(command);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
