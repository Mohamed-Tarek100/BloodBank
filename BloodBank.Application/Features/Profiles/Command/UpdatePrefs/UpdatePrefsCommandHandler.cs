using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Command.UpdatePrefs
{
    public class UpdatePrefsCommandHandler(
        IAppDbContext context,
        IIdentityService identityService,
        IUser user,
        IProfileBuilder profileBuilder) : IRequestHandler<UpdatePrefsCommand, Result<ProfileDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IIdentityService _identityService = identityService;
        private readonly IUser _user = user;
        private readonly IProfileBuilder _profileBuilder = profileBuilder;

        public async Task<Result<ProfileDto>> Handle(UpdatePrefsCommand request, CancellationToken cancellationToken)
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

            var prefsResult = donor.UpdatePreferences(
                request.Availability,
                request.MaxDistanceKm,
                request.EmergencyNotifs);

            if (prefsResult.IsError)
                return prefsResult.Errors;

            if (request.Complete == true)
                donor.MarkProfileCompleted();

            await _context.SaveChangesAsync(cancellationToken);

            return await _profileBuilder.BuildAsync(userId, cancellationToken);
        }
    }
}
