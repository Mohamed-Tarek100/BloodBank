using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Common.Models;
using BloodBank.Application.Features.Notification.Dtos;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Notification.Query.GetNotifications
{
    public class GetNotificationsQueryHandler(IAppDbContext context,IUser user) : IRequestHandler<GetNotificationQuery, Result<PaginatedList<NotificationDto>>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IUser _user = user;

        public async Task<Result<PaginatedList<NotificationDto>>> Handle(GetNotificationQuery request, CancellationToken cancellationToken)
        {
            var userId = _user.Id;

            if(userId is null)
            {
                return ApplicationErrors.UserNotAuthenticated;
            }


            var notifications = _context.Notifications.AsNoTracking().Where(x => x.UserId == userId);

            if (request.UnReadOnly)
            {
                notifications = notifications.Where(x => !x.IsRead);
            }
            if(request.Category.HasValue)
            {
                notifications = notifications.Where(x => x.Category == request.Category);
            }

            var count = await notifications.CountAsync(cancellationToken);

            var items = await notifications.OrderByDescending(X => X.CreatedAtUtc)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new NotificationDto(x.Id,x.Category.ToString().ToLowerInvariant(), x.Title, x.Body, x.Type, x.Data, x.IsRead, x.CreatedAtUtc.UtcDateTime))
                .ToListAsync(cancellationToken);


            var result = new PaginatedList<NotificationDto>
            {
                Items = items,
                PageNumber = request.Page,
                PageSize = request.PageSize,
                TotalCount = count,
                TotalPages = (int)Math.Ceiling(count / (double)request.PageSize)
            };


            return result;
        }
    }
}
