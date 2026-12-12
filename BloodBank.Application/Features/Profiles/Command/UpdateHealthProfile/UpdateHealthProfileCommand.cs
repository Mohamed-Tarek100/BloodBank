using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Command.UpdateHealthProfile
{
    public sealed record UpdateHealthProfileCommand(
        string? BloodType,
        decimal? WeightKg,
        string? Chronic,
        string? Meds,
        DateOnly? LastDonation,
        string? Emergency) : IRequest<Result<ProfileDto>>;
}
