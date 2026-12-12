using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Common.Models;
using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Domain.Features.Hospital;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace BloodBank.Application.Features.Admin.Query.GetHospitals
{
    public sealed record GetHospitalsQuery(
    int Page = 1,
    int PageSize = 20,
    string Sort = "CREATED",
    string Dir = "desc",
    string? SearchTerm = null,
    HospitalStatus? Status = null
) : ICachedQuery<Result<PaginatedList<HospitalDto>>>
    {
        public string CacheKey =>
        $"hospitals:" +
        $"page={Page}" +
        $":size={PageSize}" +
        $":search={SearchTerm?.Trim().ToLowerInvariant() ?? "all"}" +
        $":sort={Sort.Trim().ToLowerInvariant()}" +
        $":dir={Dir.Trim().ToLowerInvariant()}" +
        $":status={Status?.ToString().ToLowerInvariant() ?? "all"}";

        public string[] Tags => ["hospitals"];

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);
    }
}
