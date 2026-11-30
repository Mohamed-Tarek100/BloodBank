using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Query.GenerateToken
{
    public sealed record GenerateTokenQuery(string Email , string Password) : IRequest<Result<TokenResponse>>;
   
}
