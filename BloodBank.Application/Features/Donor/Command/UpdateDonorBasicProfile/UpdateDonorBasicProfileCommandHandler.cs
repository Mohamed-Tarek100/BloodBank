using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Donor.Dtos;
using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Donor.Command.UpdateDonorBasicProfile
{
    public class UpdateDonorBasicProfileCommandHandler(IAppDbContext context,IIdentityService identityService,IUser user,HybridCache cache) : IRequestHandler<UpdateDonorBasicProfileCommand, Result<Updated>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IIdentityService _identityService = identityService;
        private readonly IUser _user = user;
        private readonly HybridCache _cache = cache;

        public async Task<Result<Updated>> Handle(UpdateDonorBasicProfileCommand request, CancellationToken cancellationToken)
        {
            var userId = _user.Id;

            if(userId is null)
            {
                return ApplicationErrors.UserNotAuthenticated;
            }

            var donor = await _context.Donors
               .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);

            if (donor is null)
                return ApplicationErrors.DonorNotFound;

           
            if (!string.IsNullOrWhiteSpace(request.Governorate) ||
                !string.IsNullOrWhiteSpace(request.City))
            {
                var area = Area.Create(
                    string.IsNullOrWhiteSpace(request.Governorate) ? donor.Area.Governorate : request.Governorate,
                    string.IsNullOrWhiteSpace(request.City) ? donor.Area.City : request.City);

                if (area.IsError)
                    return area.Errors;

                donor.UpdateArea(area.Value);
            }

            
            if (request.BloodType.HasValue)
            {
                if (!request.BloodType.Value.IsValid())
                    return DonorErrors.InvalidBloodType;
                var blood = donor.UpdateHealthDetails(
                    request.BloodType, null, null, null, null, null);

                if (blood.IsError)
                    return blood.Errors;
            }

           
            if (!string.IsNullOrWhiteSpace(request.Name) ||
                !string.IsNullOrWhiteSpace(request.Phone))
            {
                var identityResult = await _identityService.UpdateUserBasicInfoAsync(
                    userId, request.Name, request.Phone, cancellationToken);

                if (identityResult.IsError)
                    return identityResult.Errors;
            }

          
            await _context.SaveChangesAsync(cancellationToken);
            await _cache.RemoveByTagAsync("donors");
            return Result.Updated;



        }
    }
}
