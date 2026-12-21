using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.DonorInvitation.Enums
{
    public enum InvitationStatus
    {

        Pending,
        Accepted,
        Declined,
        Expired,
        Withdrawn,
        Cancelled,
        CheckedIn,
        Attended,
        NoShow

    }
}
