using Microsoft.Maui.Controls;
using ProjectFramework.App.ViewContents;

namespace ProjectFramework.App.ViewContents
{
    public partial class MainHeaderControl : ContentView
    {
        public MainHeaderControl()
        {
            InitializeComponent();
        }

        private async void MenuButton_Clicked(object sender, EventArgs e)
        {
            // Show the burger menu
            var burgerMenu = new BurgerMenuView();
            await Navigation.PushModalAsync(new NavigationPage(burgerMenu));
        }
    }
}
