using BloodBank.Application.Common.Interfaces;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Query.GenerateToken
{
    public class GenerateTokenQueryHandler(IIdentityService identityService,ITokenService tokenService,ILogger<GenerateTokenQueryHandler>logger) : IRequestHandler<GenerateTokenQuery, Result<TokenResponse>>
    {
        private readonly IIdentityService _identityService = identityService;
        private readonly ITokenService _tokenService = tokenService;
        private readonly ILogger<GenerateTokenQueryHandler> _logger = logger;

        public async Task<Result<TokenResponse>> Handle(GenerateTokenQuery request, CancellationToken cancellationToken)
        {

            var userResponse = await _identityService.AuthenticateAsync(request.Email, request.Password);

            if (userResponse.IsError)
            {
              
                return userResponse.Errors;
            }

            var generateTokenResult = await _tokenService.GenerateJwtTokenAsync(userResponse.Value, cancellationToken);
            if (generateTokenResult.IsError)
            {
                _logger.LogError("Generate token error occurred: {ErrorDescription}", generateTokenResult.TopError.Description);
                return generateTokenResult.Errors;
            }
            return generateTokenResult.Value;


        }
    }
}
