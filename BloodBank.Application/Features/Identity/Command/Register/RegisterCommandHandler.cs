using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Common.Models;
using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Donor;
using BloodBank.Domain.Features.Patient;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Command.Register
{
    public class RegisterCommandHandler(IIdentityService identityService,IAppDbContext context) : IRequestHandler<RegisterCommand, Result<string>>
    {
        private readonly IIdentityService _identityService = identityService;
        private readonly IAppDbContext _context = context;

        public async Task<Result<string>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {

            if(request.UserType==UserTypes.Admin)
            {
                return ApplicationErrors.InvalidAdminRegisteration;
            }

            await using var transaction = await _context.BeginTransactionAsync(cancellationToken);

            var registerResult = await _identityService
                .Register(request.FullName, request.Phone, request.Email, request.Governorate, request.City,request.UserType ,request.Password);

            if(registerResult.IsError)
            {
                return ApplicationErrors.RegisterationGoWrogn;
            }

            if(request.UserType==UserTypes.Donor)
            {

                var areaResult = Area.Create(request.Governorate,request.City);

                if (areaResult.IsError)
                    return areaResult.Errors;

                var donorResult =Domain.Features.Donor.Donor.Create(Guid.NewGuid(),
                    registerResult.Value,
                    areaResult.Value
                );

                if (donorResult.IsError)
                    return donorResult.Errors;

                await _context.Donors.AddAsync(donorResult.Value);

            }
            if(request.UserType==UserTypes.Patient)
            {

                var areaResult = Area.Create(request.Governorate,request.City);

                if (areaResult.IsError)
                    return areaResult.Errors;

                var patientResult = Patient.Create(Guid.NewGuid(),
                    registerResult.Value,
                    request.FullName.Trim(),
                    areaResult.Value
                );

                if (patientResult.IsError)
                    return patientResult.Errors;

                await _context.Patients.AddAsync(patientResult.Value);

            }


            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return registerResult.Value;



        }
    }
}
