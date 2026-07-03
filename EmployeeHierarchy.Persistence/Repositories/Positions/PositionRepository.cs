using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Perago.SharedKernel.Abstraction.Domain;
using EmployeeHierarchy.Domain.Positions;
using EmployeeHierarchy.Persistence.Context;
using EmployeeHierarchyContext = EmployeeHierarchy.Persistence.Context.EmployeeHierarchy;

namespace EmployeeHierarchy.Persistence.Repositories.Positions
{
    public class PositionRepository : IPositionRepository
    {
        private readonly EmployeeHierarchyContext _context;

        public IUnitOfWork UnitOfWork
        {
            get { return _context; }
        }

        public PositionRepository(EmployeeHierarchyContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Position Add(Position position)
        {
            return _context.Positions.Add(position).Entity;
        }

        public async Task<Position> GetAsync(Guid id)
        {
            var position = await _context.Positions.FindAsync(id);

            return position;
        }

        public void Update(Position position)
        {
            _context.Entry(position).State = EntityState.Modified;
        }

        public async void Delete(Guid id)
        {
            _context.Remove(_context.Positions.FindAsync(id).Result);
        }
    }
}
