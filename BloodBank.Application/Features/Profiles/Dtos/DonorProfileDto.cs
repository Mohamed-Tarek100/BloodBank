using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Dtos
{
    public sealed record DonorProfileDto(
        Guid Id,
        string Name,
        string City,
        string Phone,
        string PhoneMasked,
        DateOnly? BirthDate,
        string? Gender,
        string? BloodType,
        decimal? WeightKg,
        DateOnly? LastDonation,
        int DonationsCount,
        int Points,
        string Level,
        string Availability,
        string Status,
        DateTimeOffset? Until,
        DateTimeOffset? JoinedAt,
        int ResponseRate,
        decimal? BaseDistanceKm);
}
