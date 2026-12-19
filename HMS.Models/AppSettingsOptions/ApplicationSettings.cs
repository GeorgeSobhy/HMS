using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Models.AppSettingsOptions
{
    public class ApplicationSettings
    {
        public int AppVersion { get; set; }
        public int AppSubVersion { get; set; } 
        public string AppAPIUrl { get; set; } = null!;
        public string FrontendUrl { get; set; } = null!;
    }
}
