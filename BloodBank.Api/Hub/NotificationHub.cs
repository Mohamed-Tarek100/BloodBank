using BloodBank.Api.Hub.Interfaces;
using BloodBank.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace BloodBank.Api.Hub
{
    [Authorize]
    public class NotificationHub():Hub<INotificationClient>
    {
        //private readonly IUser _user = user;

        public static class NotificationGroups
        {
            public static string Role(string role) => $"role:{role.ToLowerInvariant()}";
        }

        public async override Task OnConnectedAsync()
        {

            var role = Context.User?.FindFirst(ClaimTypes.Role)?.Value;

            if (!string.IsNullOrWhiteSpace(role))
                await Groups.AddToGroupAsync(Context.ConnectionId, NotificationGroups.Role(role));

            await base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            
            return base.OnDisconnectedAsync(exception);
        }

    }
}
