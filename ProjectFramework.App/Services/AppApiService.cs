using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using Microsoft.Maui.Networking;
using Newtonsoft.Json;
using ProjectFramework.DS.Lib;

namespace ProjectFramework.App.Services
{
    public partial class AppApiService
    {
        AppCommunicationClient? AppServiceClient;
        bool IsConnected => Connectivity.Current.NetworkAccess == NetworkAccess.Internet;
        public HttpStatusCode StatusCode { get; set; }
        
        // Public property to access the communication client
        public AppCommunicationClient? CommunicationClient => AppServiceClient;

        public AppApiService()
        {
            InitializeClient();
        }
        
        public void InitializeClient()
        {
            AppServiceClient = new AppCommunicationClient();
            // Don't add trailing slash since App.AzureBackendUrl already has one
            AppServiceClient.BaseAddress = new Uri(App.AzureBackendUrl);
        }
        
        public void SetUserCredentials(int CustomerID, string CustomerEmail, string AuthenticationToken)
        {
            if (AppServiceClient != null)
            {
                AppServiceClient.SetUserCredentials(CustomerID, CustomerEmail, AuthenticationToken);
            }
        }

        public async Task<AppSettings?> GetAppSettingsFromWebAsync()
        {
            try
            {
                if (AppServiceClient == null)
                {
                    throw new Exception("AppServiceClient is not initialized");
                }

                if (!IsConnected)
                {
                    throw new Exception("No internet connection available");
                }

                // Log the URL being called
                var fullUrl = $"{App.AzureBackendUrl}api/settings/GetSettingsInfo";
                System.Diagnostics.Debug.WriteLine($"Calling API: {fullUrl}");
                System.Diagnostics.Debug.WriteLine($"Base URL: {App.AzureBackendUrl}");
                System.Diagnostics.Debug.WriteLine($"Network access: {Connectivity.Current.NetworkAccess}");
                
                // Ensure the client is using the current backend URL
                if (AppServiceClient.BaseAddress?.ToString() != App.AzureBackendUrl)
                {
                    AppServiceClient.BaseAddress = new Uri(App.AzureBackendUrl);
                    System.Diagnostics.Debug.WriteLine($"Updated client base address to: {App.AzureBackendUrl}");
                }

                var response = await AppServiceClient.GetAsync("api/settings/GetSettingsInfo");
                
                System.Diagnostics.Debug.WriteLine($"API Response: {response}");
                
                if (!string.IsNullOrEmpty(response))
                {
                    try
                    {
                        // Parse the JSON response and return AppSettings
                        var settings = Newtonsoft.Json.JsonConvert.DeserializeObject<AppSettings>(response);
                        if (settings != null)
                        {
                            System.Diagnostics.Debug.WriteLine($"Successfully deserialized settings: {settings.AppName}");
                            return settings;
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine("Deserialization returned null");
                        }
                    }
                    catch (JsonException jsonEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"JSON parsing error: {jsonEx.Message}");
                        System.Diagnostics.Debug.WriteLine($"Raw response: {response}");
                        throw new Exception($"Failed to parse JSON response: {jsonEx.Message}. Response: {response}");
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("API returned empty response");
                }
                
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAppSettingsFromWebAsync error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Exception type: {ex.GetType().Name}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                throw new Exception($"Failed to get settings from web: {ex.Message}");
            }
        }

        public async Task<string> UpdateAppSettingsToWebAsync(AppSettings settings)
        {
            try
            {
                if (AppServiceClient != null && IsConnected)
                {
                    var jsonContent = Newtonsoft.Json.JsonConvert.SerializeObject(settings);
                    System.Diagnostics.Debug.WriteLine($"DEBUG: Sending settings to WebAPI: {jsonContent}");
                    
                    var response = await AppServiceClient.PostAsync("api/settings/UpdateSettingsInfo", jsonContent);
                    System.Diagnostics.Debug.WriteLine($"DEBUG: WebAPI response: {response}");
                    
                    if (!string.IsNullOrEmpty(response))
                    {
                        return response;
                    }
                    else
                    {
                        return "No response received from server";
                    }
                }
                return "No internet connection or service client not available";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: Exception in UpdateAppSettingsToWebAsync: {ex.Message}");
                throw new Exception($"Failed to update settings to web: {ex.Message}");
            }
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                if (AppServiceClient == null)
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: AppServiceClient is null");
                    return false;
                }

                if (!IsConnected)
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: No internet connection");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine("Testing connection to WebAPI...");
                
