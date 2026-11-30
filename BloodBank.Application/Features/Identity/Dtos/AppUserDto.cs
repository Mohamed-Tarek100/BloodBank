using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace BloodBank.Application.Features.Identity.Dtos
{

    public sealed record AppUserDto(string UserId, string Email, string FullName, IList<string> Roles, IList<Claim> Claims);

}
