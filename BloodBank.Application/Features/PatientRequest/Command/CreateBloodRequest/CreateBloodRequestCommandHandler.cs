using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.PatientRequest.Dtos;
using BloodBank.Domain.Common;
using BloodBank.Domain.Features.BloodRequest;
using BloodBank.Domain.Features.BloodRequest.Enums;
using BloodBank.Domain.Features.BloodRequest.Event;
using BloodBank.Domain.Features.Hospital;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.Command.CreateBloodRequest
{
    public class CreateBloodRequestCommandHandler(
        IAppDbContext context,
        IFileStorage fileStorage,
        IUser user,
        IIdentityService identityService,
        HybridCache cache) : IRequestHandler<CreateBloodRequestCommand, Result<PatientBloodRequestDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IFileStorage _fileStorage = fileStorage;
        private readonly IUser _user = user;
        private readonly IIdentityService _identityService = identityService;
        private readonly HybridCache _cache = cache;

        public async Task<Result<PatientBloodRequestDto>> Handle(CreateBloodRequestCommand request, CancellationToken cancellationToken)
        {
            var hospital = await _context.Hospitals.AsNoTracking()
                .Include(x => x.Location)
                .Include(x => x.Area)
                .FirstOrDefaultAsync(x => x.Id == request.HospitalId, cancellationToken);

            if (hospital is null)
            {
                return ApplicationErrors.HospitalNotFound;
            }

            if(!hospital.Verified||hospital.Status!=HospitalStatus.Active)
            {
                return ApplicationErrors.HospitalNotActive;
            }


            var hospitalAsp = await _identityService.GetUserByIdAsyncIgnoringRolesAndClaims(hospital.UserId, cancellationToken);
            if(hospitalAsp.IsError)
            {
                return hospitalAsp.Errors;
            }

            var patientId = _user.Id;
            if (patientId is null)
            {
                return ApplicationErrors.UserNotAuthenticated;
            }

            var patientProfileId = await _context.Patients
                .AsNoTracking()
                .Where(p => p.UserId == patientId)
                .Select(p => p.Id)
                .FirstOrDefaultAsync(cancellationToken);


            string? imagePath = null;
            string? pdfPath = null;

            try
            {
                imagePath = await _fileStorage.SaveAsync(request.Imaged, "blood-requests/images", cancellationToken);

                if (request.Pdf is not null)
                    pdfPath = await _fileStorage.SaveAsync(request.Pdf, "blood-requests/docs", cancellationToken);

            }
            catch
            {

                if (imagePath != null) await _fileStorage.DeleteAsync(imagePath, cancellationToken);
                if (pdfPath != null) await _fileStorage.DeleteAsync(pdfPath, cancellationToken);

                return ApplicationErrors.SaveFilesFailed;
            }

            var bloodRequest = BloodRequest.Create(Guid.NewGuid(),
                hospital.Id,
                patientId,
                patientProfileId,
                request.BloodTypes,
                request.BloodUnits,
                request.Urgency,
                DateTimeOffset.Now.AddDays(1),
                imagePath,
                pdfPath,
                request.Reason.Trim());

            if(bloodRequest.IsError)
            {
                await _fileStorage.DeleteAsync(imagePath, cancellationToken);
                if (pdfPath != null) await _fileStorage.DeleteAsync(pdfPath, cancellationToken);
                return bloodRequest.Errors;
            }

            await _context.BloodRequests.AddAsync(bloodRequest.Value, cancellationToken);

            bloodRequest.Value.AddDomainEvent(new BloodRequestCreated(
                bloodRequest.Value.Id,
                bloodRequest.Value.HospitalId,
                bloodRequest.Value.BloodType,
                bloodRequest.Value.UnitsRequested,
                bloodRequest.Value.Urgency));

           

            var created = bloodRequest.Value;

           

            await _context.SaveChangesAsync(cancellationToken);
            await _cache.RemoveByTagAsync("blood-requests");

            var resultDto = new PatientBloodRequestDto
            {

                Id = created.Id,
                RequestNumber = $"REQ-{created.RequestNumber}",
                Status = created.Status.ToString().ToLowerInvariant(),
                Urgency = created.Urgency.ToString().ToLowerInvariant(),
                BloodType = created.BloodType.ToDisplay(),
                UnitsRequested = created.UnitsRequested,
                NeededByUtc = created.NeededByUtc.UtcDateTime,
                Reason = created.Reason,
                EmergencyJustification = null,
                ImagePath = _fileStorage.GetUrl(created.ImagePath)!,
                DocumentPath =_fileStorage.GetUrl( created.DocumentPath),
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
                ReviewNote = created.ReviewNote,
                CancelReason = null,
                CancelNote = null,

                CanCancel = created.Status == BloodRequestStatus.Pending,

                CreatedAtUtc = created.CreatedAtUtc.UtcDateTime,
                UpdatedAtUtc = created.LastModifiedUtc.UtcDateTime
            };

            return resultDto;


        }
    }
}