                // Try multiple URLs to find the working one
                foreach (var url in App.BackendUrls)
                {
                    try
                    {
                        System.Diagnostics.Debug.WriteLine($"Trying URL: {url}");
                        
                        // Update the client's base address
                        AppServiceClient.BaseAddress = new Uri(url);
                        
                                                    // Try to call the health endpoint first
                            try
                            {
                                var healthResponse = await AppServiceClient.GetAsync("health");
                                System.Diagnostics.Debug.WriteLine($"Health check response from {url}: {healthResponse}");
                                
                                // If health check succeeds, try the settings endpoint
                                var settingsResponse = await AppServiceClient.GetAsync("api/settings/GetSettingsInfo");
                                System.Diagnostics.Debug.WriteLine($"Settings API response from {url}: {settingsResponse}");
                                
                                // Test the auth test endpoint first
                                try
                                {
                                    var authTestResponse = await AppServiceClient.GetAsync("api/Auth/Test");
                                    System.Diagnostics.Debug.WriteLine($"Auth test endpoint response from {url}: {authTestResponse}");
                                }
                                catch (Exception authTestEx)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Auth test endpoint failed for {url}: {authTestEx.Message}");
                                }
                                
                                // Also try the auth endpoint to make sure it's accessible
                                try
                                {
                                    var encodedTestUser = Uri.EscapeDataString("test");
                                    var encodedTestPass = Uri.EscapeDataString("test");
                                    var authResponse = await AppServiceClient.GetAsync($"api/Auth/ValidateUser?UserID={encodedTestUser}&Password={encodedTestPass}");
                                    System.Diagnostics.Debug.WriteLine($"Auth endpoint test response from {url}: {authResponse}");
                                }
                                catch (Exception authEx)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Auth endpoint test failed for {url}: {authEx.Message}");
                                }
                            
                            if (!string.IsNullOrEmpty(settingsResponse))
                            {
                                // Found a working URL, update the app's backend URL
                                App.AzureBackendUrl = url;
                                System.Diagnostics.Debug.WriteLine($"SUCCESS: Found working backend URL: {url}");
                                return true;
                            }
                        }
                        catch (Exception endpointEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"Endpoint test failed for {url}: {endpointEx.Message}");
                        }
                    }
                    catch (Exception urlEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"URL test failed for {url}: {urlEx.Message}");
                    }
                }
                
                System.Diagnostics.Debug.WriteLine("ERROR: No working backend URL found");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Connection test failed: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Exception type: {ex.GetType().Name}");
                return false;
            }
        }
        
        public async Task<string> TestAuthEndpointAsync()
        {
            try
            {
                if (AppServiceClient == null)
                {
                    return "ERROR: AppServiceClient is null";
                }

                System.Diagnostics.Debug.WriteLine("Testing auth endpoint specifically...");
                System.Diagnostics.Debug.WriteLine($"Current base address: {AppServiceClient.BaseAddress}");
                
                // Test the auth endpoint directly with properly encoded parameters
                var encodedAdmin = Uri.EscapeDataString("admin");
                var response = await AppServiceClient.GetAsync($"api/Auth/ValidateUser?UserID={encodedAdmin}&Password={encodedAdmin}");
                return $"Auth endpoint response: {response}";
            }
            catch (Exception ex)
            {
                return $"Auth endpoint test failed: {ex.Message}";
            }
        }
        
        public async Task<string> TestAuthControllerAsync()
        {
            try
            {
                if (AppServiceClient == null)
                {
                    return "ERROR: AppServiceClient is null";
                }

                System.Diagnostics.Debug.WriteLine("Testing auth controller test endpoint...");
                System.Diagnostics.Debug.WriteLine($"Current base address: {AppServiceClient.BaseAddress}");
                
                // Test the simple test endpoint first
                var testResponse = await AppServiceClient.GetAsync("api/Auth/Test");
                System.Diagnostics.Debug.WriteLine($"Auth test endpoint response: {testResponse}");
                
                return $"Auth test endpoint response: {testResponse}";
            }
            catch (Exception ex)
            {
                return $"Auth test endpoint failed: {ex.Message}";
            }
        }
        
        public string GetDebugInfo()
        {
            try
            {
                if (AppServiceClient == null)
                {
                    return "ERROR: AppServiceClient is null";
                }

                var info = $"App.AzureBackendUrl: {App.AzureBackendUrl}\n";
                info += $"AppServiceClient.BaseAddress: {AppServiceClient.BaseAddress}\n";
                info += $"Full URL would be: {AppServiceClient.BaseAddress}api/Auth/ValidateUser?UserID=admin&Password=admin";
                
                return info;
            }
            catch (Exception ex)
            {
                return $"Debug info failed: {ex.Message}";
            }
        }

        public async Task<string> TestEchoAsync(string message)
        {
            try
            {
                if (AppServiceClient == null)
                {
                    return "ERROR: AppServiceClient is null";
                }

                if (!IsConnected)
                {
                    return "ERROR: No internet connection available";
                }

                System.Diagnostics.Debug.WriteLine($"Testing echo with message: {message}");
                
                var jsonContent = Newtonsoft.Json.JsonConvert.SerializeObject(message);
                var response = await AppServiceClient.PostAsync("api/settings/TestEcho", jsonContent);
                
                System.Diagnostics.Debug.WriteLine($"Echo test response: {response}");
                return response;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Echo test failed: {ex.Message}");
                return $"Echo test failed: {ex.Message}";
            }
        }
    }
}
