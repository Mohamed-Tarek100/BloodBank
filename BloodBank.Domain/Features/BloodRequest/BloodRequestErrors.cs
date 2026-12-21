using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.BloodRequest
{
    public static class BloodRequestErrors
    {
        public static readonly Error HospitalRequired =
            Error.Validation("Request.HospitalRequired", "Hospital is required.");

        public static readonly Error PatientRequired =
            Error.Validation("Request.PatientRequired", "Patient is required.");

        public static readonly Error ReviewerRequired =
            Error.Validation("Request.ReviewerRequired", "Reviewer is required.");

        public static readonly Error InvalidBloodType =
            Error.Validation("Request.BloodType.Invalid", "Blood type is invalid.");

        public static readonly Error InvalidUnits =
            Error.Validation("Request.Units.Invalid", "Units requested must be between 1 and 6.");

        public static readonly Error InvalidUrgency =
            Error.Validation("Request.Urgency.Invalid", "Urgency is invalid.");

        public static readonly Error InvalidNeededBy =
            Error.Validation("Request.NeededBy.Invalid", "Needed-by must be in the future.");

        public static readonly Error NotFound =
            Error.NotFound("Request.NotFound", "Blood request was not found.");

        public static readonly Error CannotApprove =
            Error.Conflict("Request.CannotApprove", "This request cannot be approved in its current state.");

        public static readonly Error InvalidTransition =
            Error.Conflict("Request.InvalidTransition", "The request status transition is not allowed.");

        public static readonly Error HospitalNotFound =
            Error.NotFound("Request.HospitalNotFound", "Hospital profile was not found.");

        public static readonly Error HospitalNotActive =
            Error.Forbidden("Request.HospitalNotActive", "Only an active hospital can approve requests.");
    }
}
