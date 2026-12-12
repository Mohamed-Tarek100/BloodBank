using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.Donor
{
    public class Donor : AuditableEntity, ILocatable
    {
        public string UserId { get; private set; } = default!;
        public Location? Location { get; private set; }

        public Area Area { get; private set; } = default!;
        public BloodTypes? BloodType { get; private set; }

        public DateOnly? BirthDate { get; private set; }
        public string? Gender { get; private set; }
        public decimal? WeightKg { get; private set; }
        public DateOnly? LastDonationDate { get; private set; }
        public string Availability { get; private set; } = "available";
        public int MaxDistanceKm { get; private set; } = 20;
        public bool EmergencyNotifications { get; private set; } = true;
        public string? ChronicConditions { get; private set; }
        public string? CurrentMedication { get; private set; }
        public string? EmergencyContact { get; private set; }
        public decimal? BaseDistanceKm { get; private set; } = 5m;
        public int ResponseRate { get; private set; } = 50;
        public DateTimeOffset? ProfileCompletedAt { get; private set; }

        private Donor() { }

        private Donor(Guid id, string userId, Area area, Location? location, BloodTypes? bloodType) : base(id)
        {
            UserId = userId;
            Area = area;
            Location = location;
            BloodType = bloodType;
            CreatedAtUtc = DateTimeOffset.UtcNow;
        }

        public static Result<Donor> Create(Guid id, string userId, Area area, Location? location = null, BloodTypes? bloodType = null)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return DonorErrors.UserIdRequired;

            if (area is null) return DonorErrors.AreaIsRequired;

            if (bloodType.HasValue && !bloodType.Value.IsValid())
                return DonorErrors.InvalidBloodType;

            return new Donor(id, userId, area, location, bloodType);
        }

        public Result<Updated> UpdateLocation(Location location)
        {
            if (location is null)
                return DonorErrors.LocationRequired;

            Location = location;
            return Result.Result.Updated;
        }

        public void UpdateArea(Area area)
        {
            if (area is not null)
                Area = area;
        }

        public Result<Updated> UpdateBasicDetails(DateOnly? birthDate, string? gender)
        {
            if (birthDate.HasValue && birthDate.Value > DateOnly.FromDateTime(DateTime.UtcNow))
                return DonorErrors.InvalidBirthDate;

            if (!string.IsNullOrWhiteSpace(gender) && !ProfileRules.IsValidGender(gender))
                return DonorErrors.InvalidGender;

            if (birthDate.HasValue)
                BirthDate = birthDate;

            if (!string.IsNullOrWhiteSpace(gender))
                Gender = ProfileRules.NormalizeGender(gender);

            return Result.Result.Updated;
        }

        public Result<Updated> UpdateHealthDetails(
            BloodTypes? bloodType,
            decimal? weightKg,
            DateOnly? lastDonationDate,
            string? chronicConditions,
            string? currentMedication,
            string? emergencyContact)
        {
            if (bloodType.HasValue && !bloodType.Value.IsValid())
                return DonorErrors.InvalidBloodType;

            if (weightKg.HasValue && (weightKg.Value < 30 || weightKg.Value > 300))
                return DonorErrors.InvalidWeight;

            if (lastDonationDate.HasValue && lastDonationDate.Value > DateOnly.FromDateTime(DateTime.UtcNow))
                return DonorErrors.InvalidLastDonation;

            if (bloodType.HasValue)
                BloodType = bloodType;

            if (weightKg.HasValue)
                WeightKg = weightKg;

            if (lastDonationDate.HasValue)
                LastDonationDate = lastDonationDate;

            if (chronicConditions is not null)
                ChronicConditions = chronicConditions.Trim();

            if (currentMedication is not null)
                CurrentMedication = currentMedication.Trim();

            if (emergencyContact is not null)
                EmergencyContact = emergencyContact.Trim();

            return Result.Result.Updated;
        }

        public Result<Updated> UpdatePreferences(string? availability, int? maxDistanceKm, bool? emergencyNotifications)
        {
            if (!string.IsNullOrWhiteSpace(availability))
            {
                var normalized = ProfileRules.NormalizeAvailability(availability);
                if (normalized is null)
                    return DonorErrors.InvalidAvailability;

                Availability = normalized;
            }

            if (maxDistanceKm.HasValue && (maxDistanceKm.Value < 1 || maxDistanceKm.Value > 60))
                return DonorErrors.InvalidMaxDistance;

            if (maxDistanceKm.HasValue)
                MaxDistanceKm = maxDistanceKm.Value;

            if (emergencyNotifications.HasValue)
                EmergencyNotifications = emergencyNotifications.Value;

            return Result.Result.Updated;
        }

        public void MarkProfileCompleted()
        {
            ProfileCompletedAt ??= DateTimeOffset.UtcNow;
        }
    }
}
