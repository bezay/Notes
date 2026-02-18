using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.Models
{
    internal class About
    {
        public string Title => AppInfo.Name;
        public string Version => AppInfo.VersionString;
        public string MoreInfoUrl => "https://aka/ms/maui";
        public string Message => $"{Title} is a sample application demonstrating .NET MAUI capabilities.";
    }
}
