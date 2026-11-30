using BloodBank.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NetTopologySuite;
using NetTopologySuite.Geometries;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Data.Interceptors
{
    public class GeoPointInterceptor:SaveChangesInterceptor
    {

        private static readonly GeometryFactory Factory =
        NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            SyncGeo(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
        {
            SyncGeo(eventData.Context);
            return base.SavedChanges(eventData, result);
        }


        private static void SyncGeo(DbContext? ctx)
        {
            if (ctx is null) return;

            ctx.ChangeTracker.DetectChanges();

            foreach (var entry in ctx.ChangeTracker.Entries<ILocatable>())
            {
                if (entry.State is EntityState.Detached or EntityState.Deleted) continue;

                var locEntry = entry.Reference(nameof(ILocatable.Location)).TargetEntry;
                var changed = entry.State == EntityState.Added|| locEntry?.State is EntityState.Added or EntityState.Modified;
                if (!changed) continue;

                var loc = entry.Entity.Location;
                entry.Property("Geo").CurrentValue = loc is null
                    ? null
                    : Factory.CreatePoint(new Coordinate(loc.Longitude, loc.Latitude)); 
            }
        }
    }
}
