using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Dtos
{
    public sealed record UpdatePrefsRequest(
        string? Availability,
        int? MaxDistanceKm,
        bool? EmergencyNotifs,
        bool? Complete);
}
