using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Application.Features.Admin.Mapper;
using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Command.UpdateHospital
{
    public class UpdateHospitalCommandHandler(IAppDbContext context,IIdentityService identityService,HybridCache cache) : IRequestHandler<UpdateHospitalCommand, Result<HospitalDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IIdentityService _identityService = identityService;
        private readonly HybridCache _cache = cache;

        public async Task<Result<HospitalDto>> Handle(UpdateHospitalCommand request, CancellationToken cancellationToken)
        {

            // 1. Get Hospital
            var hospital = await _context.Hospitals
                .FirstOrDefaultAsync(
                    x => x.Id == request.Id,
                    cancellationToken);

            if (hospital is null)
                return ApplicationErrors.HospitalNotFound;

            // 2. Update Area
            Area? area = null;

            if (request.City is not null ||
                request.Governorate is not null)
            {
                var areaResult = Area.Create(
                    request.Governorate ?? hospital.Area.Governorate,
                    request.City ?? hospital.Area.City);

                if (areaResult.IsError)
                    return areaResult.Errors;

                area = areaResult.Value;
            }

            // 3. Update Location
            Location? location = null;

            if (request.Latitude.HasValue ||
                request.Longitude.HasValue ||
                request.Address is not null)
            {
                var locationResult = Location.Create(
                    request.Latitude ?? hospital.Location.Latitude,
                    request.Longitude ?? hospital.Location.Longitude,
                    request.Address ?? hospital.Location.Address);

                if (locationResult.IsError)
                    return locationResult.Errors;

                location = locationResult.Value;
            }

            if(!string.IsNullOrWhiteSpace(request.name))
            {
                var isNameexist =await _context.Hospitals.AsNoTracking().AnyAsync(x => x.Name == request.name, cancellationToken);
                if(isNameexist)
                {
                    return ApplicationErrors.NameExist;
                }
            }

            // 4. Update Hospital
            var updateResult = hospital.UpdateDetails(
                area,
                location,
                request.Beds,request.name,request.License);

            if (updateResult.IsError)
                return updateResult.Errors;

            // 5. Update Identity only when needed
            if (!string.IsNullOrWhiteSpace(request.Email) ||
                !string.IsNullOrWhiteSpace(request.Phone))
            {
                var identityResult =
                    await _identityService.UpdateHospitalAspIdentityAsync(
                        hospital.UserId,
                        request.Email,
                        request.Phone,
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
