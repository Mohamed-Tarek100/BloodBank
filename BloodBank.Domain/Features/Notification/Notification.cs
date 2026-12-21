using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.Notification
{
    public class Notification:AuditableEntity
    {
        public string UserId { get; private set; } = default!;
        public string Title { get; private set; } = default!;
        public string Body { get; private set; } = default!;
        public string Type { get; private set; } = default!;


        public string? Data { get; private set; }

        public bool IsRead { get; private set; }

        public DateTime? ReadAtUtc { get; private set; }

        public NotificationCategory Category { get; private set; }

        private Notification() { }


        private Notification(Guid id, string userId, string title, string body, string type, NotificationCategory category, string? data)
            : base(id)
        {
            UserId = userId;
            Title = title;
            Body = body;
            Type = type;
            Data = data;
            CreatedAtUtc = DateTime.UtcNow;
            Category = category;
        }

        public static Result<Notification> Create(Guid Id, string userId, string title, string body, string type,NotificationCategory category ,string? data = null)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return NotificationErrors.UserIdRequired;//.UserIdRequired;
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                return NotificationErrors.TitleRequired;
            }

            if (string.IsNullOrWhiteSpace(body))
            {
                return NotificationErrors.BodyRequired;
            }

            if (string.IsNullOrWhiteSpace(type))
            {
                return NotificationErrors.TypeRequired;
            }




            return new Notification(Id, userId, title.Trim(), body.Trim(), type,category ,data);
        }

        public void MarkAsRead()
        {
            if (IsRead) return;
            IsRead = true;
            ReadAtUtc = DateTime.UtcNow;
        }
    }
}
