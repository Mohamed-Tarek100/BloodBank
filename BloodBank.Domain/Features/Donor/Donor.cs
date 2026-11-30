using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.Donor
{
    public class Donor:AuditableEntity,ILocatable
    {
        public string UserId { get; private set; } = default!;
        public Location? Location { get; private set; }

        public Area Area { get; private set; } = default!;
        public  BloodTypes? BloodType { get; private set; }


        private Donor() { }

        private Donor(Guid id, string userId,Area area, Location? location, BloodTypes? bloodType):base(id) 
        {
            UserId = userId;
            Area= area;
            Location = location;
            BloodType = bloodType;
        }

        public static Result<Donor> Create(Guid id, string userId,Area area, Location? location = null,BloodTypes? bloodType=null)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return DonorErrors.UserIdRequired;

            if (area is null) return DonorErrors.AreaIsRequired;

            if (bloodType.HasValue&&!bloodType.Value.IsValid())
            {
                return DonorErrors.InvalidBloodType;
            }

            return new Donor(id,userId,area, location,bloodType);
        }

        public Result<Updated> UpdateLocation(Location location)
        {
            if (location is null)
                return DonorErrors.LocationRequired;

            Location = location;
            return Result.Result.Updated;
        }

    }
}
