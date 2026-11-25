using Microsoft.Maui.Controls;
using ProjectFramework.App.Utils;
using ProjectFramework.App.Views;
using System.Threading.Tasks;

namespace ProjectFramework.App.ViewContents
{
    public partial class BurgerMenuView : ContentPage
    {
        private bool _isAuthenticated = false;

        public BurgerMenuView()
        {
            InitializeComponent();
            CheckAuthenticationStatus();
        }

        private async void CheckAuthenticationStatus()
        {
            try
            {
                if (App.SettingsManagerObj != null)
                {
                    _isAuthenticated = await App.SettingsManagerObj.HasValidCredentialsAsync();
                    UpdateAuthButton();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking authentication status: {ex.Message}");
                _isAuthenticated = false;
                UpdateAuthButton();
            }
        }

        private void UpdateAuthButton()
        {
            if (_isAuthenticated)
            {
                AuthButton.Text = "Logout";
                AuthButton.BackgroundColor = Colors.Red;
            }
            else
            {
                AuthButton.Text = "Login";
                AuthButton.BackgroundColor = Colors.Blue;
            }
        }

        private async void HomeButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
            // Navigate to home page
        }

        private async void AboutButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
            // Navigate to about page
            try
            {
                if (Application.Current?.MainPage is NavigationPage navPage)
                {
                    // When not logged in (using NavigationPage)
                    await navPage.PushAsync(new Views.AboutPage());
                }
                else if (Application.Current?.MainPage is AppShell shell)
                {
                    // When logged in (using AppShell)
                    await shell.Navigation.PushAsync(new Views.AboutPage());
                }
                else
                {
                    // Fallback: try to get the current page and navigate from there
                    var currentPage = Application.Current?.MainPage;
                    if (currentPage != null)
                    {
                        await currentPage.Navigation.PushAsync(new Views.AboutPage());
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error navigating to About page: {ex.Message}");
            }
        }

        private async void SettingsButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
            // Navigate to settings page
        }

        private async void AuthButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
            
            if (_isAuthenticated)
            {
                // Handle logout with comprehensive cleanup
                if (Application.Current is App app)
                {
                    await app.PerformLogoutAsync();
                }
            }
            else
            {
                // Navigate to login page
                if (Application.Current is App app)
                {
                    app.RelaunchLoginForm();
                }
            }
        }

        private async void CloseButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }
    }
}
