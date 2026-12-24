using BloodBank.Application.Common.Errors;
using BloodBank.Application.Common.Interfaces;
using BloodBank.Domain.Features.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Notification.Query.GetUnReadCountNotification
{
    public class GetUnReadCountNotificationQueryHandler(IAppDbContext context,IUser user) : IRequestHandler<GetUnReadCountNotificationQuery, Result<int>>
    {
        private readonly IAppDbContext _context = context;
        private readonly IUser _user = user;

        public async Task<Result<int>> Handle(GetUnReadCountNotificationQuery request, CancellationToken cancellationToken)
        {
            var userId = _user.Id;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ApplicationErrors.UserNotAuthenticated;
            }

            var count = await _context.Notifications.AsNoTracking().CountAsync(x => x.UserId == userId && !x.IsRead, cancellationToken);//.CountAsync(cancellationToken);

            return count;
        }
    }
}
