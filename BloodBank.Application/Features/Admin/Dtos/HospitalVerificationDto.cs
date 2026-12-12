using BloodBank.Domain.Features.Hospital;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Admin.Dtos
{
    public sealed record HospitalVerificationDto(Guid Id, bool Verified,string Status);

   

}
