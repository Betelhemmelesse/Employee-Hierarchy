using System;

namespace EmployeeHierarchy.Application.Common
{
    public interface IHasId
    {
        Guid Id { get; }
    }
}
