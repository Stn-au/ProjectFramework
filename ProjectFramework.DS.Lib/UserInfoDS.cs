using System;
using System.Security.Cryptography;
using System.Text;

namespace ProjectFramework.DS.Lib
{
    /// <summary>
    /// Summary Common class to encrypt and all types of data
    /// </summary>
    /// 
    
    public class AuthInfo
    {
        public int          UserID { get; set; }
        public string AuthenticationToken { get; set; }
        public bool EnableRealTimeComm { get; set; }
        public AuthInfo()
        {
            UserID = -1;
            AuthenticationToken = "";
            EnableRealTimeComm = false;
        }
    }

    public class UserInfo
    {
        public string FirstName { get; set; } = string.Empty; //First Name
        public string LastName { get; set; } = string.Empty; //Last Name
        public string EMail { get; set; } = string.Empty; //E Mail
        public string PhoneNo { get; set; } = string.Empty; //Phone Number


    }
    public enum MessageType
    {
        Info = 1,
        Warning = 2,
        Error = 3,
        Debug = 4
    }
    public interface IAppEvents
    {
        void OnAppMessageReceived(MessageType MType, int Code,string Desc="",string AddlInfo="");

    }

}
