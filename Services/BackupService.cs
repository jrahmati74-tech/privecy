using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using PrivacyManager.Models;

namespace PrivacyManager.Services;

public sealed class BackupService
{
    private readonly string _backupDir;
    private readonly WindowsPrivacyService _privacy;
    private readonly OperationLogger _logger;

    public BackupService(WindowsPrivacyService privacy, OperationLogger logger)
    {
        _privacy = privacy;
        _logger = logger;
        _backupDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PrivacyManager",
            "Backups");
        Directory.CreateDirectory(_backupDir);
    }

    public BackupFileModel CreateBackup(string label, string note = "")
    {
        var permissions = new Dictionary<string, PermissionBackupEntry>();
        foreach (PrivacyPermissionKind kind in Enum.GetValues(typeof(PrivacyPermissionKind)))
        {
            var snap = _privacy.ReadPermission(kind);
            permissions[kind.ToString()] = new PermissionBackupEntry(snap.Value, snap.DesktopAppsAllowed);
        }

        var model = new BackupFileModel(
            Id: Guid.NewGuid().ToString("N")[..12],
            Label: string.IsNullOrWhiteSpace(label) ? $"Backup {DateTime.Now:yyyy-MM-dd HH:mm}" : label.Trim(),
            Note: note.Trim(),
            CreatedAtUtc: DateTimeOffset.UtcNow,
            Permissions: permissions);

        var filePath = Path.Combine(_backupDir, $"{model.Id}.json");
        File.WriteAllText(filePath, JsonSerializer.Serialize(model, new JsonSerializerOptions { WriteIndented = true }));
        _logger.LogConfirmed("backup", $"Created backup snapshot '{model.Label}'", filePath);
        return model;
    }

    public IReadOnlyList<BackupFileModel> ListBackups()
    {
        var results = new List<BackupFileModel>();
        foreach (var file in Directory.GetFiles(_backupDir, "*.json"))
        {
            try
            {
                var item = JsonSerializer.Deserialize<BackupFileModel>(File.ReadAllText(file));
                if (item is not null)
                    results.Add(item);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("backup", $"Skipped invalid backup file {Path.GetFileName(file)}", ex.Message);
            }
        }
        return results.OrderByDescending(b => b.CreatedAtUtc).ToList();
    }

    public bool RestoreBackup(BackupFileModel backup)
    {
        var allOk = true;
        foreach (var (key, entry) in backup.Permissions)
        {
            if (Enum.TryParse<PrivacyPermissionKind>(key, ignoreCase: true, out var kind))
            {
                var allow = string.Equals(entry.Value, "Allow", StringComparison.OrdinalIgnoreCase);
                if (!_privacy.TrySetPermission(kind, allow, entry.DesktopAppsAllowed))
                    allOk = false;
            }
        }

        if (allOk)
            _logger.LogConfirmed("backup", $"Restored backup '{backup.Label}'");
        else
            _logger.LogWarning("backup", $"Backup '{backup.Label}' restored with partial errors");

        return allOk;
    }
}
