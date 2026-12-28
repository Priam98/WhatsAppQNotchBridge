
using System;
using System.Threading.Tasks;
using Windows.ApplicationModel;

namespace WhatsAppQNotchBridge.Services;

public sealed class StartupManager
{
    private const string TaskId =
        "WhatsAppQNotchStartup";

    public async Task<StartupTaskState> GetStateAsync()
    {
        var task = await StartupTask.GetAsync(TaskId);
        return task.State;
    }

    public async Task<StartupTaskState> EnableAsync()
    {
        var task = await StartupTask.GetAsync(TaskId);

        return await task.RequestEnableAsync();
    }

    public async Task DisableAsync()
    {
        var task = await StartupTask.GetAsync(TaskId);

        if (task.State == StartupTaskState.Enabled)
        {
            task.Disable();
        }
    }
}
