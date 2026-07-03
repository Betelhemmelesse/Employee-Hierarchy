using System;
using Microsoft.AspNetCore.Http;
using Perago.SharedKernel.Abstraction.Application.Services;

namespace EmployeeHierarchy.Api.Infrastructure.Services
{
    public class IdentityService : IIdentityService
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public IdentityService(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor ?? throw new ArgumentNullException(nameof(contextAccessor));
        }

        public string GetUserIdentity()
        {
            var sub = _contextAccessor.HttpContext?.User?.FindFirst("sub");
            return sub?.Value;
        }
    }
}
