using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Notification.Query.GetUnReadCountNotification
{
    public sealed record GetUnReadCountNotificationQuery : IRequest<Result<int>>;
    
}
