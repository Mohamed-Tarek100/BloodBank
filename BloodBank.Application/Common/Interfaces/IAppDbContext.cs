using BloodBank.Domain.Features.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Interfaces
{
    public interface IAppDbContext
    {
        public DbSet<RefreshToken> RefreshTokens { get; }


        Task<int> SaveChangesAsync(CancellationToken cancellationToken);

    }
}
