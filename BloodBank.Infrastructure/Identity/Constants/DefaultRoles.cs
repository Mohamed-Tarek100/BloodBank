using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Identity.Constants
{
    public static class DefaultRoles
    {
        public const string Admin = nameof(Admin);
        public const string AdminRoleId = "9dc0ef3a-3978-4550-8102-c4c069f46eec";
        public const string AdminRoleConcurrencyStamp = "a7b11d9a-89ee-45ad-9563-57bafffac4da";



        public const string Member = nameof(Member);
        public const string MemberRoleId = "7a3d81af-f0c5-48a6-98a6-e4bce26bac5a";
        public const string MemberRoleConcurrencyStamp = "79f5edbb-0911-4d8c-97af-497592dc3a7c";


        public const string Patient = nameof(Patient);
        public const string PaitentRoleId = "a9fd1653-7fd0-40fc-abc5-a66c99fda5b6";
        public const string PatientRoleConcurrencyStamp = "b110b7ea-ae91-455d-8ae5-b306d4b45252";


        public const string Donor = nameof(Donor);
        public const string DonorRoleId = "512f5f33-4887-4fa4-9559-0c3ea0d05ced";
        public const string DonorRoleConcurrencyStamp = "b63411e0-fff0-4171-8f17-e743425313ae";


        public const string Hospital = nameof(Hospital);
        public const string HospitalRoleId = "1921065e-e99d-4bf1-bc7b-e72625a252d7";
        public const string HospitalRoleConcurrencyStamp = "c88bfc30-7823-4110-bfb7-2fbb50434e36";
    }
}
