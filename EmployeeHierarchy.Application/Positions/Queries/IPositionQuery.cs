using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using EmployeeHierarchy.Application.Positions.Queries.Models;

namespace EmployeeHierarchy.Application.Positions.Queries
{
    public interface IPositionQuery
    {
        Task<PositionQueryModel> GetPositionAsync(Guid id);
        Task<CollectionDtoModel<PositionSummary>> GetPositionsAsync(CollectionQuery query);
        Task<CollectionDtoModel<PositionSummary>> GetPositionsByDepartmentAsync(Guid departmentId, CollectionQuery query);
    }
}
