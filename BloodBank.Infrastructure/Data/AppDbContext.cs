using BloodBank.Application.Common.Interfaces;
using BloodBank.Domain.Features.Identity;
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
        IdentityDbContext<AppUser, /*ApplicationRole when create Authorizzation and Roles*/ IdentityRole, string>(options),IAppDbContext
    {

        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();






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
