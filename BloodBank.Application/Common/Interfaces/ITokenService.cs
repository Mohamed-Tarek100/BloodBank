using BloodBank.Application.Features.Identity;
using BloodBank.Application.Features.Identity.Dtos;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace BloodBank.Application.Common.Interfaces
{
    public interface ITokenService
    {
        Task<Result<TokenResponse>> GenerateJwtTokenAsync(AppUserDto user, CancellationToken ct = default);



        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
