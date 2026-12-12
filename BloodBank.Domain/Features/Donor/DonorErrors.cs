using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.Donor
{
    public class DonorErrors
    {
        public static readonly Error UserIdRequired =
           Error.Validation("Donor.UserIdRequired", "User id is required.");

        public static readonly Error LocationRequired =
            Error.Validation("Donor.LocationRequired", "Location is required.");

        public static readonly Error InvalidBloodType =
           Error.Validation("Donor.BloodType.Invalid", "Donor Blood Type Is Invalid");
        public static readonly Error AreaIsRequired =
           Error.Validation("Area.Required", "Area Is Required");
        public static readonly Error InvalidBirthDate =
            Error.Validation("Donor.BirthDate.Invalid", "Birth date cannot be in the future.");
        public static readonly Error InvalidGender =
            Error.Validation("Donor.Gender.Invalid", "Gender must be Male or Female.");
        public static readonly Error InvalidWeight =
            Error.Validation("Donor.Weight.Invalid", "Weight must be between 30 and 300 kg.");
        public static readonly Error InvalidLastDonation =
            Error.Validation("Donor.LastDonation.Invalid", "Last donation date cannot be in the future.");
        public static readonly Error InvalidAvailability =
            Error.Validation("Donor.Availability.Invalid", "Availability must be available, soon or unavailable.");
        public static readonly Error InvalidMaxDistance =
            Error.Validation("Donor.MaxDistance.Invalid", "Maximum distance must be between 1 and 60 km.");
    }
}
