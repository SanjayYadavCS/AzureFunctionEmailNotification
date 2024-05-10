using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Models
{
    public class AzureInput
    {
        public string recipientUserName { get; set; }
        public string template { get; set; }
        public string detailType { get; set; }
        public int detailId { get; set; }
        public string message { get; set; }
        public string replyToEmail { get; set; }
        public string recipientEmail { get; set; }
        public string ccEmail { get; set; }
        public string bccEmail { get; set; }

        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
