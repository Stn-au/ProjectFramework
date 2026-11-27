using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectFramework.DS.Lib
{
    public class AppSettings
    {
        public string AppName { get; set; }
        public string MainHeading { get; set; }

        public string MainDesc { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string ContactPhoto { get; set; }

        public AppSettings()
        {
            AppName = "";
            MainHeading = "";
            MainDesc = "";
            Email = "";
            Phone = "";
            ContactPhoto = "";
        }
    }
}
