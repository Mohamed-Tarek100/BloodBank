using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.Patient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Mappers
{
    public static class ProfileMapper
    {
        public static DonorProfileDto ToDonorDto(Donor donor, string name, string? phone)
        {
            var points = 0;
            var phoneValue = phone ?? string.Empty;

            return new DonorProfileDto(
                donor.Id,
                name,
                donor.Area.City,
                phoneValue,
                MaskPhone(phoneValue),
                donor.BirthDate,
                donor.Gender,
                donor.BloodType?.ToDisplay(),
                donor.WeightKg,
                donor.LastDonationDate,
                DonationsCount: 0,
                points,
                ProfileMapper.LevelFor(points),
                donor.Availability,
                "active",
                Until: null,
                donor.CreatedAtUtc == default ? null : donor.CreatedAtUtc,
                donor.ResponseRate,
                donor.BaseDistanceKm);
        }

        public static PatientProfileDto ToPatientDto(Patient patient, string name, string? phone)
        {
            var phoneValue = phone ?? string.Empty;

            return new PatientProfileDto(
                patient.Id,
                name,
                patient.Area.City,
                phoneValue,
                MaskPhone(phoneValue),
                "active",
                Until: null,
                patient.CreatedAtUtc == default ? null : patient.CreatedAtUtc,
                RequestsCount: 0);
        }

        public static ProfileDetailsDto ToDetails(Patient patient) => new(
            patient.BirthDate,
            patient.Gender,
            patient.BloodTypes?.ToDisplay(),
            WeightKg: null,
            patient.ChronicConditions,
            patient.CurrentMedication,
            LastDonation: null,
            patient.EmergencyContact,
            Availability: null,
            MaxDistanceKm: null,
            EmergencyNotifs: null);

        public static ProfileDetailsDto ToDetails(Donor donor) => new(
            donor.BirthDate,
            donor.Gender,
            donor.BloodType?.ToDisplay(),
            donor.WeightKg,
            donor.ChronicConditions,
            donor.CurrentMedication,
            donor.LastDonationDate,
            donor.EmergencyContact,
            donor.Availability,
            donor.MaxDistanceKm,
            donor.EmergencyNotifications);

        public static string LevelFor(int points) => points switch
        {
            >= 150 => "gold",
            >= 80 => "silver",
            >= 30 => "bronze",
            _ => "none"
        };

        public static int? NextLevelAt(int points) => points switch
        {
            >= 150 => null,
            >= 80 => 150,
            >= 30 => 80,
            _ => 30
        };

        public static string MaskPhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return string.Empty;

            var value = phone.Trim();
            if (value.Length <= 4)
                return new string('*', value.Length);

            return value[..2] + new string('*', value.Length - 4) + value[^2..];
        }
    }
}
