using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.Patient;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Command.UpdateHealthProfile
{
    public class UpdateHealthProfileCommandHandler(
        IAppDbContext context,
        IIdentityService identityService,
        IUser user,
        IProfileBuilder profileBuilder) : IRequestHandler<UpdateHealthProfileCommand, Result<ProfileDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IIdentityService _identityService = identityService;
        private readonly IUser _user = user;
        private readonly IProfileBuilder _profileBuilder = profileBuilder;

        public async Task<Result<ProfileDto>> Handle(UpdateHealthProfileCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_user.Id))
                return ApplicationErrors.UserIdClaimInvalid;

            var userId = _user.Id!;

            var appUser = await _identityService.GetUserByIdAsync(userId, cancellationToken);
            if (appUser.IsError)
                return appUser.Errors;

            var role = appUser.Value.Roles.FirstOrDefault() ?? string.Empty;

            if (role is not ("Patient" or "Donor"))
                return ApplicationErrors.ProfileUpdateNotSupported;

            BloodTypes? bloodType = null;
            if (!string.IsNullOrWhiteSpace(request.BloodType))
            {
                bloodType = BloodTypeDisplay.Parse(request.BloodType);
                if (bloodType is null)
                    return ApplicationErrors.InvalidBloodType;
            }

            if (role == "Patient")
            {
                var patient = await _context.Patients
                    .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

                if (patient is null)
                    return ApplicationErrors.ProfileNotFound;

                if (bloodType.HasValue)
                    patient.UpdateBloodType(bloodType.Value);

                // The demo's patient profile form only sends chronic/meds/emergency.
                // Weight and last donation are donor-only concepts here, so they are ignored for patients.
                patient.UpdateHealthDetails(request.Chronic, request.Meds, request.Emergency);
            }
            else
            {
                var donor = await _context.Donors
                    .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

                if (donor is null)
                    return ApplicationErrors.ProfileNotFound;

                var healthResult = donor.UpdateHealthDetails(
                    bloodType,
                    request.WeightKg,
                    request.LastDonation,
                    request.Chronic,
                    request.Meds,
                    request.Emergency);

                if (healthResult.IsError)
                    return healthResult.Errors;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return await _profileBuilder.BuildAsync(userId, cancellationToken);
        }
    }
}
