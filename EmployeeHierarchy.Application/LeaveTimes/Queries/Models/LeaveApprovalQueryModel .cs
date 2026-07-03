using System;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using ERP.EmployeeHierarchy.Domain.LeaveTimes;

namespace ERP.EmployeeHierarchy.Application.Queries.Models
{
    public class LeaveApprovalSummary
    {
        // TODO: Trim unnecessary properties that you dont want end users see
        public Guid Id { get; set; }

        public Guid LeaveRequestId { get; set; }

        public Guid ApproverId { get; set; }

        public string ApproverName { get; set; }

        public string Status { get; set; }

        public string Comments { get; set; }

        public int ApprovalLevel { get; set; }

        public DateTime? ActionDate { get; set; }

        public DateTime Timestamp { get; set; }

        // Consider moving this to separate factory to have clean DTO classes
        internal static Domain.LeaveTimes.LeaveApproval ToModel(LeaveApprovalSummary item)
        {
            var approval = new Domain.LeaveTimes.LeaveApproval(
                item.LeaveRequestId,
                item.ApproverId,
                item.ApproverName,
                item.ApprovalLevel
            );
            
            approval.SetStatus(item.Status);
            approval.SetComments(item.Comments);
            approval.SetActionDate(item.ActionDate);
            approval.SetTimestamp(item.Timestamp);
            
            return approval;
        }

        internal static List<Domain.LeaveTimes.LeaveApproval> ToModel(List<LeaveApprovalSummary> lists)
        {
            return lists.Select(x => ToModel(x)).ToList();
        }

        // internal static LeaveApprovalSummary ToSummary(Domain.LeaveTimes.LeaveApproval item)
        // {
        //     return new LeaveApprovalSummary()
        //     {
        //         Id = item.Id,
        //         LeaveRequestId = item.LeaveRequestId,
        //         ApproverId = item.ApproverId,
        //         ApproverName = item.ApproverName,
        //         Status = item.Status,
        //         Comments = item.Comments,
        //         ApprovalLevel = item.ApprovalLevel,
        //         ActionDate = item.ActionDate,
        //         Timestamp = item.Timestamp
        //     };
        // }

        // internal static List<LeaveApprovalSummary> ToSummaries(List<Domain.LeaveTimes.LeaveApproval> lists)
        // {
        //     return lists.Select(x => ToSummary(x)).ToList();
        // }
    }

    public class LeaveApprovalQueryModel : LeaveApprovalSummary
    {

    }
}