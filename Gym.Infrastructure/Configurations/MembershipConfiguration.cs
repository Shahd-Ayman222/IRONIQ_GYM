using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Gym.Domain.Entities;
namespace Gym.Infrastructure.Configurations
{
    public class MembershipConfiguration:IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.ToTable("Memberships", t =>
            {
                t.HasCheckConstraint(
                    "CK_Memberships_Dates",
                    "[EndDate] > [StartDate]");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.StartDate)
                .HasDefaultValueSql("SYSUTCDATETIME()")
                .IsRequired();
            builder.Property(x => x.EndDate)
                .IsRequired();
            builder.HasIndex(x => new { x.MemberId, x.EndDate });
            builder.HasIndex(x => new { x.PlanId, x.EndDate });
            builder.HasOne(x => x.Member)
                .WithMany(m => m.Memberships)
                .HasForeignKey(x => x.MemberId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Plan)
                .WithMany(p => p.Memberships)
                .HasForeignKey(x => x.PlanId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
