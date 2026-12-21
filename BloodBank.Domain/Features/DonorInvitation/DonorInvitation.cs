using BloodBank.Domain.Common;
using BloodBank.Domain.Features.DonorInvitation.Enums;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.DonorInvitation
{
    public class DonorInvitation:AuditableEntity
    {
        public Guid RequestId { get; private set; }
        public BloodRequest.BloodRequest Request { get; private set; } = default!;
        public string DonorUserId { get; private set; } = default!;
        public Guid HospitalId { get; private set; }
        public Hospital.Hospital Hospital { get; private set; } = default!;
        public int Rank { get; private set; }
        public decimal DistanceKm { get; private set; }
        public BloodTypes BloodType { get; private set; }
        public InvitationStatus Status { get; private set; }
        public DateTimeOffset SentAtUtc { get; private set; }
        public DateTimeOffset ExpiresAtUtc { get; private set; }
        public DateTimeOffset? RespondedAtUtc { get; private set; }
        public string? DeclineReason { get; private set; }
        public string? WithdrawReason { get; private set; }
       // public byte[] RowVersion { get; private set; } = [];

        private DonorInvitation() { }

        private DonorInvitation(
            Guid id,
            Guid requestId,
            string donorUserId,
            Guid hospitalId,
            int rank,
            decimal distanceKm,
            BloodTypes bloodType,
            DateTimeOffset sentAtUtc,
            DateTimeOffset expiresAtUtc) : base(id)
        {
            RequestId = requestId;
            DonorUserId = donorUserId;
            HospitalId = hospitalId;
            Rank = rank;
            DistanceKm = distanceKm;
            BloodType = bloodType;
            SentAtUtc = sentAtUtc;
            ExpiresAtUtc = expiresAtUtc;
            Status = InvitationStatus.Pending;
        }

        public static Result<DonorInvitation> Create(
            Guid id,
            Guid requestId,
            string donorUserId,
            Guid hospitalId,
            int rank,
            decimal distanceKm,
            BloodTypes bloodType,
            DateTimeOffset sentAtUtc,
            DateTimeOffset expiresAtUtc)
        {
            if (requestId == Guid.Empty)
                return InvitationErrors.RequestRequired;

            if (string.IsNullOrWhiteSpace(donorUserId))
                return InvitationErrors.DonorRequired;

            if (hospitalId == Guid.Empty)
                return InvitationErrors.HospitalRequired;

            if (rank <= 0)
                return InvitationErrors.InvalidRank;

            if (distanceKm < 0)
                return InvitationErrors.InvalidDistance;

            if (!bloodType.IsValid())
                return InvitationErrors.InvalidBloodType;

            if (expiresAtUtc <= sentAtUtc)
                return InvitationErrors.InvalidExpiry;

            return new DonorInvitation(
                id,
                requestId,
                donorUserId.Trim(),
                hospitalId,
                rank,
                distanceKm,
                bloodType,
                sentAtUtc,
                expiresAtUtc);
        }

        public Result<Updated> Accept(DateTimeOffset now)
        {
            if (Status == InvitationStatus.Accepted)
                return Result.Result.Updated;

            if (Status != InvitationStatus.Pending)
                return InvitationErrors.NotPending;

            if (now >= ExpiresAtUtc)
                return InvitationErrors.Expired;

            Status = InvitationStatus.Accepted;
            RespondedAtUtc = now;

            return Result.Result.Updated;
        }

        public Result<Updated> Decline(string? reason, DateTimeOffset now)
        {
            if (Status == InvitationStatus.Declined)
                return Result.Result.Updated;

            if (Status != InvitationStatus.Pending)
                return InvitationErrors.NotPending;

            if (now >= ExpiresAtUtc)
                return InvitationErrors.Expired;

            var normalized = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
            if (normalized?.Length > 100)
                return InvitationErrors.InvalidReason;

            Status = InvitationStatus.Declined;
            RespondedAtUtc = now;
            DeclineReason = normalized;

            return Result.Result.Updated;
        }

        public Result<Updated> Withdraw(string reason, DateTimeOffset now)
        {
            if (Status == InvitationStatus.Withdrawn)
                return Result.Result.Updated;

            if (Status != InvitationStatus.Accepted)
                return InvitationErrors.CannotWithdraw;

            if (string.IsNullOrWhiteSpace(reason))
                return InvitationErrors.ReasonRequired;

            var normalized = reason.Trim();
            if (normalized.Length > 100)
                return InvitationErrors.InvalidReason;

            Status = InvitationStatus.Withdrawn;
            WithdrawReason = normalized;

            return Result.Result.Updated;
        }

        public bool IsExpired(DateTimeOffset now) =>
            Status == InvitationStatus.Pending && now >= ExpiresAtUtc;
    }
}
