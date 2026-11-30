using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Identity;
using BloodBank.Application.Features.Identity.Dtos;
using BloodBank.Domain.Features.Identity;
using BloodBank.Domain.Features.Result;
using BloodBank.Infrastructure.Identity.Models;
using BloodBank.Infrastructure.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace BloodBank.Infrastructure.Identity
{
    public class TokenService(
        UserManager<AppUser> userManager,
        IOptions<JwtOptions> configuration,
        IAppDbContext context,
        IPermissionService permissionService) : ITokenService
    {
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly IAppDbContext _context = context;
        private readonly IPermissionService _permissionService = permissionService;
        private readonly JwtOptions _configuration = configuration.Value;

        public async Task<Result<TokenResponse>> GenerateJwtTokenAsync(AppUserDto user, CancellationToken ct = default)
        {
            var appUser = await _userManager.FindByIdAsync(user.UserId);

            var Roles = await _userManager.GetRolesAsync(appUser!);



            var tokenResult = await CreateAsync(user, Roles, await _permissionService.GetPermissionsAsync(Roles, ct), ct);
            if (tokenResult.IsError)
            {
                return tokenResult.Errors;
            }

            return tokenResult.Value;
        }

        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.Secret)),
                ValidateIssuer = true,
                ValidIssuer = _configuration.Issuer,
                ValidateAudience = true,
                ValidAudience = _configuration.Audience,
                ValidateLifetime = false,
                ClockSkew = TimeSpan.Zero
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new SecurityTokenException("Invalid token.");
            }

            return principal;
        }



        private async Task<Result<TokenResponse>> CreateAsync(AppUserDto user, IEnumerable<string> roles, IEnumerable<string> Permissions, CancellationToken ct)
        {


            var issuer = _configuration.Issuer;
            var audience = _configuration.Audience;
            var key = _configuration.Secret;
            var expires = DateTime.UtcNow.AddMinutes(_configuration.TokenExpirationInMinutes);


            var claims = new List<Claim>
        {
            new (ClaimTypes.NameIdentifier, user.UserId!),
            new (ClaimTypes.Email, user.Email!),
            new (nameof(roles),JsonSerializer.Serialize(roles),JsonClaimValueTypes.JsonArray),
            new (nameof(Permissions),JsonSerializer.Serialize(Permissions),JsonClaimValueTypes.JsonArray)
        };



            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expires,
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    SecurityAlgorithms.HmacSha256Signature),
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var securityToken = tokenHandler.CreateToken(descriptor);

            var oldRefreshTokens = await _context.RefreshTokens
            .Where(x => x.UserId == user.UserId)
            .ExecuteDeleteAsync(ct);

            var refreshTokenResult = RefreshToken
            .Create(
                Guid.NewGuid(),
                GenerateRefreshToken(),
                user.UserId,
                DateTime.UtcNow.AddDays(7));

            var refreshToken = refreshTokenResult.Value;

            _context.RefreshTokens.Add(refreshToken);

            await _context.SaveChangesAsync(ct);

            return new TokenResponse
            {
                AccessToken = tokenHandler.WriteToken(securityToken),
                RefreshToken = refreshToken.Token,
                ExpiresOnUtc = expires
            };



        }

        private static string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        }
    }
}
