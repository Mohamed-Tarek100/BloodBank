using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Dtos
{
    public sealed record UpdateBasicProfileRequest(
        string? Name,
        string? Phone,
        string? City,
        DateOnly? BirthDate,
        string? Gender);
}
