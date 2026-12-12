using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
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

        public string License { get; private set; }

        public int Beds { get; private set; }

        public HospitalStatus Status { get; private set; }

        public bool Verified { get; private set; } = false;
        public string UserId { get; private set; } = default!;


        private Hospital()
        {
            
        }


        private Hospital(Guid id,string name,string ? description,Area area,Location location,string userid,string license,int beds,HospitalStatus status):base(id)
        {
            Name= name;
            Description = description;
            Area = area;
            License = license;
            Beds = beds;
            Status= status;
            Location = location;
            UserId = userid;
                            
        }

        public static Result<Hospital> Create(Guid Id,
            string name, string? description, Area area,Location location, string userId, string license, int beds, HospitalStatus status)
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

            if(string.IsNullOrWhiteSpace(license))
            {
                return HospitalErrors.LicenseRequired;
            }

            if(beds<0)
            {
                return HospitalErrors.InvalidNumberBeds;
            }
            if (!IsValidStatus(status))
                return HospitalErrors.InvalidStatus;

            return new Hospital(Id,name.Trim(), description?.Trim(), area,location, userId,license,beds,status);
        }

        private static bool IsValidStatus(HospitalStatus status) => status switch
        {
            HospitalStatus.Active => true,
            HospitalStatus.Inactive => true,
            HospitalStatus.Pending => true,
            _ => false
        };


        public void Verify()
        {
            Verified = true;
            Status = HospitalStatus.Active;
        }
        public void UnVerify()
        {
            Verified = false;
           
        }

        public Result<Updated> UpdateDetails(Area? area, Location? location, int? beds,string?name,string? license)
        {
            if (beds.HasValue && beds.Value < 0)
                return HospitalErrors.InvalidNumberBeds;

            if (area is not null)
                Area = area;

            if (location is not null)
                Location = location;

            if (beds.HasValue)
                Beds = beds.Value;

            if(!string.IsNullOrWhiteSpace(name))
            {
                Name = name.Trim();
            }

            if(!string.IsNullOrWhiteSpace(license))
            {
                License = license.Trim();
            }

            return Result.Result.Updated;
        }

        public Result<Updated>UpdateBeds(int number)
        {
            if(number <0)
            {
                return HospitalErrors.InvalidNumberBeds;
            }
            Beds=number;
            return Result.Result.Updated;

        }

    }
}
