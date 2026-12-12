using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Common
{
    public static class ProfileRules
    {
        public static bool IsValidGender(string gender)
        {
            if (string.IsNullOrWhiteSpace(gender))
                return false;

            var normalized = gender.Trim();
            return normalized.Equals("Male", StringComparison.OrdinalIgnoreCase)
                || normalized.Equals("Female", StringComparison.OrdinalIgnoreCase);
        }

        public static string NormalizeGender(string gender)
            => gender.Trim().Equals("Female", StringComparison.OrdinalIgnoreCase) ? "Female" : "Male";

        public static string? NormalizeAvailability(string availability)
        {
            if (string.IsNullOrWhiteSpace(availability))
                return null;

            return availability.Trim().ToLowerInvariant() switch
            {
                "available" => "available",
                "soon" => "soon",
                "unavailable" => "unavailable",
                _ => null
            };
        }

        public static bool IsValidAvailability(string availability)
            => NormalizeAvailability(availability) is not null;
    }
}
