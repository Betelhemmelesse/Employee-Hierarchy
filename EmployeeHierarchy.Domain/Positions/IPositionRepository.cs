using System;
using System.Threading.Tasks;
using Perago.SharedKernel.Abstraction.Domain;

namespace EmployeeHierarchy.Domain.Positions
{
    //This is just the RepositoryContracts or Interface defined at the Domain Layer as requisite for each Aggregate
    public interface IPositionRepository : IRepository<Position>
    {
        Position Add(Position position);

        void Update(Position position);

        void Delete(Guid id);

        Task<Position> GetAsync(Guid id);
    }
}
