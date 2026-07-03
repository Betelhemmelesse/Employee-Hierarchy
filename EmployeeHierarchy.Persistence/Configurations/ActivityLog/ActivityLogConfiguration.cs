using ActivityLogEntity = EmployeeHierarchy.Domain.ActivityLog.ActivityLog;
using EmployeeHierarchy.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeHierarchy.Persistence.Configurations.ActivityLog
{
    public class ActivityLogConfiguration : IEntityTypeConfiguration<ActivityLogEntity>
    {
        public void Configure(EntityTypeBuilder<ActivityLogEntity> builder)
        {
            builder.ToTable("activity_logs", Context.EmployeeHierarchy.DEFAULT_SCHEMA);
            builder.HasKey(a => a.Id);
            builder.Ignore(b => b.DomainEvents);

            var jObjectConverter = new JObjectJsonbConverter();

            builder.Property(a => a.Id)
                .HasDefaultValueSql("gen_random_uuid()").HasColumnName("id");
           
            builder.Property(a => a.Title)
                .IsRequired()
                .HasMaxLength(200).HasColumnName("title");

            builder.Property(a => a.Message)
                .IsRequired()
                .HasMaxLength(1000).HasColumnName("message");

            builder.Property(a => a.Type)
                .IsRequired()
                .HasMaxLength(50).HasColumnName("type");

            builder.Property(a => a.ObjectId)
                .IsRequired()
                .HasColumnName("object_id");

            builder.Property(a => a.ObjectType)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("object_type");

            builder.Property(a => a.UserId)
                .IsRequired()
                .HasColumnName("user_id");

            builder.Property(a => a.UserName)
                .IsRequired(false)
                .HasMaxLength(200)
                .HasColumnName("user_name");

            builder.HasIndex(a => a.ObjectId);
            builder.HasIndex(a => a.ObjectType);

            // NEW: Configure AdditionalData as JSONB column
            builder.Property(a => a.AdditionalData)
                .HasColumnType("jsonb")
                .HasConversion(jObjectConverter)
                .IsRequired(false)
                .HasColumnName("additional_data");

            builder.Property(a => a.SnapshotObject)
                .HasColumnType("jsonb")
                .HasConversion(jObjectConverter)
                .IsRequired(false)
                .HasColumnName("snapshot_object");

            builder.Property(a => a.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");

        }
    }
}
