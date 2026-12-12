using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.Patient
{
    public static class PatientErrors
    {
        public static readonly Error UserIdRequired =
            Error.Validation("User Id.Required", "Description Is Required");
        public static readonly Error LocationRequired =
            Error.Validation("Patient.LocationRequired", "Patient location is required.");
        public static readonly Error InvalidBloodType =
            Error.Validation("Patient.BloodType.Invalid", "Patient Blood Type Is Invalid");
        public static readonly Error AreaIsRequired =
            Error.Validation("Area.Required", "Area Is Required");
        public static readonly Error InvalidBirthDate =
            Error.Validation("Patient.BirthDate.Invalid", "Birth date cannot be in the future.");
        public static readonly Error InvalidGender =
            Error.Validation("Patient.Gender.Invalid", "Gender must be Male or Female.");

    }
}
