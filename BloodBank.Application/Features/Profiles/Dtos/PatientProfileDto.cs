using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Dtos
{
    public sealed record PatientProfileDto(
        Guid Id,
        string Name,
        string City,
        string Phone,
        string PhoneMasked,
        string Status,
        DateTimeOffset? Until,
        DateTimeOffset? JoinedAt,
        int RequestsCount);
}
