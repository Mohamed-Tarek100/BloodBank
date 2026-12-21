using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.DonorInvitation
{
    public static class InvitationErrors
    {
        public static readonly Error RequestRequired =
            Error.Validation("Invitation.RequestRequired", "Request is required.");

        public static readonly Error DonorRequired =
            Error.Validation("Invitation.DonorRequired", "Donor is required.");

        public static readonly Error HospitalRequired =
            Error.Validation("Invitation.HospitalRequired", "Hospital is required.");

        public static readonly Error InvalidRank =
            Error.Validation("Invitation.Rank.Invalid", "Rank must be positive.");

        public static readonly Error InvalidDistance =
            Error.Validation("Invitation.Distance.Invalid", "Distance cannot be negative.");

        public static readonly Error InvalidBloodType =
            Error.Validation("Invitation.BloodType.Invalid", "Blood type is invalid.");

        public static readonly Error InvalidExpiry =
            Error.Validation("Invitation.Expiry.Invalid", "Expiry must be after the sent time.");

        public static readonly Error NotFound =
            Error.NotFound("Invitation.NotFound", "Invitation was not found.");

        public static readonly Error NotPending =
            Error.Conflict("Invitation.NotPending", "Only a pending invitation can be answered.");

        public static readonly Error Expired =
            Error.Conflict("Invitation.Expired", "This invitation has expired.");

        public static readonly Error CannotWithdraw =
            Error.Conflict("Invitation.CannotWithdraw", "Only an accepted invitation can be withdrawn.");

        public static readonly Error RequestClosed =
            Error.Conflict("Invitation.RequestClosed", "The related request is closed.");

        public static readonly Error InvalidReason =
            Error.Validation("Invitation.Reason.Invalid", "Reason must be 100 characters or fewer.");

        public static readonly Error ReasonRequired =
            Error.Validation("Invitation.Reason.Required", "A withdrawal reason is required.");

        public static readonly Error ConcurrencyConflict =
            Error.Conflict("Invitation.ConcurrencyConflict", "The invitation was changed by another request. Reload and try again.");
    }
}

