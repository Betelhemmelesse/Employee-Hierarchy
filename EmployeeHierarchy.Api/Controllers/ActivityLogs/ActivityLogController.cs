using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EmployeeHierarchy.Api.Controllers;
using EmployeeHierarchy.Api.Infrastructure.Tools;
using EmployeeHierarchy.Application.ActivityLogs.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Perago.SharedKernel.Abstraction.Application.Query.Models;

namespace EmployeeHierarchy.Api.Controllers.ActivityLogs
{
    public class ActivityLogController : BaseController
    {
        private readonly IActivityLogQuery _activityLogQueries;

        public ActivityLogController(IActivityLogQuery activityLogQueries)
        {
            _activityLogQueries = activityLogQueries ?? throw new ArgumentNullException(nameof(activityLogQueries));
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats([FromQuery] CollectionQuery query)
        {
            try
            {
                var activities = await _activityLogQueries.GetRecentActivitiesAsync(query ?? new CollectionQuery());
                return Ok(activities);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var activity = await _activityLogQueries.GetActivityLogAsync(id);
                if (activity == null)
                    return NotFound();

                return Ok(activity);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("object/{objectId}")]
        public async Task<IActionResult> GetByObjectId(Guid objectId, [FromQuery] CollectionQuery query)
        {
            try
            {
                query ??= new CollectionQuery();
                if (query.Filter == null)
                    query.Filter = new List<List<Filter>>();
                query.Filter.Add(new List<Filter>
                {
                    new Filter { Field = "object_id", Operator = "=", Value = objectId.ToString() }
                });

                var activities = await _activityLogQueries.GetRecentActivitiesAsync(query);
                return Ok(activities);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("object-type/{objectType}")]
        public async Task<IActionResult> GetByObjectType(string objectType, [FromQuery] CollectionQuery query)
        {
            try
            {
                query ??= new CollectionQuery();
                if (query.Filter == null)
                    query.Filter = new List<List<Filter>>();
                query.Filter.Add(new List<Filter>
                {
                    new Filter { Field = "object_type", Operator = "=", Value = objectType }
                });

                var activities = await _activityLogQueries.GetRecentActivitiesAsync(query);
                return Ok(activities);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [AllowAnonymous]
        [HttpPost("rehash-immudb-once")]
        public async Task<IActionResult> RehashImmuDbOnce()
        {
            try
            {
                var result = await Mediator.Send(new RehashActivityLogsCommand());
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
