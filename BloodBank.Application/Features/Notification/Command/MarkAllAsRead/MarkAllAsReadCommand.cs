using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Notification.Command.MarkAllAsRead
{
    public sealed record MarkAllAsReadCommand() : IRequest<Result<Unit>>;
}
