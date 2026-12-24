using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Notification.Command.MarkAsRead
{
    public class MarkAsReadCommandHandler(IAppDbContext context,IUser user,INotificationPusherRealTime notificationPusherRealTime) : IRequestHandler<MarkAsReadCommand, Result<Unit>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IUser _user = user;
        private readonly INotificationPusherRealTime _notificationPusherRealTime = notificationPusherRealTime;

        public async Task<Result<Unit>> Handle(MarkAsReadCommand request, CancellationToken cancellationToken)
        {
            var userId = _user.Id;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ApplicationErrors.UserNotAuthenticated;
            }


            var notification = await _context.Notifications
                .FirstOrDefaultAsync(x => x.Id == request.NotificationId && x.UserId == userId, cancellationToken); 

            if (notification is null)
            {
                return ApplicationErrors.NotificationNotFound;
            }


            notification.MarkAsRead();
            await _context.SaveChangesAsync(cancellationToken);

           

            var unread = await _context.Notifications.AsNoTracking().CountAsync(x => x.UserId == userId && !x.IsRead, cancellationToken);

            await _notificationPusherRealTime.PushUnreadCountAsync(userId, unread, cancellationToken);

            return Unit.Value;


        }
    }
}
