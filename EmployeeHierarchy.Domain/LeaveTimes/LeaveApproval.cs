using System;
using Perago.SharedKernel.Abstraction.Domain;

namespace ERP.EmployeeHierarchy.Domain.LeaveTimes
{
    public class LeaveApproval : Entity<Guid>
    {
        public Guid LeaveRequestId { get; private set; }
        public Guid ApproverId { get; private set; }
        public string ApproverName { get; private set; }
        public string Status { get; private set; }
        public string Comments { get; private set; }
        public int ApprovalLevel { get; private set; }
        public DateTime? ActionDate { get; private set; }
        public DateTime Timestamp { get; private set; }

        protected LeaveApproval()
        {
        }

        public LeaveApproval(Guid leaveRequestId, Guid approverId, string approverName, int approvalLevel) : this()
        {

            this.SetLeaveRequestId(leaveRequestId);
            this.SetApproverId(approverId);
            this.SetApproverName(approverName);
            this.SetApprovalLevel(approvalLevel);
            this.SetStatus("Pending");
            this.SetComments(string.Empty);
            this.SetTimestamp(DateTime.UtcNow);
        }


        public void SetLeaveRequestId(Guid leaveRequestId)
        {
            LeaveRequestId = leaveRequestId;
        }

        public void SetApproverId(Guid approverId)
        {
            ApproverId = approverId;
        }

        public void SetApproverName(string approverName)
        {
            ApproverName = approverName;
        }

        public void SetStatus(string status)
        {
            Status = status;
        }

        public void SetComments(string comments)
        {
            Comments = comments;
        }

        public void SetApprovalLevel(int approvalLevel)
        {
            ApprovalLevel = approvalLevel;
        }

        public void SetActionDate(DateTime? actionDate)
        {
            ActionDate = actionDate;
        }

        public void SetTimestamp(DateTime timestamp)
        {
            Timestamp = timestamp;
        }
    }
}