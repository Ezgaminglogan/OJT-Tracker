using OjtTracker.Services;

namespace OjtTracker;

public partial class MainPage : ContentPage
{
    public MainPage(FormPrinter printer)
    {
        InitializeComponent();
        WebView.BlazorWebViewInitialized += (_, e) => printer.WebView = e.WebView;
    }
}
