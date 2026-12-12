using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Command.UpdateHospital
{
    public sealed record UpdateHospitalCommand(Guid Id,string? name,string? License,string? Phone,string? Email,int? Beds,string? City,string? Governorate, double? Latitude,
        double? Longitude,string? Address) : IRequest<Result<HospitalDto>>;
    
}
