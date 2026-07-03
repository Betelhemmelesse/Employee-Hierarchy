using System;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace EmployeeHierarchy.Application.Common
{
    public interface IActivityLogContentBuilder
    {
        Task<string> ResolveUserNameAsync(Guid userId, CancellationToken cancellationToken);
        (string Title, string Message) BuildTitleAndMessage(string objectType, string action, string actorLabel);
        JObject? BuildAdditionalData(object? payload);
    }
}
