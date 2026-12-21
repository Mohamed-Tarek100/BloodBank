using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Donor.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Donor.Query.GetDonorBasicProfile
{
    public class GetDonorBasicProfileQueryHandler(IAppDbContext context,IIdentityService identityService,IUser user) : IRequestHandler<GetDonorBasicProfileQuery, Result<DonorBasicProfileDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IIdentityService _identityService = identityService;
        private readonly IUser _user = user;

        public async Task<Result<DonorBasicProfileDto>> Handle(GetDonorBasicProfileQuery request, CancellationToken cancellationToken)
        {
            var userId = _user.Id;
            if(userId is null)
            {
                return ApplicationErrors.UserNotAuthenticated;
            }
            var donorAspuser= await _identityService.GetUserByIdAsyncIgnoringRolesAndClaims(userId, cancellationToken);
            if(donorAspuser.IsError)
            {
                return donorAspuser.Errors;
            }

            var donor = await _context.Donors.Include(x=>x.Area).Include(x=>x.Location).AsNoTracking().FirstOrDefaultAsync(x => x.UserId ==userId, cancellationToken);

            if(donor is null)
            {
                return ApplicationErrors.DonorNotFound;
            }

            var result = new DonorBasicProfileDto(donorAspuser.Value.FullName,
                donorAspuser.Value.Email,
                donorAspuser.Value.Phone,
                donor!.Area.Governorate,
                donor.Area.City,
                donor.Location?.Address,
                donor.BloodType.ToString()!);

            return result;


        }
    }
}
