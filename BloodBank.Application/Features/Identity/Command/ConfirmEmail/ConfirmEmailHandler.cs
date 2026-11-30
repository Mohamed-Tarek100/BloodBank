using BloodBank.Application.Common.Interfaces;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Command.ConfirmEmail
{
    public class ConfirmEmailHandler(IIdentityService identityService) : IRequestHandler<ConfirmEmailCommand, Result>
    {
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {

            var result = await _identityService.ConfirmEmail(request.userId, request.code);

            if(result.IsError)
            {
                return result.Errors;
            }
            return Result.Success;
            
        }
    }
}
