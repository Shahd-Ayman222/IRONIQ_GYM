using Gym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Infrastructure.Configurations
{
    public class PlanConfiguration:IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.ToTable("Plans", t =>
            {
                t.HasCheckConstraint(
                    "CK_Plans_DurationDays",
                    "[DurationDays] BETWEEN 1 AND 365");

                t.HasCheckConstraint(
                    "CK_Plans_Price",
                    "[Price] >= 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(x => x.Description)
                .HasMaxLength(200);
            builder.Property(x => x.DurationDays)
                .IsRequired();
            builder.Property(x => x.Price)
                .HasPrecision(10, 2);
            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);
            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false);
            builder.Property(x => x.DeletedAt)
                .IsRequired(false);
            builder.HasQueryFilter(x => !x.IsDeleted);
            builder.HasMany(x => x.Memberships)
                .WithOne(x => x.Plan)
                .HasForeignKey(x => x.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
