using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.PatientRequest.Dtos;
using BloodBank.Domain.Features.BloodRequest;
using BloodBank.Domain.Features.BloodRequest.Enums;
using BloodBank.Domain.Features.BloodRequest.Event;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.Command.CreateBloodRequest
{
    public class CreateBloodRequestCommandHandler(IAppDbContext context, IFileStorage fileStorage, IUser user,IIdentityService identityService) : IRequestHandler<CreateBloodRequestCommand, Result<PatientBloodRequestDto>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IFileStorage _fileStorage = fileStorage;
        private readonly IUser _user = user;
        private readonly IIdentityService _identityService = identityService;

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
                _user.Id!,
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

            var resultDto = new PatientBloodRequestDto
            {
                Id = created.Id,
                RequestNumber = null,                       
                Status = created.Status.ToString(),
                Urgency = created.Urgency.ToString(),
                BloodType = created.BloodType.ToString(),
                UnitsRequested = created.UnitsRequested,
                NeededByUtc = created.NeededByUtc.UtcDateTime,
                Reason = request.Reason,                    
                EmergencyJustification = null,

                Hospital = new HospitalSummaryDto
                {
                    Id = hospital.Id,
                    Name = hospitalAsp.Value.FullName,
                    City = hospital.Area?.City,
                    Address = hospital.Location.Address,
                    Phone = hospitalAsp.Value.Phone,
                    Latitude = hospital.Location?.Latitude ?? 0,
                    Longtiude = hospital.Location?.Longitude ?? 0
                },

                ApprovedAtUtc =null,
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

            await _context.SaveChangesAsync(cancellationToken);

            return resultDto;


        }
    }
}