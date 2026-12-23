using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.PatientRequest.Dtos
{
    public sealed record FileDto(Stream Content, string FileName, string ContentType, long Length);
}
