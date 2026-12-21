using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.Donor.DonorProfileHealth
{
    public static class DonorProfileHealthErrors
    {
        public static readonly Error DonorIdRequired =
            Error.Validation("DonorProfileHealth.DonorIdRequired", "Donor id is required.");

        public static readonly Error HasAnemiaRequired =
            Error.Validation("DonorProfileHealth.HasAnemia.Required", "Anemia status is required.");

        public static readonly Error HasAnemiaTooLong =
            Error.Validation("DonorProfileHealth.HasAnemia.TooLong", "Anemia status must not exceed 16 characters.");

        public static readonly Error TakesMedicationRequired =
            Error.Validation("DonorProfileHealth.TakesMedication.Required", "Regular medication status is required.");

        public static readonly Error TakesMedicationTooLong =
            Error.Validation("DonorProfileHealth.TakesMedication.TooLong", "Regular medication status must not exceed 16 characters.");

        public static readonly Error PregnancyStatusTooLong =
            Error.Validation("DonorProfileHealth.PregnancyStatus.TooLong", "Pregnancy status must not exceed 16 characters.");

        public static readonly Error InvalidPreviousDonationCount =
            Error.Validation("DonorProfileHealth.PreviousDonationCount.Invalid", "Previous donation count is required and must be 0 or more when the donor has donated before.");

        public static readonly Error ChronicDiseaseDetailsRequired =
            Error.Validation("DonorProfileHealth.ChronicDiseaseDetails.Required", "Chronic disease details are required.");

        public static readonly Error ChronicDiseaseDetailsTooLong =
            Error.Validation("DonorProfileHealth.ChronicDiseaseDetails.TooLong", "Chronic disease details must not exceed 2000 characters.");

        public static readonly Error PreventionReasonRequired =
            Error.Validation("DonorProfileHealth.PreventionReason.Required", "Prevention reason is required.");

        public static readonly Error PreventionReasonTooLong =
            Error.Validation("DonorProfileHealth.PreventionReason.TooLong", "Prevention reason must not exceed 2000 characters.");

        public static readonly Error AllergyDetailsRequired =
            Error.Validation("DonorProfileHealth.AllergyDetails.Required", "Allergy details are required.");

        public static readonly Error AllergyDetailsTooLong =
            Error.Validation("DonorProfileHealth.AllergyDetails.TooLong", "Allergy details must not exceed 2000 characters.");

        public static readonly Error SurgeryDetailsRequired =
            Error.Validation("DonorProfileHealth.SurgeryDetails.Required", "Surgery details are required.");

        public static readonly Error SurgeryDetailsTooLong =
            Error.Validation("DonorProfileHealth.SurgeryDetails.TooLong", "Surgery details must not exceed 2000 characters.");
    }
}
