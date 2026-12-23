using BloodBank.Domain.Features.Notification;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Interfaces
{
    public interface INotificationService
    {
        Task<Result> SendAsync(string userId, NotificationCategory category, string title, string body,
    string type, object? data = null, CancellationToken ct = default);

        Task<Result> SendToUsersAsync(IReadOnlyCollection<string> userIds, NotificationCategory category, string title, string body, string type,
            object? data = null, CancellationToken ct = default);

        Task<Result> SendToRoleAsync(string role, NotificationCategory category, string title, string body, string type,
            object? data = null, CancellationToken ct = default);
    }
}
