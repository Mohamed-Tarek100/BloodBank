using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Errors
{
    public static class ApplicationErrors
    {
        public static Error InvalidAdminRegisteration => Error.Validation("Register.Admin.Invlaid", "Admin Can not Create Account ");
        public static Error DonorNotFound => Error.NotFound("Donor.NotFound", "Donor Not Found");
        public static Error NotificationNotFound => Error.NotFound("Notification.NotFound", "Notification Not Found");
        public static Error BloodRequestNotFound => Error.NotFound("Blood Request.NotFound", "Blood Request Not Found in Data base");
        public static Error RegisterationGoWrogn => Error.Failure("Register.Failed", "Register is Failed !!");
        public static Error ExpiredAccessTokenInvalid => Error.Validation("Expired.AccessToken.Invalid", "Expired Access Token Is Invalid");
        public static Error UserIdClaimInvalid => Error.Validation("UserId.Claim.Invalid", "UserId Claim Is Invalid");
        public static Error RefreshTokenExpire => Error.Conflict("RefreshToken.Expired", "Refresh Token Is Expired");
        public static Error HospitalNotFound => Error.Conflict("Hospital.Not Found", "Hospital Not Found In Data Base !");
        public static Error NameExist => Error.Conflict("Name.Exist", "Name Is already used");
        public static Error ProfileNotFound => Error.NotFound("Profile.NotFound", "Profile was not found for this user.");
        public static Error ProfileUpdateNotSupported => Error.Validation("Profile.Role.NotSupported", "Profile update is not available for this role.");
        public static Error InvalidBloodType => Error.Validation("BloodType.Invalid", "Blood type must be one of A+, A-, B+, B-, AB+, AB-, O+, O-.");
        public static Error UserNotAuthenticated => Error.Validation("User.NotAuthenticated", "User Is Not Authenticated");
        public static Error SaveFilesFailed => Error.Failure("Saving Files.Failed", "Save File Failed !");
        public static Error HospitalNotActive => Error.Conflict("Hospital.Not Active", "Hospital Is Not Active !");
    }
}
