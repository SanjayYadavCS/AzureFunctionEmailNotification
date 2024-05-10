using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Notification.BLL;
using Notification.Models;
using Notification.Helpers;


namespace Notification
{
    public class EmailNotification
    {
        private readonly ILogger _logger;
        public static IConfigurationRoot? Settings;

        static EmailNotification()
        {
            Settings = HtmlHelpers.GetConfigs();
        }

        public EmailNotification(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<EmailNotification>();
        }

        [Function("Function1")]
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequestData req)
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");

            if (req.Method.Equals("POST"))
            {
                UserInput userInput = new UserInput(req);

                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                if (!string.IsNullOrWhiteSpace(requestBody))
                {
                    AzureInput? azureInput = JsonSerializer.Deserialize<AzureInput>(requestBody);

                    if (azureInput != null && Settings != null)
                    {
                        var u = HtmlHelpers.GetConfig("System:LoginUserName");
                        var p = HtmlHelpers.GetConfig("System:LoginPassword");

                        if (azureInput.UserName.Equals(u.Trim()) && azureInput.Password.Equals(p.Trim()))
                        {
                            bool success = await Notifier.QueueSystemNotificationAsync(
                                actingUserName: HtmlHelpers.GetConfig("Smtp:SystemEmailName"),
                                recipientUserName: azureInput.recipientUserName,
                                template: azureInput.template,
                                detailType: azureInput.detailType,
                                detailId: azureInput.detailId,
                                message: azureInput.message,
                                replyToEmail: azureInput.replyToEmail,
                                recipientEmail: azureInput.recipientEmail,
                                ccEmail: azureInput.ccEmail,
                                bccEmail: azureInput.bccEmail
                            ).ConfigureAwait(false);
                        }
                    }
                }
            }

            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "text/plain; charset=utf-8");

            response.WriteString("Welcome to Azure Functions!");

            return response;
        }
    }
}
