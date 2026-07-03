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
    public class LeaveApprovalsController : BaseController
    {
        private readonly ILeaveApprovalQuery _leaveApprovalQueries;

        public LeaveApprovalsController(ILeaveApprovalQuery leaveApprovalQueries)
        {
            _leaveApprovalQueries = leaveApprovalQueries ?? throw new ArgumentNullException(nameof(leaveApprovalQueries));
        }

        [HttpGet]
        public async Task<IActionResult> GetLeaveApprovals([FromQuery] CollectionQuery query)
        {
            try
            {
                var result = await _leaveApprovalQueries.GetLeaveApprovalsAsync(query ?? new CollectionQuery());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // [HttpGet("{id:guid}")]
        // public async Task<IActionResult> GetLeaveApproval(Guid id)
        // {
        //     try
        //     {
        //         var result = await _leaveApprovalQueries.GetLeaveApprovalAsync(id);
        //         if (result == null) return NotFound();
        //         return Ok(result);
        //     }
        //     catch (Exception ex)
        //     {
        //         return BadRequest(ex.Message);
        //     }
        // }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddLeaveApproval([FromBody] AddLeaveApprovalCommand command)
        {
            try
            {   
                var result = await Mediator.Send(command);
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

        [HttpPost("{id:guid}/approve")]
        [Consumes("application/json", "application/json-patch+json", "text/json")]
        public async Task<IActionResult> ApproveLeaveApproval(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ApproveLeaveApprovalCommand? command)
        {
            try
            {
                command ??= new ApproveLeaveApprovalCommand();
                command.LeaveRequestOrApprovalRowId = id;
                if (command.ApprovalId == null || command.ApprovalId == Guid.Empty)
                    return BadRequest("Send JSON field approvalId (approver position id).");

                var result = await Mediator.Send(command);
                return result > 0 ? Ok() : BadRequest("Save returned no rows.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id:guid}/reject")]
        [Consumes("application/json", "application/json-patch+json", "text/json")]
        public async Task<IActionResult> RejectLeaveApproval(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RejectLeaveApprovalCommand? command)
        {
            try
            {
                command ??= new RejectLeaveApprovalCommand();
                command.LeaveRequestOrApprovalRowId = id;
                if (command.ApprovalId == null || command.ApprovalId == Guid.Empty)
                    return BadRequest("Send JSON field approvalId (approver position id).");

                var result = await Mediator.Send(command);
                return result > 0 ? Ok() : BadRequest("Save returned no rows.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
