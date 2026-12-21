using BloodBank.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Donor.Dtos
{
    public sealed record DonorBasicProfileDto(
        string Name,
        string Email,
        string Phone,
        string Governorate,
        string City,
        string? Address,
        string BloodType);
   
}
