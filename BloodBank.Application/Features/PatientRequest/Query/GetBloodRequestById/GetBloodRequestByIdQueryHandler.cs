using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.PatientRequest.Dtos;
using BloodBank.Domain.Features.BloodRequest.Enums;
using BloodBank.Domain.Features.Hospital;
using BloodBank.Domain.Features.Result;
using BloodBank.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.Query.GetBloodRequestById
{
    public class GetBloodRequestByIdQueryHandler(IAppDbContext context,
        ILogger<GetBloodRequestByIdQueryHandler> logger,
        IIdentityService identityService,
        IFileStorage fileStorage) : IRequestHandler<GetBloodRequestByIdQuery, Result<PatientBloodRequestDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly ILogger<GetBloodRequestByIdQueryHandler> _logger = logger;
        private readonly IIdentityService _identityService = identityService;
        private readonly IFileStorage _fileStorage = fileStorage;

        public async Task<Result<PatientBloodRequestDto>> Handle(GetBloodRequestByIdQuery request, CancellationToken cancellationToken)
        {
            var bloodrequest = await _context.BloodRequests.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.RequestId, cancellationToken);

            if(bloodrequest is null)
            {
                _logger.LogError("this request {id} not found", request.RequestId);
                return ApplicationErrors.BloodRequestNotFound;
            }

            var hospital = await _context.Hospitals.AsNoTracking().FirstOrDefaultAsync(x => x.Id == bloodrequest.HospitalId, cancellationToken);
            if (hospital is null)
            {
                _logger.LogError("hospital {id} not found", hospital!.UserId);
                return ApplicationErrors.HospitalNotFound;
            }

            var hospitalAsp = await _identityService.GetUserByIdAsyncIgnoringRolesAndClaims(hospital.UserId, cancellationToken);

            if(hospitalAsp is null)
            {
                _logger.LogError("hospital {id} not found", hospital.UserId);
                return ApplicationErrors.HospitalNotFound;
            }

            var patientName = await _context.Patients
     .AsNoTracking()
     .Where(x => x.Id == bloodrequest.PatientProfileId)
     .Select(x => x.Name)
     .FirstOrDefaultAsync(cancellationToken);

            var resultDto = new PatientBloodRequestDto
            {

                Id = bloodrequest.Id,
                RequestNumber = $"REQ-{bloodrequest.RequestNumber}",
                Status = bloodrequest.Status.ToString().ToLowerInvariant(),
                Urgency = bloodrequest.Urgency.ToString().ToLowerInvariant(),
                BloodType = bloodrequest.BloodType.ToDisplay(),
                UnitsRequested = bloodrequest.UnitsRequested,
                NeededByUtc = bloodrequest.NeededByUtc.UtcDateTime,
                Reason = bloodrequest.Reason,
                EmergencyJustification = null,
                ImagePath=_fileStorage.GetUrl( bloodrequest.ImagePath)!,
                DocumentPath=_fileStorage.GetUrl( bloodrequest.DocumentPath),
                PatientName=patientName!,
                Hospital = new HospitalSummaryDto
                {
                    Id = hospital.Id,
                    Name = hospital.Name,
                    City = hospital.Area?.City,
                    Address = hospital.Location.Address,
                    Phone = hospitalAsp.Value.Phone,
                    Latitude = hospital.Location?.Latitude ?? 0,
                    Longtiude = hospital.Location?.Longitude ?? 0
                },

                ApprovedAtUtc = null,
                RejectedAtUtc = null,
                CancelledAtUtc = null,
                RejectReason = null,
                ReviewNote = bloodrequest.ReviewNote,
                CancelReason = null,
                CancelNote = null,

                CanCancel = bloodrequest.Status == BloodRequestStatus.Pending,

                CreatedAtUtc = bloodrequest.CreatedAtUtc.UtcDateTime,
                UpdatedAtUtc = bloodrequest.LastModifiedUtc.UtcDateTime
            };

            return resultDto;

        }
    }
}
