using EmployeeHierarchy.Api.Controllers;
using EmployeeHierarchy.Application.Positions.Commands;
using EmployeeHierarchy.Application.Positions.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perago.SharedKernel.Abstraction.Application.Query.Models;

namespace EmployeeHierarchy.Api.Controllers.Positions
{
    [Authorize]
    public class PositionsController : BaseController
    {
        private readonly IPositionQuery _positionQueries;

        public PositionsController(IPositionQuery positionQueries)
        {
            _positionQueries = positionQueries ?? throw new ArgumentNullException(nameof(positionQueries));
        }

        [HttpGet]
        public async Task<IActionResult> GetTree()
        {
            var result = await _positionQueries.GetPositionsAsync(new CollectionQuery());
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePositionCommand command)
        {
            try {
                var result = await Mediator.Send(command);
                return Ok(result);
            } catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var result = await _positionQueries.GetPositionAsync(id);
                if (result == null)
                {
                    return NotFound(new { message = $"Position with ID {id} not found." });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePositionCommand command)
        {
            try {
                command.Id = id;
                await Mediator.Send(command);
                return NoContent();
            } catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try {
                var command = new DeletePositionCommand { Id = id };
                await Mediator.Send(command);
                return NoContent();
            } catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}
