using BloodBank.Application.Common.Interfaces;
using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.Donor.DonorProfileHealth;
using BloodBank.Domain.Features.Hospital;
using BloodBank.Domain.Features.Identity;
using BloodBank.Domain.Features.Patient;
using BloodBank.Infrastructure.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) :
        IdentityDbContext<AppUser, /*ApplicationRole when create Authorizzation and Roles*/ ApplicationRole, string>(options),IAppDbContext
    {

        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<Donor> Donors => Set<Donor>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Hospital> Hospitals => Set<Hospital>();
        public DbSet<DonorProfileHealth> DonorProfileHealth => Set<DonorProfileHealth>();






        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {

            return await base.SaveChangesAsync(cancellationToken);
        }


        // for configuration 
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

        

    }
}
