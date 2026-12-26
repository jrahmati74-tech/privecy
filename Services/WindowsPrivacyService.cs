using System;
using System.Diagnostics;
using Microsoft.Win32;
using PrivacyManager.Models;

namespace PrivacyManager.Services;

public sealed class WindowsPrivacyService
{
    private readonly OperationLogger _logger;

    public WindowsPrivacyService(OperationLogger logger)
    {
        _logger = logger;
    }

    private static (string SubKey, string SettingsUri) GetOfficialTargets(PrivacyPermissionKind kind) => kind switch
    {
        PrivacyPermissionKind.Location => (
            @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\location",
            "ms-settings:privacy-location"),
        PrivacyPermissionKind.Camera => (
            @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\webcam",
            "ms-settings:privacy-webcam"),
        PrivacyPermissionKind.Microphone => (
            @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\microphone",
            "ms-settings:privacy-microphone"),
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    public PermissionSnapshot ReadPermission(PrivacyPermissionKind kind)
    {
        var (subKey, uri) = GetOfficialTargets(kind);
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(subKey, writable: false);
            var value = key?.GetValue("Value")?.ToString() ?? "Unknown";

            using var desktopKey = Registry.CurrentUser.OpenSubKey($@"{subKey}\NonPackaged", writable: false);
            var desktopValue = desktopKey?.GetValue("Value")?.ToString();
            var desktopAllowed = !string.Equals(desktopValue, "Deny", StringComparison.OrdinalIgnoreCase);

            return new PermissionSnapshot(kind, value, desktopAllowed, $@"HKCU\{subKey}", uri, key is not null);
        }
        catch (Exception ex)
        {
            _logger.LogError("privacy", $"Failed reading {kind} permission", ex.Message);
            return new PermissionSnapshot(kind, "Unknown", false, $@"HKCU\{subKey}", uri, false, ex.Message);
        }
    }

    /// <summary>
    /// Call ONLY after explicit user confirmation in the UI.
    /// Never deletes personal files.
    /// </summary>
    public bool TrySetPermission(PrivacyPermissionKind kind, bool allow, bool desktopAppsAllowed)
    {
        var (subKey, _) = GetOfficialTargets(kind);
        var targetValue = allow ? "Allow" : "Deny";
        var desktopTarget = desktopAppsAllowed ? "Allow" : "Deny";

        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(subKey, writable: true);
            key.SetValue("Value", targetValue, RegistryValueKind.String);

            using var desktopKey = Registry.CurrentUser.CreateSubKey($@"{subKey}\NonPackaged", writable: true);
            desktopKey.SetValue("Value", desktopTarget, RegistryValueKind.String);

            _logger.LogConfirmed("privacy", $"Updated {kind} permission to {targetValue} (NonPackaged={desktopTarget})");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError("privacy", $"Failed updating {kind} permission", ex.Message);
            return false;
        }
    }

    public void OpenOfficialSettingsPage(PrivacyPermissionKind kind)
    {
        var (_, uri) = GetOfficialTargets(kind);
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = uri,
                UseShellExecute = true
            });
            _logger.LogInfo("privacy", $"Opened official Windows Settings page: {uri}");
        }
        catch (Exception ex)
        {
            _logger.LogError("privacy", $"Could not open {uri}", ex.Message);
        }
    }
}
