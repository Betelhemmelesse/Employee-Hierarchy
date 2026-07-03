using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using EmployeeHierarchy.Application.Users.Queries.Models;

namespace EmployeeHierarchy.Application.Users.Queries
{
    public interface IUserQuery
    {
        Task<UserQueryModel> GetUserAsync(Guid id);
        Task<UserQueryModel> GetByUsernameOrEmailAsync(string usernameOrEmail);
        Task<CollectionDtoModel<UserSummary>> GetUsersAsync(CollectionQuery query);
    }
}
