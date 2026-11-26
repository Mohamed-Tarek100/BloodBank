using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.Result
{
    public enum ErrorKind
    {
        Failure,
        Unexpected,
        Validation,
        Conflict,
        NotFound,
        Unauthorized,
        Forbidden,
    }
}
