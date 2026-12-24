using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Notification.Command.MarkAllAsRead
{
    public class MarkAsReadAllCommandHandler(IUser user,IAppDbContext context,INotificationPusherRealTime notificationPusherRealTime) : IRequestHandler<MarkAllAsReadCommand, Result<Unit>>
    {
        private readonly IUser _user = user;
        private readonly IAppDbContext _context = context;
        private readonly INotificationPusherRealTime _notificationPusherRealTime = notificationPusherRealTime;

        public async Task<Result<Unit>> Handle(MarkAllAsReadCommand request, CancellationToken cancellationToken)
        {
            var userId = _user.Id;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ApplicationErrors.UserNotAuthenticated;
            }


            var now = DateTime.UtcNow;


            await _context.Notifications
                .Where(x => x.UserId == userId && !x.IsRead)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.IsRead, true)
                    .SetProperty(x => x.ReadAtUtc, now), cancellationToken);

            

            await _notificationPusherRealTime.PushUnreadCountAsync(userId, 0, cancellationToken);

            return Unit.Value;
        }
    }
}
