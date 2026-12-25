using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Common.Models;
using BloodBank.Application.Features.PatientRequest.Dtos;
using BloodBank.Domain.Common;
using BloodBank.Domain.Features.BloodRequest;
using BloodBank.Domain.Features.BloodRequest.Enums;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BloodBank.Application.Features.PatientRequest.Query.GetBloodRequests
{
    public class GetBloodRequestsQueryHandler(
        IAppDbContext context,
        IUser user,
        IIdentityService identityService,
        IFileStorage fileStorage) : IRequestHandler<GetBloodRequestsQuery, Result<PaginatedList<PatientBloodRequestDto>>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IUser _user = user;
        private readonly IIdentityService _identityService = identityService;
        private readonly IFileStorage _fileStorage = fileStorage;

        public async Task<Result<PaginatedList<PatientBloodRequestDto>>> Handle(GetBloodRequestsQuery request, CancellationToken cancellationToken)
        {
            var hospitalIdAsp = _user.Id;

            if(hospitalIdAsp is null)
            {
                return ApplicationErrors.UserNotAuthenticated;
            }

            

            var hospital = await _context.Hospitals
                .AsNoTracking()
                .Include(x=>x.Location)
                .Include(x=>x.Area)
                .FirstOrDefaultAsync(x => x.UserId == hospitalIdAsp, cancellationToken);



            if(hospital is null)
            {
                return ApplicationErrors.HospitalNotFound;
            }


            var hospitalAsp = await _identityService.GetUserByIdAsyncIgnoringRolesAndClaims(hospital.UserId, cancellationToken);

            if(hospitalAsp.IsError)
            {
                return hospitalAsp.Errors;
            }

            var bloodrequestQuery = _context.BloodRequests
                .AsNoTracking()
                .Where(x => x.HospitalId == hospital.Id)
                .AsQueryable();


            

            bloodrequestQuery = ApplyFilters(bloodrequestQuery, request);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                bloodrequestQuery = ApplySearchTerm(bloodrequestQuery, request.Search);
            }

            bloodrequestQuery = ApplySorting(bloodrequestQuery,request.SortBy, request.SortDirection);

            var count = await bloodrequestQuery.CountAsync(cancellationToken);

            var items = await bloodrequestQuery
                 .Skip((request.PageNumber - 1) * request.PageSize)
                 .Take(request.PageSize)
                 .ToListAsync(cancellationToken);

            var patientIds = items.Select(r => r.PatientProfileId).Distinct().ToList();

            var patientNames = await _context.Patients
                .AsNoTracking()
                .Where(p => patientIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p.Name, cancellationToken);


            var hospitalDto = new HospitalSummaryDto
            {
                Id = hospital.Id,
                Name = hospital.Name,
                City = hospital.Area?.City,
                Address = hospital.Location?.Address,   
                Phone = hospitalAsp.Value.Phone,     
                Latitude = hospital.Location?.Latitude ?? 0,
                Longtiude = hospital.Location?.Longitude ?? 0
            };

            var dtos = items.Select(r => new PatientBloodRequestDto
            {
                Id = r.Id,
                RequestNumber = $"REQ-{r.RequestNumber}",
                Status = r.Status.ToString().ToLowerInvariant(),
                Urgency = r.Urgency.ToString().ToLowerInvariant(),
                BloodType = r.BloodType.ToDisplay(),
                UnitsRequested = r.UnitsRequested,
                NeededByUtc = r.NeededByUtc.UtcDateTime,
                Reason = r.Reason,
                PatientName= patientNames.GetValueOrDefault(r.PatientProfileId)!,
                ImagePath = _fileStorage.GetUrl(r.ImagePath) ?? string.Empty,
                DocumentPath = _fileStorage.GetUrl(r.DocumentPath),

                EmergencyJustification = null,
                Hospital = hospitalDto,

                ApprovedAtUtc = r.ApprovedAtUtc?.UtcDateTime,
                RejectedAtUtc = null,
                CancelledAtUtc = null,
                RejectReason = null,
                ReviewNote = r.ReviewNote,
                CancelReason = null,
                CancelNote = null,

                CanCancel = r.Status == BloodRequestStatus.Pending,

                CreatedAtUtc = r.CreatedAtUtc.UtcDateTime,
                UpdatedAtUtc = r.LastModifiedUtc.UtcDateTime
            }).ToList();

            return new PaginatedList<PatientBloodRequestDto>
            {
                Items = dtos,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = count,
                TotalPages = (int)Math.Ceiling(count / (double)request.PageSize)
            };

        }

        private IQueryable<BloodRequest> ApplySorting(IQueryable<BloodRequest> query, string sortBy, string sortDirection)
        {
            var isDescending = sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase);

            return sortBy.ToLower() switch
            {
                "urgency" => isDescending ? query.OrderByDescending(r => r.Urgency) : query.OrderBy(r => r.Urgency),
                "units" => isDescending ? query.OrderByDescending(r => r.UnitsRequested) : query.OrderBy(r => r.UnitsRequested),
                "neededby" => isDescending ? query.OrderByDescending(r => r.NeededByUtc) : query.OrderBy(r => r.NeededByUtc),
                "status" => isDescending ? query.OrderByDescending(r => r.Status) : query.OrderBy(r => r.Status),
                "requestnumber" => isDescending ? query.OrderByDescending(r => r.RequestNumber) : query.OrderBy(r => r.RequestNumber),
                "receivedat" => isDescending ? query.OrderByDescending(r => r.CreatedAtUtc) : query.OrderBy(r => r.CreatedAtUtc),
                _ => isDescending ? query.OrderByDescending(r => r.CreatedAtUtc) : query.OrderBy(r => r.CreatedAtUtc)
            };
        }

        private IQueryable<BloodRequest> ApplySearchTerm(IQueryable<BloodRequest> bloodrequestQuery, string search)
        {
            var normalized = search.Trim().ToLower();
            var numberTerm = normalized.Replace("req-", "");
            return bloodrequestQuery.Where(x => x.RequestNumber.ToString().Contains(numberTerm)
            || _context.Patients.AsNoTracking().Any(p => p.Id == x.PatientProfileId && p.Name.ToLower().Contains(normalized)));
        }

        private IQueryable<BloodRequest> ApplyFilters(IQueryable<BloodRequest> bloodrequestQuery, GetBloodRequestsQuery request)
        {
            if(!string.IsNullOrWhiteSpace(request.BloodType))
            {
                var bloodType = BloodTypeDisplay.Parse(request.BloodType);
                if (bloodType is not null)
                    bloodrequestQuery = bloodrequestQuery.Where(x => x.BloodType == bloodType);
            }
            if (!string.IsNullOrWhiteSpace(request.Status) && Enum.TryParse<BloodRequestStatus>(request.Status, true, out var status))
            {
                bloodrequestQuery = bloodrequestQuery.Where(r => r.Status == status);
            }

            return bloodrequestQuery;
        }


    }
}
