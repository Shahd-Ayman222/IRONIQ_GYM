using System;
using System.Collections.Generic;
using System.Text;
using Gym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Gym.Infrastructure.Configurations
{
   public class TrainingSessionConfiguration:IEntityTypeConfiguration<TrainingSession>
    {
        public void Configure(EntityTypeBuilder<TrainingSession> builder)
        {
            builder.ToTable("Sessions", t =>
            {
                t.HasCheckConstraint(
                    "CK_Sessions_Capacity",
                    "[Capacity] BETWEEN 1 AND 25");
                t.HasCheckConstraint(
                    "CK_Sessions_Dates",
                    "[EndDate] > [StartDate]");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(500);
            builder.Property(x => x.Capacity)
                .IsRequired();
            builder.Property(x => x.StartDate)
                .IsRequired();
            builder.Property(x => x.EndDate)
                .IsRequired();

            builder.HasOne(x => x.Trainer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(x => x.TrainerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Category)
                .WithMany(c => c.Sessions)
                .HasForeignKey(x => x.CategoryId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Bookings)
                .WithOne(b => b.Session)
                .HasForeignKey(b => b.SessionId)
                .OnDelete(DeleteBehavior.Restrict);

        }
   
    }
}
