using BloodBank.Application.Features.Notification.Command.MarkAllAsRead;
using BloodBank.Application.Features.Notification.Command.MarkAsRead;
using BloodBank.Application.Features.Notification.Query.GetNotifications;
using BloodBank.Application.Features.Notification.Query.GetUnReadCountNotification;
using BloodBank.Domain.Features.Notification;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BloodBank.Api.Controllers
{

    [Route("api/notifications")]
    [Authorize]
    public class NotificationController(ISender sender):ApiContorller
    {
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20, NotificationCategory? category=null, [FromQuery] bool unreadOnly = false, CancellationToken ct = default)
        {
            var result = await sender.Send(new GetNotificationQuery(page, pageSize ,unreadOnly, category), ct);
            return result.Match(x => Ok(x), Problem);
        }

        [HttpGet("unread-count")]
        public async Task<IActionResult> UnreadCount(CancellationToken ct)
        {
            var result = await sender.Send(new GetUnReadCountNotificationQuery(), ct);
            return result.Match(x => Ok(x), Problem);
        }

        [HttpPut("{id:guid}/read")]
        public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken ct)
        {
            var result = await sender.Send(new MarkAsReadCommand(id), ct);
            return result.Match(_ => NoContent(), Problem);
        }

        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead(CancellationToken ct)
        {
            var result = await sender.Send(new MarkAllAsReadCommand(), ct);
            return result.Match(_ => NoContent(), Problem);
        }
    }
}
