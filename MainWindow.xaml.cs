
using Microsoft.UI.Xaml;
using Microsoft.UI.Windowing;
using System.Windows.Input;
using System.Threading.Tasks;

namespace WhatsAppQNotchBridge;

public sealed partial class MainWindow : Window
{
    private bool _isExiting;

    public ICommand OpenDashboardCommand { get; }
    public ICommand PauseCommand { get; }
    public ICommand ResumeCommand { get; }
    public ICommand ExitCommand { get; }

    public MainWindow()
    {
        // Initialize commands before XAML initialization.
        OpenDashboardCommand =
            new DelegateCommand(OpenDashboard);

        PauseCommand =
            new DelegateCommand(PauseNotifications);

        ResumeCommand =
            new DelegateCommand(ResumeNotifications);

        ExitCommand =
            new DelegateCommand(ExitApplication);

        InitializeComponent();

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);

        AppWindow.SetIcon("Assets/AppIcon.ico");

        RootFrame.Navigate(typeof(MainPage));

        AppWindow.Closing += AppWindow_Closing;
    }

    private void OpenDashboard()
    {
        AppWindow.Show();
        Activate();
    }

    private void PauseNotifications()
    {
        if (RootFrame.Content is MainPage page)
        {
            page.SetPaused(true);
        }
    }

    private void ResumeNotifications()
    {
        if (RootFrame.Content is MainPage page)
        {
            page.SetPaused(false);
        }
    }

    private void ExitApplication()
    {
        _isExiting = true;

        if (RootFrame.Content is MainPage page)
        {
            page.StopServices();
        }

        TrayIcon.Dispose();

        Close();
    }

    private void AppWindow_Closing(
        AppWindow sender,
        AppWindowClosingEventArgs args)
    {
        if (!_isExiting)
        {
            args.Cancel = true;
            AppWindow.Hide();
        }
    }

    public void StartInBackground()
    {
        HideWindowForStartup();
    }

    private void HideWindowForStartup()
    {
        AppWindow.Hide();

        if (RootFrame.Content is MainPage page)
        {
            _ = page.StartListenerAsync();
        }
    }
}   