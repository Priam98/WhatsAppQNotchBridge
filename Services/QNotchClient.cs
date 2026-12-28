
using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace WhatsAppQNotchBridge.Services;

public sealed class QNotchClient
{
    private const string PipeName = "QNotch.Notify";

    public async Task<bool> SendAsync(
        string title,
        string body)
    {
        try
        {
            using var pipe = new NamedPipeClientStream(
                ".",
                PipeName,
                PipeDirection.InOut,
                PipeOptions.Asynchronous);

            await pipe.ConnectAsync(2000);

            var payload = new
            {
                app = "WhatsApp",
                title = Truncate(title, 80),
                body = Truncate(body, 300),
                icon = "chat",
                level = "info"
            };

            string json = JsonSerializer.Serialize(payload);

            using var writer = new StreamWriter(
                pipe,
                new UTF8Encoding(false),
                leaveOpen: true)
            {
                AutoFlush = true
            };

            using var reader = new StreamReader(
                pipe,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                leaveOpen: true);

            // Send one JSON line.
            await writer.WriteLineAsync(json);

            // Read QNotch response.
            string? response = await reader.ReadLineAsync()
                .WaitAsync(TimeSpan.FromSeconds(5));

            System.Diagnostics.Debug.WriteLine(
                $"QNotch response: {response}");

            return !string.IsNullOrWhiteSpace(response);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"QNotch connection error: {ex.Message}");

            return false;
        }
    }

    private static string Truncate(string value, int maxLength)
    {
        if (string.IsNullOrEmpty(value))
            return "";

        return value.Length <= maxLength
            ? value
            : value[..maxLength];
    }
}
