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
    private bool IsDeleting = false;
    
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
            ResizeBorderThickness = new Thickness(10), // Makes edges resizable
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
        // Current mouse pos relative to the top border
        Point mousePos = e.GetPosition(Top);
        
        // Check if the mouse is within the top border
        if (mousePos.X >= 0 && mousePos.X <= Top.ActualWidth && mousePos.Y >= 0 && mousePos.Y <= Top.ActualHeight) {
            DragMove();
        }
    }

    // Open links in the list view when the user double clicks the entire item
    // Non-MVVM version: Uses MouseDoubleClick in the ListView
    private void OpenLink(object sender, MouseButtonEventArgs e) {

        // Check that there is a selected link in the ListView
        if (LinkListView.SelectedItem == null) { return; }

        // Get the UI container for the selected link
        var itemContainer = LinkListView.ItemContainerGenerator.ContainerFromItem(LinkListView.SelectedItem) as ListViewItem;
        if (itemContainer == null) { return; }

        // Get mouse position relative to the links UI container
        Point mousePos = e.GetPosition(itemContainer);

        // Return if the mouse is not hovering over the selected link
        if (!(mousePos.X >= 0 && mousePos.X <= itemContainer.ActualWidth && mousePos.Y >= 0 && mousePos.Y <= itemContainer.ActualHeight)) {
            return;
        }

        Link selectedLink = (Link)LinkListView.SelectedItem; // Get the selected link object to open
        string url = selectedLink.Url;        

        // Check if the URL is a youtube or twitch link, then add the timestamp to the url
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

        // Opens the URL using the defualt web browser. Code from stackoverflow
        var sInfo = new System.Diagnostics.ProcessStartInfo(url);
        sInfo.UseShellExecute = true;
        System.Diagnostics.Process.Start(sInfo);
    }

    // TODO: add link validation using a CheckIfLink function
    private void Window_Drop(object sender, DragEventArgs e) {
        string url = "";

        DragOverlay.Visibility = Visibility.Collapsed;

        // Get the url from the dropped link
        if (e.Data.GetDataPresent(DataFormats.Text)) {
            url = (string)e.Data.GetData(DataFormats.Text);
        }

        // Checks if DataContext is set to a MainViewModel object, if it is, then assign it to mainViewModel
        // Sets the same object instance from this class's constructor to mainViewModel
        if (DataContext is MainViewModel mainViewModel) {
            mainViewModel.ProcessUrl(url);
        }
    }

    // Implements focusing on the main window border
    /* By default, you cannot focus on a border. This function implements border
     * focusing so that the LostFocus event will fire when clicking on it.*/
    private void FocusBorder(object sender, MouseButtonEventArgs e) {
        FrameworkElement borderElement = (FrameworkElement)sender; // Get the border object

        Keyboard.ClearFocus(); // Clear keyboard focus
        FocusManager.SetFocusedElement(FocusManager.GetFocusScope(borderElement), null); // Set logical focus to border    
    }

    // Prevents the user from typing anything except numbers and ":" into the timestamp text box
    private void Timestamp_PreviewTextInput(object sender, TextCompositionEventArgs e) {
        if (!char.IsDigit(e.Text, 0) && e.Text != ":") {
            /* When e.Handled is marked true, future events on the route will not fire */
            e.Handled = true;
        }
    }

    // Saves links when the timestamp textbox loses focus
    private void Timestamp_LostFocus(object sender, RoutedEventArgs e)
    {
        LinkTracker.SaveAllLinks();
    }

    /*private void Window_DragOver(object sender, DragEventArgs e) {
        DragOverlay.Visibility = Visibility.Visible;
    }

    private void Window_DragLeave(object sender, DragEventArgs e) {
        Point mousePos = e.GetPosition(this);

        if (mousePos.X < 0 || mousePos.Y < 0 || mousePos.X > ActualWidth || mousePos.Y > ActualHeight) {
            DragOverlay.Visibility = Visibility.Collapsed;
        }
    }*/
}