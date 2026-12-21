using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;


namespace BloodBank.Domain.Features.Notification
{
    public static class NotificationErrors
    {
        public static readonly Error UserIdRequired = Error.Validation("User Id.Required", "User Id Is Required");
        public static readonly Error TitleRequired = Error.Validation(" Title.Required", " Title Is Required");
        public static readonly Error TypeRequired = Error.Validation("Type.Required", "Type Is Required");
        public static readonly Error BodyRequired = Error.Validation("Body.Required", "Body Is Required");

    }
}
