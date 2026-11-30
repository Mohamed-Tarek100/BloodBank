using BloodBank.Application.Common.Interfaces;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Command.ForgetPassword
{
    public class ForgetPasswordCommandHandler(IIdentityService identityService) : IRequestHandler<ForgetPasswordCommand, Result>
    {
        private readonly IIdentityService _identityService = identityService;

        public async Task<Result> Handle(ForgetPasswordCommand request, CancellationToken cancellationToken)
        {
            var result = await _identityService.SendResentPasswordCodeAsync(request.email);
            if(result.IsError)
            {
                return result.Errors;
            }

            return Result.Success;
        }
    }
}
