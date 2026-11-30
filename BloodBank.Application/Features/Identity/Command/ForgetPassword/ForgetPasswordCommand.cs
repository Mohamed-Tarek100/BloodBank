using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Command.ForgetPassword
{
    public sealed record ForgetPasswordCommand(string email) : IRequest<Result>;
}
