using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Gym.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Gym.Infrastructure.Configurations
{
  public class UserConfiguration: IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users", t =>
            {
                t.HasCheckConstraint(
                    "CK_Users_Phone",
                    "LEN([Phone]) = 11 AND [Phone] LIKE '01[0125]%' AND [Phone] NOT LIKE '%[^0-9]%'");
                t.HasCheckConstraint(
                    "CK_Users_Email",
                    "[Email] LIKE '_%@_%._%'");
                t.HasCheckConstraint(
                    "CK_Users_TrainerSpecialty",
                    "[Discriminator] <> 'Trainer' OR [Specialty] IS NOT NULL");
            });
            builder.HasKey(x => x.Id);
            builder.HasDiscriminator<string>("Discriminator")
                .HasValue<Member>("Member")
                .HasValue<Trainer>("Trainer");
            builder.Property("Discriminator")
                .HasMaxLength(10);
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(x => x.Phone)
                .IsRequired()
                .HasMaxLength(11)
                .HasColumnType("varchar(11)");
            builder.Property(x => x.Gender)
                .HasConversion<string>()
                .HasMaxLength(10);
            builder.HasIndex(x => x.Email)
                .IsUnique();
            builder.HasIndex(x => x.Phone)
                .IsUnique();
            builder.OwnsOne(x => x.Address, a =>
            {
                a.Property(p => p.BuildingNumber)
                    .HasColumnName("BuildingNumber")
                    .IsRequired();

                a.Property(p => p.Street)
                    .HasColumnName("Street")
                    .IsRequired()
                    .HasMaxLength(100);

                a.Property(p => p.City)
                    .HasColumnName("City")
                    .IsRequired()
                    .HasMaxLength(50);
            });

            builder.Property(x => x.IsActive)
                .HasDefaultValue(true);
        }
    }


}
