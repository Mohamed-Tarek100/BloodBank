using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Errors
{
    public static class InfrastructureErrors
    {

        public static Error DuplicatedEmail => Error.Conflict("Email.Exist", "This Email Is Already Exist");
        public static Error UserNotFound => Error.Validation("User.Not Found", "This USer Not Found!");
        public static Error HospitalNotFound => Error.Conflict("Hospital.Not Found", "This Hospital Not Found!");
        public static Error InvalidCode => Error.Failure("Code.Invalid", "This is Invalid Code");
        public static Error DuplicatedPhone => Error.Failure("Phone.exist", "Phone Is Already Exist");
        public static Error LockoutUser => Error.Conflict("User.LockedOut", "Account User Is Locked Out Temporary");
        public static Error EmailNotConfirmed => Error.Conflict("Email.Not Confirmed", "Email Is Not Confirmed");
        public static Error IdentityUpdateHospitalFailed => Error.Failure("Update.Hospital.Failed", "Hospital updated failed!");
        //public static Error EmailNotConfirmed => Error.Conflict("Email.Not Confirmed", "Email Is Not Confirmed");


    }
}
