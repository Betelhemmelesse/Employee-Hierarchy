using EmployeeHierarchy.Domain.Departments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newtonsoft.Json.Linq;

namespace EmployeeHierarchy.Persistence.Configurations.Departments
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("departments", Context.EmployeeHierarchy.DEFAULT_SCHEMA);
            builder.HasKey(d => d.Id);
            builder.Ignore(b => b.DomainEvents);


            builder.Property(d => d.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");

            builder.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("name");
        

            // NEW: Configure CreatedAt property
            builder.Property(d => d.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired()
                .HasColumnName("created_at");

            // NEW: Configure AdditionalData as JSONB column
            builder.Property(d => d.AdditionalData)
                .HasColumnType("jsonb")
                .IsRequired(false)
                .HasColumnName("additional_data");

            builder.HasMany(d => d.Positions)
                .WithOne(p => p.Department)
                .HasForeignKey(p => p.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
