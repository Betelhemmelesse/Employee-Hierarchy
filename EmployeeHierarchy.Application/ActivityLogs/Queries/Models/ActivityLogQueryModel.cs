using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using EmployeeHierarchy.Domain.ActivityLog;

namespace EmployeeHierarchy.Application.ActivityLogs.Queries.Models
{
    public class ActivityLogSummary
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Type { get; set; }
        public Guid ObjectId { get; set; }
        public string ObjectType { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public DateTime CreatedAt { get; set; }
        public JObject AdditionalData { get; set; }
        public JObject SnapshotObject { get; set; }

        /// <summary>
        /// Computed at read time from immudb; never persisted in Postgres.
        /// </summary>
        public bool Tampered { get; set; }

        internal static ActivityLog ToDomainEntity(ActivityLogSummary item)
        {
            return new ActivityLog
            {
                Id = item.Id,
                Title = item.Title ?? string.Empty,
                Message = item.Message ?? string.Empty,
                Type = item.Type ?? string.Empty,
                ObjectId = item.ObjectId,
                ObjectType = item.ObjectType ?? string.Empty,
                UserId = item.UserId,
                UserName = item.UserName ?? string.Empty,
                AdditionalData = item.AdditionalData,
                SnapshotObject = item.SnapshotObject,
                CreatedAt = item.CreatedAt
            };
        }

        internal static List<ActivityLog> ToModel(List<ActivityLogSummary> lists)
        {
            return lists.Select(x => ToDomainEntity(x)).ToList();
        }
    }

    public class ActivityLogQueryModel : ActivityLogSummary
    {
    }
}
