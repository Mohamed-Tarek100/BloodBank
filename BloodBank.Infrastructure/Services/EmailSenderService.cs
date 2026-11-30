using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Common.Models;
using BloodBank.Infrastructure.Options;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Services
{
    public class EmailSenderService(IOptions<EmailOptions> options): IEmailNotification, IEmailSender
    {
        private readonly EmailOptions _emailSettings = options.Value;

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            return SendCore(email, subject, htmlMessage, null!, CancellationToken.None);
        }

        Task IEmailNotification.EmailNotificationAsync(string email, string subject, string htmlMessage)
        {
            return SendEmailAsync(email, subject, htmlMessage);
        }

        Task IEmailNotification.SendEmailWithAttachmentsAsync(string email, string subject, string htmlMessage, IReadOnlyList<EmailAttachment> attachments, CancellationToken cancellationToken)
        {
            return SendCore(email, subject, htmlMessage, attachments, cancellationToken);
        }


        private async Task SendCore(string email,string subject,string htmlMessage,IReadOnlyList<EmailAttachment>attachments,CancellationToken cancellationToken=default)
        {
            var message = new MimeMessage
            {
                Sender = MailboxAddress.Parse(_emailSettings.Mail),
                Subject = subject
            };

            message.To.Add(MailboxAddress.Parse(email));

            var builder = new BodyBuilder
            {
                HtmlBody = htmlMessage
            };

            if (attachments is { Count: > 0 })
            {
                foreach (var attachment in attachments)
                {
                    builder.Attachments.Add(attachment.FileName, attachment.Content, ContentType.Parse(attachment.ContentType));
                }
            }

            message.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();

            try 
            {
                await smtp.ConnectAsync(_emailSettings.Host, _emailSettings.Port, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_emailSettings.Mail, _emailSettings.Password);
                await smtp.SendAsync(message);
                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                
                throw;
            }


        }
    }
}
