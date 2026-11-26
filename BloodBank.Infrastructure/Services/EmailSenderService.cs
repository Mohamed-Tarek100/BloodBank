using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Common.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Services
{
    public class EmailSenderService : IEmailNotification, IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            throw new NotImplementedException();
        }

        Task IEmailNotification.EmailNotificationAsync(string email, string subject, string htmlMessage)
        {
            throw new NotImplementedException();
        }

        Task IEmailNotification.SendEmailWithAttachmentsAsync(string email, string subject, string htmlMessage, IReadOnlyList<EmailAttachment> attachments, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }


        private async Task SendCore(string email,string subject,string htmlMessage,IReadOnlyList<EmailAttachment>attachments,CancellationToken cancellationToken=default)
        {
            var message = new MimeMessage
            {
                Subject = subject
            };

            message.From.Add(new MailboxAddress(
                _emailOptions.DisplayName,
                _emailOptions.Mail));

            message.To.Add(MailboxAddress.Parse(email));

            var builder = new BodyBuilder
            {
                HtmlBody = htmlMessage
            };

            if (attachments is { Count: > 0 })
            {
                foreach (var attachment in attachments)
                {
                    builder.Attachments.Add(
                        attachment.FileName,
                        attachment.Content,
                        ContentType.Parse(attachment.ContentType));
                }
            }

            message.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();

            try
            {
                await smtp.ConnectAsync(
                    _emailOptions.Host,
                    _emailOptions.Port,
                    SecureSocketOptions.StartTls,
                    cancellationToken);

                

                await smtp.AuthenticateAsync(
                    _emailOptions.Username,
                    _emailOptions.Password,
                    cancellationToken);

               

                var response = await smtp.SendAsync(
                    message, cancellationToken);

                logger.LogInformation(
                     "SMTP Send Response: {Response}", response);

                await smtp.DisconnectAsync(true, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email sending failed.");
                throw;
            }
        }
    }
}
