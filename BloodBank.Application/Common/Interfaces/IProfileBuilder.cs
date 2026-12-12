using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Interfaces
{
    public interface IProfileBuilder
    {
        Task<Result<ProfileDto>> BuildAsync(string userId, CancellationToken cancellationToken);
        Task<Result<DonorProfileResponseDto>> BuildDonorAsync(string userId, CancellationToken cancellationToken);
    }
}
