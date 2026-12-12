using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Dtos
{
    public sealed record UserDto(
        string Id,
        string Role,
        string Name,
        string Email,
        string? Phone,
        string? City,
        Guid? HospitalId);
}
