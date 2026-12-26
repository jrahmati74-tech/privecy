using System.Linq;
using System.Windows;
using System.Windows.Media;
using PrivacyManager.Models;
using PrivacyManager.Services;

namespace PrivacyManager;

public partial class MainWindow : Window
{
    private readonly WindowsPrivacyService _privacy;
    private readonly BackupService _backups;
    private readonly VpnKillSwitchCoordinator _vpn;
    private bool _isPersian = true;
    private bool _isDark;

    public MainWindow()
    {
        InitializeComponent();
        _privacy = new WindowsPrivacyService(App.Logger);
        _backups = new BackupService(_privacy, App.Logger);
        _vpn = new VpnKillSwitchCoordinator(App.Logger);

        ApplyLanguage();
        RefreshPrivacyStatuses();
        RefreshVpnStatus();
        RefreshLogs();
    }

    private void LanguageButton_Click(object sender, RoutedEventArgs e)
    {
        _isPersian = !_isPersian;
        ApplyLanguage();
    }

    private void ThemeButton_Click(object sender, RoutedEventArgs e)
    {
        _isDark = !_isDark;
        Resources["CanvasBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_isDark ? "#020617" : "#F8FAFC"));
        Resources["SurfaceBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_isDark ? "#0F172A" : "#FFFFFF"));
        Resources["BorderBrushSubtle"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_isDark ? "#1E293B" : "#E2E8F0"));
        Resources["TextPrimaryBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_isDark ? "#F1F5F9" : "#0F172A"));
        Resources["TextSecondaryBrush"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_isDark ? "#94A3B8" : "#475569"));
        ThemeButton.Content = _isDark ? (_isPersian ? "حالت روشن" : "Light Mode") : (_isPersian ? "حالت تاریک" : "Dark Mode");
    }

    private void ApplyLanguage()
    {
        FlowDirection = _isPersian ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        LanguageButton.Content = _isPersian ? "English" : "فارسی";
        TabPrivacy.Header = _isPersian ? "حریم خصوصی ویندوز" : "Windows Privacy";
        TabVpn.Header = _isPersian ? "VPN و نشت IP" : "VPN & IP Leak";
        TabLogs.Header = _isPersian ? "گزارش عملیات" : "Operation Logs";
        SubtitleText.Text = _isPersian
            ? "مدیریت محلی حریم خصوصی Windows 10 و 11 · بدون ارسال داده"
            : "Local Windows 10 & 11 privacy management · Zero telemetry";
    }

    private void RefreshPrivacyStatuses()
    {
        LocationStatusText.Text = _privacy.ReadPermission(PrivacyPermissionKind.Location).Value;
        CameraStatusText.Text = _privacy.ReadPermission(PrivacyPermissionKind.Camera).Value;
        MicStatusText.Text = _privacy.ReadPermission(PrivacyPermissionKind.Microphone).Value;
    }

    private void ConfirmAndToggle(PrivacyPermissionKind kind)
    {
        var current = _privacy.ReadPermission(kind);
        var nextAllow = !string.Equals(current.Value, "Allow", System.StringComparison.OrdinalIgnoreCase);
        var confirm = MessageBox.Show(
            $"Change {kind} permission from '{current.Value}' to '{(nextAllow ? "Allow" : "Deny")}'?\nA local backup will be created automatically first.",
            "Privacy Manager — Confirm Change",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (confirm != MessageBoxResult.Yes)
            return;

        _backups.CreateBackup($"Auto backup before {kind} change");
        _privacy.TrySetPermission(kind, nextAllow, nextAllow);
        RefreshPrivacyStatuses();
        RefreshLogs();
    }

    private void ToggleLocation_Click(object sender, RoutedEventArgs e) => ConfirmAndToggle(PrivacyPermissionKind.Location);
    private void ToggleCamera_Click(object sender, RoutedEventArgs e) => ConfirmAndToggle(PrivacyPermissionKind.Camera);
    private void ToggleMicrophone_Click(object sender, RoutedEventArgs e) => ConfirmAndToggle(PrivacyPermissionKind.Microphone);

    private void OpenLocationSettings_Click(object sender, RoutedEventArgs e) => _privacy.OpenOfficialSettingsPage(PrivacyPermissionKind.Location);
    private void OpenCameraSettings_Click(object sender, RoutedEventArgs e) => _privacy.OpenOfficialSettingsPage(PrivacyPermissionKind.Camera);
    private void OpenMicSettings_Click(object sender, RoutedEventArgs e) => _privacy.OpenOfficialSettingsPage(PrivacyPermissionKind.Microphone);

    private void CreateBackup_Click(object sender, RoutedEventArgs e)
    {
        _backups.CreateBackup("Manual snapshot");
        RefreshLogs();
    }

    private void RefreshVpnStatus()
    {
        var res = _vpn.InspectInstalledVpnClient();
        VpnSummaryText.Text = $"{res.ClientName} — {res.HonestStatusSummary} (Active: {res.ProtectionActive})";
        VpnAdminButton.IsEnabled = res.SupportLevel == VpnSupportLevel.SupportedOfficialClient;
    }

    private void RefreshVpn_Click(object sender, RoutedEventArgs e) => RefreshVpnStatus();

    private void VpnAdmin_Click(object sender, RoutedEventArgs e)
    {
        var res = MessageBox.Show(
            "This operation requests Windows Administrator confirmation (UAC) strictly on demand. Continue?",
            "Privacy Manager — UAC Confirmation",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (res == MessageBoxResult.Yes)
        {
            _vpn.RequestOnDemandElevation("--verify-official-vpn-admin");
            RefreshLogs();
        }
    }

    private void RefreshLogs()
    {
        LogsListBox.ItemsSource = App.Logger.ReadRecent(150)
            .Select(r => $"[{r.TimestampUtc:yyyy-MM-dd HH:mm:ss}] [{r.Level.ToUpperInvariant()}] ({r.Category}) {r.Message}");
    }

    private void RefreshLogs_Click(object sender, RoutedEventArgs e) => RefreshLogs();
}
