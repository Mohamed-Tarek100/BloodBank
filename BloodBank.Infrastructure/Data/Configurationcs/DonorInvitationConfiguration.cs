using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.DonorInvitation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Data.Configurationcs
{
    public class DonorInvitationConfiguration : IEntityTypeConfiguration<DonorInvitation>
    {
        public void Configure(EntityTypeBuilder<DonorInvitation> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.DonorUserId).IsRequired();
            builder.Property(x => x.DistanceKm).HasColumnType("decimal(6,2)");
            builder.Property(x => x.BloodType).HasConversion<string>();
            builder.Property(x => x.Status).HasConversion<string>();
           
            //builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasOne(x => x.Request)
                .WithMany()
                .HasForeignKey(x => x.RequestId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Hospital)
                .WithMany()
                .HasForeignKey(x => x.HospitalId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Donor>()
                .WithMany()
                .HasForeignKey(x => x.DonorUserId)
                .HasPrincipalKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.RequestId, x.DonorUserId }).IsUnique();
            builder.HasIndex(x => new { x.DonorUserId, x.Status, x.ExpiresAtUtc });
            builder.HasIndex(x => new { x.RequestId, x.Status });
            builder.HasIndex(x => new { x.HospitalId, x.Status });
            builder.HasIndex(x => x.ExpiresAtUtc);
        }
    }
}
