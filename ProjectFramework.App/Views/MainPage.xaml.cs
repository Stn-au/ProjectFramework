using Microsoft.Maui.Controls;
using ProjectFramework.App.Views;
using ProjectFramework.App.Services;
using ProjectFramework.DS.Lib;
using System;
using System.Text;
using System.Threading.Tasks;

namespace ProjectFramework.App.Views
{
    public partial class MainPage : ContentPage
    {
        private readonly AppSettingsService _settingsService;
        private readonly AppAuthService _authService;
        private SignalRService? _signalRService;
        private bool _realTimeEnabled = false;
        private string _currentUserName = "";
        private int _currentUserId = 0;
        private bool _isRealTimeExpanded = false; // Start collapsed by default

        public MainPage()
        {
            InitializeComponent();
            _settingsService = new AppSettingsService();
            _authService = new AppAuthService(new AppApiService());
            LoadSettings();
            InitializeRealTimeCommunication();
        }

        public MainPage(string errorMessage) : this()
        {
            lblStatus.Text = $"Error: {errorMessage}";
            lblStatus.TextColor = Colors.Red;
        }

        private void DisplayContactPhoto(string base64Photo)
        {
            if (!string.IsNullOrEmpty(base64Photo))
            {
                byte[] imageBytes = Convert.FromBase64String(base64Photo);
                imgContactPhoto.Source = ImageSource.FromStream(() => new System.IO.MemoryStream(imageBytes));
            }
        }


