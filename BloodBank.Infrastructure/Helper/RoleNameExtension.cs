using BloodBank.Application.Common.Models;
using BloodBank.Infrastructure.Identity.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Helper
{
    public class RoleNameExtenstion
    {
        private static string ToRoleName(UserTypes type) => type switch
        {
            UserTypes.Patient => DefaultRoles.Patient,
            UserTypes.Donor => DefaultRoles.Donor,
            UserTypes.Hospital => DefaultRoles.Hospital,
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
    }
}
