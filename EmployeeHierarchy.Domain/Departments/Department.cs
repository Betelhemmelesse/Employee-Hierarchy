using System;
using Newtonsoft.Json.Linq;
using Perago.SharedKernel.Abstraction.Domain;
using EmployeeHierarchy.Domain.Positions;

namespace EmployeeHierarchy.Domain.Departments
{
    public class Department : Entity<Guid>, IAggregateRoot
    {
        public string Name { get; private set; } = string.Empty; 
        
        public DateTime CreatedAt { get; set; }
        public JObject AdditionalData { get; set; } = new JObject();
        
        public ICollection<Position> Positions { get; set; } = new List<Position>();

        public Department(string name)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            AdditionalData = new JObject();
            SetName(name);
        }

        public Department()
        {
            // For EF Core
        }

        // Domain methods for updating properties
        public void SetName(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }

        public void SetCreatedAt(DateTime createdAt)
        {
            CreatedAt = createdAt;
        }
    }
}