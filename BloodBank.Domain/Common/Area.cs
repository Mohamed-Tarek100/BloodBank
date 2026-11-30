using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Common
{
    public   class Area
    {
        public string Governorate { get; private set; } = default!;
        public string City { get; private set; } = default!;

        private Area() { }
        private Area(string governorate, string city) { Governorate = governorate; City = city; }

        public static Result<Area> Create(string governorate, string city)
        {
            if (string.IsNullOrWhiteSpace(governorate)) return AreaErrors.GovernorateRequired;
            if (string.IsNullOrWhiteSpace(city)) return AreaErrors.CityRequired;

            return new Area(governorate.Trim(), city.Trim());
        }
    }

    public static class AreaErrors
    {
        public static readonly Error GovernorateRequired =
           Error.Validation("Area.GovernorateRequired", "The Governorate Is Required");
        public static readonly Error CityRequired =
            Error.Validation("Area.CityRequired", "City Is Required");
    }
}
