using System;
using System.Collections.Generic;

namespace PrivacyManager.Models;

public enum PrivacyPermissionKind
{
    Location,
    Camera,
    Microphone
}

public sealed record PermissionSnapshot(
    PrivacyPermissionKind Kind,
    string Value,
    bool DesktopAppsAllowed,
    string RegistryPath,
    string SettingsUri,
    bool IsReadable,
    string? ErrorMessage = null);

public sealed record BackupFileModel(
    string Id,
    string Label,
    string Note,
    DateTimeOffset CreatedAtUtc,
    Dictionary<string, PermissionBackupEntry> Permissions);

public sealed record PermissionBackupEntry(
    string Value,
    bool DesktopAppsAllowed);

public enum VpnSupportLevel
{
    NotDetected,
    Unsupported,
    SupportedOfficialClient
}

public sealed record VpnInspectionResult(
    string ClientName,
    VpnSupportLevel SupportLevel,
    string OfficialFeatureName,
    string HonestStatusSummary,
    bool ProtectionActive,
    string? OfficialDocsUrl);

public sealed record OperationLogRecord(
    DateTimeOffset TimestampUtc,
    string Level,
    string Category,
    string Message,
    string? Detail);
