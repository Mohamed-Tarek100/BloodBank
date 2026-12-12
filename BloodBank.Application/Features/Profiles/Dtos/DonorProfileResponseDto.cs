using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Dtos
{
    public sealed record DonorProfileResponseDto(
        DonorProfileDto Donor,
        bool Eligible,
        string EligibilityReason);
}
