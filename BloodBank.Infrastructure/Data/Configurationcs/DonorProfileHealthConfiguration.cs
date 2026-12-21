using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.Donor.DonorProfileHealth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Data.Configurationcs
{
    public class DonorProfileHealthConfiguration : IEntityTypeConfiguration<DonorProfileHealth>
    {
        public void Configure(EntityTypeBuilder<DonorProfileHealth> builder)
        {
            builder.ToTable("DonorProfileHealths");

            builder.HasKey(x => x.Id).IsClustered(false);

            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.DonorId)
                .IsRequired();

           
            builder.HasOne<Donor>()
                .WithOne()
                .HasForeignKey<DonorProfileHealth>(x => x.DonorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.DonorId)
                .IsUnique();

           

            
            builder.Property(x => x.HasAnemia)
                .HasConversion<string>()
                
                .IsRequired();

            builder.Property(x => x.TakesMedicationRegularly)
                .HasConversion<string>()              
                .IsRequired();

            builder.Property(x => x.PregnancyStatus)
                .HasConversion<string>()
                
                .IsRequired();

            builder.Property(x => x.HasChronicDisease)
                .IsRequired();

          
        }
    }
}
