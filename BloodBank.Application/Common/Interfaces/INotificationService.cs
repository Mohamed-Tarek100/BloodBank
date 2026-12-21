using BloodBank.Domain.Features.Notification;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Interfaces
{
    public interface INotificationService
    {
        Task SendAsync(string userId, NotificationCategory category, string title, string body,
    string type, object? data = null, CancellationToken ct = default);

        Task SendToUsersAsync(IReadOnlyCollection<string> userIds, string title, string body, string type,
            object? data = null, CancellationToken ct = default);

        Task SendToRoleAsync(string role, string title, string body, string type,
            object? data = null, CancellationToken ct = default);
    }
}
