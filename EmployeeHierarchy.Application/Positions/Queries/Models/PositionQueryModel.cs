using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using EmployeeHierarchy.Application.Common;
using EmployeeHierarchy.Domain.Positions;

namespace EmployeeHierarchy.Application.Positions.Queries.Models
{
    public class PositionSummary : IHasId
    {
        // TODO: Trim unnecessary properties that you dont want end users see
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string EmployeeName { get; set; }
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public Guid? ParentId { get; set; }
        public string ParentName { get; set; }
        public DateTime CreatedAt { get; set; }

        // When AggregateIncludes are used, child rows can be aggregated into this collection.
        public List<PositionSummary> Children { get; set; } = new List<PositionSummary>();

        // Consider moving this to separate factory to have clean DTO classes
        internal static Position ToModel(PositionSummary item)
        {
            var position = new Position
            {
                DepartmentId = item.DepartmentId,
                ParentId = item.ParentId,
            };
            
            // Set domain properties using methods
            position.SetName(item.Name);
            position.SetEmployeeName(item.EmployeeName);
            position.SetDepartmentName(item.DepartmentName);
            position.SetParentName(item.ParentName);
            position.SetCreatedAt(item.CreatedAt);
            
            return position;
        }

        internal static List<Position> ToModel(List<PositionSummary> lists)
        {
            return lists.Select(x => ToModel(x)).ToList();
        }
    }

    // Aggregate roots and entities need to have additional properties when detail is required
    public class PositionQueryModel : PositionSummary
    {
        public string Description { get; set; }
        // More detailed tree for endpoints that return PositionQueryModel.
        public new List<PositionQueryModel> Children { get; set; } = new List<PositionQueryModel>();
        public JObject AdditionalData { get; set; }
    }
}
