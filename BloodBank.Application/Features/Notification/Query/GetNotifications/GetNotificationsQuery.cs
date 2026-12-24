using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Common.Models;
using BloodBank.Application.Features.Notification.Dtos;
using BloodBank.Domain.Features.Notification;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Notification.Query.GetNotifications
{
    public sealed record GetNotificationQuery(int Page=1, int PageSize=10, bool UnReadOnly = false, NotificationCategory? Category=null) : IRequest<Result<PaginatedList<NotificationDto>>>
    ;
}
