using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Common
{
    public static class BloodTypeDisplay
    {
        public static string ToDisplay(this BloodTypes bloodType) => bloodType switch
        {
            BloodTypes.APositive => "A+",
            BloodTypes.ANegative => "A-",
            BloodTypes.BPositive => "B+",
            BloodTypes.BNegative => "B-",
            BloodTypes.ABPositive => "AB+",
            BloodTypes.ABNegative => "AB-",
            BloodTypes.OPositive => "O+",
            BloodTypes.ONegative => "O-",
            _ => string.Empty
        };

        public static BloodTypes? Parse(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var normalized = value.Trim().ToUpperInvariant()
                .Replace("POSITIVE", "+")
                .Replace("NEGATIVE", "-");

            return normalized switch
            {
                "A+" => BloodTypes.APositive,
                "A-" => BloodTypes.ANegative,
                "B+" => BloodTypes.BPositive,
                "B-" => BloodTypes.BNegative,
                "AB+" => BloodTypes.ABPositive,
                "AB-" => BloodTypes.ABNegative,
                "O+" => BloodTypes.OPositive,
                "O-" => BloodTypes.ONegative,
                _ => null
            };
        }
    }
}
