using BloodBank.Application.Common.Interfaces;
using BloodBank.Domain.Common;
using BloodBank.Domain.Features.BloodRequest;
using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.Donor.DonorProfileHealth;
using BloodBank.Domain.Features.Hospital;
using BloodBank.Domain.Features.Identity;
using BloodBank.Domain.Features.Notification;
using BloodBank.Domain.Features.Patient;
using BloodBank.Infrastructure.Identity.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options,IMediator mediator) :
        IdentityDbContext<AppUser, /*ApplicationRole when create Authorizzation and Roles*/ ApplicationRole, string>(options),IAppDbContext
    {

        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<Donor> Donors => Set<Donor>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Hospital> Hospitals => Set<Hospital>();
        public DbSet<DonorProfileHealth> DonorProfileHealth => Set<DonorProfileHealth>();
        public DbSet<BloodRequest> BloodRequests => Set<BloodRequest>();
        public DbSet<Notification> Notifications => Set<Notification>();

        public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    => Database.BeginTransactionAsync(cancellationToken);




        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var result = await base.SaveChangesAsync(cancellationToken);

            await DispatchDomainEventsAsync(cancellationToken);

            return result;
        }


        // for configuration 
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

        private async Task DispatchDomainEventsAsync(CancellationToken cancellationToken)
        {
            var domainEntities = ChangeTracker.Entries()
                .Where(e => e.Entity is Entity baseEntity && baseEntity.DomainEvents.Count != 0)
                .Select(e => (Entity)e.Entity)
                .ToList();

            var domainEvents = domainEntities
    .SelectMany(e => e.DomainEvents)
    .ToList();


            foreach (var entity in domainEntities)
            {
                entity.ClearDomainEvents();
            }


            foreach (var domainEvent in domainEvents)
            {
                await mediator.Publish(domainEvent, cancellationToken);
            }
        }

    }
}
