using System;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Domain;

namespace EmployeeHierarchy.Domain.Departments
{
    //This is just the RepositoryContracts or Interface defined at the Domain Layer as requisite for each Aggregate
    public interface IDepartmentRepository : IRepository<Department>
    {
        Department Add(Department department);

        void Update(Department department);

        void Delete(Guid id);

        Task<Department> GetAsync(Guid id);
        Task<Department> GetByIdAsync(Guid id);
    }
}
