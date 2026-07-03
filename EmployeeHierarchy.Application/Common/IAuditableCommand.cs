using System;

namespace EmployeeHierarchy.Application.Common
{
    public interface IAuditableCommand
    {
        Guid ObjectId { get; }
        string ObjectType { get; }
        string Action { get; }
        object? CapturedEntity { get; set; }
    }
}
