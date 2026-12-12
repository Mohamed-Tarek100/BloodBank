using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.Profiles
{
    public sealed record EligibilityResult(bool Eligible, string Reason);

    public static class EligibilityEvaluator
    {
        public const int MinimumWeightKg = 50;
        public const int MinimumDaysBetweenDonations = 90;

        public static EligibilityResult Evaluate(
            string? status,
            string? availability,
            decimal? weightKg,
            DateOnly? lastDonationDate,
            DateOnly? today = null)
        {
            if (!string.IsNullOrWhiteSpace(status)
                && !status.Trim().Equals("active", StringComparison.OrdinalIgnoreCase))
            {
                return new EligibilityResult(false, "Donor account is not active");
            }

            if (string.Equals(availability, "unavailable", StringComparison.OrdinalIgnoreCase))
            {
                return new EligibilityResult(false, "Donor marked as unavailable");
            }

            if (!weightKg.HasValue || weightKg.Value < MinimumWeightKg)
            {
                return new EligibilityResult(false, "Weight under 50 kg");
            }

            if (lastDonationDate.HasValue)
            {
                var current = today ?? DateOnly.FromDateTime(DateTime.UtcNow);
                var days = current.DayNumber - lastDonationDate.Value.DayNumber;
                if (days < MinimumDaysBetweenDonations)
                {
                    return new EligibilityResult(
                        false,
                        $"Last donation was {days} days ago ({MinimumDaysBetweenDonations} required)");
                }
            }

            return new EligibilityResult(true, string.Empty);
        }
    }
}
