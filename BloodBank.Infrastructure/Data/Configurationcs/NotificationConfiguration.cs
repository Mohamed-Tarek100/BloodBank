using BloodBank.Domain.Features.Notification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Data.Configurationcs
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("Notifications");

            builder.HasKey(x => x.Id).IsClustered(false);
            builder.Property(x => x.Id).ValueGeneratedNever();

            builder.Property(x => x.Category).HasConversion<string>();

            builder.HasIndex(x => new { x.UserId, x.IsRead, x.CreatedAtUtc });
        }
    }
}
