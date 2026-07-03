using System;
using EmployeeHierarchy.Api.Controllers;
using ERP.EmployeeHierarchy.Application.LeaveTimes.Commands;
using ERP.EmployeeHierarchy.Application.LeaveTimes.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Perago.SharedKernel.Abstraction.Application.Query.Models;

namespace EmployeeHierarchy.Api.Controllers.LeaveRequests
{
    [Authorize]
    public class LeaveRequestsController : BaseController
    {
        private readonly ILeaveRequestQuery _leaveRequestQueries;

        public LeaveRequestsController(ILeaveRequestQuery leaveRequestQueries)
        {
            _leaveRequestQueries = leaveRequestQueries ?? throw new ArgumentNullException(nameof(leaveRequestQueries));
        }

        [HttpGet]
        public async Task<IActionResult> GetLeaveRequests([FromQuery] CollectionQuery query)
        {
            try
            {
                var result = await _leaveRequestQueries.GetLeaveRequestsAsync(query ?? new CollectionQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetLeaveRequest(Guid id)
        {
            try
            {
                var result = await _leaveRequestQueries.GetLeaveRequestAsync(id);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateLeaveRequest([FromBody] CreateLeaveRequestCommand command)
        {
            try
            {
                var result = await Mediator.Send(command);
                return result != null ? Ok(result) : (IActionResult)BadRequest();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateLeaveRequest(Guid id, [FromBody] UpdateLeaveRequestCommand command)
        {
            try
            {
                command.Id = id;
                var result = await Mediator.Send(command);
                return result != null ? Ok(result) : (IActionResult)BadRequest();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteLeaveRequest(Guid id)
        {
            try
            {
                var result = await Mediator.Send(new DeleteLeaveRequestCommand
                {
                    Id = id,
                    ActingPositionId = ParseActingPositionIdHeader(),
                    CallerIsAdmin = CallerHasAdminRole()
                });
                return result > 0 ? Ok() : (IActionResult)BadRequest();
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id:guid}/cancel")]
        public async Task<IActionResult> CancelLeaveRequest(Guid id)
        {
            try
            {
                var result = await Mediator.Send(new CancelLeaveRequestCommand
                {
                    LeaveRequestId = id,
                });
                return result > 0 ? Ok() : (IActionResult)BadRequest();
            }

            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Approve/Reject endpoints are intentionally hosted under `LeaveApprovalsController`.
    }
}
