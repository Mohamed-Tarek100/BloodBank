using BloodBank.Domain.Features.BloodRequest;
using BloodBank.Infrastructure.Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Data.Configurationcs
{
    public class BloodRequestConfiguration : IEntityTypeConfiguration<BloodRequest>
    {
        public void Configure(EntityTypeBuilder<BloodRequest> builder)
        {
            builder.HasKey(x => x.Id).IsClustered(false);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.PatientUserId).IsRequired();
            builder.Property(x => x.BloodType).HasConversion<string>();

            builder.Property(x => x.Urgency).HasConversion<string>();
            builder.Property(x => x.Status).HasConversion<string>();

            builder.Property(x => x.RequestNumber)
    .UseIdentityColumn(1000, 1);

            builder.HasOne(x => x.Hospital)
                .WithMany()
                .HasForeignKey(x => x.HospitalId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(x => x.PatientUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.HospitalId, x.Status, x.Urgency, x.CreatedAtUtc });
            builder.HasIndex(x => new { x.Status, x.NeededByUtc });
        }
    }
}
