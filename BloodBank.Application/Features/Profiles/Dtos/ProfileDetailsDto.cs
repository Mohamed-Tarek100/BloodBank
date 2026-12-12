using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Dtos
{
    public sealed record ProfileDetailsDto(
        DateOnly? BirthDate,
        string? Gender,
        string? BloodType,
        decimal? WeightKg,
        string? Chronic,
        string? Meds,
        DateOnly? LastDonation,
        string? Emergency,
        string? Availability,
        int? MaxDistanceKm,
        bool? EmergencyNotifs);
}
