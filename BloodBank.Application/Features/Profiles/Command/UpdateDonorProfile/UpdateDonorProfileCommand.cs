using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Command.UpdateDonorProfile
{
    public sealed record UpdateDonorProfileCommand(
        string? Phone,
        string? City,
        decimal? WeightKg,
        DateOnly? LastDonation,
        string? Availability) : IRequest<Result<DonorProfileResponseDto>>;
}
