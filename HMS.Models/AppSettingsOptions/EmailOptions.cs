using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Models.AppSettingsOptions
{
    public class EmailOptions
    {
        public string SmtpServer { get; set; } = null!;
        public int SmtpPort { get; set; }
        /// <summary>Must match Credentials.Username — Exchange Online rejects sends where From ≠ authenticated account.</summary>
        public string SenderEmail { get; set; } = null!;
        public string SenderName { get; set; } = "HCM System - Do Not Reply";
        public bool UseSsl { get; set; }
        public EmailCredentials Credentials { get; set; } = null!;


        /// <summary>
        /// Prepended to every outgoing email subject.
        /// Set to "Development: " in non-production appsettings; leave empty in Production.
        /// </summary>
        public string SubjectPrefix { get; set; } = string.Empty;
    }

    public class EmailCredentials
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
