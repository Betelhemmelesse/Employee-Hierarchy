using System;
using Newtonsoft.Json.Linq;
using Perago.SharedKernel.Abstraction.Domain;

namespace EmployeeHierarchy.Domain.ActivityLog
{
    public class ActivityLog : Entity<Guid>, IAggregateRoot
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;       
        public string Message { get; set; } = string.Empty;     
        public string Type { get; set; } = string.Empty;
        public Guid ObjectId { get; set; }
        public string ObjectType { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public JObject AdditionalData { get; set; }
        public JObject SnapshotObject { get; set; }
    }
}