using BloodBank.Domain.Features.Notification;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Common
{
    public abstract class DomainEvent : INotification;
}
