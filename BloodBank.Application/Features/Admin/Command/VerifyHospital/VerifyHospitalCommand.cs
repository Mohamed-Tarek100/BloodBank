using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Command.VerifyHospital
{
    public sealed record VerifyHospitalCommand(Guid Id) : IRequest<Result<HospitalVerificationDto>>;
   
}
