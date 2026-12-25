using BloodBank.Domain.Features.BloodRequest;
using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.Donor.DonorProfileHealth;
using BloodBank.Domain.Features.Hospital;
using BloodBank.Domain.Features.Identity;
using BloodBank.Domain.Features.Notification;
using BloodBank.Domain.Features.Patient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Interfaces
{
    public interface IAppDbContext
    {
        public DbSet<RefreshToken> RefreshTokens { get; }


        public DbSet<Donor>Donors  { get; }
        public DbSet<Patient> Patients  { get; }
        public DbSet<Hospital> Hospitals  { get; }
        public DbSet<DonorProfileHealth> DonorProfileHealth  { get; }
        public DbSet<BloodRequest> BloodRequests  { get; }
        public DbSet<Notification> Notifications  { get; }

        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);

    }
}
