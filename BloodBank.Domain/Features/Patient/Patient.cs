using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Hospital;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;

using System.Text;

namespace BloodBank.Domain.Features.Patient
{
    public class Patient : AuditableEntity, ILocatable
    {
        public string UserId { get; private set; } = default!;

        public  string Name { get; private set; }
        public Location? Location { get; private set; }

        public BloodTypes? BloodTypes { get; private set; }
        public Area Area { get; private set; } = default!;

        public DateOnly? BirthDate { get; private set; }
        public string? Gender { get; private set; }
        public string? ChronicConditions { get; private set; }
        public string? CurrentMedication { get; private set; }
        public string? EmergencyContact { get; private set; }
        public DateTimeOffset? ProfileCompletedAt { get; private set; }

        private Patient() { }

        private Patient(Guid id, string userId,string name ,Area area, Location? location, BloodTypes? bloodTypes) : base(id)
        {
            UserId = userId;
            Name = name;
            Area = area;
            Location = location;
            BloodTypes = bloodTypes;
            CreatedAtUtc = DateTimeOffset.UtcNow;
        }

        public static Result<Patient> Create(Guid id, string userId,string name, Area area, Location? location = null, BloodTypes? bloodType = null)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return PatientErrors.UserIdRequired;

            if (bloodType.HasValue && !bloodType.Value.IsValid())
                return PatientErrors.InvalidBloodType;
            if (area is null)
                return PatientErrors.AreaIsRequired;

            return new Patient(id, userId,name, area, location, bloodType);
        }

        public Result<Updated> UpdateLocation(Location location)
        {
            if (location is null)
                return PatientErrors.LocationRequired;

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
                return PatientErrors.InvalidBirthDate;

            if (!string.IsNullOrWhiteSpace(gender) && !ProfileRules.IsValidGender(gender))
                return PatientErrors.InvalidGender;

            if (birthDate.HasValue)
                BirthDate = birthDate;

            if (!string.IsNullOrWhiteSpace(gender))
                Gender = ProfileRules.NormalizeGender(gender);

            return Result.Result.Updated;
        }

        public void UpdateBloodType(BloodTypes bloodType)
        {
            if (bloodType.IsValid())
                BloodTypes = bloodType;
        }

        public void UpdateHealthDetails(string? chronicConditions, string? currentMedication, string? emergencyContact)
        {
            if (chronicConditions is not null)
                ChronicConditions = chronicConditions.Trim();

            if (currentMedication is not null)
                CurrentMedication = currentMedication.Trim();

            if (emergencyContact is not null)
                EmergencyContact = emergencyContact.Trim();
        }

        public void MarkProfileCompleted()
        {
            ProfileCompletedAt ??= DateTimeOffset.UtcNow;
        }
    }
}
