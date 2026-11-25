using Microsoft.Maui.Controls;
using ProjectFramework.App.Views;
using ProjectFramework.App.Services;
using ProjectFramework.DS.Lib;
using System;

namespace ProjectFramework.App.Views
{
    public partial class LoginPage : ContentPage
    {
        private readonly AppAuthService _authService;
        private readonly AppSettingsService _settingsService;

        public LoginPage()
        {
            InitializeComponent();
            _authService = new AppAuthService(new AppApiService());
            _settingsService = new AppSettingsService();
        }

        private async void ButtonLogin_Clicked(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Logging in...";
                lblStatus.TextColor = Colors.Blue;

                if (string.IsNullOrEmpty(lblUsername.Text) || string.IsNullOrEmpty(lblPassword.Text))
                {
                    lblStatus.Text = "Please enter username and password";
                    lblStatus.TextColor = Colors.Red;
                    return;
                }

                var authInfo = await _authService.AuthenticateUserAsync(lblUsername.Text, lblPassword.Text);
                
                if (authInfo != null && authInfo.UserID > 0)
                {
                    // Save user credentials
                    await _settingsService.SetUserIdAsync(authInfo.UserID);
                    await _settingsService.SetEmailAsync(lblUsername.Text);
                    await _settingsService.SetAuthTokenAsync(authInfo.AuthenticationToken);
                    await _settingsService.SetEnableRealTimeCommunicationAsync(authInfo.EnableRealTimeComm);

                    lblStatus.Text = "Login successful!";
                    lblStatus.TextColor = Colors.Green;

                    // Navigate to main page
                    if (Application.Current is App app)
                    {
                        app.RelaunchMasterForm();
                    }
                }
                else
                {
                    lblStatus.Text = "Invalid credentials";
                    lblStatus.TextColor = Colors.Red;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Login error: {ex.Message}";
                lblStatus.TextColor = Colors.Red;
            }
        }

        private void ButtonSignup_Clicked(object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Sign up functionality not implemented yet";
                lblStatus.TextColor = Colors.Orange;
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Sign up error: {ex.Message}";
                lblStatus.TextColor = Colors.Red;
            }
        }
    }
}
