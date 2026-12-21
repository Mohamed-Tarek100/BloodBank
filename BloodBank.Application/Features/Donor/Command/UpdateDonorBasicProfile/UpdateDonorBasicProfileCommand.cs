using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Donor.Command.UpdateDonorBasicProfile
{
    public sealed record UpdateDonorBasicProfileCommand(string? Name, string? Phone, string? Governorate,
        string? City,
        string? Address,
        BloodTypes? BloodType):IRequest<Result<Updated>>;
    
}
