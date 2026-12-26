using System;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;
using PrivacyManager.Models;

namespace PrivacyManager.Services;

/// <summary>
/// Important boundary:
/// - Does NOT implement custom network traffic blocking or hidden firewall rules.
/// - Does NOT modify any VPN configuration without explicit user action.
/// - Defers strictly to the official Kill Switch inside supported VPN clients.
/// </summary>
public sealed class VpnKillSwitchCoordinator
{
    private readonly OperationLogger _logger;

    public VpnKillSwitchCoordinator(OperationLogger logger)
    {
        _logger = logger;
    }

    public bool IsCurrentProcessAdministrator()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    public VpnInspectionResult InspectInstalledVpnClient()
    {
        var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);

        if (File.Exists(Path.Combine(programFiles, "Proton", "VPN", "ProtonVPN.exe")))
        {
            return new VpnInspectionResult(
                ClientName: "Proton VPN",
                SupportLevel: VpnSupportLevel.SupportedOfficialClient,
                OfficialFeatureName: "Proton VPN Kill Switch",
                HonestStatusSummary: "Supported inside the official Proton VPN app. Protection is NOT reported active until you verify it there.",
                ProtectionActive: false,
                OfficialDocsUrl: "https://protonvpn.com/support/what-is-kill-switch/");
        }

        if (File.Exists(Path.Combine(programFiles, "Mullvad VPN", "Mullvad VPN.exe")))
        {
            return new VpnInspectionResult(
                ClientName: "Mullvad VPN",
                SupportLevel: VpnSupportLevel.SupportedOfficialClient,
                OfficialFeatureName: "Mullvad Lockdown Mode",
                HonestStatusSummary: "Supported inside the official Mullvad VPN app. Protection is NOT reported active until you verify it there.",
                ProtectionActive: false,
                OfficialDocsUrl: "https://mullvad.net/en/help/intro-to-kill-switch/");
        }

        if (File.Exists(Path.Combine(programFiles, "WireGuard", "wireguard.exe")))
        {
            return new VpnInspectionResult(
                ClientName: "WireGuard for Windows",
                SupportLevel: VpnSupportLevel.Unsupported,
                OfficialFeatureName: "Managed internally by official client",
                HonestStatusSummary: "Privacy Manager does not alter WireGuard settings or create custom traffic blocks. Status remains inactive.",
                ProtectionActive: false,
                OfficialDocsUrl: "https://www.wireguard.com/install/");
        }

        return new VpnInspectionResult(
            ClientName: "No supported VPN detected",
            SupportLevel: VpnSupportLevel.NotDetected,
            OfficialFeatureName: "Unavailable",
            HonestStatusSummary: "No VPN client with an official Kill Switch was detected. IP leak protection remains OFF.",
            ProtectionActive: false,
            OfficialDocsUrl: null);
    }

    /// <summary>
    /// Requests Windows Administrator confirmation (UAC) strictly on demand.
    /// Returns false if the user cancels UAC.
    /// </summary>
    public bool RequestOnDemandElevation(string argumentFlag)
    {
        var exePath = Environment.ProcessPath;
        if (string.IsNullOrEmpty(exePath))
            return false;

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = exePath,
                Arguments = argumentFlag,
                UseShellExecute = true,
                Verb = "runas"
            });
            _logger.LogConfirmed("vpn", "User approved on-demand Administrator (UAC) request.");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning("vpn", "Administrator (UAC) confirmation cancelled or failed.", ex.Message);
            return false;
        }
    }
}
