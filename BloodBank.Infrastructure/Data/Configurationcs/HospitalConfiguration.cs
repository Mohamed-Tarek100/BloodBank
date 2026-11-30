using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.Hospital;
using BloodBank.Infrastructure.Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Data.Configurationcs
{
    public class HospitalConfiguration : IEntityTypeConfiguration<Hospital>
    {
        public void Configure(EntityTypeBuilder<Hospital> b)
        {
            b.ToTable("Hospitals");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).ValueGeneratedNever();

            b.Property(x => x.Name).IsRequired();
            b.Property(x => x.Description);
            b.Property(x => x.UserId).IsRequired();
           

            
            b.HasIndex(x => x.UserId).IsUnique();
            b.HasIndex(x => x.Name).IsUnique();

            b.ConfigureLocation(required: true);
            b.ConfigureArea();

            b.HasOne<AppUser>()
                .WithOne(x => x.HospitalProfile)
                .HasForeignKey<Hospital>(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
