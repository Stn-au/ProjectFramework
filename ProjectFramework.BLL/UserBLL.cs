using ProjectFramework.DS.Lib;
using System;
using System.Data;

namespace ProjectFramework.BLL
{
    public enum UserRole { None,NormalUser, Admin }
    public class UserBLL : BLLBase
    {
        public AuthInfo GetUserInfo(string UserNameOrEmail, string Password)
        {
            AuthInfo Info = new AuthInfo();
            try
            {
                // Validate input parameters
                if (string.IsNullOrEmpty(UserNameOrEmail))
                {
                    Info.AuthenticationToken = "ERROR: Username or Email is required";
                    return Info;
                }

                if (string.IsNullOrEmpty(Password))
                {
                    Info.AuthenticationToken = "ERROR: Password is required";
                    return Info;
                }

                //Encrypt the password to compare that with the Database
                string EncryptedPassword = Encrypt(Password);
                string QueryString = "select ID , EMail from user_info_tb where UserName='" + UserNameOrEmail + "' and Password='"+EncryptedPassword+"'";
                if(UserNameOrEmail.Contains("@"))
                {
                    //The Given Query is with E Mail so change the SQL Query
                    QueryString = "select ID , EMail from user_info_tb where EMail='"+ UserNameOrEmail + "' and Password='"+EncryptedPassword+"'";
                }
                
                Console.WriteLine($"DEBUG: Executing query: {QueryString}");
                
                DataSet ds = m_objDatabaseUtils.GetRecords("UserInfo", QueryString);

                if (ds == null)
                {
                    Info.AuthenticationToken = "ERROR: Database connection failed or query returned null";
                    return Info;
                }

                if (ds.Tables.Count == 0)
                {
                    Info.AuthenticationToken = "ERROR: Database query returned no tables";
                    return Info;
                }

                if (ds.Tables[0].Rows.Count > 0)
                {
                    Info.UserID = Convert.ToInt32(ds.Tables[0].Rows[0]["ID"]?.ToString() ?? "0");
                    string EMail = ds.Tables[0].Rows[0]["EMail"]?.ToString() ?? string.Empty;
                    Info.AuthenticationToken = GetAuthenticationToken(EMail, Info.UserID.ToString());
                    Console.WriteLine($"DEBUG: User authenticated successfully. UserID: {Info.UserID}, Email: {EMail}");
                }
                else
                {
                    // Check if user exists but password is wrong
                    string userCheckQuery = "select ID from user_info_tb where UserName='" + UserNameOrEmail + "'";
                    if(UserNameOrEmail.Contains("@"))
                    {
                        userCheckQuery = "select ID from user_info_tb where EMail='" + UserNameOrEmail + "'";
                    }
                    
                    DataSet userCheckDs = m_objDatabaseUtils.GetRecords("UserCheck", userCheckQuery);
                    
                    if (userCheckDs != null && userCheckDs.Tables.Count > 0 && userCheckDs.Tables[0].Rows.Count > 0)
                    {
                        Info.AuthenticationToken = "ERROR: Invalid password for user '" + UserNameOrEmail + "'. Please check your password and try again.";
                    }
                    else
                    {
                        Info.AuthenticationToken = "ERROR: User '" + UserNameOrEmail + "' not found. Please check your username/email and try again.";
                    }
                }
                return Info;
            }
            catch(Exception Ex)
            {
                //the ID will be -1 
                Info.AuthenticationToken = $"ERROR: Authentication failed due to exception: {Ex.Message}. Stack trace: {Ex.StackTrace}";
                Console.WriteLine($"ERROR in GetUserInfo: {Ex.Message}");
                Console.WriteLine($"Stack Trace: {Ex.StackTrace}");
                return Info;
            }
            
        }
        public UserRole GetUserRole(int UserID)
        {
            UserRole Role= UserRole.None;
            try
            {
                string QueryString = "select Role from user_info_tb where ID=" + UserID.ToString() + " ";
                DataSet ds = m_objDatabaseUtils.GetRecords("UserInfo", QueryString);
                if ((ds != null) && (ds.Tables[0].Rows.Count > 0))
                {
                    string roleString = ds.Tables[0].Rows[0]["Role"]?.ToString() ?? "None";
                    Role = (UserRole)Enum.Parse(typeof(UserRole), roleString);
                }
                return Role;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"ERROR in GetUserRole: {ex.Message}");
                return Role;
            }
        }

        public bool CheckValidUser(string Email , string UserID)
        {
            bool bValid=false;
            try
            {
                string QueryString = "select Role from user_info_tb where ID=" + UserID.ToString() + " and EMail='"+ Email + "' ";
                DataSet ds = m_objDatabaseUtils.GetRecords("UserInfo", QueryString);
                if ((ds != null) && (ds.Tables[0].Rows.Count > 0))
                {
                    bValid = true;
                }
                return bValid;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in CheckValidUser: {ex.Message}");
                return bValid;
            }

        }
    }
}
