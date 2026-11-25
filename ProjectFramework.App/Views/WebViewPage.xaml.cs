using Microsoft.Maui.Controls;

namespace ProjectFramework.App.Views
{
    public partial class WebViewPage : ContentPage
    {
        public WebViewPage()
        {
            InitializeComponent();
        }

        public WebViewPage(string url)
        {
            InitializeComponent();
            if (!string.IsNullOrEmpty(url))
            {
                webView.Source = url;
            }
        }
    }
}
