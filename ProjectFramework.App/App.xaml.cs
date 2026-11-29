using Microsoft.Maui.Controls;
using ProjectFramework.App.Services;
using ProjectFramework.App.Utils;
using ProjectFramework.DS.Lib;
using System.Reflection;
using System.Threading.Tasks;

namespace ProjectFramework.App
{
    public partial class App : Application
    {
        private const string AppEncryptionKey = "KtsInfotechPalaKeralaIndia";
        
        // TODO: Replace with *.azurewebsites.net url after deploying backend to Azure
        public static string LocalDevelepmentURL = "https://localhost:44379/";
        public static string LocalDevelepmentHTTPURL = "http://localhost:5000/";
        public static string LocalDevelepmentHTTPSURL = "https://localhost:5001/";
        public static string TestHostingURL = "http://testaspnet.virtualtutor.co.in/";
        public static string ProductionURL = "http://testaspnet.virtualtutor.co.in/";
        public static string AzureTestURL = "http://testaspnet.virtualtutor.co.in/";
        
        // For now, use test hosting URL
        public static string AzureBackendUrl = "https://stace4-001-site1.jtempurl.com/";
        
        // List of URLs to try for connection
        public static List<string> BackendUrls = new List<string>
        {
            AzureBackendUrl,
            LocalDevelepmentURL,        // https://localhost:44379/ (IIS Express SSL)
            LocalDevelepmentHTTPSURL,   // https://localhost:5001/ (Kestrel SSL)
            LocalDevelepmentHTTPURL,    // http://localhost:5000/ (Kestrel HTTP)
            "http://localhost:23505/",  // http://localhost:23505/ (IIS Express HTTP)
            TestHostingURL              // http://testaspnet.virtualtutor.co.in/
        };

        public static AppSettingsManager? SettingsManagerObj = null;
        public static AppApiService? ApiServiceObj = null;
        public static Views.MainPage? MainPageObj { get; set; }

        public App()
        {
            try
            {
                InitializeComponent();

                // Set the Encryption Key AppEncryptionKey. This key value should be same in both Mobile and MobAPI to communicate 
                PFCrypt.Key = AppEncryptionKey;

                if (App.SettingsManagerObj == null)
                {
                    var settingsService = new AppSettingsService();
                    App.SettingsManagerObj = new AppSettingsManager(settingsService);
                }

                if (ApiServiceObj == null)
                {
                    ApiServiceObj = new AppApiService();
                }
                
                // Test the WebAPI connection on startup
                _ = Task.Run(async () => 
                {
                    try
                    {
                        System.Diagnostics.Debug.WriteLine("Testing WebAPI connection on startup...");
                        var connectionTest = await ApiServiceObj.TestConnectionAsync();
                        System.Diagnostics.Debug.WriteLine($"WebAPI connection test result: {connectionTest}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"WebAPI connection test failed: {ex.Message}");
                    }
                });

                // Load settings asynchronously
                if (App.SettingsManagerObj != null)
                {
                    _ = Task.Run(async () => await App.SettingsManagerObj.LoadSettingsAsync());
                }
                
                LaunchForms();
            }
            catch (Exception Ex)
            {
                MainPageObj = new Views.MainPage(Ex.Message);
                MainPage = new NavigationPage(MainPageObj);
            }
        }

        private void LaunchForms()
        {
            MainPageObj = new Views.MainPage();
            
            // Check if user is authenticated
            var hasCredentials = false;
            if (App.SettingsManagerObj != null)
            {
                hasCredentials = Task.Run(async () => await App.SettingsManagerObj.HasValidCredentialsAsync()).Result;
            }
            
            if (!hasCredentials)
            {
                MainPage = new NavigationPage(new Views.LoginPage());
            }
            else
            {
                MainPage = new AppShell();
            }
        }

        public void RelaunchMasterForm()
        {
            // Create a new MainPageObj if it doesn't exist
            if (MainPageObj == null)
            {
                MainPageObj = new Views.MainPage();
            }
            
            MainPage = new AppShell();
        }

        public void RelaunchLoginForm()
        {
            MainPage = new NavigationPage(new Views.LoginPage());
        }

        public async Task PerformLogoutAsync()
        {
            try
            {
                // Get the current main page instance to access its services
                if (MainPageObj != null)
                {
                    // Access the main page's services through reflection or by making them public
                    var mainPage = MainPageObj;
                    
                    // Disconnect from real-time communication first
                    var signalRServiceField = mainPage.GetType().GetField("_signalRService", 
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (signalRServiceField?.GetValue(mainPage) is SignalRService signalRService && signalRService != null)
                    {
                        await signalRService.DisconnectAsync();
                        System.Diagnostics.Debug.WriteLine("Disconnected from real-time communication before logout.");
                    }

                    // Clear all local settings
                    var settingsServiceField = mainPage.GetType().GetField("_settingsService", 
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (settingsServiceField?.GetValue(mainPage) is AppSettingsService settingsService && settingsService != null)
                    {
                        await settingsService.ClearAllSettingsAsync();
                        System.Diagnostics.Debug.WriteLine("All local settings cleared.");
                    }
                }
                else
                {
                    // Fallback: Clear settings through the global settings manager
                    if (SettingsManagerObj != null)
                    {
                        await SettingsManagerObj.ClearSettingsAsync();
                        System.Diagnostics.Debug.WriteLine("All local settings cleared via SettingsManagerObj.");
                    }
                }

                // Reset the main page object
                MainPageObj = null;
                
                // Relaunch login form
                RelaunchLoginForm();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error during logout: {ex.Message}");
                // Still try to relaunch login form even if there was an error
                RelaunchLoginForm();
            }
        }

        protected override void OnStart()
        {
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}
