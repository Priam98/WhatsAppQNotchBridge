
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Windows.UI.Notifications;
using Windows.UI.Notifications.Management;

namespace WhatsAppQNotchBridge.Services;

public sealed class NotificationListenerService
{
    private UserNotificationListener? _listener;

    private readonly HashSet<string> _processed = new();

    public event Action<string, string, string>? NotificationReceived;

    public async Task<bool> StartAsync()
    {
        try
        {
            _listener = UserNotificationListener.Current;

            var permission = await _listener.RequestAccessAsync();

            if (permission != UserNotificationListenerAccessStatus.Allowed)
            {
                return false;
            }

            _listener.NotificationChanged += OnNotificationChanged;

            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Listener error: {ex.Message}");

            return false;
        }
    }

    private async void OnNotificationChanged(
        UserNotificationListener sender,
        UserNotificationChangedEventArgs args)
    {
        try
        {
            // Ambil notifikasi yang berubah.
            var notification = sender.GetNotification(
                args.UserNotificationId);

            if (notification == null)
                return;

            // Identifikasi aplikasi sumber.
            string appName =
                notification.AppInfo.DisplayInfo.DisplayName;

            // Hanya proses WhatsApp.
            if (!appName.Contains(
                "WhatsApp",
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // Ambil konten notifikasi.
            var binding = notification.Notification.Visual
                .GetBinding(
                    KnownNotificationBindings.ToastGeneric);

            if (binding == null)
                return;

            var elements = binding.GetTextElements();

            if (elements.Count == 0)
                return;

            string title = elements[0].Text ?? "";

            string body = string.Join(
                "\n",
                elements.Skip(1)
                    .Select(x => x.Text)
                    .Where(x => !string.IsNullOrWhiteSpace(x)));

            if (string.IsNullOrWhiteSpace(title) &&
                string.IsNullOrWhiteSpace(body))
            {
                return;
            }

            // Cegah event yang sama diproses berulang.
            string signature =
                $"{notification.Id}|{title}|{body}";

            lock (_processed)
            {
                if (!_processed.Add(signature))
                    return;

                // Batasi cache agar tidak terus membesar.
                if (_processed.Count > 500)
                    _processed.Clear();
            }

            NotificationReceived?.Invoke(
                appName,
                title,
                body);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Notification processing error: {ex.Message}");
        }

        await Task.CompletedTask;
    }

    public void Stop()
    {
        if (_listener != null)
        {
            _listener.NotificationChanged -= OnNotificationChanged;
            _listener = null;
        }

        lock (_processed)
        {
            _processed.Clear();
        }
    }
}
