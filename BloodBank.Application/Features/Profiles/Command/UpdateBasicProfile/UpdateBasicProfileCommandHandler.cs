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

namespace BloodBank.Application.Features.Profiles.Command.UpdateBasicProfile
{
    public class UpdateBasicProfileCommandHandler(
        IAppDbContext context,
        IIdentityService identityService,
        IUser user,
        IProfileBuilder profileBuilder) : IRequestHandler<UpdateBasicProfileCommand, Result<ProfileDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IIdentityService _identityService = identityService;
        private readonly IUser _user = user;
        private readonly IProfileBuilder _profileBuilder = profileBuilder;

        public async Task<Result<ProfileDto>> Handle(UpdateBasicProfileCommand request, CancellationToken cancellationToken)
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

            Domain.Features.Patient.Patient? patient = null;
            Domain.Features.Donor.Donor? donor = null;

            if (role == "Patient")
            {
                patient = await _context.Patients
                    .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

                if (patient is null)
                    return ApplicationErrors.ProfileNotFound;
            }
            else
            {
                donor = await _context.Donors
                    .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

                if (donor is null)
                    return ApplicationErrors.ProfileNotFound;
            }

            if (!string.IsNullOrWhiteSpace(request.Name) || !string.IsNullOrWhiteSpace(request.Phone))
            {
                var identityResult = await _identityService
                    .UpdateUserBasicInfoAsync(userId, request.Name, request.Phone, cancellationToken);

                if (identityResult.IsError)
                    return identityResult.Errors;
            }

            if (!string.IsNullOrWhiteSpace(request.City))
            {
                var currentArea = patient is not null ? patient.Area : donor!.Area;
                var areaResult = Area.Create(currentArea.Governorate, request.City);

                if (areaResult.IsError)
                    return areaResult.Errors;

                if (patient is not null)
                    patient.UpdateArea(areaResult.Value);
                else
                    donor!.UpdateArea(areaResult.Value);
            }

            var basicResult = patient is not null
                ? patient.UpdateBasicDetails(request.BirthDate, request.Gender)
                : donor!.UpdateBasicDetails(request.BirthDate, request.Gender);

            if (basicResult.IsError)
                return basicResult.Errors;

            await _context.SaveChangesAsync(cancellationToken);

            return await _profileBuilder.BuildAsync(userId, cancellationToken);
        }
    }
}
