using System;
using System.Collections.Generic;
using System.Text;
using Gym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Infrastructure.Configurations
{
    internal class BookingConfiguration :IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.ToTable("Bookings", t => t.HasCheckConstraint("CK_Bookings_Rating", "[Rating] BETWEEN 1 AND 5"));
            builder.Property(x => x.Comment).HasMaxLength(300);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.BookingDate)
                .HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.IsAttended)
                .HasDefaultValue(false);
            builder.HasIndex(x => new { x.MemberId, x.SessionId })
                .IsUnique();
            builder.HasOne(x => x.Member)
                .WithMany(m => m.Bookings)
                .HasForeignKey(x => x.MemberId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Session)
                .WithMany(s => s.Bookings)
                .HasForeignKey(x => x.SessionId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
