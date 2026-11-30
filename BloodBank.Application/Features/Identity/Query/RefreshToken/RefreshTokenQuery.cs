using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Query.RefreshToken
{
    public sealed record RefreshTokenQuery(string ExpiredAccessToken, string refreshtoken) : IRequest<Result<TokenResponse>>;
}
