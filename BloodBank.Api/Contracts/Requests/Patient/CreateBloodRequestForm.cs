using BloodBank.Domain.Common;
using BloodBank.Domain.Features.BloodRequest.Enums;

namespace BloodBank.Api.Contracts.Requests.Patient
{
    public class CreateBloodRequestForm
    {
        public BloodTypes BloodTypes { get; set; }
        public int BloodUnits { get; set; }
        public RequestUrgency Urgency { get; set; }
        public string Reason { get; set; } = string.Empty;
        public Guid HospitalId { get; set; }
        public IFormFile Imaged { get; set; } = default!;  
        public IFormFile? Pdf { get; set; }                
    }
}
