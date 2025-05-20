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

namespace Tracker;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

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
    }

    // Clicking and dragging to move window
    private void dragClick(object sender, MouseButtonEventArgs e)
    {
        Point mousePos = e.GetPosition(Top); // Current mouse pos relative to the top border
        
        // Video said it needed to be in try catch block
        try
        {
            // Check if the mouse is within the top border
            if (mousePos.X >= 0 && mousePos.X <= Top.ActualWidth && mousePos.Y >= 0 && mousePos.Y <= Top.ActualHeight) {
                DragMove();
            }
        }
        catch (Exception) { 
            
        }
    }
}