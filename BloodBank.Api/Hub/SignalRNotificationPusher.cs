using BloodBank.Api.Hub.Interfaces;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Notification.Dtos;
using Microsoft.AspNetCore.SignalR;
using static BloodBank.Api.Hub.NotificationHub;

namespace BloodBank.Api.Hub
{
    public class SignalRNotificationPusher(IHubContext<NotificationHub,INotificationClient>hub) : INotificationPusherRealTime
    {
        private readonly IHubContext<NotificationHub, INotificationClient> _hub = hub;

        public Task PushAsync(string userId, NotificationDto notification, CancellationToken ct = default)
       => _hub.Clients.User(userId).ReceiveNotification(notification);

        
        public Task PushUnreadCountAsync(string userId, int unreadCount, CancellationToken ct = default)
        => _hub.Clients.User(userId).UnreadCountChanged(unreadCount);
    }
}
