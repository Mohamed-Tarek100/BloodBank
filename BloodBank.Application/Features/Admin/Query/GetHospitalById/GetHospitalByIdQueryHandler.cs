using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Application.Features.Admin.Mapper;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Query.GetHospitalById
{
    public class GetHospitalByIdQueryHandler(IAppDbContext context,ILogger<GetHospitalByIdQueryHandler>logger,IIdentityService identityService) : IRequestHandler<GetHospitalByIdQuery, Result<HospitalDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<GetHospitalByIdQueryHandler> _logger = logger;
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result<HospitalDto>> Handle(GetHospitalByIdQuery request, CancellationToken cancellationToken)
        {
           var hospital= await _context.Hospitals
                .Include(x=>x.Location).Include(x=>x.Area)
                .AsNoTracking()
                .FirstOrDefaultAsync(x=>x.Id== request.Id,cancellationToken);
            if(hospital is null)
            {
                _logger.LogError("Hospital_{id} not found", request.Id);
                return ApplicationErrors.HospitalNotFound;
            }

            var appUser =await _identityService.GetUserByIdAsyncIgnoringRolesAndClaims(hospital.UserId,cancellationToken);

            if(appUser.IsError)
            {
                return appUser.Errors;
            }


            return hospital.ToDto(new HospitalAspUserDto(appUser.Value.Email,appUser.Value.Phone,appUser.Value.UserId));

        }
    }
}
