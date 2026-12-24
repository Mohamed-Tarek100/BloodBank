using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.PatientRequest.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.Query.GetBloodRequestById
{
    public sealed record GetBloodRequestByIdQuery(Guid RequestId) : ICachedQuery<Result<PatientBloodRequestDto>>
    {
        public string CacheKey => $"blood-request:id={RequestId}";

        public string[] Tags => ["blood-requests"]
        ;
        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
