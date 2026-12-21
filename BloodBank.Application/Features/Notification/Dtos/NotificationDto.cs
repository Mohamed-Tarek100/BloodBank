using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Notification.Dtos
{
    public sealed record NotificationDto(
     Guid Id, string Category, string Title, string Body, string Type,
     string? Data, bool IsRead, DateTime CreatedAtUtc);
}
