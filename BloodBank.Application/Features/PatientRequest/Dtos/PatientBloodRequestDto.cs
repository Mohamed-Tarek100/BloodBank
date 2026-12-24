using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.Dtos
{
    public class PatientBloodRequestDto
    {
        public Guid Id { get; set; }

        public string? RequestNumber { get; set; }
        public string PatientName { get; set; }
        
        public string Status { get; set; } = string.Empty;
        //c
        public string Urgency { get; set; } = string.Empty;

        public string BloodType { get; set; } = string.Empty;

        public int UnitsRequested { get; set; }

        public DateTime NeededByUtc { get; set; }

        public string Reason { get; set; } = string.Empty;

       

        public string ImagePath { get; set; } = string.Empty;
        public string? DocumentPath { get; set; }
        public string? EmergencyJustification { get; set; }

        public HospitalSummaryDto Hospital { get; set; } = null!;

        public DateTime? ApprovedAtUtc { get; set; }

        public DateTime? RejectedAtUtc { get; set; }

        public DateTime? CancelledAtUtc { get; set; }

        public string? RejectReason { get; set; }

        public string? ReviewNote { get; set; }

        public string? CancelReason { get; set; }

        public string? CancelNote { get; set; }

        public bool CanCancel { get; set; }

       // public string? Version { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime UpdatedAtUtc { get; set; }
    }
}
