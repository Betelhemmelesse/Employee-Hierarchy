using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Perago.SharedKernel.Abstraction.Domain;
using EmployeeHierarchy.Domain.Users;
using EmployeeHierarchy.Persistence.Context;
using EmployeeHierarchyContext = EmployeeHierarchy.Persistence.Context.EmployeeHierarchy;

namespace EmployeeHierarchy.Persistence.Repositories.Users
{
    public class UserRepository : IUserRepository
    {
        private readonly EmployeeHierarchyContext _context;

        public IUnitOfWork UnitOfWork
        {
            get { return _context; }
        }

        public UserRepository(EmployeeHierarchyContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public User Add(User user)
        {
            return _context.Users.Add(user).Entity;
        }

        public async Task<User> GetAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);

            return user;
        }

        public async Task<User?> FindByUsernameAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public void Update(User user)
        {
            _context.Entry(user).State = EntityState.Modified;
        }

        public async void Delete(Guid id)
        {
            _context.Remove(_context.Users.FindAsync(id).Result);
        }
    }
}
