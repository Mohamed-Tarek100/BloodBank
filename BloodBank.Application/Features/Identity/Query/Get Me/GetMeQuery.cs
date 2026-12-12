using BloodBank.Application.Features.Identity.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Query.Get_Me
{
    public sealed record GetMeQuery : IRequest<Result<UserDto>>;
}
