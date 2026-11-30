using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Command.ConfirmEmail
{
    public sealed record ConfirmEmailCommand(string userId, string code) : IRequest<Result>;
    
}
