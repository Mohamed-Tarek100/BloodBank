using BloodBank.Application.Features.Donor.Dtos;
using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.Donor.DonorProfileHealth;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Donor.Command.SteupDonorHelthProfile
{
    public sealed record SetupDonorHelthProfileCommand(
        DateOnly BirthDate,
        Gender Gender,
        BloodTypes BloodTypes,
        bool HasDonatedBefore,
        int? PreviousDonationCount,
        DateOnly? LastDonationDate,
        decimal WeightKg,
        PublicEnum HasAnemia,
        PublicEnum TakesMedicationRegularly,
        bool HasChronicDisease,
        string? ChronicDiseaseDetails,
        bool WasPreventedFromDonating,
        string? PreventionReason,
        bool HasAllergy,
        string? AllergyDetails,
        bool HadRecentSurgery,
        string? SurgeryDetails,
        PublicEnum PregnancyStatus
        ) : IRequest<Result<DonorHealthProfileDto>>;
   
}
