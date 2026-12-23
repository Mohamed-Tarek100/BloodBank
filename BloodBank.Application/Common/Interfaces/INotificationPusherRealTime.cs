using BloodBank.Application.Features.Notification.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Interfaces
{
    public interface INotificationPusherRealTime
    {
        Task PushAsync(string userId, NotificationDto notification, CancellationToken ct = default);
        Task PushUnreadCountAsync(string userId, int unreadCount, CancellationToken ct = default);
       

    }
}
