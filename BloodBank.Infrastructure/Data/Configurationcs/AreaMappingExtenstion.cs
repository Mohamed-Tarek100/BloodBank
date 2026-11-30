using BloodBank.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Data.Configurationcs
{
   
    public static class AreaMappingExtenstion
    {
        public static void ConfigureArea<T>(this EntityTypeBuilder<T> builder) where T : class
        {
            builder.OwnsOne<Area>("Area", a =>
            {
                a.Property(x => x.Governorate).HasColumnName("Governorate").IsRequired();
                a.Property(x => x.City).HasColumnName("City").IsRequired();
            });

            builder.Navigation("Area").IsRequired();
        }
    }
}
