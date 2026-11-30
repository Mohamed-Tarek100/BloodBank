using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Hospital;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;

using System.Text;

namespace BloodBank.Domain.Features.Patient
{
    public class Patient:AuditableEntity,ILocatable
    {
        public string UserId { get; private set; } = default!;

        public Location? Location { get; private set; }

        public BloodTypes? BloodTypes { get; private set; }
        public Area  Area { get; private set; }

        private Patient() { }

        private Patient(Guid id,string userId,Area area, Location? location,BloodTypes ? bloodTypes):base(id) 
        {
            UserId = userId;
            Area = area;
            Location = location;
            BloodTypes = bloodTypes;
        }

        public static Result<Patient> Create(Guid id,string userId,Area area ,Location? location = null,BloodTypes? bloodType=null)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return PatientErrors.UserIdRequired;

            if (bloodType.HasValue && !bloodType.Value.IsValid())
                return PatientErrors.InvalidBloodType;
            if(area is null )
            {
                return PatientErrors.AreaIsRequired;
            }
            

            return new Patient(id,userId, area,location,bloodType);
        }

        public  Result<Updated> UpdateLocation(Location location)
        {
            if (location is null)
                return PatientErrors.LocationRequired;

            Location = location;


            return Result.Result.Updated;
        }





    }
}
