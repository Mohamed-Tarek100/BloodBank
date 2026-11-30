using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Dtos
{
    public class AppUserConfimationEmailDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Userid { get; set; }
    }
}
