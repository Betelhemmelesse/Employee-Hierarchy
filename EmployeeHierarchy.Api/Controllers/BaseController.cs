using System;
using System.Collections.Generic;
using System.Linq;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Core.Packages;
using Newtonsoft.Json.Linq;
using Perago.SharedKernel.Authorization.Models.UserInfo;

namespace EmployeeHierarchy.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseController : ControllerBase
    {
        private IMediator? _mediator;
        private string? _organizationId;
        private string? _unitId;
        private string? _personnelId;
        private string? _appKey;
        private CurrentUserInfoDto? _currentUserInfo;

        public string personnelId => _personnelId ??= HttpContext?.Request?.Headers["X-Personnel-Id"].ToString() ?? string.Empty;
        public string appKey => _appKey ??= HttpContext?.Request?.Headers["X-Application-Key"].ToString() ?? string.Empty;
        public string unitId => _unitId ??= HttpContext?.Request?.Headers["X-Unit-Id"].ToString() ?? string.Empty;
        public string organizationId => _organizationId ??= HttpContext?.Request?.Headers["X-Organization-Id"].ToString() ?? string.Empty;

        protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<IMediator>();
        protected CurrentUserInfoDto CurrentUserInfo =>
            _currentUserInfo ??= new CurrentUserInfoDto(
                UserData,
                ParseGuidOrEmpty(personnelId),
                ParseGuidOrEmpty(unitId),
                ParseGuidOrEmpty(organizationId),
                Organizations,
                appKey);

        protected UserProfileApiDto UserData => new UserProfileApiDto
        {
            FirstName = new JObject(new JProperty("en", string.Empty), new JProperty("am", string.Empty)),
            LastName = new JObject(new JProperty("en", string.Empty), new JProperty("am", string.Empty)),
            Email = string.Empty
        };

        protected List<OrganizationApiDto> Organizations => new();

        private static Guid ParseGuidOrEmpty(string? value) =>
            Guid.TryParse(value, out var g) ? g : Guid.Empty;

        /// <summary>Header <c>X-Position-Id</c>: which position is acting (cancel, update, approve, etc.).</summary>
        protected Guid? ParseActingPositionIdHeader()
        {
            var raw = HttpContext?.Request?.Headers["X-Position-Id"].ToString();
            return Guid.TryParse(raw, out var g) && g != Guid.Empty ? g : null;
        }

        protected bool CallerHasAdminRole() =>
            User.IsInRole("Admin")
            || User.Claims.Any(c =>
                c.Type.EndsWith("/role", StringComparison.OrdinalIgnoreCase)
                && string.Equals(c.Value, "Admin", StringComparison.OrdinalIgnoreCase));
    }
}
