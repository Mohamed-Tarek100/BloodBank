using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace BloodBank.Application.Features.Identity.Query.RefreshToken
{
    public class RefreshTokenQueryHandler(
        ITokenService tokenService,
        ILogger<RefreshTokenQueryHandler> logger,
        IIdentityService identityService,
        IAppDbContext context) : IRequestHandler<RefreshTokenQuery, Result<TokenResponse>>
    {
        private readonly ITokenService _tokenProivder = tokenService;
        private readonly ILogger<RefreshTokenQueryHandler> _logger = logger;
        private readonly IIdentityService _identityService = identityService;
        private readonly IAppDbContext _context = context;

        public async Task<Result<TokenResponse>> Handle(RefreshTokenQuery request, CancellationToken cancellationToken)
        {
            var claims = _tokenProivder.GetPrincipalFromExpiredToken(request.ExpiredAccessToken);
            if (claims is null)
            {
                _logger.LogError("Expired Access Token Is not Valid");
                return ApplicationErrors.ExpiredAccessTokenInvalid;
            }

            var userid = claims.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userid is null)
            {
                _logger.LogError("Invalid User Id claim");
                return ApplicationErrors.UserIdClaimInvalid;
            }

           var user = await _identityService.GetUserByIdAsync(userid, cancellationToken);

            

            if (user is null)
            {
                _logger.LogError("Get user by id error occurred: {ErrorDescription}", user!.TopError.Description);
                return user!.Errors;
            }


            var resfreshToken = await _context.RefreshTokens
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Token == request.refreshtoken && x.UserId == userid, cancellationToken);
            if (resfreshToken is null || resfreshToken.ExpiresOnUtc < DateTime.UtcNow)
            {
                _logger.LogError("Refresh token has expired");

                return ApplicationErrors.RefreshTokenExpire;
            }

            var generateTokenResult = await _tokenProivder.GenerateJwtTokenAsync(user.Value, cancellationToken);
            if (generateTokenResult.IsError)
            {
                _logger.LogError("Generate token error occurred: {ErrorDescription}", generateTokenResult.TopError.Description);

                return generateTokenResult.Errors;
            }

            return generateTokenResult.Value;

        }
    }
}
