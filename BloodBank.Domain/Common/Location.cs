using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Common
{
    public  class Location 
    {
        public double Latitude { get; private set; }
        public double Longitude { get; private set; }
        public string? Address { get; private set; }
      

        private Location () { }

        public Location(double lat, double lng, string? address = null)
        {

            Latitude = lat;
            Longitude = lng;
            Address = address;
           
        }


        public static Result<Location> Create(double latitude, double longitude,string? address = null)
        {
            if (double.IsNaN(latitude) || latitude is < -90 or > 90)
                return LocationErrors.InvalidLatitude;

            if (double.IsNaN(longitude) || longitude is < -180 or > 180)
                return LocationErrors.InvalidLongitude;

            if (latitude == 0 && longitude == 0)
                return LocationErrors.InvalidCoordinates;

            if (address is not null && string.IsNullOrWhiteSpace(address))
                return LocationErrors.AddressInvalid;

            return new Location(latitude, longitude,address?.Trim());
        }



    }

    public interface ILocatable { Location? Location { get; } }

}
