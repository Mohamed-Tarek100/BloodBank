using BloodBank.Domain.Features.Donor;
using BloodBank.Infrastructure.Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Data.Configurationcs
{
    public class DonorConfigurations : IEntityTypeConfiguration<Donor>
    {
        public void Configure(EntityTypeBuilder<Donor> builder)
        {
            builder.ToTable("Donors");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();


            builder.Property(x => x.UserId).IsRequired().HasMaxLength(450);
            builder.HasIndex(x => x.UserId).IsUnique();

            builder.Property(x => x.BloodType)
                .HasConversion<string>()
                .HasMaxLength(20);
            builder.Property(x => x.Gender)
    .HasConversion<string>()
    ;

            builder.Property(x => x.BirthDate).HasColumnType("date");
            builder.Property(x => x.Gender).HasMaxLength(16);
            builder.Property(x => x.WeightKg).HasColumnType("decimal(5,2)");
            builder.Property(x => x.LastDonationDate).HasColumnType("date");
            builder.Property(x => x.Availability).IsRequired().HasMaxLength(16).HasDefaultValue("available");
            builder.Property(x => x.MaxDistanceKm).HasDefaultValue(20);
            builder.Property(x => x.EmergencyNotifications).HasDefaultValue(true);
            builder.Property(x => x.ChronicConditions).HasMaxLength(2000);
            builder.Property(x => x.CurrentMedication).HasMaxLength(2000);
            builder.Property(x => x.EmergencyContact).HasMaxLength(200);
            builder.Property(x => x.BaseDistanceKm).HasColumnType("decimal(6,2)").HasDefaultValue(5m);
            builder.Property(x => x.ResponseRate).HasDefaultValue(50);

            builder.HasIndex(x => x.BloodType);

            builder.ConfigureLocation(required: false);
            builder.ConfigureArea();

            builder.HasOne<AppUser>()
                .WithOne(x => x.DonorProfile)
                .HasForeignKey<Donor>(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
