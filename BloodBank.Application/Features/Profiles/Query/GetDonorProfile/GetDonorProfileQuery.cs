using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Query.GetDonorProfile
{
    public sealed record GetDonorProfileQuery : IRequest<Result<DonorProfileResponseDto>>;
}
