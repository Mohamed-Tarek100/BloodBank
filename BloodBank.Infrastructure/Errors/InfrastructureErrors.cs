using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Errors
{
    public static class InfrastructureErrors
    {

        public static Error DuplicatedEmail => Error.Conflict("Email.Exist", "This Email Is Already Exist");


    }
}
