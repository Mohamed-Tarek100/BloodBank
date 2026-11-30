using BloodBank.Infrastructure.Identity.Constants;
using BloodBank.Infrastructure.Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Data.Configurationcs
{
    internal class RoleConfigurations : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {


            //default data

            builder.HasData([

                new ApplicationRole
                {
                    Id=DefaultRoles.AdminRoleId,
                    Name=DefaultRoles.Admin,
                    NormalizedName=DefaultRoles.Admin.ToUpper(),
                    ConcurrencyStamp=DefaultRoles.AdminRoleConcurrencyStamp,

                },
                new ApplicationRole
                {
                    Id=DefaultRoles.MemberRoleId,
                    Name=DefaultRoles.Member,
                    NormalizedName=DefaultRoles.Member.ToUpper(),
                    ConcurrencyStamp=DefaultRoles.MemberRoleConcurrencyStamp,
                    IsDefault=true

                },
                new ApplicationRole
                {
                    Id=DefaultRoles.PaitentRoleId,
                    Name=DefaultRoles.Patient,
                    NormalizedName=DefaultRoles.Patient.ToUpper(),
                    ConcurrencyStamp=DefaultRoles.PatientRoleConcurrencyStamp                    

                },
                new ApplicationRole
                {
                    Id=DefaultRoles.DonorRoleId,
                    Name=DefaultRoles.Donor,
                    NormalizedName=DefaultRoles.Donor.ToUpper(),
                    ConcurrencyStamp=DefaultRoles.DonorRoleConcurrencyStamp                     

                },
                new ApplicationRole
                {
                    Id=DefaultRoles.HospitalRoleId,
                    Name=DefaultRoles.Hospital,
                    NormalizedName=DefaultRoles.Hospital.ToUpper(),
                    ConcurrencyStamp=DefaultRoles.HospitalRoleConcurrencyStamp                     

                }

                ]);

        }
    }
}
