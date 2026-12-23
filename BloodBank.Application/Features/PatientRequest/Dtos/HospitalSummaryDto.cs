using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.Dtos
{
    public class HospitalSummaryDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? City { get; set; }

        public string? Address { get; set; }

        public string? Phone { get; set; }

        public double Latitude { get; set; }
        public double Longtiude { get; set; }
    }
}
