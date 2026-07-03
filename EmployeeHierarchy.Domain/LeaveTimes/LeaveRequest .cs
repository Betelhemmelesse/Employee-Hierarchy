using System;
using System.Collections.Generic;
using System.Linq;
using Perago.SharedKernel.Abstraction.Domain;

namespace ERP.EmployeeHierarchy.Domain.LeaveTimes
{
    public class LeaveRequest : Entity<Guid>, IAggregateRoot
    {
        public Guid PositionId { get; private set; }
        public void SetPositionId(Guid positionId)
        {
            this.PositionId = positionId;
        }

        public string EmployeeName { get; private set; }
        public void SetEmployeeName(string employeeName)
        {
            this.EmployeeName = employeeName;
        }

        public string PositionName { get; private set; }
        public void SetPositionName(string positionName)
        {
            this.PositionName = positionName;
        }

        public Guid DepartmentId { get; private set; }
        public void SetDepartmentId(Guid departmentId)
        {
            this.DepartmentId = departmentId;
        }

        public string DepartmentName { get; private set; }
        public void SetDepartmentName(string departmentName)
        {
            this.DepartmentName = departmentName;
        }

        public string LeaveType { get; private set; }
        public void SetLeaveType(string leaveType)
        {
            this.LeaveType = leaveType;
        }

        public string Reason { get; private set; }
        public void SetReason(string reason)
        {
            this.Reason = reason;
        }

        public LeaveDuration Duration { get; private set; }
        public void SetDuration(LeaveDuration duration)
        {
            this.Duration = duration;
        }

        public string Status { get; private set; }
        public void SetStatus(string status)
        {
            this.Status = status;
        }

        public DateTime Timestamp { get; private set; }
        public void SetTimestamp(DateTime timestamp)
        {
            this.Timestamp = timestamp;
        }

        public DateTime? LastModifiedDate { get; private set; }
        public void SetLastModifiedDate(DateTime? lastModifiedDate)
        {
            this.LastModifiedDate = lastModifiedDate;
        }

        public string Comments { get; private set; }
        public void SetComments(string comments)
        {
            this.Comments = comments;
        }

        // Collection of child entities
        private readonly List<LeaveApproval> approvals;
        public IReadOnlyCollection<LeaveApproval> Approvals => approvals;

        protected LeaveRequest()
        {
            approvals = new List<LeaveApproval>();
        }

        public LeaveRequest(Guid positionId, string employeeName, string positionName,
            Guid departmentId, string departmentName, string leaveType,
            string reason, LeaveDuration duration) : this()
        {
            Id = Guid.CreateVersion7();
            this.SetPositionId(positionId);
            this.SetEmployeeName(employeeName);
            this.SetPositionName(positionName);
            this.SetDepartmentId(departmentId);
            this.SetDepartmentName(departmentName);
            this.SetLeaveType(leaveType);
            this.SetReason(reason);
            this.SetDuration(duration);
            this.SetStatus("Pending");
            this.SetTimestamp(DateTime.UtcNow);
            this.SetComments(string.Empty);
        }


        public void AddApproval(LeaveApproval newItem)
        {
            approvals.Add(newItem);
        }

        public void AddApproval(Guid leaveRequestId, Guid approverId, string approverName, int approvalLevel)
        {
            var newItem = new LeaveApproval(leaveRequestId, approverId, approverName, approvalLevel);
            AddApproval(newItem);
        }

        public void UpdateApproval(Guid id, Guid approverId, string approverName, int approvalLevel)
        {
            var existing = approvals.Where(o => o.Id == id).SingleOrDefault();
            if (existing != null)
            {
                existing.SetApproverId(approverId);
                existing.SetApproverName(approverName);
                existing.SetApprovalLevel(approvalLevel);
            }
        }

        public void RemoveApproval(LeaveApproval item)
        {
            approvals.Remove(item);
        }

        public void RemoveApproval(Guid id)
        {
            var existing = approvals.Where(o => o.Id == id).SingleOrDefault();
            if (existing != null)
            {
                RemoveApproval(existing);
            }
        }

        public void RemoveAllApprovals()
        {
            approvals.Clear();
        }

        // Sets aggregate status from child approvals: any Rejected → Rejected; all Approved → Approved; else Pending. Ignored when Cancelled.
        public void RecalculateOverallStatusFromApprovals()
        {
            if (Status == "Cancelled")
                return;

            var list = approvals.ToList();
            if (list.Count == 0)
            {
                SetStatus("Pending");
                return;
            }

            if (list.Any(a => a.Status == "Rejected"))
            {
                SetStatus("Rejected");
                return;
            }

            if (list.All(a => a.Status == "Approved"))
            {
                SetStatus("Approved");
                return;
            }

            SetStatus("Pending");
        }
    }
}