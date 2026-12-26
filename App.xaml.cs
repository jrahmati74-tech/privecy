using System;
using System.Linq;
using System.Windows;
using PrivacyManager.Services;

namespace PrivacyManager;

public partial class App : Application
{
    public static OperationLogger Logger { get; } = new OperationLogger();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += (_, args) =>
        {
            Logger.LogError("system", "Unhandled UI exception", args.Exception.Message);
            MessageBox.Show(
                $"An unexpected error occurred and was recorded in the local log.\n\n{args.Exception.Message}",
                "Privacy Manager",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            args.Handled = true;
        };

        // Optional elevated confirmation helper flag (only triggered by explicit user click)
        if (e.Args.Contains("--verify-official-vpn-admin", StringComparer.OrdinalIgnoreCase))
        {
            Logger.LogConfirmed("vpn", "Administrator confirmation step verified by Windows UAC.");
        }
        else
        {
            Logger.LogInfo("system", "Privacy Manager started (standard user mode, local-only).");
        }
    }
}
