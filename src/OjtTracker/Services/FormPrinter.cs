using Android.Content;
using Android.Print;

namespace OjtTracker.Services;

/// <summary>Opens Android's print screen, which can also save a PDF without a network.</summary>
public class FormPrinter
{
    public Android.Webkit.WebView? WebView { get; set; }

    public void Print(string jobName)
    {
        if (WebView is null || Platform.CurrentActivity?.GetSystemService(Context.PrintService) is not PrintManager manager)
            throw new InvalidOperationException("Printing is not available on this device.");

        // The web view paints its own background, the app's green, into the paper margins.
        WebView.SetBackgroundColor(Android.Graphics.Color.White);
        var paper = new PrintAttributes.Builder().SetMediaSize(PrintAttributes.MediaSize.IsoA4!)!.Build();
        manager.Print(jobName, WebView.CreatePrintDocumentAdapter(jobName), paper);
    }
}
