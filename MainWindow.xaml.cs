using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Shell;
using Tracker.Models;

namespace Tracker;

public partial class MainWindow : Window
{
    
    public MainWindow()
    {
        InitializeComponent();

        MainViewModel mainViewModel = new MainViewModel();
        this.DataContext = mainViewModel; // Sets default object for data binding

        // WindowChrome is needed for window resizing
        var chrome = new WindowChrome
        {
            CaptionHeight = 0, // No draggable title area
            CornerRadius = new CornerRadius(0),
            GlassFrameThickness = new Thickness(0),
            ResizeBorderThickness = new Thickness(6), // Makes edges resizable
            UseAeroCaptionButtons = false
        };
        WindowChrome.SetWindowChrome(this, chrome);

        // Display an error if duplicate link
        // TODO: Learn events and event subscription and lambdas
        mainViewModel.DuplicatedLink += message =>
        {
            MessageBox.Show(message);
        };

        LinkTracker.Load();
    }

    // Clicking and dragging to move window
    private void dragClick(object sender, MouseButtonEventArgs e)
    {
        Point mousePos = e.GetPosition(Top); // Current mouse pos relative to the top border
        
        // Check if the mouse is within the top border
        if (mousePos.X >= 0 && mousePos.X <= Top.ActualWidth && mousePos.Y >= 0 && mousePos.Y <= Top.ActualHeight) {
            DragMove();
        }
    }

    // TODO: need to check the user is actually hovering a link when they double click in the listview. crashes with no links in listview
    // Open links in the list view when the user double clicks them
    private void OpenLink(object sender, MouseButtonEventArgs e) {
        Link selectedLink = (Link)Links.SelectedItem; // Get the selected link object to open
        string url = selectedLink.Url;

        // Check if the URL is a youtube or twitch link
        if (url.Contains("youtube"))
        {
            url += "&t=" + (int)selectedLink.TimeStamp.TotalSeconds + "s";
        }
        else if (url.Contains("twitch")) {
            if (url.Contains('?'))
            {
                url += '&';
            }
            else { url += '?'; }

            url += "t=" + selectedLink.TimeStamp.Hours + 'h' + selectedLink.TimeStamp.Minutes + 'm' + selectedLink.TimeStamp.Seconds + 's';
        }

        // Opens the URL. Code from stackoverflow
        var sInfo = new System.Diagnostics.ProcessStartInfo(url);
        sInfo.UseShellExecute = true;
        System.Diagnostics.Process.Start(sInfo);
    }
}