using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.Donor.DonorProfileHealth
{
    public class DonorProfileHealth:AuditableEntity
    {
        public Guid DonorId { get; private set; }

        public bool HasDonatedBefore { get; private set; }
        public int? PreviousDonationCount { get; private set; }

        public PublicEnum HasAnemia { get; private set; } = default!;
        public PublicEnum TakesMedicationRegularly { get; private set; } = default!;

        public bool HasChronicDisease { get; private set; }
        public string? ChronicDiseaseDetails { get; private set; }

        public bool WasPreventedFromDonating { get; private set; }
        public string? PreventionReason { get; private set; }

        public bool HasAllergy { get; private set; }// حساسيه
        public string? AllergyDetails { get; private set; }

        public bool HadRecentSurgery { get; private set; }
        public string? SurgeryDetails { get; private set; }

        public PublicEnum PregnancyStatus { get; private set; }

        private DonorProfileHealth() { }

        private DonorProfileHealth(
            Guid id,
            Guid donorId,
            bool hasDonatedBefore,
            int? previousDonationCount,
            PublicEnum hasAnemia,
            PublicEnum takesMedicationRegularly,
            bool hasChronicDisease,
            string? chronicDiseaseDetails,
            bool wasPreventedFromDonating,
            string? preventionReason,
            bool hasAllergy,
            string? allergyDetails,
            bool hadRecentSurgery,
            string? surgeryDetails,
            PublicEnum pregnancyStatus) : base(id)
        {
            DonorId = donorId;

            HasDonatedBefore = hasDonatedBefore;
            PreviousDonationCount = hasDonatedBefore ? previousDonationCount : null;

            HasAnemia = hasAnemia;
            TakesMedicationRegularly = takesMedicationRegularly;

            HasChronicDisease = hasChronicDisease;
            ChronicDiseaseDetails = hasChronicDisease ? chronicDiseaseDetails!.Trim() : null;

            WasPreventedFromDonating = wasPreventedFromDonating;
            PreventionReason = wasPreventedFromDonating ? preventionReason!.Trim() : null;

            HasAllergy = hasAllergy;
            AllergyDetails = hasAllergy ? allergyDetails!.Trim() : null;

            HadRecentSurgery = hadRecentSurgery;
            SurgeryDetails = hadRecentSurgery ? surgeryDetails!.Trim() : null;

            PregnancyStatus = pregnancyStatus;

           
        }

        public static Result<DonorProfileHealth> Create(
            Guid id,
            Guid donorId,
            bool hasDonatedBefore,
            int? previousDonationCount,
            PublicEnum hasAnemia,
            PublicEnum takesMedicationRegularly,
            bool hasChronicDisease,
            string? chronicDiseaseDetails,
            bool wasPreventedFromDonating,
            string? preventionReason,
            bool hasAllergy,
            string? allergyDetails,
            bool hadRecentSurgery,
            string? surgeryDetails,
            PublicEnum pregnancyStatus )
        {
            if (donorId == Guid.Empty)
                return DonorProfileHealthErrors.DonorIdRequired;

            var error = Validate(
                hasDonatedBefore, previousDonationCount,
                hasAnemia, takesMedicationRegularly,
                hasChronicDisease, chronicDiseaseDetails,
                wasPreventedFromDonating, preventionReason,
                hasAllergy, allergyDetails,
                hadRecentSurgery, surgeryDetails,
                pregnancyStatus);

            if (error is not null)
                return error.Value;

            return new DonorProfileHealth(
                id, donorId,
                hasDonatedBefore, previousDonationCount,
                hasAnemia, takesMedicationRegularly,
                hasChronicDisease, chronicDiseaseDetails,
                wasPreventedFromDonating, preventionReason,
                hasAllergy, allergyDetails,
                hadRecentSurgery, surgeryDetails,
                pregnancyStatus);
        }

        public Result<Updated> Update(
            bool hasDonatedBefore,
            int? previousDonationCount,
            PublicEnum hasAnemia,
            PublicEnum takesMedicationRegularly,
            bool hasChronicDisease,
            string? chronicDiseaseDetails,
            bool wasPreventedFromDonating,
            string? preventionReason,
            bool hasAllergy,
            string? allergyDetails,
            bool hadRecentSurgery,
            string? surgeryDetails,
            PublicEnum pregnancyStatus )
        {
            var error = Validate(
                hasDonatedBefore, previousDonationCount,
                hasAnemia, takesMedicationRegularly,
                hasChronicDisease, chronicDiseaseDetails,
                wasPreventedFromDonating, preventionReason,
                hasAllergy, allergyDetails,
                hadRecentSurgery, surgeryDetails,
                pregnancyStatus);

            if (error is not null)
                return error.Value;

            HasDonatedBefore = hasDonatedBefore;
            PreviousDonationCount = hasDonatedBefore ? previousDonationCount : null;

            HasAnemia = hasAnemia;
            TakesMedicationRegularly = takesMedicationRegularly;

            HasChronicDisease = hasChronicDisease;
            ChronicDiseaseDetails = hasChronicDisease ? chronicDiseaseDetails!.Trim() : null;

            WasPreventedFromDonating = wasPreventedFromDonating;
            PreventionReason = wasPreventedFromDonating ? preventionReason!.Trim() : null;

            HasAllergy = hasAllergy;
            AllergyDetails = hasAllergy ? allergyDetails!.Trim() : null;

            HadRecentSurgery = hadRecentSurgery;
            SurgeryDetails = hadRecentSurgery ? surgeryDetails!.Trim() : null;

            PregnancyStatus = pregnancyStatus;

            LastModifiedUtc = DateTimeOffset.UtcNow;

            return Result.Result.Updated;
        }

        private static Error? Validate(
            bool hasDonatedBefore,
            int? previousDonationCount,
            PublicEnum hasAnemia,
            PublicEnum takesMedicationRegularly,
            bool hasChronicDisease,
            string? chronicDiseaseDetails,
            bool wasPreventedFromDonating,
            string? preventionReason,
            bool hasAllergy,
            string? allergyDetails,
            bool hadRecentSurgery,
            string? surgeryDetails,
            PublicEnum pregnancyStatus)
        {
            

            if (hasDonatedBefore && (previousDonationCount is null || previousDonationCount < 0))
                return DonorProfileHealthErrors.InvalidPreviousDonationCount;

            if (hasChronicDisease)
            {
                if (string.IsNullOrWhiteSpace(chronicDiseaseDetails))
                    return DonorProfileHealthErrors.ChronicDiseaseDetailsRequired;
                if (chronicDiseaseDetails.Trim().Length > 2000)
                    return DonorProfileHealthErrors.ChronicDiseaseDetailsTooLong;
            }

            if (wasPreventedFromDonating)
            {
                if (string.IsNullOrWhiteSpace(preventionReason))
                    return DonorProfileHealthErrors.PreventionReasonRequired;
                if (preventionReason.Trim().Length > 2000)
                    return DonorProfileHealthErrors.PreventionReasonTooLong;
            }

            if (hasAllergy)
            {
                if (string.IsNullOrWhiteSpace(allergyDetails))
                    return DonorProfileHealthErrors.AllergyDetailsRequired;
                if (allergyDetails.Trim().Length > 2000)
                    return DonorProfileHealthErrors.AllergyDetailsTooLong;
            }

            if (hadRecentSurgery)
            {
                if (string.IsNullOrWhiteSpace(surgeryDetails))
                    return DonorProfileHealthErrors.SurgeryDetailsRequired;
                if (surgeryDetails.Trim().Length > 2000)
                    return DonorProfileHealthErrors.SurgeryDetailsTooLong;
            }

            return null;
        }
    }
}
