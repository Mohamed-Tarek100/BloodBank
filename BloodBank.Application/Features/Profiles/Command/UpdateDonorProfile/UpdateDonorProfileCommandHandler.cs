using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Command.UpdateDonorProfile
{
    public class UpdateDonorProfileCommandHandler(
        IAppDbContext context,
        IIdentityService identityService,
        IUser user,
        IProfileBuilder profileBuilder) : IRequestHandler<UpdateDonorProfileCommand, Result<DonorProfileResponseDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IIdentityService _identityService = identityService;
        private readonly IUser _user = user;
        private readonly IProfileBuilder _profileBuilder = profileBuilder;

        public async Task<Result<DonorProfileResponseDto>> Handle(UpdateDonorProfileCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_user.Id))
                return ApplicationErrors.UserIdClaimInvalid;

            var userId = _user.Id!;

            var appUser = await _identityService.GetUserByIdAsync(userId, cancellationToken);
            if (appUser.IsError)
                return appUser.Errors;

            var role = appUser.Value.Roles.FirstOrDefault() ?? string.Empty;

            if (role != "Donor")
                return ApplicationErrors.ProfileUpdateNotSupported;

            var donor = await _context.Donors
                .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (donor is null)
                return ApplicationErrors.ProfileNotFound;

            if (!string.IsNullOrWhiteSpace(request.Phone))
            {
                var identityResult = await _identityService
                    .UpdateUserBasicInfoAsync(userId, null, request.Phone, cancellationToken);

                if (identityResult.IsError)
                    return identityResult.Errors;
            }

            if (!string.IsNullOrWhiteSpace(request.City))
            {
                var areaResult = Area.Create(donor.Area.Governorate, request.City);
                if (areaResult.IsError)
                    return areaResult.Errors;

                donor.UpdateArea(areaResult.Value);
            }

            var healthResult = donor.UpdateHealthDetails(
                bloodType: null,
                request.WeightKg,
                request.LastDonation,
                chronicConditions: null,
                currentMedication: null,
                emergencyContact: null);

            if (healthResult.IsError)
                return healthResult.Errors;

            var prefsResult = donor.UpdatePreferences(request.Availability, maxDistanceKm: null, emergencyNotifications: null);
            if (prefsResult.IsError)
                return prefsResult.Errors;

            await _context.SaveChangesAsync(cancellationToken);

            return await _profileBuilder.BuildDonorAsync(userId, cancellationToken);
        }
    }
}
