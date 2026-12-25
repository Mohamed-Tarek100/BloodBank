using BloodBank.Application.Common.Models;
using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Command.Register
{
    public sealed record RegisterCommand(string FullName, string Phone, string Email ,string Password,string Governorate, string City,
    UserTypes UserType) :IRequest<Result<string>>;
    
}
