using BloodBank.Application.Features.Donor.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Donor.Query.GetDonorBasicProfile
{
    public sealed record GetDonorBasicProfileQuery() : IRequest<Result<DonorBasicProfileDto>>;
    
}
