using BloodBank.Domain.Common;
using BloodBank.Domain.Features.BloodRequest.Enums;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.BloodRequest
{
    public class BloodRequest : AuditableEntity
    {

        public string PatientUserId { get; private set; } = default!;
        public Guid PatientProfileId { get; private set; } 
        public Guid HospitalId { get; private set; }
        public Domain.Features.Hospital.Hospital Hospital { get; private set; } = default!;
        public BloodTypes BloodType { get; private set; }
        public int UnitsRequested { get; private set; }

        public int RequestNumber { get; private set; }
        public string Reason { get; private set; }
        public RequestUrgency Urgency { get; private set; }
        public DateTimeOffset NeededByUtc { get; private set; }
        public BloodRequestStatus Status { get; private set; }
        public DateTimeOffset? ApprovedAtUtc { get; private set; }
        public string? ReviewerUserId { get; private set; }
        public string? ReviewNote { get; private set; }
        //public byte[] RowVersion { get; private set; } = [];

        public string ImagePath { get; private set; }      
        public string? DocumentPath { get; private set; }  

        private BloodRequest() { }

        private BloodRequest(
            Guid id,
            Guid hospitalId,
            string patientUserId,
            Guid patientprofileid,
            BloodTypes bloodType,
            int unitsRequested,
            RequestUrgency urgency,
            DateTimeOffset neededByUtc,
            string imagePath,
            string? PdfPath,
            string reason) : base(id)
        {
            HospitalId = hospitalId;
            PatientUserId = patientUserId;
            PatientProfileId = patientprofileid;
            BloodType = bloodType;
            UnitsRequested = unitsRequested;
            Urgency = urgency;
            NeededByUtc = neededByUtc;
            Status = BloodRequestStatus.Pending;
            ImagePath = imagePath;
            DocumentPath = PdfPath;
            Reason = reason;
        }

        public static Result<BloodRequest> Create(
            Guid id,
            Guid hospitalId,
            string patientUserId,
            Guid patientprofileid,
            BloodTypes bloodType,
            int unitsRequested,
            RequestUrgency urgency,
            DateTimeOffset neededByUtc,
            string image,
            string? pdf,
            string reason)
        {
            if (hospitalId == Guid.Empty)
                return BloodRequestErrors.HospitalRequired;

            if (string.IsNullOrWhiteSpace(patientUserId))
                return BloodRequestErrors.PatientRequired;

            if (!bloodType.IsValid())
                return BloodRequestErrors.InvalidBloodType;

            if (unitsRequested is < 1 or > 6)
                return BloodRequestErrors.InvalidUnits;

            if (!Enum.IsDefined(typeof(RequestUrgency), urgency))
                return BloodRequestErrors.InvalidUrgency;

            if (neededByUtc <= DateTimeOffset.UtcNow)
                return BloodRequestErrors.InvalidNeededBy;

            return new BloodRequest(
                id,
                hospitalId,
                
                patientUserId.Trim(),
                patientprofileid,
                bloodType,
                unitsRequested,
                urgency,
                neededByUtc,image , pdf,reason);
        }

        public Result<Updated> Approve(string reviewerUserId, DateTimeOffset now, string? note)
        {
            if (string.IsNullOrWhiteSpace(reviewerUserId))
                return BloodRequestErrors.ReviewerRequired;

            if (Status is BloodRequestStatus.Rejected
                or BloodRequestStatus.Cancelled
                or BloodRequestStatus.Fulfilled
                or BloodRequestStatus.InProgress)
                return BloodRequestErrors.CannotApprove;

            if (Status is BloodRequestStatus.Approved
                or BloodRequestStatus.WaitingDonors
                or BloodRequestStatus.ResponsesReceived)
                return Result.Result.Updated;

            Status = BloodRequestStatus.Approved;
            ApprovedAtUtc = now;
            ReviewerUserId = reviewerUserId.Trim();
            ReviewNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

            return Result.Result.Updated;
        }

        public Result<Updated> MarkWaitingDonors()
        {
            if (Status == BloodRequestStatus.WaitingDonors)
                return Result.Result.Updated;

            if (Status != BloodRequestStatus.Approved)
                return BloodRequestErrors.InvalidTransition;

            Status = BloodRequestStatus.WaitingDonors;
            return Result.Result.Updated;
        }

        public Result<Updated> MarkResponsesReceived()
        {
            if (Status is BloodRequestStatus.ResponsesReceived or BloodRequestStatus.InProgress)
                return Result.Result.Updated;

            if (Status is not (BloodRequestStatus.Approved or BloodRequestStatus.WaitingDonors))
                return BloodRequestErrors.InvalidTransition;

            Status = BloodRequestStatus.ResponsesReceived;
            return Result.Result.Updated;
        }

        public bool CanInvite =>
            Status is BloodRequestStatus.Approved
                or BloodRequestStatus.WaitingDonors
                or BloodRequestStatus.ResponsesReceived;
    }


}

