using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Command.VerifyHospital
{
    public class VerifyHospitalCommandHandler(IAppDbContext context,HybridCache cache) : IRequestHandler<VerifyHospitalCommand, Result<HospitalVerificationDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly HybridCache _cache = cache;

        public async Task<Result<HospitalVerificationDto>> Handle(VerifyHospitalCommand request, CancellationToken cancellationToken)
        {
            var hospital = await _context.Hospitals
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);


            if(hospital is null)
            {
                return ApplicationErrors.HospitalNotFound;
            }
            if (request.verified.Verified)
                hospital.Verify();
            else
                hospital.UnVerify();


            await _context.SaveChangesAsync(cancellationToken);

            await _cache.RemoveByTagAsync("hospitals", cancellationToken); 

            var response = new HospitalVerificationDto(hospital.Id, hospital.Verified,hospital.Status.ToString().ToLower());

            return response;

        }
    }
}
