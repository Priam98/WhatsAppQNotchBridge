# WhatsApp QNotch Bridge

A lightweight Windows application that forwards WhatsApp desktop notifications to **QNotch** through a local Named Pipe connection.

## Overview

WhatsApp QNotch Bridge connects Windows notification services with QNotch, allowing incoming WhatsApp notifications to appear directly in the QNotch notification interface.

The application runs in the system tray and provides simple controls to manage notification forwarding.

## Features

- **Windows Notification Listener** — captures notifications from WhatsApp Desktop.
- **QNotch Integration** — forwards notifications through the `QNotch.Notify` Named Pipe.
- **System Tray Support** — runs with a system tray icon.
- **Pause & Resume** — temporarily stops or resumes notification forwarding.
- **Notification Dashboard** — displays incoming notification information.
- **Windows Startup** — includes an auto-start configuration.
- **MSIX Packaging** — uses Windows packaged application deployment.

## Requirements

- Windows 11
- WhatsApp Desktop (Microsoft Store version)
- QNotch
- .NET SDK 11.0.101 or compatible SDK
- Windows App SDK 2.7.2

## Architecture

```text
WhatsApp Desktop
       |
       v
Windows Notification Listener
       |
       v
WhatsApp QNotch Bridge
       |
       v
Named Pipe: QNotch.Notify
       |
       v
QNotch
```

## Project Structure

```text
WhatsAppQNotchBridge/
├── Assets/
├── Services/
│   ├── NotificationListenerService.cs
│   ├── QNotchClient.cs
│   └── StartupManager.cs
├── App.xaml
├── App.xaml.cs
├── MainPage.xaml
├── MainPage.xaml.cs
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── Package.appxmanifest
└── WhatsAppQNotchBridge.csproj
```

## Building

Clone the repository:

```powershell
git clone https://github.com/Priam98/WhatsAppQNotchBridge.git
cd WhatsAppQNotchBridge
```

Build the project:

```powershell
dotnet restore
dotnet build
```

## Usage

1. Install and run QNotch.
2. Launch WhatsApp QNotch Bridge.
3. Grant Windows notification access when prompted.
4. Enable the notification listener.
5. Send or receive a WhatsApp message.
6. Incoming notifications should be forwarded to QNotch.

Use the system tray menu to open the dashboard, pause forwarding, resume forwarding, or exit the application.

## Permissions

The application requires Windows notification access to read incoming notifications.

Notification access is controlled by Windows and must be granted by the user.

## Development Status

**Work in Progress**

Core notification forwarding and system tray controls are implemented. Windows startup integration is still being tested.

## License

No license has been specified yet. All rights reserved unless otherwise stated.

---

Developed by [Priam98](https://github.com/Priam98).
