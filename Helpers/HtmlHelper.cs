using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic;
using Notification.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Helpers
{
    public static class HtmlHelpers
    {
        public static IConfigurationRoot? GetConfigs()
        {
            try
            {

                var configBuilder = new ConfigurationBuilder()
                .SetBasePath(Environment.CurrentDirectory)
                .AddJsonFile("local.settings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();

                IConfigurationRoot configuration = configBuilder.Build();

                return configuration;

            }catch (Exception ex)
            {
                return null;
            }
        }

        public static string GetConfig(string key)
        {
            // Check if environment variable is not null
            string? envValue = Environment.GetEnvironmentVariable(key.Replace(":", "__"));
            if (!string.IsNullOrEmpty(envValue))
            {
                // If environment variable is not null, return its value
                return envValue;
            }

            // Otherwise, return the value from local.settings.json
            return EmailNotification.Settings![key];
        }
    }
}
