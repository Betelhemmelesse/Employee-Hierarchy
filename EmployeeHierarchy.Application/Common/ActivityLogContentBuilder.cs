using System;
using System.Threading;
using System.Threading.Tasks;
using EmployeeHierarchy.Application.Users.Queries;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;

namespace EmployeeHierarchy.Application.Common
{
    public class ActivityLogContentBuilder : IActivityLogContentBuilder
    {
        private readonly IUserQuery _userQuery;
        private readonly ILogger<ActivityLogContentBuilder> _logger;

        public ActivityLogContentBuilder(IUserQuery userQuery, ILogger<ActivityLogContentBuilder> logger)
        {
            _userQuery = userQuery;
            _logger = logger;
        }

        public async Task<string> ResolveUserNameAsync(Guid userId, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userQuery.GetUserAsync(userId);
                if (user == null)
                    return "Unknown";

                if (!string.IsNullOrWhiteSpace(user.Username))
                    return user.Username;

                if (!string.IsNullOrWhiteSpace(user.Email))
                    return user.Email;

                return "Unknown";
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to resolve username for personnel id {UserId}.", userId);
                return "Unknown";
            }
        }

        public (string Title, string Message) BuildTitleAndMessage(string objectType, string action, string actorLabel)
        {
            var verbPastTense = action switch
            {
                "Create" => "created",
                "Update" => "updated",
                "Delete" => "deleted",
                "Cancel" => "cancelled",
                "Approve" => "approved",
                "Reject" => "rejected",
                _ => action.ToLowerInvariant()
            };

            var subject = string.IsNullOrWhiteSpace(objectType) ? "Object" : objectType;
            var actor = string.IsNullOrWhiteSpace(actorLabel) ? "an unknown user" : actorLabel;
            return (
                $"{subject} {verbPastTense}",
                $"{subject} was {verbPastTense} by {actor}");
        }

        public JObject? BuildAdditionalData(object? payload)
        {
            if (payload == null)
                return null;

            try
            {
                if (payload is JObject jObject)
                    return jObject;

                if (payload is JToken token)
                    return new JObject { ["value"] = token };

                return JObject.FromObject(payload);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to serialize audit payload of type {PayloadType}.", payload.GetType().FullName);
                return null;
            }
        }
    }
}
