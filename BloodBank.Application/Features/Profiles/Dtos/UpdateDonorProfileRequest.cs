using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Dtos
{
    public sealed record UpdateDonorProfileRequest(
        string? Phone,
        string? City,
        decimal? WeightKg,
        DateOnly? LastDonation,
        string? Availability);
}
