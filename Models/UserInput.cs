using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker.Http;

namespace Notification.Models
{
    public class UserInput
    {
        public Dictionary<string, string> Items { get; set; }

        public UserInput()
        {
            Items = new Dictionary<string, string>();
        }

        public UserInput(HttpRequestData req)
        {
            Items = new Dictionary<string, string>();

            if (req.Method.Equals("POST") && req != null && req.Query != null)
            {
                foreach (string? key in req.Query.AllKeys)
                {
                    if (!string.IsNullOrWhiteSpace(key))
                    {
                        if (Items.ContainsKey(key))
                        {
                            Items[key] += "," + Items[key];
                        }
                        else
                        {
                            Items.Add(key, req.Query[key]?.Trim() ?? string.Empty);
                        }

                    }
                }
            }
        }
    }
}
