using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Perago.SharedKernel.Abstraction.Domain;
using EmployeeHierarchy.Domain.Departments;

namespace EmployeeHierarchy.Domain.Positions
{
    public class Position : Entity<Guid>, IAggregateRoot
    {
        public string Name { get; private set; } = string.Empty;

        public string EmployeeName { get; private set; } = string.Empty;

        public string Description { get; private set; } = string.Empty;

        public string DepartmentName { get; private set; } = string.Empty;

        public string ParentName { get; private set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public JObject AdditionalData { get; set; }

        public Guid? ParentId { get; set; }
        
        public Position? Parent { get; set; }

        public Guid DepartmentId { get; set; }
        public Department? Department { get; set; }
        
        public ICollection<Position> Children { get; set; } = new List<Position>();

        public Position(string name, string employeeName, string description, string departmentName, string parentName, Guid departmentId, Guid? parentId = null)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            AdditionalData = new JObject();
            SetName(name);
            SetEmployeeName(employeeName);
            SetDescription(description);
            SetDepartmentName(departmentName);
            SetParentName(parentName);
            DepartmentId = departmentId;
            ParentId = parentId;
        }

        public Position()
        {
            // For EF Core
        }

        // Domain methods for updating properties
        public void SetName(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }

        public void SetEmployeeName(string employeeName)
        {
            EmployeeName = employeeName ?? throw new ArgumentNullException(nameof(employeeName));
        }

        public void SetDescription(string description)
        {
            Description = description ?? throw new ArgumentNullException(nameof(description));
        }

        public void SetDepartmentName(string departmentName)
        {
            DepartmentName = departmentName ?? throw new ArgumentNullException(nameof(departmentName));
        }

        public void SetParentName(string parentName)
        {
            ParentName = parentName ?? throw new ArgumentNullException(nameof(parentName));
        }

        public void SetCreatedAt(DateTime createdAt)
        {
            CreatedAt = createdAt;
        }
    }
}