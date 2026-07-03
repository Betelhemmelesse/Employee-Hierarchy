using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Domain;

namespace EmployeeHierarchy.Domain.Users
{
    //This is just the RepositoryContracts or Interface defined at the Domain Layer as requisite for each Aggregate
    public interface IUserRepository : IRepository<User>
    {
        User Add(User user);

        void Update(User user);

        void Delete(Guid id);

        Task<User> GetAsync(Guid id);

        Task<User?> FindByUsernameAsync(string username);

        Task<IEnumerable<User>> GetAllAsync();
    }
}
