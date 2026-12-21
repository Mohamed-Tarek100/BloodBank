using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.BloodRequest.Enums
{
    public enum BloodRequestStatus
    {
        Pending,
        InfoRequested,
        Approved,
        Rejected,
        WaitingDonors,
        ResponsesReceived,
        InProgress,
        Fulfilled,
        Cancelled
    }
}
