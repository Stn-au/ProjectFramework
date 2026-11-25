using Microsoft.Maui.Controls;

namespace ProjectFramework.App.Views
{
    public partial class AboutPage : ContentPage
    {
        public AboutPage()
        {
            InitializeComponent();
            SetupPage();
        }

        private void SetupPage()
        {
            // Set page background color
            BackgroundColor = Color.FromArgb("#F5F5F5");
        }

        private async void BackButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
