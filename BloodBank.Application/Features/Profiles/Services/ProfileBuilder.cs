using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Application.Features.Profiles.Mappers;
using BloodBank.Domain.Features.Profiles;
using BloodBank.Domain.Features.Result;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Services
{
    public class ProfileBuilder(IAppDbContext context, IIdentityService identityService) : IProfileBuilder
    {
        private readonly IAppDbContext _context = context;
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result<ProfileDto>> BuildAsync(string userId, CancellationToken cancellationToken)
        {
            var appUser = await _identityService.GetUserByIdAsync(userId, cancellationToken);
            if (appUser.IsError)
                return appUser.Errors;

            var extended = await _identityService
                .GetUserByIdAsyncIgnoringRolesAndClaims(userId, cancellationToken);

            var phone = extended.IsError ? null : extended.Value.Phone;
            var name = appUser.Value.FullName;
            var email = appUser.Value.Email;
            var role = appUser.Value.Roles.FirstOrDefault() ?? string.Empty;

            var details = new ProfileDetailsDto(
                BirthDate: null,
                Gender: null,
                BloodType: null,
                WeightKg: null,
                Chronic: null,
                Meds: null,
                LastDonation: null,
                Emergency: null,
                Availability: null,
                MaxDistanceKm: null,
                EmergencyNotifs: null);

            string? city = null;
            var profileComplete = false;
            DonorProfileDto? donorDto = null;
            PatientProfileDto? patientDto = null;
            int? points = null;
            string? level = null;
            int? nextLevelAt = null;
            bool? eligible = null;
            string? eligibilityReason = null;

            switch (role)
            {
                case "Patient":
                    var patient = await _context.Patients
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

                    if (patient is null)
                        return ApplicationErrors.ProfileNotFound;

                    details = ProfileMapper.ToDetails(patient);
                    patientDto = ProfileMapper.ToPatientDto(patient, name, phone);
                    city = patient.Area.City;
                    profileComplete = patient.ProfileCompletedAt.HasValue;
                    break;

                case "Donor":
                    var donor = await _context.Donors
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

                    if (donor is null)
                        return ApplicationErrors.ProfileNotFound;

                    var eligibility = EligibilityEvaluator.Evaluate(
                        "active",
                        donor.Availability,
                        donor.WeightKg,
                        donor.LastDonationDate);

                    donorDto = ProfileMapper.ToDonorDto(donor, name, phone);
                    details = ProfileMapper.ToDetails(donor);
                    city = donor.Area.City;
                    profileComplete = donor.ProfileCompletedAt.HasValue;
                    points = 0;
                    level = ProfileMapper.LevelFor(points.Value);
                    nextLevelAt = ProfileMapper.NextLevelAt(points.Value);
                    eligible = eligibility.Eligible;
                    eligibilityReason = eligibility.Reason;
                    break;

                case "Hospital":
                    var hospital = await _context.Hospitals
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

                    if (hospital is not null)
                        city = hospital.Area.City;
                    break;
            }

            return new ProfileDto(
                userId,
                role,
                name,
                email,
                phone,
                city,
                profileComplete,
                details,
                donorDto,
                patientDto,
                points,
                level,
                nextLevelAt,
                eligible,
                eligibilityReason);
        }

        public async Task<Result<DonorProfileResponseDto>> BuildDonorAsync(string userId, CancellationToken cancellationToken)
        {
            var appUser = await _identityService.GetUserByIdAsync(userId, cancellationToken);
            if (appUser.IsError)
                return appUser.Errors;

            var extended = await _identityService
                .GetUserByIdAsyncIgnoringRolesAndClaims(userId, cancellationToken);

            var phone = extended.IsError ? null : extended.Value.Phone;

            var donor = await _context.Donors
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (donor is null)
                return ApplicationErrors.ProfileNotFound;

            var eligibility = EligibilityEvaluator.Evaluate(
                "active",
                donor.Availability,
                donor.WeightKg,
                donor.LastDonationDate);

            var dto = ProfileMapper.ToDonorDto(donor, appUser.Value.FullName, phone);

            return new DonorProfileResponseDto(dto, eligibility.Eligible, eligibility.Reason);
        }
    }
}
