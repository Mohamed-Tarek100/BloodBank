using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Application.Features.Admin.Mapper;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Hospital.Command.UpdateHospitalProfile
{
    public class UpdateHospitalProfileCommandHandler(IAppDbContext context,IIdentityService identityService,HybridCache cache,IUser user) : IRequestHandler<UpdateHospitalProfileCommand, Result<HospitalDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IIdentityService _identityService = identityService;
        private readonly HybridCache _cache = cache;
        private readonly IUser _user = user;

        public async Task<Result<HospitalDto>> Handle(UpdateHospitalProfileCommand request, CancellationToken cancellationToken)
        {
            var id = _user.Id;

            var hospital = await _context.Hospitals
                .FirstOrDefaultAsync(
                    x => x.UserId==id,
                    cancellationToken);

            if (hospital is null)
                return ApplicationErrors.HospitalNotFound;

            if(request.beds.HasValue)
            {
               var bedsres= hospital.UpdateBeds(request.beds.Value);
                if(bedsres.IsError)
                {
                    return bedsres.Errors;
                }
                
            }

            
            if (!string.IsNullOrWhiteSpace(request.email) ||
                !string.IsNullOrWhiteSpace(request.phone))
            {
                var identityResult =
                    await _identityService.UpdateHospitalAspIdentityAsync(
                        hospital.UserId,
                        request.email,
                        request.phone,
                        cancellationToken);

                if (identityResult.IsError)
                    return identityResult.Errors;
            }

            await _context.SaveChangesAsync(cancellationToken);


            var userResult = await _identityService
                .GetUserByIdAsyncIgnoringRolesAndClaims(
                    hospital.UserId,
                    cancellationToken);

            if (userResult.IsError)
                return userResult.Errors;

            var HosAsp = new HospitalAspUserDto(userResult.Value.Email, userResult.Value.Phone, userResult.Value.UserId);


            var response = hospital.ToDto(HosAsp);


            await _cache.RemoveByTagAsync(
                "hospitals",
                cancellationToken);

            return response;
        }
    }
}
