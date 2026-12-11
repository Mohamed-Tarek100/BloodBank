using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Command.CreateHospitalAccount
{
    public sealed record CreateHospitalAccountCommand(
        string HospitalName,
        string City,
        string License,
        string Address,
        string Phone,
        string Email,
        string Governorate,
        string description,
        double Latitude,
        double Longitude,
        int beds,
        string Password) : IRequest<Result<HospitalDto>>;
   
}
