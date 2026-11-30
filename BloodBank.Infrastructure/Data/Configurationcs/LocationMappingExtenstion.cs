using BloodBank.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Data.Configurationcs
{
    public static class LocationMappingExtenstion
    {

        public static void ConfigureLocation<T>(this EntityTypeBuilder<T>builder,bool required) where T : class, ILocatable
        {
            builder.OwnsOne<Domain.Common.Location>("Location", l =>
            {
                l.Property(x => x.Latitude).HasColumnName("Latitude");
                l.Property(x => x.Longitude).HasColumnName("Longitude");
                l.Property(x => x.Address).HasColumnName("Address");
                

            });

            builder.Navigation("Location").IsRequired(required);

            
            builder.Property<Point?>("Geo").HasColumnType("geography");
        }


    }
}
