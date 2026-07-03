using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Perago.SharedKernel.Abstraction.Domain;
using EmployeeHierarchy.Domain.Departments;
using EmployeeHierarchy.Persistence.Context;
using EmployeeHierarchyContext = EmployeeHierarchy.Persistence.Context.EmployeeHierarchy;

namespace EmployeeHierarchy.Persistence.Repositories.Departments
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly EmployeeHierarchyContext _context;

        public IUnitOfWork UnitOfWork
        {
            get { return _context; }
        }

        public DepartmentRepository(EmployeeHierarchyContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Department Add(Department department)
        {
            return _context.Departments.Add(department).Entity;
        }

        public async Task<Department> GetAsync(Guid id)
        {
            var department = await _context.Departments.FindAsync(id);

            return department;
        }
        
        public async Task<Department> GetByIdAsync(Guid id)
        {
            var department = await _context.Departments.FindAsync(id);

            return department;
        }

        public void Update(Department department)
        {
            _context.Entry(department).State = EntityState.Modified;
        }

        public async void Delete(Guid id)
        {
            _context.Remove(_context.Departments.FindAsync(id).Result);
        }
    }
}
