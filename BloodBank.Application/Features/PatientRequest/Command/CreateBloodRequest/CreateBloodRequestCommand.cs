using BloodBank.Application.Features.PatientRequest.Dtos;
using BloodBank.Domain.Common;
using BloodBank.Domain.Features.BloodRequest.Enums;
using BloodBank.Domain.Features.Result;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.Command.CreateBloodRequest
{
    public sealed record CreateBloodRequestCommand(
        BloodTypes BloodTypes,
        int BloodUnits,
        RequestUrgency Urgency,
        string Reason,
        Guid HospitalId,
        FileDto Imaged,
        FileDto? Pdf) : IRequest<Result<PatientBloodRequestDto>>;
    
}
