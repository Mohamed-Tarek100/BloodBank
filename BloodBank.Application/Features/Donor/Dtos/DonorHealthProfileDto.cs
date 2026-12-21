using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Donor.Dtos
{
    public record DonorHealthProfileDto(
    Guid DonorId,
    bool HasDonatedBefore,
    int? PreviousDonationCount,
    DateOnly? LastDonationDate,
    decimal WeightKg,
    string HasAnemia,
    string TakesMedicationRegularly,
    bool HasChronicDisease,
    string? ChronicDiseaseDetails,
    bool WasPreventedFromDonating,
    string? PreventionReason,
    bool HasAllergy,
    string? AllergyDetails,
    bool HadRecentSurgery,
    string? SurgeryDetails,
    string? PregnancyStatus,
    DateTimeOffset CreatedAtUtc)
    ;
    
}
