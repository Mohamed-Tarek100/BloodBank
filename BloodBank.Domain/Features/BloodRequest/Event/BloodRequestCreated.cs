using BloodBank.Domain.Common;
using BloodBank.Domain.Features.BloodRequest.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.BloodRequest.Event
{
    public class BloodRequestCreated:DomainEvent
    {
        public Guid RequestId { get; }
        public Guid HospitalId { get; }
        public BloodTypes BloodType { get; }
        public int BloodUnits { get; }
        public RequestUrgency Urgency { get; }

        public BloodRequestCreated(Guid requestId, Guid hospitalId,
            BloodTypes bloodType, int bloodUnits, RequestUrgency urgency)
        {
            RequestId = requestId;
            HospitalId = hospitalId;
            BloodType = bloodType;
            BloodUnits = bloodUnits;
            Urgency = urgency;
        }
    }
}
