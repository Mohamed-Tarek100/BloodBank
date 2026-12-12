using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Identity.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Query.Get_Me
{
    public class GetMeQueryHandler (IAppDbContext context,IIdentityService identityService,IUser user): IRequestHandler<GetMeQuery, Result<UserDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IIdentityService _identityService = identityService;
        private readonly IUser _user = user;

        public async Task<Result<UserDto>> Handle(GetMeQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_user.Id))
                return ApplicationErrors.UserIdClaimInvalid;

            var appUser = await _identityService.GetUserByIdAsync(_user.Id!, cancellationToken);
            if (appUser.IsError)
                return appUser.Errors;

            var extended = await _identityService
                .GetUserByIdAsyncIgnoringRolesAndClaims(_user.Id!, cancellationToken);

            var role = appUser.Value.Roles.FirstOrDefault() ?? string.Empty;
            string? city = null;
            Guid? hospitalId = null;

            switch (role)
            {
                case "Hospital":
                    var h = await _context.Hospitals.AsNoTracking()
                        .Where(x => x.UserId == _user.Id)
                        .Select(x => new { x.Id, x.Area.City })
                        .FirstOrDefaultAsync(cancellationToken);
                    if (h is not null) { hospitalId = h.Id; city = h.City; }
                    break;

                case "Patient":
                    city = await _context.Patients.AsNoTracking()
                        .Where(x => x.UserId == _user.Id)
                        .Select(x => x.Area.City)
                        .FirstOrDefaultAsync(cancellationToken);
                    break;

                case "Donor":
                    city = await _context.Donors.AsNoTracking()
                        .Where(x => x.UserId == _user.Id)
                        .Select(x => x.Area.City)
                        .FirstOrDefaultAsync(cancellationToken);
                    break;
            }

            return new UserDto(
                appUser.Value.UserId,
                role,
                appUser.Value.FullName,
                appUser.Value.Email,
                extended.IsError ? null : extended.Value.Phone,
                city,
                hospitalId);
        }
    }
}
