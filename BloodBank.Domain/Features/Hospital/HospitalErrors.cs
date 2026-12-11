using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.Hospital
{
    public static class HospitalErrors
    {

        public static readonly Error NameRquired =
            Error.Validation("Name.Required","Name Is REquired");


        public static readonly Error DescriptionRequired =
            Error.Validation("Description.Required","Description Is Required");

        public static readonly Error UserIdRequired =
            Error.Validation("User Id.Required","Description Is Required");
        public static readonly Error LocationRequired =
            Error.Validation("Hospital.LocationRequired", "Hospital location is required.");
        public static readonly Error AreaRequired =
            Error.Validation("Area.Required", "Area is required.");
        public static readonly Error LicenseRequired =
            Error.Validation("License.Required", "License is required.");
        public static readonly Error BedsRequired =
            Error.Validation("Beds.Required", "Beds is required.");
        public static readonly Error InvalidNumberBeds =
            Error.Validation("Beds.Number.Invalid", "Beds  Number is Invalid.");
        public static readonly Error InvalidStatus =
    Error.Validation("Hospital.InvalidStatus", "Hospital status is not valid.");

    }
}
