using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Dtos
{
    public sealed record AppUserDtoExtend(string UserId, string Email, string FullName, string Phone);
   
}
