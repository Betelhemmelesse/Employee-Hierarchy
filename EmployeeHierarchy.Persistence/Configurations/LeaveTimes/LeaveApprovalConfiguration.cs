using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ERP.EmployeeHierarchy.Domain.LeaveTimes;

namespace EmployeeHierarchy.Persistence.Configurations.LeaveTimes
{
    public class LeaveApprovalConfiguration : IEntityTypeConfiguration<LeaveApproval>
    {
        public void Configure(EntityTypeBuilder<LeaveApproval> config)
        {
            config.ToTable("leave_approvals", Context.EmployeeHierarchy.DEFAULT_SCHEMA);
            config.HasKey(o => o.Id);
            config.Ignore(b => b.DomainEvents);

            config.Property(o => o.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            config.Property(o => o.LeaveRequestId)
                .HasColumnName("leave_request_id")
                .IsRequired();

            config.HasOne<LeaveRequest>()
                .WithMany(x => x.Approvals)
                .HasForeignKey(y => y.LeaveRequestId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            // Stores approver position id (positions.id), not users.id
            config.Property(o => o.ApproverId)
                .HasColumnName("approver_id")
                .IsRequired();

            config.Property(o => o.ApproverName)
                .HasColumnName("approver_name")
                .IsRequired();

            config.Property(o => o.Status)
                .HasColumnName("status")
                .IsRequired();

            config.Property(o => o.Comments)
                .HasColumnName("comments")
                .IsRequired(false);

            config.Property(o => o.ApprovalLevel)
                .HasColumnName("approval_level")
                .IsRequired();

            config.Property(o => o.ActionDate)
                .HasColumnName("action_date")
                .IsRequired(false);

            config.Property(o => o.Timestamp)
                .HasColumnName("timestamp")
                .IsRequired();
        }
    }
}