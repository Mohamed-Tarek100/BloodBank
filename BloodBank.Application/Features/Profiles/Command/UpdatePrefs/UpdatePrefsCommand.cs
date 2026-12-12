using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Command.UpdatePrefs
{
    public sealed record UpdatePrefsCommand(
        string? Availability,
        int? MaxDistanceKm,
        bool? EmergencyNotifs,
        bool? Complete) : IRequest<Result<ProfileDto>>;
}
