using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Dtos
{
    public sealed record HospitalAspUserDto(string email, string phone,string id);
    
}
