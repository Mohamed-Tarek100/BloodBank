using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Runtime;
using System.Text;

namespace BloodBank.Domain.Features.Hospital
{
    public class Hospital:AuditableEntity,ILocatable
    {
        public string Name { get; private set; } = default!;
        public string? Description { get; private set; }
        public Location Location { get; private set; } = default!;
        public Area  Area { get; private set; } = default!;

        public string UserId { get; private set; } = default!;


        private Hospital()
        {
            
        }


        private Hospital(string name,string ? description,Area area,Location location,string userid)
        {
            Name= name;
            Description = description;
            Area = area
                ;
            Location = location;
            UserId = userid;
                            
        }

        public static Result<Hospital> Create(
            string name, string? description, Area area,Location location, string userId)
        {
            if (string.IsNullOrWhiteSpace(name))
                return HospitalErrors.NameRquired;

            if (description is not null && string.IsNullOrWhiteSpace(description))
                return HospitalErrors.DescriptionRequired;

            if (location is null)
                return HospitalErrors.LocationRequired;

            if(area is   null)
            {
                return HospitalErrors.AreaRequired;
            }
            if (string.IsNullOrWhiteSpace(userId))
                return HospitalErrors.UserIdRequired;

            return new Hospital(name.Trim(), description?.Trim(), area,location, userId);
        }





    }
}
