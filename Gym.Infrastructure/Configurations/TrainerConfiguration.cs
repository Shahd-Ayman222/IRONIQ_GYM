using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Gym.Domain.Entities;

namespace Gym.Infrastructure.Configurations
{
    public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.HireDate)
                .HasDefaultValueSql("CAST(GETUTCDATE() AS date)");

            builder.Property(x => x.PhotoPath).HasMaxLength(500);

            builder.Property(x => x.Specialty)
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.HasMany(x => x.Sessions)
                .WithOne(x => x.Trainer)
                .HasForeignKey(x => x.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
