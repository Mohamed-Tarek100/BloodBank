using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Common.Models;
using BloodBank.Application.Features.Admin.Dtos;
using BloodBank.Domain.Features.Hospital;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BloodBank.Application.Features.Admin.Query.GetHospitals
{
    public class GetHospitalsQueryHandler(IAppDbContext context, ILogger<GetHospitalsQueryHandler> logger,IIdentityService identityService) : IRequestHandler<GetHospitalsQuery, Result<PaginatedList<HospitalDto>>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<GetHospitalsQueryHandler> _logger = logger;
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result<PaginatedList<HospitalDto>>> Handle(GetHospitalsQuery request, CancellationToken cancellationToken)
        {
            var hospitals = _context.Hospitals
       .AsNoTracking()
      
       .AsQueryable();

            // 1. Filtering
            hospitals = ApplyFilters(hospitals, request);

            // 2. Search
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                hospitals = ApplySearchTerm(hospitals, request.SearchTerm);
            }

            // 3. Count before pagination
            var count = await hospitals.CountAsync(cancellationToken);

            // 4. Sorting
            hospitals = ApplySorting(hospitals, request.Sort, request.Dir);

            // 5. Pagination
            var hospitalItems = await hospitals
               
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            // 6. Get users for current page only
            var userIds = hospitalItems
                .Select(x => x.UserId)
                .Distinct()
                .ToList();

            var usersResult = await _identityService.GetHospitalUsersByIdsAsync(
    userIds,
    cancellationToken);

            if (usersResult.IsError)
            {
                return usersResult.Errors;
            }

            var users = usersResult.Value;
            // 7. Mapping
            var items = hospitalItems.Select(h =>
            {
                users.TryGetValue(h.UserId, out var user);

                return new HospitalDto
                {
                    Id = h.Id,
                    Name = h.Name,
                    Address = h.Location.Address!,
                    Beds = h.Beds,
                    City = h.Area.City,
                    CreatedAt = h.CreatedAtUtc,
                    Email = user?.email,
                    Phone = user?.phone,
                    Status = h.Status.ToString().ToLowerInvariant(),
                    Verified = h.Verified,
                    Governorate=h.Area.Governorate,
                    License=h.License,
                    Latitude=h.Location.Latitude,
                    Longitude=h.Location.Longitude
                };
            }).ToList();

            // 8. Return paginated result
            var result = new PaginatedList<HospitalDto> {
                Items = items,
                TotalCount= count,
                PageNumber= request.Page,
                PageSize=request.PageSize,
                TotalPages= (int)Math.Ceiling(count / (double)request.PageSize)
            };

            return result;
        }

        private IQueryable<Domain.Features.Hospital.Hospital> ApplySorting(IQueryable<Domain.Features.Hospital.Hospital> hospitals, string sort, string dir)
        {
            var isAscending = dir.Equals("asc",StringComparison.OrdinalIgnoreCase);

            return sort.ToLowerInvariant() switch
            {
                "createdat" => isAscending
                    ? hospitals.OrderBy(h => h.CreatedAtUtc)
                    : hospitals.OrderByDescending(h => h.CreatedAtUtc),

                "hospital" => isAscending
                    ? hospitals.OrderBy(h => h.Name)
                    : hospitals.OrderByDescending(h => h.Name),

                "city" => isAscending
                    ? hospitals.OrderBy(h => h.Area.City)
                    : hospitals.OrderByDescending(h => h.Area.City),

                _ => hospitals.OrderByDescending(h => h.CreatedAtUtc)
            };
        }

        private IQueryable<Domain.Features.Hospital.Hospital> ApplySearchTerm(IQueryable<Domain.Features.Hospital.Hospital> hospitals, string searchTerm)
        {
            var normalized = searchTerm.Trim().ToLower();

            hospitals = hospitals.Where(x =>
               x.Name.ToLower().Contains(normalized)
            || x.Area.City.ToLower().Contains(normalized)
            || x.Area.Governorate.ToLower().Contains(normalized));

            return hospitals;


        }

        private IQueryable<Domain.Features.Hospital.Hospital> ApplyFilters(IQueryable<Domain.Features.Hospital.Hospital> hospitals, GetHospitalsQuery request)
        {
           if(request.Status.HasValue)
           {
                hospitals = hospitals.Where(x => x.Status == request.Status.Value);
           }

            return hospitals;
        }
    }
}
