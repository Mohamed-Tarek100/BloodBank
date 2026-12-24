using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Notification.Command.MarkAsRead
{
    public sealed record MarkAsReadCommand(Guid NotificationId) : IRequest<Result<Unit>>;

}
