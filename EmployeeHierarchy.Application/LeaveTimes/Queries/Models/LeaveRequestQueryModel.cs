using System;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using EmployeeHierarchy.Application.Common;
using ERP.EmployeeHierarchy.Domain.LeaveTimes;

namespace ERP.EmployeeHierarchy.Application.Queries.Models
{
    public class LeaveRequestSummary : IHasId
    {
        public Guid Id { get; set; }

        public Guid PositionId { get; set; }

        // Backing field for DB column employee_id (legacy naming); filled by CollectionQuery / QueryString.
        [JsonIgnore]
        public Guid EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public string PositionName { get; set; }

        public Guid DepartmentId { get; set; }

        public string DepartmentName { get; set; }

        public string LeaveType { get; set; }

        public string Reason { get; set; }

        // Public API shape (built in query layer from duration_* columns).
        public JObject? Duration { get; set; }

        // Backing fields for DB columns duration_*; filled by CollectionQuery / QueryString.
        [JsonIgnore] public DateTime DurationStartDate { get; set; }
        [JsonIgnore] public DateTime DurationEndDate { get; set; }
        [JsonIgnore] public int DurationTotalDays { get; set; }

        public string Status { get; set; }

        public DateTime Timestamp { get; set; }

        public DateTime? LastModifiedDate { get; set; }

        public string Comments { get; set; }

        // Immediate Parent Approver (employee name)
        public string ApproverName { get; set; } = string.Empty;

        public List<LeaveApprovalListItem> Approvals { get; set; } = new List<LeaveApprovalListItem>();

        // Consider moving this to separate factory to have clean DTO classes
        internal static Domain.LeaveTimes.LeaveRequest ToModel(LeaveRequestSummary item)
        {
            var startDate = item.Duration?["startDate"]?.Value<DateTime>() ?? item.DurationStartDate;
            var endDate = item.Duration?["endDate"]?.Value<DateTime>() ?? item.DurationEndDate;
            var duration = new LeaveDuration(startDate, endDate);

            return new Domain.LeaveTimes.LeaveRequest(
                item.PositionId,
                item.EmployeeName,
                item.PositionName,
                item.DepartmentId,
                item.DepartmentName,
                item.LeaveType,
                item.Reason,
                duration
            );
        }

        internal static List<Domain.LeaveTimes.LeaveRequest> ToModel(List<LeaveRequestSummary> lists)
        {
            return lists.Select(x => ToModel(x)).ToList();
        }

        // internal static LeaveRequestSummary ToSummary(Domain.LeaveTimes.LeaveRequest item)
        // {
        //     return new LeaveRequestSummary()
        //     {
        //         Id = item.Id,
        //         PositionId = item.PositionId,
        //         EmployeeName = item.EmployeeName,
        //         PositionName = item.PositionName,
        //         DepartmentId = item.DepartmentId,
        //         DepartmentName = item.DepartmentName,
        //         LeaveType = item.LeaveType,
        //         Reason = item.Reason,
        //         Duration = JObject.FromObject(new
        //         {
        //             startDate = item.Duration.StartDate,
        //             endDate = item.Duration.EndDate,
        //             totalDays = item.Duration.TotalDays
        //         }),
        //         Status = item.Status,
        //         Timestamp = item.Timestamp,
        //         LastModifiedDate = item.LastModifiedDate,
        //         Comments = item.Comments
        //     };
        // }

        // internal static List<LeaveRequestSummary> ToSummaries(List<Domain.LeaveTimes.LeaveRequest> lists)
        // {
        //     return lists.Select(x => ToSummary(x)).ToList();
        // }
    }

    public class LeaveRequestQueryModel : LeaveRequestSummary
    {
    }

    internal static class LeaveRequestSnapshotMapper
    {
        internal static LeaveRequestQueryModel FromDomain(LeaveRequest model)
        {
            var list = new List<LeaveApprovalListItem>();
            foreach (var a in model.Approvals)
            {
                list.Add(LeaveApprovalSnapshotMapper.ToListItem(a));
            }

            return new LeaveRequestQueryModel
            {
                Id = model.Id,
                PositionId = model.PositionId,
                EmployeeName = model.EmployeeName,
                PositionName = model.PositionName,
                DepartmentId = model.DepartmentId,
                DepartmentName = model.DepartmentName,
                LeaveType = model.LeaveType,
                Reason = model.Reason,
                Duration = JObject.FromObject(new
                {
                    startDate = model.Duration.StartDate,
                    endDate = model.Duration.EndDate,
                    totalDays = model.Duration.TotalDays
                }),
                Status = model.Status,
                Timestamp = model.Timestamp,
                LastModifiedDate = model.LastModifiedDate,
                Comments = model.Comments,
                ApproverName = list.FirstOrDefault(a => a.ApprovalLevel == 1)?.ApproverName ?? string.Empty,
                Approvals = list
            };
        }
    }

    internal static class LeaveApprovalSnapshotMapper
    {
        internal static LeaveApprovalListItem ToListItem(LeaveApproval approval) => new()
        {
            Id = approval.Id,
            LeaveRequestId = approval.LeaveRequestId,
            ApproverId = approval.ApproverId,
            ApproverName = approval.ApproverName,
            Status = approval.Status,
            Comments = approval.Comments,
            ApprovalLevel = approval.ApprovalLevel,
            ActionDate = approval.ActionDate,
            Timestamp = approval.Timestamp
        };
    }

    public class LeaveApprovalListItem
    {
        public Guid Id { get; set; }
        public Guid LeaveRequestId { get; set; }
        public Guid ApproverId { get; set; }
        public string ApproverName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Comments { get; set; } = string.Empty;
        public int ApprovalLevel { get; set; }
        public DateTime? ActionDate { get; set; }
        public DateTime Timestamp { get; set; }
    }
}