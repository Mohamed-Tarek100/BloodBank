using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Common.Models;
using BloodBank.Application.Features.PatientRequest.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.Query.GetBloodRequests
{
    public sealed record GetBloodRequestsQuery(int PageNumber = 1,
        int PageSize = 10,
        string? Status = null,
        string? BloodType = null,
        string? Search = null,
        string SortBy = "receivedAt",
        string SortDirection = "desc") : IRequest<Result<PaginatedList<PatientBloodRequestDto>>>;
    
}
