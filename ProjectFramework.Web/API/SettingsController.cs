using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using ProjectFramework.DS.Lib;
using ProjectFramework.BLL;
using ProjectFramework.Web.Hubs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ProjectFramework.Web.API
{
    [Route("api/settings")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        private readonly SettingsBLL _settingsBLL;
        private readonly IHubContext<ProjectFrameworkHub> _hubContext;

        public SettingsController(IHubContext<ProjectFrameworkHub> hubContext)
        {
            _settingsBLL = new SettingsBLL();
            _hubContext = hubContext;
        }

        [Route("GetSettingsInfo")]
        [HttpGet]
        public ActionResult GetSettingsInfo()
        {
            try
            {
                Console.WriteLine("DEBUG: WebAPI GetSettingsInfo called");
                Console.WriteLine($"DEBUG: Request URL: {Request.Path}");
                Console.WriteLine($"DEBUG: Request Method: {Request.Method}");
                Console.WriteLine($"DEBUG: Controller: {ControllerContext.ActionDescriptor.ControllerName}");
                Console.WriteLine($"DEBUG: Action: {ControllerContext.ActionDescriptor.ActionName}");
                Console.WriteLine($"DEBUG: Request Headers: {string.Join(", ", Request.Headers.Select(h => $"{h.Key}={h.Value}"))}");
                Console.WriteLine($"DEBUG: User Agent: {Request.Headers["User-Agent"]}");
                Console.WriteLine($"DEBUG: Accept: {Request.Headers["Accept"]}");
                
                // Use the actual database settings by getting individual values
                var appSettings = new AppSettings();
                
                try
                {
                    appSettings.AppName = _settingsBLL.GetValue("AppName");
                    appSettings.MainHeading = _settingsBLL.GetValue("MainHeading");
                    appSettings.MainDesc = _settingsBLL.GetValue("MainDesc");
                    appSettings.Email = _settingsBLL.GetValue("Email");
                    appSettings.Phone = _settingsBLL.GetValue("Phone");
                    appSettings.ContactPhoto = _settingsBLL.GetValue("ContactPhoto");
                    
                    Console.WriteLine($"DEBUG: Settings retrieved successfully. AppName: {appSettings.AppName}");
                    Console.WriteLine($"DEBUG: MainHeading: {appSettings.MainHeading}");
                    Console.WriteLine($"DEBUG: MainDesc: {appSettings.MainDesc}");
                    
                    return Ok(appSettings);
                }
                catch (Exception dbEx)
                {
                    Console.WriteLine($"DEBUG: Database retrieval failed, using fallback settings. Error: {dbEx.Message}");
                    // Fallback to default settings if database fails
                    appSettings.AppName = "Project Framework Web";
                    appSettings.MainHeading = "ASP.NET Core Project Framework";
                    appSettings.MainDesc = "This Application can be used as a Template to develop future applications.";
                    return Ok(appSettings);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in WebAPI GetSettingsInfo: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                
                // Return default settings on error
                var fallbackSettings = new AppSettings
                {
                    AppName = "Project Framework Web (Fallback)",
                    MainHeading = "ASP.NET Core Project Framework",
                    MainDesc = "This Application can be used as a Template to develop future applications. (Database connection failed)"
                };
                return Ok(fallbackSettings);
            }
        }

        [Route("GetSettingsInfoEx")]
        [HttpGet]
        public ActionResult GetSettingsInfoEx(string Key)
        {
            try
            {
                Console.WriteLine($"DEBUG: WebAPI GetSettingsInfoEx called with Key: {Key}");
                
                if (string.IsNullOrEmpty(Key))
                {
                    return BadRequest(new { Error = "Key parameter is required" });
                }
                
                // Use the actual database settings
                var value = _settingsBLL.GetValue(Key);
                
                if (!string.IsNullOrEmpty(value))
                {
                    Console.WriteLine($"DEBUG: Setting value retrieved successfully. Key: {Key}, Value: {value}");
                    return Ok(value);
                }
                else
                {
                    Console.WriteLine($"DEBUG: Setting not found for Key: {Key}");
                    return NotFound(new { Key = Key, Error = "Setting not found" });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in WebAPI GetSettingsInfoEx: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return StatusCode(500, new { Key = Key, Error = $"Server error: {ex.Message}" });
            }
        }

        [Route("UpdateSettingsInfo")]
        [HttpPost]
        public async Task<ActionResult> UpdateSettingsInfo(AppSettings Settings)
        {
            try
            {
                Console.WriteLine($"DEBUG: WebAPI UpdateSettingsInfo called with AppName: {Settings?.AppName}");
                
                if (Settings == null)
                {
                    return BadRequest(new { Error = "Settings object is required" });
                }
                
                // Use the actual database settings update
                try
                {
                    if (!string.IsNullOrEmpty(Settings.AppName))
                        _settingsBLL.SetValue("AppName", Settings.AppName);
                    
                    if (!string.IsNullOrEmpty(Settings.MainHeading))
                        _settingsBLL.SetValue("MainHeading", Settings.MainHeading);
                    
                    if (!string.IsNullOrEmpty(Settings.MainDesc))
                        _settingsBLL.SetValue("MainDesc", Settings.MainDesc);

                    if (!string.IsNullOrEmpty(Settings.Email))
                        _settingsBLL.SetValue("Email", Settings.Email);

                    if (!string.IsNullOrEmpty(Settings.Phone))
                        _settingsBLL.SetValue("Phone", Settings.Phone);

                    Console.WriteLine("DEBUG: Settings updated successfully");
                    
                    // Send real-time update to all connected clients
                    try
                    {
                        var settingsJson = Newtonsoft.Json.JsonConvert.SerializeObject(Settings);
                        await _hubContext.Clients.All.SendAsync("ReceiveSettingsUpdate", "Server", settingsJson, DateTime.Now);
                        await _hubContext.Clients.All.SendAsync("ReceiveRealTimeMessage", "Server", "Settings have been updated successfully", MessageType.Info.ToString(), DateTime.Now);
                        Console.WriteLine("DEBUG: Real-time settings update sent to all clients");
                    }
                    catch (Exception signalREx)
                    {
                        Console.WriteLine($"DEBUG: Failed to send real-time update: {signalREx.Message}");
                    }
                    
                    return Ok(new { Message = "Settings Updated Successfully", Updated = true });
                }
                catch (Exception dbEx)
                {
                    Console.WriteLine($"DEBUG: Failed to update settings in database: {dbEx.Message}");
                    return StatusCode(500, new { Error = "Failed to update settings in database", Updated = false, Details = dbEx.Message });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in WebAPI UpdateSettingsInfo: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return StatusCode(500, new { Error = $"Server error: {ex.Message}", Updated = false });
            }
        }

        [Route("GetRealTimeCommunication")]
        [HttpGet]
        public ActionResult GetRealTimeCommunication()
        {
            try
            {
                Console.WriteLine("DEBUG: WebAPI GetRealTimeCommunication called");
                
                var value = _settingsBLL.GetValue("EnableRealTimeCommunication");
                bool enableRealTime = false;
                
                if (!string.IsNullOrEmpty(value) && bool.TryParse(value, out bool parsedValue))
                {
                    enableRealTime = parsedValue;
                }
                
                Console.WriteLine($"DEBUG: RealTimeCommunication setting retrieved: {enableRealTime}");
                return Ok(new { EnableRealTimeCommunication = enableRealTime });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in WebAPI GetRealTimeCommunication: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return StatusCode(500, new { Error = $"Server error: {ex.Message}" });
            }
        }

        [Route("TestEcho")]
        [HttpPost]
        public async Task<ActionResult> TestEcho([FromBody] string message)
        {
            try
            {
                Console.WriteLine($"DEBUG: WebAPI TestEcho called with message: {message}");
                
                // Send echo message to all connected clients
                await _hubContext.Clients.All.SendAsync("ReceiveEchoMessage", "Server", $"Echo from server: {message}", DateTime.Now);
                
                Console.WriteLine("DEBUG: Echo message sent to all clients");
                return Ok(new { Message = "Echo message sent successfully", EchoMessage = message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in WebAPI TestEcho: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return StatusCode(500, new { Error = $"Server error: {ex.Message}" });
            }
        }
                
    }
}
