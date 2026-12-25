using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Application.Features.Admin.Mapper;
using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Hospital;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Command.CreateHospitalAccount
{
    public class CreateHospitalAccountCommandHandler(IIdentityService identityService,HybridCache cache,IAppDbContext context ) : IRequestHandler<CreateHospitalAccountCommand, Result<HospitalDto>>
    {
        private readonly IIdentityService _identityService = identityService;
        private readonly HybridCache _cache = cache;
        private readonly IAppDbContext _context = context;

        public async Task<Result<HospitalDto>> Handle(CreateHospitalAccountCommand request, CancellationToken cancellationToken)
        {// 1. Create Area
            var area = Area.Create(request.Governorate, request.City);

            if (area.IsError)
                return area.Errors;

            // 2. Create Location
            var location = Location.Create(
                request.Latitude,
                request.Longitude,
                request.Address
            );

            if (location.IsError)
                return location.Errors;

            await using var transaction = await _context.BeginTransactionAsync(cancellationToken);

            // 3. Create Identity User
            var aspUser = await _identityService.CreateConfirmedUserAsync(
                request.Email,
                request.Phone,
                request.HospitalName,
                request.Password,
                "Hospital",
                cancellationToken
            );

            if (aspUser.IsError)
                return aspUser.Errors;

            // 4. Create Hospital
            var hospitalProfile = Domain.Features.Hospital.Hospital.Create(
                Guid.NewGuid(),
                request.HospitalName,
                request.description,
                area.Value,
                location.Value,
                aspUser.Value.id,
                request.License,
                request.beds,
                HospitalStatus.Pending
            );

            if (hospitalProfile.IsError)
            {
                // TODO: Delete the created Identity User
                return hospitalProfile.Errors;
            }



            // 5. Map Response
            await _context.Hospitals.AddAsync(hospitalProfile.Value);

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);


            var response = hospitalProfile.Value.ToDto(aspUser.Value);

            await _cache.RemoveByTagAsync("hospitals", cancellationToken);
          

            return response;

        }
    }
}
