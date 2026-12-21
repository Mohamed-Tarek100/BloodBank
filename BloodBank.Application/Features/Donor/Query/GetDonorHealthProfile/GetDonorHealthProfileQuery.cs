using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Donor.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Donor.Query.GetDonorProfile
{
    public sealed record GetDonorHealthProfileQuery(string userId) : ICachedQuery<Result<DonorHealthProfileDto>>
    {
        public string CacheKey => $"donor-{userId}";

        public string[] Tags => ["donors"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
