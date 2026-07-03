using EmployeeHierarchy.Api.Controllers;
using EmployeeHierarchy.Application.Departments.Commands;
using EmployeeHierarchy.Application.Departments.Queries;
using EmployeeHierarchy.Application.Departments.Queries.Models;
using Microsoft.AspNetCore.Mvc;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;   

namespace EmployeeHierarchy.Api.Controllers.Departments
{
    public class DepartmentsController : BaseController
    {
        private readonly IDepartmentQuery _departmentQueries;

        public DepartmentsController(IDepartmentQuery departmentQueries)
        {
            _departmentQueries = departmentQueries ?? throw new ArgumentNullException(nameof(departmentQueries));
        }


        [HttpGet]
        public async Task<ActionResult<CollectionDtoModel<DepartmentSummary>>> GetDepartments([FromQuery] CollectionQuery query)
        {
            var departments = await _departmentQueries.GetDepartmentsAsync(query);
            return Ok(departments);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var dept = await _departmentQueries.GetDepartmentAsync(id);
            if (dept == null) return NotFound();
            return Ok(dept);
        }


        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] CreateDepartmentCommand command)
        {
            try
            {
                var result = await Mediator.Send(command);
                return Ok(result);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDepartmentCommand command)
        {
            try
            {
                command.Id = id;
                var result = await Mediator.Send(command);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var command = new DeleteDepartmentCommand { Id = id };
                var affectedRows = await Mediator.Send(command);
                if (affectedRows <= 0) return NotFound();
                return NoContent();
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
