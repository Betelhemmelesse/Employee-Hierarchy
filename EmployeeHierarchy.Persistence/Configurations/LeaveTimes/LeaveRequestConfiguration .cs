using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ERP.EmployeeHierarchy.Domain.LeaveTimes;

namespace EmployeeHierarchy.Persistence.Configurations.LeaveTimes
{
    public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
    {
        public void Configure(EntityTypeBuilder<LeaveRequest> config)
        {
            config.ToTable("leave_requests", Context.EmployeeHierarchy.DEFAULT_SCHEMA);
            config.HasKey(o => o.Id);
            config.Ignore(b => b.DomainEvents);

            config.Property(o => o.Id)
                .HasColumnName("id")
                .ValueGeneratedNever();

            config.Property(o => o.PositionId)
                .HasColumnName("employee_id")
                .IsRequired();

            config.Property(o => o.EmployeeName)
                .HasColumnName("employee_name")
                .IsRequired();

            config.Property(o => o.PositionName)
                .HasColumnName("position_name")
                .IsRequired(false);

            config.Property(o => o.DepartmentId)
                .HasColumnName("department_id")
                .IsRequired();

            config.Property(o => o.DepartmentName)
                .HasColumnName("department_name")
                .IsRequired();

            config.Property(o => o.LeaveType)
                .HasColumnName("leave_type")
                .IsRequired();

            config.Property(o => o.Reason)
                .HasColumnName("reason")
                .IsRequired(false);

            config.OwnsOne(o => o.Duration, p =>
            {
                p.Property(q => q.StartDate)
                    .HasColumnName("duration_start_date")
                    .IsRequired();
                p.Property(q => q.EndDate)
                    .HasColumnName("duration_end_date")
                    .IsRequired();
                p.Property(q => q.TotalDays)
                    .HasColumnName("duration_total_days")
                    .IsRequired();
            });

            config.Property(o => o.Status)
                .HasColumnName("status")
                .IsRequired();

            config.Property(o => o.Timestamp)
                .HasColumnName("timestamp")
                .IsRequired();

            config.Property(o => o.LastModifiedDate)
                .HasColumnName("last_modified_date")
                .IsRequired(false);

            config.Property(o => o.Comments)
                .HasColumnName("comments")
                .IsRequired(false);

            var navApprovals = config.Metadata.FindNavigation(nameof(LeaveRequest.Approvals));
            navApprovals.SetPropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}