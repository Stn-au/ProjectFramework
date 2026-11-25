using Microsoft.AspNetCore.SignalR.Client;
using ProjectFramework.DS.Lib;
using System;
using System.Threading.Tasks;

namespace ProjectFramework.App.Services
{
    public class SignalRService : IAppEvents
    {
        private HubConnection? _hubConnection;
        private bool _isConnected = false;
        private string _baseUrl;
        private string _userName = string.Empty;
        private int _userId;

        public event EventHandler<string>? OnMessageReceived;
        public event EventHandler<string>? OnSettingsUpdateReceived;
        public event EventHandler<string>? OnStatusUpdateReceived;
        public event EventHandler<string>? OnEchoMessageReceived;
        public event EventHandler<bool>? OnConnectionStatusChanged;

        public bool IsConnected => _isConnected;

        public SignalRService(string baseUrl)
        {
            _baseUrl = baseUrl.TrimEnd('/');
        }

        public async Task<bool> ConnectAsync(string userName, int userId)
        {
            try
            {
                _userName = userName;
                _userId = userId;

                if (_hubConnection != null)
                {
                    await DisconnectAsync();
                }

                var hubUrl = $"{_baseUrl}/projectframeworkhub";
                _hubConnection = new HubConnectionBuilder()
                    .WithUrl(hubUrl)
                    .Build();

                // Register event handlers
                RegisterEventHandlers();

                await _hubConnection.StartAsync();
                _isConnected = true;
                OnConnectionStatusChanged?.Invoke(this, true);
                
                // Join a group for this user
                await _hubConnection.InvokeAsync("JoinGroup", $"User_{userId}");
                
                OnMessageReceived?.Invoke(this, $"Connected to real-time communication at {DateTime.Now:HH:mm:ss}");
                return true;
            }
            catch (Exception ex)
            {
                OnMessageReceived?.Invoke(this, $"Failed to connect: {ex.Message}");
                _isConnected = false;
                OnConnectionStatusChanged?.Invoke(this, false);
                return false;
            }
        }

        public async Task DisconnectAsync()
        {
            try
            {
                if (_hubConnection != null)
                {
                    if (_isConnected)
                    {
                        await _hubConnection.InvokeAsync("LeaveGroup", $"User_{_userId}");
                    }
                    await _hubConnection.DisposeAsync();
                }
                _hubConnection = null;
                _isConnected = false;
                OnConnectionStatusChanged?.Invoke(this, false);
                OnMessageReceived?.Invoke(this, $"Disconnected from real-time communication at {DateTime.Now:HH:mm:ss}");
            }
            catch (Exception ex)
            {
                OnMessageReceived?.Invoke(this, $"Error during disconnect: {ex.Message}");
            }
        }

        public async Task SendMessageAsync(string message)
        {
            try
            {
                if (_isConnected && _hubConnection != null)
                {
                    await _hubConnection.InvokeAsync("SendMessage", _userName, message);
                    OnMessageReceived?.Invoke(this, $"Sent: {message}");
                }
                else
                {
                    OnMessageReceived?.Invoke(this, "Not connected to real-time communication");
                }
            }
            catch (Exception ex)
            {
                OnMessageReceived?.Invoke(this, $"Failed to send message: {ex.Message}");
            }
        }

        public async Task SendEchoMessageAsync(string message)
        {
            try
            {
                if (_isConnected && _hubConnection != null)
                {
                    await _hubConnection.InvokeAsync("SendEchoMessage", _userName, message);
                    OnMessageReceived?.Invoke(this, $"Echo sent: {message}");
                }
                else
                {
                    OnMessageReceived?.Invoke(this, "Not connected to real-time communication");
                }
            }
            catch (Exception ex)
            {
                OnMessageReceived?.Invoke(this, $"Failed to send echo message: {ex.Message}");
            }
        }

