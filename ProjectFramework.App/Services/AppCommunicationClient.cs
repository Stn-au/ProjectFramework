using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace ProjectFramework.App.Services
{
    public class AppCommunicationClient
    {
        private HttpClient _httpClient;
        private int _customerID;
        private string? _customerEmail;
        private string? _authenticationToken;

        public Uri? BaseAddress
        {
            get { return _httpClient.BaseAddress; }
            set { _httpClient.BaseAddress = value; }
        }

        public AppCommunicationClient()
        {
            // Use simple HttpClient approach like ProjectFrameworkAPITest (which works)
            _httpClient = new HttpClient();
            
            // Set timeout to prevent hanging requests
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
            var authBytes = System.Text.Encoding.ASCII.GetBytes("11344541:60-dayfreetrial");
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(authBytes));

        }

        public void SetUserCredentials(int customerID, string customerEmail, string authenticationToken)
        {
            _customerID = customerID;
            _customerEmail = customerEmail;
            _authenticationToken = authenticationToken;

            if (!string.IsNullOrEmpty(_authenticationToken))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authenticationToken);
            }
        }

        public async Task<string> GetAsync(string endpoint)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: Making GET request to endpoint: {endpoint}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Base address: {_httpClient.BaseAddress}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Full URL: {_httpClient.BaseAddress}{endpoint}");
                
                // Log the exact URL construction like ProjectFrameworkAPITest
                var fullUrl = $"{_httpClient.BaseAddress}{endpoint}";
                System.Diagnostics.Debug.WriteLine($"DEBUG: Constructed full URL: {fullUrl}");
                
                // Use simple approach like ProjectFrameworkAPITest (which works)
                var response = await _httpClient.GetAsync(endpoint);
                
                System.Diagnostics.Debug.WriteLine($"DEBUG: Response status code: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Response reason phrase: {response.ReasonPhrase}");
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"DEBUG: Error response content: {errorContent}");
                    System.Diagnostics.Debug.WriteLine($"DEBUG: Error response headers: {string.Join(", ", response.Headers.Select(h => $"{h.Key}={string.Join(",", h.Value)}"))}");
                    throw new Exception($"HTTP {response.StatusCode}: {errorContent}");
                }
                
                var content = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"DEBUG: Response content length: {content?.Length ?? 0}");
                return content ?? string.Empty;
            }
            catch (HttpRequestException httpEx)
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: HttpRequestException: {httpEx.Message}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Inner exception: {httpEx.InnerException?.Message}");
                throw new Exception($"Network error in GET request to {endpoint}: {httpEx.Message}");
            }
            catch (TaskCanceledException taskEx)
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: TaskCanceledException (timeout): {taskEx.Message}");
                throw new Exception($"Request timeout for {endpoint}: {taskEx.Message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: General exception: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Exception type: {ex.GetType().Name}");
                throw new Exception($"Error in GET request to {endpoint}: {ex.Message}");
            }
        }

        public async Task<string> PostAsync(string endpoint, string content)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: Making POST request to endpoint: {endpoint}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: Full URL: {_httpClient.BaseAddress}{endpoint}");
                System.Diagnostics.Debug.WriteLine($"DEBUG: POST content: {content}");
                
                // Use simple approach like ProjectFrameworkAPITest (which works)
                var stringContent = new StringContent(content, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(endpoint, stringContent);
                
                System.Diagnostics.Debug.WriteLine($"DEBUG: Response status code: {response.StatusCode}");
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"DEBUG: Error response content: {errorContent}");
                    throw new Exception($"HTTP {response.StatusCode}: {errorContent}");
                }
                
                var responseContent = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"DEBUG: Response content length: {responseContent?.Length ?? 0}");
                return responseContent ?? string.Empty;
            }
            catch (HttpRequestException httpEx)
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: HttpRequestException: {httpEx.Message}");
                throw new Exception($"Network error in POST request to {endpoint}: {httpEx.Message}");
            }
            catch (TaskCanceledException taskEx)
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: TaskCanceledException (timeout): {taskEx.Message}");
                throw new Exception($"Request timeout for {endpoint}: {taskEx.Message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DEBUG: General exception: {ex.Message}");
                throw new Exception($"Error in POST request to {endpoint}: {ex.Message}");
            }
        }
    }
}
