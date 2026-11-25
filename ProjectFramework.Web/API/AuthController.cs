using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ProjectFramework.DS.Lib;
using ProjectFramework.BLL;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ProjectFramework.Web.API
{
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserBLL _userBLL;
        private readonly SettingsBLL _settingsBLL;
        public AuthController()
        {
            _userBLL = new UserBLL();
            _settingsBLL = new BLL.SettingsBLL();
        }

        // GET: api/<controller>
        [Route("ValidateUser")]
        [HttpGet]
        public ActionResult ValidateUser(string UserID, string Password)
        {
            try
            {
                Console.WriteLine($"DEBUG: WebAPI ValidateUser called with UserID: {UserID}");
                Console.WriteLine($"DEBUG: Request URL: {Request.Path}");
                Console.WriteLine($"DEBUG: Request Method: {Request.Method}");
                Console.WriteLine($"DEBUG: Request Headers: {string.Join(", ", Request.Headers.Select(h => $"{h.Key}={h.Value}"))}");
                
                // Use the actual database authentication
                var authInfo = _userBLL.GetUserInfo(UserID, Password);
                string EnableRealTimeComm = _settingsBLL.GetValue("EnableRealTimeCommunication");
                if (EnableRealTimeComm.ToLower() == "true")
                {
                    authInfo.EnableRealTimeComm = true;
                }
                else
                {
                    authInfo.EnableRealTimeComm = false;
                }
                if (authInfo != null && authInfo.UserID > 0)
                {
                    Console.WriteLine($"DEBUG: User authenticated successfully. UserID: {authInfo.UserID}");
                    return Ok(authInfo);
                }
                else
                {
                    Console.WriteLine($"DEBUG: Authentication failed. Error: {authInfo?.AuthenticationToken}");
                    return NotFound(authInfo ?? new AuthInfo { UserID = -1, AuthenticationToken = "Authentication failed" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in WebAPI ValidateUser: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return StatusCode(500, new AuthInfo { UserID = -1, AuthenticationToken = $"Server error: {ex.Message}" });
            }
        }

        [Route("GetUserRole")]
        [HttpGet]
        public ActionResult GetUserRole(int UserID)
        {
            try
            {
                Console.WriteLine($"DEBUG: WebAPI GetUserRole called with UserID: {UserID}");
                
                var userRole = _userBLL.GetUserRole(UserID);
                
                if (userRole != UserRole.None)
                {
                    Console.WriteLine($"DEBUG: User role retrieved successfully. Role: {userRole}");
                    return Ok(new { UserID = UserID, Role = userRole.ToString() });
                }
                else
                {
                    Console.WriteLine($"DEBUG: Failed to retrieve user role for UserID: {UserID}");
                    return NotFound(new { UserID = UserID, Role = "None", Error = "User role not found" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in WebAPI GetUserRole: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return StatusCode(500, new { UserID = UserID, Role = "None", Error = $"Server error: {ex.Message}" });
            }
        }

        [Route("Test")]
        [HttpGet]
        public ActionResult Test()
        {
            try
            {
                Console.WriteLine("DEBUG: WebAPI Test endpoint called");
                return Ok(new { Message = "AuthController is working", Timestamp = DateTime.Now });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in WebAPI Test: {ex.Message}");
                return StatusCode(500, new { Error = $"Server error: {ex.Message}" });
            }
        }
    }
}