        public async Task SendSettingsUpdateAsync(string settingsData)
        {
            try
            {
                if (_isConnected && _hubConnection != null)
                {
                    await _hubConnection.InvokeAsync("SendSettingsUpdate", _userName, settingsData);
                    OnMessageReceived?.Invoke(this, "Settings update sent to all clients");
                }
                else
                {
                    OnMessageReceived?.Invoke(this, "Not connected to real-time communication");
                }
            }
            catch (Exception ex)
            {
                OnMessageReceived?.Invoke(this, $"Failed to send settings update: {ex.Message}");
            }
        }

        private void RegisterEventHandlers()
        {
            if (_hubConnection == null) return;

            _hubConnection.On<string, string, DateTime>("ReceiveMessage", (user, message, timestamp) =>
            {
                OnMessageReceived?.Invoke(this, $"[{timestamp:HH:mm:ss}] {user}: {message}");
            });

            _hubConnection.On<string, string, DateTime>("ReceiveEchoMessage", (user, message, timestamp) =>
            {
                OnEchoMessageReceived?.Invoke(this, $"[{timestamp:HH:mm:ss}] {user}: {message}");
            });

            _hubConnection.On<string, string, DateTime>("ReceiveSettingsUpdate", (user, settingsData, timestamp) =>
            {
                OnSettingsUpdateReceived?.Invoke(this, $"[{timestamp:HH:mm:ss}] Settings updated by {user}");
            });

            _hubConnection.On<string, string, string, DateTime>("ReceiveStatusUpdate", (user, status, additionalInfo, timestamp) =>
            {
                var message = $"[{timestamp:HH:mm:ss}] {user}: {status}";
                if (!string.IsNullOrEmpty(additionalInfo))
                {
                    message += $" - {additionalInfo}";
                }
                OnStatusUpdateReceived?.Invoke(this, message);
            });

            _hubConnection.On<string, string, string, DateTime>("ReceiveRealTimeMessage", (user, message, messageType, timestamp) =>
            {
                OnMessageReceived?.Invoke(this, $"[{timestamp:HH:mm:ss}] {messageType} - {user}: {message}");
            });

            _hubConnection.On<string, DateTime>("UserConnected", (connectionId, timestamp) =>
            {
                OnMessageReceived?.Invoke(this, $"[{timestamp:HH:mm:ss}] User connected: {connectionId}");
            });

            _hubConnection.On<string, DateTime>("UserDisconnected", (connectionId, timestamp) =>
            {
                OnMessageReceived?.Invoke(this, $"[{timestamp:HH:mm:ss}] User disconnected: {connectionId}");
            });

            _hubConnection.On<string, DateTime>("UserJoined", (connectionId, timestamp) =>
            {
                OnMessageReceived?.Invoke(this, $"[{timestamp:HH:mm:ss}] User joined group: {connectionId}");
            });

            _hubConnection.On<string, DateTime>("UserLeft", (connectionId, timestamp) =>
            {
                OnMessageReceived?.Invoke(this, $"[{timestamp:HH:mm:ss}] User left group: {connectionId}");
            });

            _hubConnection.Closed += async (error) =>
            {
                _isConnected = false;
                OnConnectionStatusChanged?.Invoke(this, false);
                OnMessageReceived?.Invoke(this, $"Connection closed: {error?.Message ?? "Unknown error"}");
                
                // Attempt to reconnect after a delay
                if (error != null)
                {
                    await Task.Delay(5000);
                    await ConnectAsync(_userName, _userId);
                }
            };
        }

        // IAppEvents implementation
        public void OnAppMessageReceived(MessageType MType, int Code, string Desc = "", string AddlInfo = "")
        {
            var message = $"[{MType}] Code: {Code}";
            if (!string.IsNullOrEmpty(Desc))
            {
                message += $" - {Desc}";
            }
            if (!string.IsNullOrEmpty(AddlInfo))
            {
                message += $" - {AddlInfo}";
            }
            OnMessageReceived?.Invoke(this, message);
        }

        public void Dispose()
        {
            DisconnectAsync().Wait();
        }
    }
}