        private async void LoadSettings()
        {
            try
            {
                var settings = await _settingsService.GetAppSettingsAsync();
                if (settings != null)
                {
                    lblAppName.Text = settings.AppName;
                    lblMainTitle.Text = settings.MainHeading;
                    lblMainDesc.Text = settings.MainDesc;
                    lblEmail.Text = settings.Email;
                    lblPhone.Text = settings.Phone;
                    DisplayContactPhoto(settings.ContactPhoto);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Error loading settings: {ex.Message}";
                lblStatus.TextColor = Colors.Red;
            }
        }

        private async void InitializeRealTimeCommunication()
        {
            try
            {
                // Check if user is authenticated and get real-time communication status
                if (App.SettingsManagerObj != null)
                {
                    var hasCredentials = await App.SettingsManagerObj.HasValidCredentialsAsync();
                    if (hasCredentials)
                    {
                        // Get user credentials and check real-time communication status
                        var authInfo = await App.SettingsManagerObj.GetAuthInfoAsync();
                        if (authInfo != null)
                        {
                            _currentUserId = authInfo.UserID;
                            _currentUserName = $"User_{authInfo.UserID}";
                            _realTimeEnabled = authInfo.EnableRealTimeComm;
                            
                            if (_realTimeEnabled)
                            {
                                // Initialize SignalR service
                                _signalRService = new SignalRService(App.AzureBackendUrl);
                                SetupSignalREventHandlers();
                                
                                // Show real-time communication controls
                                RealTimeFrame.IsVisible = true;
                                UpdateConnectionControls();
                                
                                // Try to connect automatically
                                await ConnectToRealTimeCommunication();
                            }
                            else
                            {
                                // Hide real-time communication controls
                                RealTimeFrame.IsVisible = false;
                                AddToMessageLog("Real-time communication is disabled for this user.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AddToMessageLog($"Error initializing real-time communication: {ex.Message}");
            }
        }

        private void SetupSignalREventHandlers()
        {
            if (_signalRService == null) return;

            _signalRService.OnMessageReceived += (sender, message) =>
            {
                Dispatcher.Dispatch(() =>
                {
                    AddToMessageLog(message);
                });
            };

            _signalRService.OnSettingsUpdateReceived += (sender, message) =>
            {
                Dispatcher.Dispatch(() =>
                {
                    AddToMessageLog($"Settings Update: {message}");
                    // Refresh settings from server
                    _ = Task.Run(async () => await LoadSettingsFromServer());
                });
            };

            _signalRService.OnStatusUpdateReceived += (sender, message) =>
            {
                Dispatcher.Dispatch(() =>
                {
                    AddToMessageLog($"Status Update: {message}");
                });
            };

            _signalRService.OnEchoMessageReceived += (sender, message) =>
            {
                Dispatcher.Dispatch(() =>
                {
                    AddToMessageLog($"Echo Received: {message}");
                });
            };

            _signalRService.OnConnectionStatusChanged += (sender, isConnected) =>
            {
                Dispatcher.Dispatch(() =>
                {
                    UpdateConnectionStatus(isConnected);
                });
            };
        }

        private async Task LoadSettingsFromServer()
        {
            try
            {
                var apiService = _authService.GetApiService();
                if (apiService != null)
                {
                    var webSettings = await apiService.GetAppSettingsFromWebAsync();
                    if (webSettings != null)
                    {
                        Dispatcher.Dispatch(() =>
                        {
                            lblAppName.Text = webSettings.AppName;
                            lblMainTitle.Text = webSettings.MainHeading;
                            lblMainDesc.Text = webSettings.MainDesc;
                            lblEmail.Text = webSettings.Email;
                            lblPhone.Text = webSettings.Phone;
                            DisplayContactPhoto(webSettings.ContactPhoto);
                            AddToMessageLog("Settings refreshed from server due to real-time update.");
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Dispatcher.Dispatch(() =>
                {
                    AddToMessageLog($"Error refreshing settings: {ex.Message}");
                });
            }
        }

        private async void GetSettings_Clicked(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Getting settings from web...";
                lblStatus.TextColor = Colors.Blue;
                
                // Check if we have an API service
                var apiService = _authService.GetApiService();
                if (apiService == null)
                {
                    lblStatus.Text = "API service not available";
                    lblStatus.TextColor = Colors.Red;
                    return;
                }
                
                // First try to get settings from web API
                var webSettings = await apiService.GetAppSettingsFromWebAsync();
                
                if (webSettings != null)
                {
                    // Update UI with web settings
                    lblAppName.Text = webSettings.AppName;
                    lblMainTitle.Text = webSettings.MainHeading;
                    lblMainDesc.Text = webSettings.MainDesc;
                    lblEmail.Text = webSettings.Email;
                    lblPhone.Text = webSettings.Phone;
                    DisplayContactPhoto(webSettings.ContactPhoto);

                    // Save web settings to local storage
                    await _settingsService.SetAppSettingsAsync(webSettings);
                    
                    lblStatus.Text = "Settings retrieved from web successfully";
                    lblStatus.TextColor = Colors.Green;
                }
                else
                {
                    // Fallback to local settings if web API fails
                    var localSettings = await _settingsService.GetAppSettingsAsync();
                    if (localSettings != null)
                    {
                        lblAppName.Text = localSettings.AppName;
                        lblMainTitle.Text = localSettings.MainHeading;
                        lblMainDesc.Text = localSettings.MainDesc;
                        lblEmail.Text = localSettings.Email;
                        lblPhone.Text = localSettings.Phone;
                        DisplayContactPhoto(localSettings.ContactPhoto);
                        lblStatus.Text = "Web API returned null, using local settings";
                        lblStatus.TextColor = Colors.Orange;
                    }
                    else
                    {
                        lblStatus.Text = "No settings available (web or local)";
                        lblStatus.TextColor = Colors.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Error getting settings: {ex.Message}";
                lblStatus.TextColor = Colors.Red;
                
                // Also try to show local settings as fallback
                try
                {
                    var localSettings = await _settingsService.GetAppSettingsAsync();
                    if (localSettings != null)
                    {
                        lblAppName.Text = localSettings.AppName;
                        lblMainTitle.Text = localSettings.MainHeading;
                        lblMainDesc.Text = localSettings.MainDesc;
                    }
                }
                catch
                {
                    // Ignore fallback errors
                }
            }
        }

        private async void UpdateSettings_Clicked(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Updating settings...";
                lblStatus.TextColor = Colors.Blue;
                
                var settings = new AppSettings
                {
                    AppName = lblAppName.Text,
                    MainHeading = lblMainTitle.Text,
                    MainDesc = lblMainDesc.Text,
                    Email=lblEmail.Text,
                    Phone=lblPhone.Text
                };
                
                // Debug: Log what we're about to send
                System.Diagnostics.Debug.WriteLine($"DEBUG: AppSettings object created:");
                System.Diagnostics.Debug.WriteLine($"  AppName: '{settings.AppName}'");
                System.Diagnostics.Debug.WriteLine($"  MainHeading: '{settings.MainHeading}'");
                System.Diagnostics.Debug.WriteLine($"  MainDesc: '{settings.MainDesc}'");
                
                // First save to local storage
                await _settingsService.SetAppSettingsAsync(settings);
                
                // Then try to save to web API
                var webUpdateResponse = await _authService.GetApiService().UpdateAppSettingsToWebAsync(settings);
                
                // Parse the response to determine success/failure
                bool webUpdateSuccess = false;
                string responseMessage = webUpdateResponse;
                
                try
                {
                    // Try to parse the JSON response
                    var responseObj = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(webUpdateResponse);
                    if (responseObj != null)
                    {
                        // Check both uppercase and lowercase property names for compatibility
                        webUpdateSuccess = (responseObj.Updated == true) || (responseObj.updated == true);
                        responseMessage = responseObj.Message?.ToString() ?? responseObj.message?.ToString() ?? webUpdateResponse;
                    }
                }
                catch
                {
                    // If JSON parsing fails, check if response contains success indicators
                    webUpdateSuccess = webUpdateResponse.Contains("Updated Successfully") || 
                                     webUpdateResponse.Contains("\"updated\":true") ||
                                     webUpdateResponse.Contains("\"Updated\":true");
                }
                
                if (webUpdateSuccess)
                {
                    lblStatus.Text = $"✅ {responseMessage}";
                    lblStatus.TextColor = Colors.Green;
                    
                    // Send real-time update to other clients
                    if (_signalRService != null && _signalRService.IsConnected)
                    {
                        var settingsJson = Newtonsoft.Json.JsonConvert.SerializeObject(settings);
                        await _signalRService.SendSettingsUpdateAsync(settingsJson);
                        AddToMessageLog("Settings update sent to all connected clients.");
                    }
                }
                else
                {
                    lblStatus.Text = $"❌ Web update failed: {responseMessage}";
                    lblStatus.TextColor = Colors.Orange;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Error updating settings: {ex.Message}";
                lblStatus.TextColor = Colors.Red;
            }
        }

        private async void Logout_Clicked(object sender, EventArgs e)
        {
            try
            {
                // Disconnect from real-time communication first
                if (_signalRService != null)
                {
                    await _signalRService.DisconnectAsync();
                    AddToMessageLog("Disconnected from real-time communication before logout.");
                }

                // Clear all local settings
                await _settingsService.ClearAllSettingsAsync();
                AddToMessageLog("All local settings cleared.");
                
                // Reset real-time communication state
                _realTimeEnabled = false;
                _currentUserId = 0;
                _currentUserName = "";
                RealTimeFrame.IsVisible = false;
                
                if (Application.Current is App app)
                {
                    await app.PerformLogoutAsync();
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Error during logout: {ex.Message}";
                lblStatus.TextColor = Colors.Red;
                AddToMessageLog($"Logout error: {ex.Message}");
            }
        }

        // Real-Time Communication Event Handlers
        private async void Connect_Clicked(object sender, EventArgs e)
        {
            await ConnectToRealTimeCommunication();
        }

        private async void Disconnect_Clicked(object sender, EventArgs e)
        {
            await DisconnectFromRealTimeCommunication();
        }

        private async void SendEcho_Clicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtEchoMessage.Text) && _signalRService != null)
            {
                await _signalRService.SendEchoMessageAsync(txtEchoMessage.Text);
                txtEchoMessage.Text = "";
            }
        }

        private async void TestEcho_Clicked(object sender, EventArgs e)
        {
            try
            {
                var testMessage = $"Test echo from {_currentUserName} at {DateTime.Now:HH:mm:ss}";
                var response = await _authService.GetApiService().TestEchoAsync(testMessage);
                AddToMessageLog($"Test Echo Response: {response}");
            }
            catch (Exception ex)
            {
                AddToMessageLog($"Test Echo Error: {ex.Message}");
            }
        }

        private void ClearLogs_Clicked(object sender, EventArgs e)
        {
            lblMessageLogs.Text = "Real-time messages will appear here...";
        }

        private async void CopyLogs_Clicked(object sender, EventArgs e)
        {
            try
            {
                await Clipboard.SetTextAsync(lblMessageLogs.Text);
                AddToMessageLog("Message logs copied to clipboard.");
            }
            catch (Exception ex)
            {
                AddToMessageLog($"Error copying logs: {ex.Message}");
            }
        }

        // Real-Time Communication Helper Methods
        private async Task ConnectToRealTimeCommunication()
        {
            if (_signalRService == null)
            {
                _signalRService = new SignalRService(App.AzureBackendUrl);
                SetupSignalREventHandlers();
            }

            if (!_signalRService.IsConnected)
            {
                var success = await _signalRService.ConnectAsync(_currentUserName, _currentUserId);
                if (success)
                {
                    AddToMessageLog("Connected to real-time communication successfully.");
                }
                else
                {
                    AddToMessageLog("Failed to connect to real-time communication.");
                }
            }
            else
            {
                AddToMessageLog("Already connected to real-time communication.");
            }
        }

        private async Task DisconnectFromRealTimeCommunication()
        {
            if (_signalRService != null && _signalRService.IsConnected)
            {
                await _signalRService.DisconnectAsync();
                AddToMessageLog("Disconnected from real-time communication.");
            }
            else
            {
                AddToMessageLog("Not connected to real-time communication.");
            }
        }

        private void UpdateConnectionControls()
        {
            if (_realTimeEnabled)
            {
                btnConnect.IsEnabled = true;
                btnDisconnect.IsEnabled = true;
                btnSendEcho.IsEnabled = true;
                btnTestEcho.IsEnabled = true;
            }
            else
            {
                btnConnect.IsEnabled = false;
                btnDisconnect.IsEnabled = false;
                btnSendEcho.IsEnabled = false;
                btnTestEcho.IsEnabled = false;
            }
        }

        private void UpdateConnectionStatus(bool isConnected)
        {
            if (isConnected)
            {
                lblConnectionStatus.Text = "Connected";
                lblConnectionStatus.TextColor = Colors.Green;
                btnConnect.IsEnabled = false;
                btnDisconnect.IsEnabled = true;
                btnSendEcho.IsEnabled = true;
                btnTestEcho.IsEnabled = true;
            }
            else
            {
                lblConnectionStatus.Text = "Disconnected";
                lblConnectionStatus.TextColor = Colors.Red;
                btnConnect.IsEnabled = true;
                btnDisconnect.IsEnabled = false;
                btnSendEcho.IsEnabled = false;
                btnTestEcho.IsEnabled = false;
            }
        }

        private void AddToMessageLog(string message)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            var logMessage = $"[{timestamp}] {message}";
            
            if (string.IsNullOrEmpty(lblMessageLogs.Text) || lblMessageLogs.Text == "Real-time messages will appear here...")
            {
                lblMessageLogs.Text = logMessage;
            }
            else
            {
                lblMessageLogs.Text += $"\n{logMessage}";
            }
        }

        // Collapsible Panel Toggle Method
        private async void ToggleRealTime_Clicked(object sender, EventArgs e)
        {
            _isRealTimeExpanded = !_isRealTimeExpanded;
            
            // Update button text immediately
            btnToggleRealTime.Text = _isRealTimeExpanded ? "▼" : "▶";
            
            // Add a subtle button press animation
            await btnToggleRealTime.ScaleTo(0.9, 100, Easing.CubicInOut);
            await btnToggleRealTime.ScaleTo(1.0, 100, Easing.CubicInOut);
            
            if (_isRealTimeExpanded)
            {
                // Expand animation
                RealTimeContent.IsVisible = true;
                RealTimeContent.Opacity = 0;
                await RealTimeContent.FadeTo(1, 300, Easing.CubicInOut);
            }
            else
            {
                // Collapse animation
                await RealTimeContent.FadeTo(0, 200, Easing.CubicInOut);
                RealTimeContent.IsVisible = false;
            }
        }
    }
}
