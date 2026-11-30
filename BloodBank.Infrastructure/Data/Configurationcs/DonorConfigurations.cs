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
