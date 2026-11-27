using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace ProjectFramework.Web.Models
{
    public class AdminViewModel : ViewModelBase
    {
        private BLL.SettingsBLL SettingsBLLObj = new BLL.SettingsBLL();
        public string EnableMobAuth { get; set; }
        public bool IsChecked { get; set; }
        public string EnableRealTimeCommunication { get; set; }
        public bool IsRealTimeCommunicationChecked { get; set; }

        //New Settings page
        public string Email { get; set; }
        public string Phone { get; set; }
        public string ContactPhoto { get; set; }
        public AdminViewModel()
        {
            LoadSettings();
        }
        private void LoadSettings()
        {
            EnableMobAuth = SettingsBLLObj.GetValue("EnableMobAuth");
            if (EnableMobAuth.ToLower() == "true")
            {
                IsChecked = true;
            }
            else
            {
                IsChecked = false;
            }

            EnableRealTimeCommunication = SettingsBLLObj.GetValue("EnableRealTimeCommunication");
            if (EnableRealTimeCommunication.ToLower() == "true")
            {
                IsRealTimeCommunicationChecked = true;
            }
            else
            {
                IsRealTimeCommunicationChecked = false;
            }
            Email = SettingsBLLObj.GetValue("Email");
            Phone = SettingsBLLObj.GetValue("Phone");
            ContactPhoto = SettingsBLLObj.GetValue("ContactPhoto");
        }
        public bool UpdateSettings()
        {
            try
            {
                SettingsBLLObj.SetValue("AppName", AppName);
                SettingsBLLObj.SetValue("MainHeading", MainHeading);
                SettingsBLLObj.SetValue("MainDesc", MainDesc);
                SettingsBLLObj.SetValue("EnableMobAuth", EnableMobAuth);
                SettingsBLLObj.SetValue("EnableRealTimeCommunication", EnableRealTimeCommunication);
                LoadSettings();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool UpdateExtraSettings()
        {
            try
            {
                SettingsBLLObj.SetValue("Email", Email ?? "");
                SettingsBLLObj.SetValue("Phone", Phone ?? "");
                if (!string.IsNullOrEmpty(ContactPhoto))
                {
                    SettingsBLLObj.SetValue("ContactPhoto", ContactPhoto);
                }
                LoadSettings();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

}

