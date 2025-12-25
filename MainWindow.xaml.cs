using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shell;
using Tracker.Models;

using System.Diagnostics;

/* Windows forms is needed for minimizing to system tray.
 * Because of overlapping names between System.Windows and
 * System.Windows.Forms, need to sometimes specifiy which.
 * ex: System.Windows.MessageBox instead of System.Windows.Forms.MessageBox */
using System.Windows.Forms;
using System.Drawing;

namespace Tracker;

public partial class MainWindow : Window
{
    private NotifyIcon TrayIcon;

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
            System.Windows.MessageBox.Show(message);
        };

        mainViewModel.PropertyChanged += ViewModel_PropertyChanged;

        LinkTracker.Load();
        SetDefaultHeight(); // Initialize with default window height

        ShowInTaskbar = false;

        // System tray icon
        TrayIcon = new NotifyIcon
        {
            Icon = new Icon("Resources/icon.ico"),
            Visible = true,
            Text = "Tracker"
        };

        // Right click menu for tray icon
        TrayIcon.ContextMenuStrip = new ContextMenuStrip();
        TrayIcon.ContextMenuStrip.Items.Add("Show", null, (s, e) => ShowApp());
        TrayIcon.ContextMenuStrip.Items.Add("Minimize", null, (s, e) => MinimizeApp());
        TrayIcon.ContextMenuStrip.Items.Add("Exit", null, (s, e) => ExitApp());
        TrayIcon.Click += (s, e) => ShowApp(); // Execute ShowApp() when the user left clicks the icon
    }

    // Minimizes the app
    private void MinimizeApp() {
        Hide();
    }

    // Closes the app
    private void ExitApp() {
        LinkTracker.SaveAllLinks();
        System.Windows.Application.Current.Shutdown();
    }

    // Restores the app from minimized
    private void ShowApp() {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }

    // Clicking and dragging to move window
    private void dragClick(object sender, MouseButtonEventArgs e)
    {
        // Current mouse pos relative to the top border
        System.Windows.Point mousePos = e.GetPosition(Top);
        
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
        var itemContainer = LinkListView.ItemContainerGenerator.ContainerFromItem(LinkListView.SelectedItem) as System.Windows.Controls.ListViewItem;
        if (itemContainer == null) { return; }

        // Get mouse position relative to the links UI container
        System.Windows.Point mousePos = e.GetPosition(itemContainer);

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
    private void Window_Drop(object sender, System.Windows.DragEventArgs e) {
        string url = "";

        DragOverlay.Visibility = Visibility.Collapsed;

        // Get the url from the dropped link
        if (e.Data.GetDataPresent(System.Windows.DataFormats.Text)) {
            url = (string)e.Data.GetData(System.Windows.DataFormats.Text);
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

    // Executes when property changes occur in the viewmodel
    private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e) {
        // Check if the property that changed was LinkCount
        if (e.PropertyName == "LinkCount") {
            UpdateHeight();
        }
    }

    // Manages the height and max height of the window
    private void UpdateHeight() {
        if (DataContext is MainViewModel mainViewModel) {
            int numOfLinks = mainViewModel.LinkCount();

            // Prevents the window from resizing too small when the number of links is 0
            if (numOfLinks < 1) { numOfLinks = 1; }

            // Calcuate max height. 28 -> top border, numOfLinks * 42.96 -> link item height, 8 -> bottom border
            MaxHeight = 28 + numOfLinks * 40.29 + 8;

            // Make the current height match the max height when the number of links is 3 or less
            if (numOfLinks <= 3) {
                // TODO: Learn this. this is AI code needed to stop crashes when going from 2 to 3 links
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    Height = MaxHeight;
                }), System.Windows.Threading.DispatcherPriority.Background);
            }
        }
    }

    // Default window height when the program launches
    private void SetDefaultHeight() {
        if (DataContext is MainViewModel mainViewModel) {
            // Limit the number of links shown intitially when the window opens to be <= 3
            int numOfLinks = Math.Clamp(mainViewModel.LinkCount(), 1, 3);
            // Calcuate height. 28 -> top border, numOfLinks * 42.96 -> link item height, 8 -> bottom border
            Height = 28 + numOfLinks * 40.29 + 8;
        }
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