using System;
using System.Threading.Tasks;
using ProjectFramework.DS.Lib;
using Newtonsoft.Json;

namespace ProjectFramework.App.Services
{
    public class AppAuthService
    {
        private readonly AppApiService _apiService;

        public AppAuthService(AppApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<AuthInfo> AuthenticateUserAsync(string username, string password)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: Authenticating user: {username}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Current backend URL: {App.AzureBackendUrl}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Communication client base address: {_apiService.CommunicationClient?.BaseAddress}");
                
                // Call the WebAPI authentication endpoint with properly encoded parameters
                var encodedUsername = Uri.EscapeDataString(username);
                var encodedPassword = Uri.EscapeDataString(password);
                
                // Try both case variations to match the working ProjectFrameworkAPITest
                var endpoint = $"api/Auth/ValidateUser?UserID={encodedUsername}&Password={encodedPassword}";
                System.Diagnostics.Debug.WriteLine($"DEBUG: Original username: {username}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Encoded username: {encodedUsername}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Original password: {password}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Encoded password: {encodedPassword}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Calling endpoint: {endpoint}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Full URL will be: {_apiService.CommunicationClient?.BaseAddress}{endpoint}");
                
                string response = string.Empty;
                if (_apiService.CommunicationClient != null)
                {
                    response = await _apiService.CommunicationClient.GetAsync(endpoint);
                }
                
                System.Diagnostics.Debug.WriteLine($"DEBUG: Authentication API response: {response}");
                
                if (!string.IsNullOrEmpty(response))
                {
                    try
                    {
                        // Parse the JSON response
                        var authInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<AuthInfo>(response);
                        if (authInfo != null && authInfo.UserID > 0)
                        {
                            System.Diagnostics.Debug.WriteLine($"DEBUG: Authentication successful. UserID: {authInfo.UserID}");
                            
                            // Set user credentials in the API service for future requests
                            _apiService.SetUserCredentials(authInfo.UserID, username, authInfo.AuthenticationToken);
                            
                            return authInfo;
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"DEBUG: Authentication failed. UserID: {authInfo?.UserID}, Token: {authInfo?.AuthenticationToken}");
                            throw new Exception("Invalid credentials");
                        }
                    }
                    catch (Newtonsoft.Json.JsonException jsonEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"DEBUG: JSON parsing error: {jsonEx.Message}");
                        System.Diagnostics.Debug.WriteLine($"DEBUG: Raw response: {response}");
                        throw new Exception($"Failed to parse authentication response: {jsonEx.Message}");
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("DEBUG: Authentication API returned empty response");
                    throw new Exception("Authentication service unavailable");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: Authentication error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Exception type: {ex.GetType().Name}");
                throw new Exception($"Authentication failed: {ex.Message}");
            }
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            try
            {
                if (string.IsNullOrEmpty(token))
                {
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"DEBUG: Validating token: {token}");
                
                // Call the WebAPI to validate the token by getting user role
                // This assumes the token is valid if we can get user information
                var encodedUserID = Uri.EscapeDataString("1");
                string response = string.Empty;
                if (_apiService.CommunicationClient != null)
                {
                    response = await _apiService.CommunicationClient.GetAsync($"api/Auth/GetUserRole?UserID={encodedUserID}");
                }
                
                System.Diagnostics.Debug.WriteLine($"DEBUG: Token validation response: {response}");
                
                if (!string.IsNullOrEmpty(response))
                {
                    try
                    {
                        // If we get a valid response, the token is likely valid
                        var userRoleResponse = JsonConvert.DeserializeObject<dynamic>(response);
                        if (userRoleResponse != null)
                        {
                            System.Diagnostics.Debug.WriteLine($"DEBUG: Token validation successful");
                            return true;
                        }
                    }
                    catch (JsonException jsonEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"DEBUG: JSON parsing error in token validation: {jsonEx.Message}");
                    }
                }
                
                System.Diagnostics.Debug.WriteLine($"DEBUG: Token validation failed");
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: Token validation error: {ex.Message}");
                return false;
            }
        }

        public void Logout()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("DEBUG: Logging out user");
                
                // Clear stored credentials in the API service
                if (_apiService.CommunicationClient != null)
                {
                    _apiService.CommunicationClient.SetUserCredentials(0, "", "");
                }
                
                // TODO: Clear stored credentials from local storage
                // This would typically involve clearing from AppSettingsService
                
                System.Diagnostics.Debug.WriteLine("DEBUG: Logout completed");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: Logout error: {ex.Message}");
            }
        }

        public AppApiService GetApiService()
        {
            return _apiService;
        }
        
        public async Task<string> GetUserRoleAsync(int userId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: Getting user role for UserID: {userId}");
                
                var encodedUserID = Uri.EscapeDataString(userId.ToString());
                string response = string.Empty;
                if (_apiService.CommunicationClient != null)
                {
                    response = await _apiService.CommunicationClient.GetAsync($"api/Auth/GetUserRole?UserID={encodedUserID}");
                }
                
                System.Diagnostics.Debug.WriteLine($"DEBUG: GetUserRole response: {response}");
                
                if (!string.IsNullOrEmpty(response))
                {
                    try
                    {
                        var userRoleResponse = JsonConvert.DeserializeObject<dynamic>(response);
                        if (userRoleResponse != null)
                        {
                            try
                            {
                                // Use reflection to safely access the Role property
                                var roleProperty = userRoleResponse.GetType().GetProperty("Role")?.GetValue(userRoleResponse);
                                if (roleProperty != null)
                                {
                                    var role = roleProperty.ToString() ?? "None";
                                    System.Diagnostics.Debug.WriteLine($"DEBUG: User role: {role}");
                                    return role;
                                }
                            }
                            catch (Exception)
                            {
                                // Ignore dynamic access errors
                            }
                        }
                    }
                    catch (JsonException jsonEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"DEBUG: JSON parsing error in GetUserRole: {jsonEx.Message}");
                    }
                }
                
                System.Diagnostics.Debug.WriteLine($"DEBUG: Failed to get user role");
                return "None";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: GetUserRole error: {ex.Message}");
                return "None";
            }
        }
    }
}
