using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using EmployeeHierarchy.Application.Departments.Queries.Models;

namespace EmployeeHierarchy.Application.Departments.Queries
{
    public interface IDepartmentQuery
    {
        Task<DepartmentQueryModel> GetDepartmentAsync(Guid id);
        Task<CollectionDtoModel<DepartmentSummary>> GetDepartmentsAsync(CollectionQuery query);
    }
}
