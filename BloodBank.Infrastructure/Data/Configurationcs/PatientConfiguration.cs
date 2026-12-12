using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.Patient;
using BloodBank.Infrastructure.Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Data.Configurationcs
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> b)
        {
            b.ToTable("Patients");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedNever();

            b.Property(x => x.UserId).IsRequired();
            b.HasIndex(x => x.UserId).IsUnique();

            b.Property(x => x.BloodTypes)
                .HasConversion<string>()
                ;//.HasMaxLength(20);

            b.Property(x => x.BirthDate).HasColumnType("date");
            b.Property(x => x.Gender).HasMaxLength(16);
            b.Property(x => x.ChronicConditions).HasMaxLength(2000);
            b.Property(x => x.CurrentMedication).HasMaxLength(2000);
            b.Property(x => x.EmergencyContact).HasMaxLength(200);

            b.ConfigureLocation(required: false);
            b.ConfigureArea();

            b.HasOne<AppUser>()
                .WithOne(x => x.PatientProfile)
                .HasForeignKey<Patient>(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
