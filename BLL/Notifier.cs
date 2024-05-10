using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf;
using Microsoft.Extensions.Configuration;
using Notification.Helpers;

namespace Notification.BLL
{
    public static class Notifier
    {
        public static async Task<bool> QueueSystemNotificationAsync(string actingUserName, string recipientUserName, string template, string detailType, int detailId, string message, string replyToEmail, string recipientEmail, string ccEmail, string bccEmail)
        {
            //sanjaycloudservice @gmail.com
            //abwlivgomtcddhfe

            var smtpClient = new SmtpClient(HtmlHelpers.GetConfig("Smtp:Hostt"))
            {
                Port = int.Parse(HtmlHelpers.GetConfig("Smtp:Port")),
                Credentials = new NetworkCredential(HtmlHelpers.GetConfig("Smtp:Username"), HtmlHelpers.GetConfig("Smtp:Password")),
                EnableSsl = true,
            };

            var t = HtmlHelpers.GetConfig("Smtp:SystemEmail");
            var i = HtmlHelpers.GetConfig("Smtp:SystemName");

            MailMessage emailMessage = new MailMessage
            {
                From = new MailAddress(HtmlHelpers.GetConfig("Smtp:SystemEmail"), HtmlHelpers.GetConfig("Smtp:SystemName")),
                Subject = detailType,
                Body = message,
                IsBodyHtml = false,
            };

            emailMessage.To.Add(recipientEmail);

            if (!string.IsNullOrEmpty(replyToEmail))
            {
                emailMessage.ReplyToList.Add(replyToEmail);
            }

            if (!string.IsNullOrEmpty(ccEmail))
            {
                emailMessage.CC.Add(ccEmail);
            }

            if (!string.IsNullOrEmpty(bccEmail))
            {
                emailMessage.Bcc.Add(bccEmail);
            }

            try
            {
                await smtpClient.SendMailAsync(emailMessage);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
