using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Errors
{
    public static class ApplicationErrors
    {
        public static Error InvalidAdminRegisteration => Error.Validation("Register.Admin.Invlaid", "Admin Can not Create Account ");
        public static Error RegisterationGoWrogn => Error.Failure("Register.Failed", "Register is Failed !!");
        public static Error ExpiredAccessTokenInvalid => Error.Validation("Expired.AccessToken.Invalid", "Expired Access Token Is Invalid");
        public static Error UserIdClaimInvalid => Error.Validation("UserId.Claim.Invalid", "UserId Claim Is Invalid");
        public static Error RefreshTokenExpire => Error.Conflict("RefreshToken.Expired", "Refresh Token Is Expired");
        public static Error HospitalNotFound => Error.Conflict("Hospital.Not Found", "Hospital Not Found In Data Base !");
        public static Error NameExist => Error.Conflict("Name.Exist", "Name Is already used");
    }
}
