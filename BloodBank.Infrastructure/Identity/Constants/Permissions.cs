using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Identity.Constants
{
    public static class Permissions
    {
        public static string Type { get; } = "Permissions";

        public const string GetUsers = "users:read";
        public const string UpdateUsers = "users:update";
        public const string DeleteUsers = "users:delete";
        public const string CreateUsers = "users:create";


        public const string CreateRole = "roles:create";
        public const string GetRoles = "roles:read";
        public const string DeleteRoles = "roles:delete";
        public const string UpdateRole = "roles:update";


        public static IList<string?> GetAllPermissions() =>
            typeof(Permissions).GetFields().Select(x => x.GetValue(x) as string).ToList();
    }
}
