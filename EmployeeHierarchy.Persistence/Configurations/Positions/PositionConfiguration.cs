using EmployeeHierarchy.Domain.Positions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newtonsoft.Json.Linq;

namespace EmployeeHierarchy.Persistence.Configurations.Positions
{
    public class PositionConfiguration : IEntityTypeConfiguration<Position>
    {
        public void Configure(EntityTypeBuilder<Position> builder)
        {
            builder.ToTable("positions", Context.EmployeeHierarchy.DEFAULT_SCHEMA);
            builder.HasKey(p => p.Id);
            builder.Ignore(b => b.DomainEvents);

            builder.Property(p => p.Id)
                .HasDefaultValueSql("gen_random_uuid()").HasColumnName("id");

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200).HasColumnName("name");

            builder.Property(p => p.EmployeeName)
                .HasMaxLength(200).HasColumnName("employee_name");

            builder.Property(p => p.Description)
                .HasMaxLength(1000).HasColumnName("description");

            builder.Property(p => p.ParentId).HasColumnName("parent_id");
            builder.Property(p => p.DepartmentId).HasColumnName("department_id");

            // NEW: Configure DepartmentName property
            builder.Property(p => p.DepartmentName)
                .HasMaxLength(200)
                .IsRequired(false)
                .HasColumnName("department_name");

            // NEW: Configure ParentName property
            builder.Property(p => p.ParentName)
                .HasMaxLength(200)
                .IsRequired(false)
                .HasColumnName("parent_name");

            // NEW: Configure CreatedAt property
            builder.Property(p => p.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnName("created_at");

            // NEW: Configure AdditionalData as JSONB column
            builder.Property(p => p.AdditionalData)
                .HasColumnType("jsonb")
                .IsRequired(false)
                .HasColumnName("additional_data");

            builder.Property(p => p.DepartmentId)
                .IsRequired();

            builder.HasOne(p => p.Parent)
                .WithMany(p => p.Children)
                .HasForeignKey(p => p.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
