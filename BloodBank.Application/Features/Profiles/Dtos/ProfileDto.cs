using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Dtos
{
    public sealed record ProfileDto(
        string Id,
        string Role,
        string Name,
        string Email,
        string? Phone,
        string? City,
        bool ProfileComplete,
        ProfileDetailsDto Profile,
        DonorProfileDto? Donor,
        PatientProfileDto? Patient,
        int? Points,
        string? Level,
        int? NextLevelAt,
        bool? Eligible,
        string? EligibilityReason);
}
