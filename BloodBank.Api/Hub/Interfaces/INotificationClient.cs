using BloodBank.Application.Features.Notification.Dtos;

namespace BloodBank.Api.Hub.Interfaces
{
    public interface INotificationClient
    {
        Task ReceiveNotification(NotificationDto notification);
       
        Task UnreadCountChanged(int unreadCount);
    }
}
