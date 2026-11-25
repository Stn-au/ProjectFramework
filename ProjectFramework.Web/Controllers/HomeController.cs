using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectFramework.BLL;
using ProjectFramework.Web.Models;
using ProjectFramework.DS.Lib;
using System;

namespace ProjectFramework.Web.Controllers
{
    public class HomeController : AppControllerBase
    {
        public HomeViewModel  HomeSettings = new HomeViewModel();
        public LoginViewModel LoginData = new LoginViewModel();
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
            
        }

        private void SetAdminFlag()
        {
            string strUserID = HttpContext.Session.GetString("UserID");
            if (string.IsNullOrEmpty(strUserID))
            {
                HomeSettings.IsAdmin = false;
            }
            else
            {
                HomeSettings.IsAdmin = true;
            }
        }
        public IActionResult Index()
        {
            SetAdminFlag();
            return View(HomeSettings);
        }

        public IActionResult About()
        {
            SetAdminFlag();
            return View(HomeSettings);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Login()
        {
            HttpContext.Session.SetString("UserID", "");
            HttpContext.Session.SetString("UserName", "");
            HttpContext.Session.SetString("Role", "");
            SetAdminFlag();
            return View(LoginData);
        }

        [HttpPost]
        public IActionResult Login(string UserName, string Password)
        {
            try
            {
                // Validate input parameters
                if (string.IsNullOrEmpty(UserName))
                {
                    LoginData.StatusString = "ERROR: Username is required";
                    return View(LoginData);
                }

                if (string.IsNullOrEmpty(Password))
                {
                    LoginData.StatusString = "ERROR: Password is required";
                    return View(LoginData);
                }

                Console.WriteLine($"DEBUG: Attempting login for user: {UserName}");
                
                AuthInfo Info = LoginData.UserBLLObj.GetUserInfo(UserName, Password);

                if (Info.UserID>0)
                {
                    UserRole Role = LoginData.UserBLLObj.GetUserRole(Info.UserID);
                    HttpContext.Session.SetString("UserID", Info.UserID.ToString());
                    HttpContext.Session.SetString("UserName", UserName);
                    HttpContext.Session.SetString("Role", Role.ToString());
                    LoginData.StatusString = "SUCCESS: Login successful! Redirecting to admin panel...";
                    Console.WriteLine($"DEBUG: Login successful for user {UserName} with role {Role}");
                    
                    //Redirect to settings View
                    return RedirectToAction("Settings","Admin");
                }
                else
                {
                    // Display the detailed error message from the authentication process
                    LoginData.StatusString = Info.AuthenticationToken;
                    Console.WriteLine($"DEBUG: Login failed for user {UserName}: {Info.AuthenticationToken}");
                    return View(LoginData);
                }
            }
            catch (Exception ex)
            {
                LoginData.StatusString = $"ERROR: Unexpected error during login: {ex.Message}";
                Console.WriteLine($"ERROR in Login action: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return View(LoginData);
            }
        }
    }
}
