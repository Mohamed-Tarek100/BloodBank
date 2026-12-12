using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Common.Models;
using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Query.GetHospitalById
{
    public sealed record GetHospitalByIdQuery(Guid Id) : ICachedQuery<Result<HospitalDto>>
    {

        public string CacheKey => $"hospital:{Id}";

        public string[] Tags => ["hospitals"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
