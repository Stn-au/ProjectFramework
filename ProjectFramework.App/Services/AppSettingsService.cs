using System;
using System.Threading.Tasks;
using ProjectFramework.DS.Lib;
using Microsoft.Maui.Storage;

namespace ProjectFramework.App.Services
{
    public class AppSettingsService
    {
        private const string UserIdKey = "UserId";
        private const string EmailKey = "Email";
        private const string AuthTokenKey = "AuthToken";
        private const string AppNameKey = "AppName";
        private const string MainHeadingKey = "MainHeading";
        private const string MainDescKey = "MainDesc";
        private const string SupportEmailKey = "SupportEmail";
        private const string ContactPhoneKey = "ContactPhone";
        private const string ContactPhotoKey = "ContactPhoto";
        private const string EnableRealTimeCommunicationKey = "EnableRealTimeCommunication";

        public Task<int> GetUserIdAsync()
        {
            return Task.FromResult(Preferences.Default.Get(UserIdKey, -1));
        }

        public Task SetUserIdAsync(int userId)
        {
            Preferences.Default.Set(UserIdKey, userId);
            return Task.CompletedTask;
        }

        public Task<string> GetEmailAsync()
        {
            return Task.FromResult(Preferences.Default.Get(EmailKey, string.Empty));
        }

        public Task SetEmailAsync(string email)
        {
            Preferences.Default.Set(EmailKey, email);
            return Task.CompletedTask;
        }

        public Task<string> GetAuthTokenAsync()
        {
            return Task.FromResult(Preferences.Default.Get(AuthTokenKey, string.Empty));
        }

        public Task SetAuthTokenAsync(string token)
        {
            Preferences.Default.Set(AuthTokenKey, token);
            return Task.CompletedTask;
        }

        public Task<bool> GetEnableRealTimeCommunicationAsync()
        {
            return Task.FromResult(Preferences.Default.Get(EnableRealTimeCommunicationKey, false));
        }

        public Task SetEnableRealTimeCommunicationAsync(bool enableRealTime)
        {
            Preferences.Default.Set(EnableRealTimeCommunicationKey, enableRealTime);
            return Task.CompletedTask;
        }

        public Task<AppSettings> GetAppSettingsAsync()
        {
            var settings = new AppSettings
            {
                AppName = Preferences.Default.Get(AppNameKey, string.Empty),
                MainHeading = Preferences.Default.Get(MainHeadingKey, string.Empty),
                MainDesc = Preferences.Default.Get(MainDescKey, string.Empty),
                Email = Preferences.Default.Get(SupportEmailKey, string.Empty),
                Phone = Preferences.Default.Get(ContactPhoneKey, string.Empty),
                ContactPhoto=Preferences.Default.Get(ContactPhotoKey,string.Empty)
            };
            return Task.FromResult(settings);
        }

        public Task SetAppSettingsAsync(AppSettings settings)
        {
            if (settings != null)
            {
                Preferences.Default.Set(AppNameKey, settings.AppName ?? string.Empty);
                Preferences.Default.Set(MainHeadingKey, settings.MainHeading ?? string.Empty);
                Preferences.Default.Set(MainDescKey, settings.MainDesc ?? string.Empty);
                Preferences.Default.Set(SupportEmailKey, settings.Email ?? string.Empty);
                Preferences.Default.Set(ContactPhoneKey, settings.Phone ?? string.Empty);
                Preferences.Default.Set(ContactPhotoKey, settings.ContactPhoto ?? string.Empty);
            }
            return Task.CompletedTask;
        }

        public Task ClearAllSettingsAsync()
        {
            Preferences.Default.Remove(UserIdKey);
            Preferences.Default.Remove(EmailKey);
            Preferences.Default.Remove(AuthTokenKey);
            Preferences.Default.Remove(AppNameKey);
            Preferences.Default.Remove(MainHeadingKey);
            Preferences.Default.Remove(MainDescKey);
            Preferences.Default.Remove(SupportEmailKey);
            Preferences.Default.Remove(ContactPhoneKey);
            Preferences.Default.Remove(EnableRealTimeCommunicationKey);
            return Task.CompletedTask;
        }

        public async Task<bool> HasValidCredentialsAsync()
        {
            var userId = await GetUserIdAsync();
            var token = await GetAuthTokenAsync();
            return userId > 0 && !string.IsNullOrEmpty(token);
        }
    }
}
