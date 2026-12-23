using BloodBank.Application.Common.Interfaces;
using BloodBank.Domain.Features.BloodRequest.Event;
using BloodBank.Domain.Features.Notification;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.EventHandler
{
    public class BloodRequestCreatedEventHandler (
        IAppDbContext context,
        INotificationService notifications,
        ILogger<BloodRequestCreatedEventHandler> logger) : INotificationHandler<BloodRequestCreated>
    {
        public async Task Handle(BloodRequestCreated e, CancellationToken cancellationToken)
        {
            try
            {
                // الحدث فيه HospitalId، والإشعار محتاج UserId بتاع المستشفى (الـ AppUser)
                var hospitalUserId = await context.Hospitals
                    .AsNoTracking()
                    .Where(h => h.Id == e.HospitalId)
                    .Select(h => h.UserId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (hospitalUserId is null)
                {
                    logger.LogWarning("Hospital {HospitalId} not found for notification", e.HospitalId);
                    return;
                }

                var result = await notifications.SendAsync(
                    userId: hospitalUserId,
                    category: NotificationCategory.BloodRequests,
                    title: "New blood request waiting for review",
                    body: $"Blood type {e.BloodType} ({e.BloodUnits} units), priority: {e.Urgency}",
                    type: "BloodRequestCreated",
                    data: new { RequestId = e.RequestId },
                    ct: cancellationToken);

                if (result.IsError)
                    logger.LogWarning("Notification failed for hospital {HospitalId}", e.HospitalId);
            }
            catch (Exception ex)
            {
                
                logger.LogError(ex, "Failed to notify hospital {HospitalId}", e.HospitalId);
            }
        }
    }
}
