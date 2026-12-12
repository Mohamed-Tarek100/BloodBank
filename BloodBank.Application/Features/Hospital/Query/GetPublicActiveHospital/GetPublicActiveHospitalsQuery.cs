using BloodBank.Application.Features.Hospital.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Hospital.Query.GetPublicActiveHospital
{
    public sealed record GetPublicActiveHospitalsQuery() : IRequest<Result<IReadOnlyList< HospitalSummaryDto>>>;
    
}
