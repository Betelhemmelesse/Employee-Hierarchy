using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using EmployeeHierarchy.Application.Common;
using EmployeeHierarchy.Domain.Departments;

namespace EmployeeHierarchy.Application.Departments.Queries.Models
{
    public class DepartmentSummary : IHasId
    {
        // TODO: Trim unnecessary properties that you dont want end users see
        public Guid Id { get; set; }

        public String Name { get; set; }

        public DateTime CreatedAt { get; set; }

        public JObject AdditionalData { get; set; }

        // Consider moving this to separate factory to have clean DTO classes
        internal static Department ToModel(DepartmentSummary item)
        {
            var department = new Department(item.Name);
            
            // Set domain properties using methods
            department.SetCreatedAt(item.CreatedAt);
            
            return department;
        }

        internal static List<Department> ToModel(List<DepartmentSummary> lists)
        {
            return lists.Select(x => ToModel(x)).ToList();
        }
    }

    // Aggregate roots and entities need to have additional properties when detail is required
    public class DepartmentQueryModel : DepartmentSummary
    {
        public int PositionCount { get; set; }

        public JObject Description { get; set; }
    }
}
