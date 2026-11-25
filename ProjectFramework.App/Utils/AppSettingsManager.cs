using ProjectFramework.DS.Lib;
using System;
using System.Threading.Tasks;
using ProjectFramework.App.Services;

namespace ProjectFramework.App.Utils
{
    public class AppSettingsManager
    {
        private readonly AppSettingsService _settingsService;
        
        public int UserID { get; set; }
        public string EMail { get; set; }
        public string AuthenticationToken { get; set; }
        public bool EnableRealTimeCommunication { get; set; }
        public AppSettings Settings { get; set; }

        public AppSettingsManager(AppSettingsService settingsService)
        {
            _settingsService = settingsService;
            UserID = -1;
            EMail = string.Empty;
            AuthenticationToken = string.Empty;
            EnableRealTimeCommunication = false;
            Settings = new AppSettings();
        }

        public async Task LoadSettingsAsync()
        {
            try
            {
                UserID = await _settingsService.GetUserIdAsync();
                EMail = await _settingsService.GetEmailAsync();
                AuthenticationToken = await _settingsService.GetAuthTokenAsync();
                EnableRealTimeCommunication = await _settingsService.GetEnableRealTimeCommunicationAsync();
                Settings = await _settingsService.GetAppSettingsAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to load settings: {ex.Message}");
            }
        }

        public async Task SaveSettingsAsync()
        {
            try
            {
                await _settingsService.SetUserIdAsync(UserID);
                await _settingsService.SetEmailAsync(EMail);
                await _settingsService.SetAuthTokenAsync(AuthenticationToken);
                await _settingsService.SetEnableRealTimeCommunicationAsync(EnableRealTimeCommunication);
                await _settingsService.SetAppSettingsAsync(Settings);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save settings: {ex.Message}");
            }
        }

        public async Task ClearSettingsAsync()
        {
            try
            {
                await _settingsService.ClearAllSettingsAsync();
                UserID = -1;
                EMail = string.Empty;
                AuthenticationToken = string.Empty;
                EnableRealTimeCommunication = false;
                Settings = new AppSettings();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to clear settings: {ex.Message}");
            }
        }

        public async Task<bool> HasValidCredentialsAsync()
        {
            return await _settingsService.HasValidCredentialsAsync();
        }

        public async Task<AuthInfo> GetAuthInfoAsync()
        {
            try
            {
                await LoadSettingsAsync();
                return new AuthInfo
                {
                    UserID = UserID,
                    AuthenticationToken = AuthenticationToken,
                    EnableRealTimeComm = EnableRealTimeCommunication
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to get auth info: {ex.Message}");
            }
        }
    }
}
