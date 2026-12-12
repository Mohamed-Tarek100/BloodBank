using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Hospital.Command.UpdateHospitalProfile
{
    public sealed record UpdateHospitalProfileCommand(string? phone, string? email, int? beds) : IRequest<Result<HospitalDto>>;
    
}
