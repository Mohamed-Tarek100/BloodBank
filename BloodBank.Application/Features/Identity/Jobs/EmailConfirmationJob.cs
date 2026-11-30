using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.Identity.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Features.Identity.Jobs
{
    public class EmailConfirmationJob(IEmailBodyBuilder emailBodyBuilder,IEmailNotification emailNotification)
    {
        private readonly IEmailBodyBuilder _emailBodyBuilder = emailBodyBuilder;
        private readonly IEmailNotification _emailNotification = emailNotification;

        public Task ExecuteAsync(AppUserConfimationEmailDto user, string code, CancellationToken cancellationToken)
        {

            var result = EmailConfirmation(user, code);

            return result;
        }

        private async Task EmailConfirmation(AppUserConfimationEmailDto user, string code)
        {

            var emailBody = _emailBodyBuilder.GenerateEmailBody("Emailconfirmation",

                new Dictionary<string, string>
                {
                    {"{{name}}",user.FirstName },
                    {"{{otp_code}}", code }
                }

                );

            await _emailNotification.EmailNotificationAsync(user.Email!, "🩸Blood Bank : Email Confirmation", emailBody);
        }

    }
}
