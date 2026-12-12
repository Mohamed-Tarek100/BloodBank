using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Hospital.Dtos
{
    public sealed record HospitalSummaryDto(Guid Id, string name, string city, string address);
    
}
