using BloodBank.Application.Features.Profiles.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Profiles.Command.UpdateBasicProfile
{
    public sealed record UpdateBasicProfileCommand(
        string? Name,
        string? Phone,
        string? City,
        DateOnly? BirthDate,
        string? Gender) : IRequest<Result<ProfileDto>>;
}
