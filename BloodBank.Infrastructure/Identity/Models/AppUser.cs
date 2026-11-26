using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Identity.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string Governorate { get; set; } = string.Empty;// Cairo
        public string District { get; set; } = string.Empty; // Korba 

    }
}
