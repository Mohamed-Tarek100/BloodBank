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
    }
}
