using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.Hospital;
using BloodBank.Domain.Features.Patient;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Identity.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        

        public Patient? PatientProfile { get; set; }
        public Donor? DonorProfile { get; set; }
        public Hospital? HospitalProfile { get; set; }

    }
}
