using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Notification.Dtos;
using BloodBank.Domain.Features.Notification;
using BloodBank.Domain.Features.Result;
using BloodBank.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace BloodBank.Infrastructure.Services
{
    public class NotificationService(IAppDbContext context, INotificationPusherRealTime notificationPusherRealTime,IIdentityService identityService) : INotificationService 
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        private readonly IAppDbContext _context = context;
        private readonly INotificationPusherRealTime _notificationPusherRealTime = notificationPusherRealTime;
        private readonly IIdentityService _identityService = identityService;

        public Task<Result> SendAsync(string userId, NotificationCategory category, string title, string body, string type, object? data = null, CancellationToken ct = default)
        => SendToUsersAsync([userId], category, title, body, type, data, ct);

        public async Task<Result> SendToRoleAsync(string role, NotificationCategory category, string title, string body, string type, object? data = null, CancellationToken ct = default)
        {
            var ids = await _identityService.GetUserIdsInRoleAsync(role, ct);
            

            return await SendToUsersAsync(ids, category, title, body, type, data, ct);
        }

        public async Task<Result> SendToUsersAsync(IReadOnlyCollection<string> userIds, NotificationCategory category, string title, string body, string type, object? data = null, CancellationToken ct = default)
        {
            var targets = userIds.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            if (targets.Count == 0) return Error.Validation("Users.NotFound", "Users Not Found in data base !");

            var json = data is null ? null : JsonSerializer.Serialize(data, JsonOptions);

            var notifications = new List<Notification>();

            foreach (var userId in targets)
            {
                var result = Notification.Create(
                    Guid.NewGuid(),
                    userId,
                    title,
                    body,
                    type,
                    category,
                    json);

                if (result.IsError)
                    return result.Errors;

                notifications.Add(result.Value);
            }


            await _context.Notifications.AddRangeAsync(notifications, ct);
            await _context.SaveChangesAsync(ct);

            //await _cache.RemoveByTagAsync("notification", ct);


            try
            {
                
                var unreadCounts = await _context.Notifications
                    .AsNoTracking()
                    .Where(x => targets.Contains(x.UserId) && !x.IsRead)
                    .GroupBy(x => x.UserId)
                    .Select(g => new { UserId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.UserId, x => x.Count, ct);

                foreach (var n in notifications)
                {
                    var dto = new NotificationDto(n.Id, n.Category.ToString(), n.Title, n.Body, n.Type,
                        n.Data, n.IsRead, n.CreatedAtUtc.UtcDateTime);

                    await _notificationPusherRealTime.PushAsync(n.UserId, dto, ct);
                    await _notificationPusherRealTime.PushUnreadCountAsync(n.UserId, unreadCounts.GetValueOrDefault(n.UserId), ct);
                }
            }
            catch (Exception ex)
            {
                // الإشعار اتخزن، فشل الـ push ما يكسرش حاجة
                //logger.LogWarning(ex, "Failed to push notifications to {Count} users", targets.Count);
            }

            return Result.Success;
        }
    }
}
