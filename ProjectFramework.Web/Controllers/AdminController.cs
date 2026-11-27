using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using ProjectFramework.Web.Models;
using ProjectFramework.Web.Hubs;
using ProjectFramework.DS.Lib;
using System.IO;

namespace ProjectFramework.Web.Controllers
{
    public class AdminController : AppControllerBase
    {
        private readonly IHubContext<ProjectFrameworkHub> _hubContext;
        public AdminViewModel AdminSettings = new AdminViewModel();

        public AdminController(IHubContext<ProjectFrameworkHub> hubContext)
        {
            _hubContext = hubContext;
        }
        public IActionResult Index()
        {
            return View("Settings");
        }

        public IActionResult MoreSettings()
        {
            SetAdminFlag();

            if (AdminSettings.IsAdmin)
            {
                return View(AdminSettings);
            }
            else
            {
                return RedirectToAction("Error", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> MoreSettings(string Email, string Phone, IFormFile PhotoFile)
        {
            AdminSettings.Email = Email;
            AdminSettings.Phone = Phone;

            if (PhotoFile !=null && PhotoFile.Length >0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await PhotoFile.CopyToAsync(memoryStream);
                    byte[] imageBytes = memoryStream.ToArray();
                    AdminSettings.ContactPhoto = Convert.ToBase64String(imageBytes);

                }
            }

            bool updateSuccess = AdminSettings.UpdateExtraSettings();

            if (updateSuccess)
            {
                AdminSettings.StatusString = "Contact Settings Updated Successfully";

                try
                {
                    await _hubContext.Clients.All.SendAsync("ReceiveRealTimeMessage", "Admin",
                        "Contact settings have been updated from the web admin panel", MessageType.Info.ToString(), DateTime.Now);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"DEBUG: Failed to send real-time notifications: {ex.Message}");
                }
            }
            else
            {
                AdminSettings.StatusString = "Contact Settings Updation Failed";
            }

            SetAdminFlag();
            return View(AdminSettings);
        }


        private void SetAdminFlag()
        {
            string strUserID = HttpContext.Session.GetString("UserID");
            if (string.IsNullOrEmpty(strUserID))
            {
                AdminSettings.IsAdmin = false;
            }
            else
            {
                AdminSettings.IsAdmin = true;
            }
        }

        public IActionResult Settings()
        {
            SetAdminFlag();
            
            if(AdminSettings.IsAdmin)
            {
                return View(AdminSettings);
               
            }
            else
            {
                return RedirectToAction("Error", "Home");
            }
            
        }
        [HttpPost]
        public async Task<IActionResult> Settings(string AppName, string MainHeading, string MainDesc,string EnableMobAuth, string EnableRealTimeCommunication)
        {
            AdminSettings.AppName = AppName;
            AdminSettings.MainHeading = MainHeading;
            AdminSettings.MainDesc = MainDesc;
            if(!string.IsNullOrEmpty(EnableMobAuth) && EnableMobAuth.ToLower()=="true")
            {
                AdminSettings.EnableMobAuth = "true";
            }
            else
            {
                AdminSettings.EnableMobAuth = "false";
            }
            if(!string.IsNullOrEmpty(EnableRealTimeCommunication) && EnableRealTimeCommunication.ToLower()=="true")
            {
                AdminSettings.EnableRealTimeCommunication = "true";
            }
            else
            {
                AdminSettings.EnableRealTimeCommunication = "false";
            }
            
            bool updateSuccess = AdminSettings.UpdateSettings();
            
            if(updateSuccess)
            {
                AdminSettings.StatusString = "Settings Updated Successfully";
                
                // Send real-time notification to all connected clients
                try
                {
                    // Create settings object for real-time notification
                    var settingsData = new AppSettings
                    {
                        AppName = AdminSettings.AppName,
                        MainHeading = AdminSettings.MainHeading,
                        MainDesc = AdminSettings.MainDesc
                    };
                    
                    var settingsJson = Newtonsoft.Json.JsonConvert.SerializeObject(settingsData);
                    
                    // Send settings update notification
                    await _hubContext.Clients.All.SendAsync("ReceiveSettingsUpdate", "Admin", settingsJson, DateTime.Now);
                    
                    // Send real-time message notification
                    await _hubContext.Clients.All.SendAsync("ReceiveRealTimeMessage", "Admin", 
                        "Settings have been updated from the web admin panel", MessageType.Info.ToString(), DateTime.Now);
                    
                    // Send status update notification
                    await _hubContext.Clients.All.SendAsync("ReceiveStatusUpdate", "Admin", 
                        "Settings Updated", $"App: {AdminSettings.AppName}, Real-time: {AdminSettings.EnableRealTimeCommunication}", DateTime.Now);
                    
                    Console.WriteLine("DEBUG: Real-time notifications sent from AdminController");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"DEBUG: Failed to send real-time notifications: {ex.Message}");
                }
            }
            else
            {
                AdminSettings.StatusString = "Settings Updation Failed";
                
                // Send error notification
                try
                {
                    await _hubContext.Clients.All.SendAsync("ReceiveRealTimeMessage", "Admin", 
                        "Settings update failed from the web admin panel", MessageType.Error.ToString(), DateTime.Now);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"DEBUG: Failed to send error notification: {ex.Message}");
                }
            }
            
            SetAdminFlag();
            return View(AdminSettings);
        }

        [HttpPost]
        public async Task<IActionResult> SendTestNotification(string message)
        {
            try
            {
                if (string.IsNullOrEmpty(message))
                {
                    message = "Test notification from Admin Panel";
                }

                // Send test notification to all connected clients
                await _hubContext.Clients.All.SendAsync("ReceiveRealTimeMessage", "Admin", 
                    message, MessageType.Info.ToString(), DateTime.Now);
                
                await _hubContext.Clients.All.SendAsync("ReceiveStatusUpdate", "Admin", 
                    "Test Notification Sent", message, DateTime.Now);

                return Json(new { success = true, message = "Test notification sent successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Failed to send test notification: {ex.Message}" });
            }
        }

    }
}