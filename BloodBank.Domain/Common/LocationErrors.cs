using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Common
{
    public static class LocationErrors
    {

        public static readonly Error InvalidLatitude =
           Error.Validation("Location.InvalidLatitude", "Latitude must be between -90 and 90.");


        public static readonly Error InvalidLongitude =
           Error.Validation("Location.InvalidLongitude", "Longitude must be between -180 and 180.");


        public static readonly Error InvalidCoordinates =
           Error.Validation("Location.InvalidCoordinates", "Coordinates (0,0) are not a valid location.");
        public static readonly Error AddressInvalid =
           Error.Validation("Location.AddressInvalid", "Address cannot be empty or whitespace.");


    }
}
