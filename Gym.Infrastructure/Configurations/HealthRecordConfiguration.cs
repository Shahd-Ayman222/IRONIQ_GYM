using Gym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Infrastructure.Configurations
{
 public class HealthRecordConfiguration:IEntityTypeConfiguration<HealthRecord>
 {
        public void Configure(EntityTypeBuilder<HealthRecord> builder)
        {
            builder.ToTable("HealthRecords", t =>
            {
                t.HasCheckConstraint("CK_HealthRecords_Height", "[Height] > 0");
                t.HasCheckConstraint("CK_HealthRecords_Weight", "[Weight] > 0");
            });
            // MemberId is both PK and FK
            builder.HasKey(x => x.MemberId);
            builder.Property(x => x.MemberId)
                .ValueGeneratedNever(); //not autogenerate
            builder.Property(x => x.Height)
                .HasPrecision(5, 2);
            builder.Property(x => x.Weight)
                .HasPrecision(5, 2);
            builder.Property(x => x.BloodType)
                .HasConversion<string>()
                .HasMaxLength(10);
            builder.Property(x => x.Note)
                .HasMaxLength(500);
            builder.Property(x => x.LastUpdate)
                .HasDefaultValueSql("SYSUTCDATETIME()");
            builder.HasOne(x => x.Member)
                .WithOne(m => m.HealthRecord)
                .HasForeignKey<HealthRecord>(x => x.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

        }


    }
}
