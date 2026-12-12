using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Hospital.Dtos;
using BloodBank.Domain.Features.Hospital;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Hospital.Query.GetPublicActiveHospital
{
    public class GetPublicActiveHospitalsQueryHandler(IAppDbContext context) : IRequestHandler<GetPublicActiveHospitalsQuery, Result<IReadOnlyList< HospitalSummaryDto>>>
    {
        private readonly IAppDbContext _context = context;

        public async Task<Result<IReadOnlyList< HospitalSummaryDto>>> Handle(GetPublicActiveHospitalsQuery request, CancellationToken cancellationToken)
        {
            var hospitals =await _context.Hospitals
                .AsNoTracking()
                .Where(x=>x.Status==HospitalStatus.Active)
                .OrderBy(x => x.Name)
                .Select(x => new HospitalSummaryDto(x.Id, x.Name, x.Area.City, x.Location.Address!))
                .ToListAsync(cancellationToken);

            return hospitals;
        }
    }
}
