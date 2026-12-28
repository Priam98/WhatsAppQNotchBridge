
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WhatsAppQNotchBridge.Services;
using System.Threading.Tasks;

namespace WhatsAppQNotchBridge;

public sealed partial class MainPage : Page
{
    public async Task StartListenerAsync()
{
    bool started = await _listener.StartAsync();

    if (started)
    {
        StatusText.Text = "Listening for WhatsApp notifications...";
    }
    else
    {
        StatusText.Text = "Notification listener failed to start.";
    }
}
    private readonly NotificationListenerService _listener = new();
    private readonly QNotchClient _qnotch = new();

    public MainPage()
    {
        InitializeComponent();

        _listener.NotificationReceived += OnNotificationReceived;
        Loaded += MainPage_Loaded;
    }

    private async void MainPage_Loaded(object sender, RoutedEventArgs e)
    {
        Loaded -= MainPage_Loaded;

        try
        {
            var state = await _startup.GetStateAsync();
            StartupStatusText.Text = $"Startup: {state}";
            EnableStartupButton.IsEnabled = state != Windows.ApplicationModel.StartupTaskState.Enabled;
            DisableStartupButton.IsEnabled = state == Windows.ApplicationModel.StartupTaskState.Enabled;
        }
        catch (Exception ex)
        {
            StartupStatusText.Text = "Startup: unavailable (install the packaged MSIX app)";
            EnableStartupButton.IsEnabled = false;
            DisableStartupButton.IsEnabled = false;
            System.Diagnostics.Debug.WriteLine($"Startup task unavailable: {ex.Message}");
        }
    }

    private async void StartButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        StartButton.IsEnabled = false;
        StatusText.Text = "Requesting permission...";

        bool started = await _listener.StartAsync();

        if (started)
        {
            StatusText.Text = "Listener: ACTIVE";
            StatusText.Foreground =
                new Microsoft.UI.Xaml.Media.SolidColorBrush(
                    Microsoft.UI.Colors.Green);
        }
        else
        {
            StatusText.Text = "Listener: Permission denied or error";
            StatusText.Foreground =
                new Microsoft.UI.Xaml.Media.SolidColorBrush(
                    Microsoft.UI.Colors.Red);

            StartButton.IsEnabled = true;
        }
    }


    private void OnNotificationReceived(
        string appName,
        string title,
        string body)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            string message = $"{appName}\n{title}\n{body}";

            NotificationList.Items.Insert(0, message);

            while (NotificationList.Items.Count > 20)
            {
                NotificationList.Items.RemoveAt(
                    NotificationList.Items.Count - 1);
            }
        });

        // Forward notification to QNotch.
        if (!_isPaused)
        {
            _ = ForwardToQNotchAsync(title, body);
        }
    }

    private async Task ForwardToQNotchAsync(
        string title,
        string body)
    {
        bool success = await _qnotch.SendAsync(title, body);

        System.Diagnostics.Debug.WriteLine(
            success
                ? "WhatsApp notification forwarded to QNotch."
                : "Failed to forward notification to QNotch.");
    }

    private bool _isPaused;

    public void SetPaused(bool paused)
    {
        _isPaused = paused;

        StatusText.Text = paused
            ? "Listener: PAUSED"
            : "Listener: ACTIVE";
    }

    public void StopServices()
    {
        _listener.Stop();
    }

private readonly StartupManager _startup = new();
private async void EnableStartup_Click(
    object sender,
    RoutedEventArgs e)
{
    EnableStartupButton.IsEnabled = false;
    try
    {
        var state = await _startup.EnableAsync();
        StartupStatusText.Text = $"Startup: {state}";
        DisableStartupButton.IsEnabled = state == Windows.ApplicationModel.StartupTaskState.Enabled;
        EnableStartupButton.IsEnabled = state != Windows.ApplicationModel.StartupTaskState.Enabled;
    }
    catch (Exception ex)
    {
        StartupStatusText.Text = "Startup: unavailable (use the installed MSIX app)";
        EnableStartupButton.IsEnabled = true;
        System.Diagnostics.Debug.WriteLine($"Could not enable startup: {ex.Message}");
    }
}

private async void DisableStartup_Click(
    object sender,
    RoutedEventArgs e)
{
    try
    {
        await _startup.DisableAsync();
        var state = await _startup.GetStateAsync();
        StartupStatusText.Text = $"Startup: {state}";
        EnableStartupButton.IsEnabled = state != Windows.ApplicationModel.StartupTaskState.Enabled;
        DisableStartupButton.IsEnabled = state == Windows.ApplicationModel.StartupTaskState.Enabled;
    }
    catch (Exception ex)
    {
        StartupStatusText.Text = "Startup: unavailable (use the installed MSIX app)";
        System.Diagnostics.Debug.WriteLine($"Could not disable startup: {ex.Message}");
    }
}
}
