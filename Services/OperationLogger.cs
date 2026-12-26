using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using PrivacyManager.Models;

namespace PrivacyManager.Services;

public sealed class OperationLogger
{
    private readonly string _logDir;
    private readonly string _logFilePath;
    private readonly object _sync = new();

    public OperationLogger()
    {
        _logDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PrivacyManager",
            "Logs");
        Directory.CreateDirectory(_logDir);
        _logFilePath = Path.Combine(_logDir, "operations.jsonl");
    }

    public string LogDirectory => _logDir;

    public void LogInfo(string category, string message, string? detail = null) =>
        Write("info", category, message, detail);

    public void LogConfirmed(string category, string message, string? detail = null) =>
        Write("confirmed", category, message, detail);

    public void LogWarning(string category, string message, string? detail = null) =>
        Write("warning", category, message, detail);

    public void LogError(string category, string message, string? detail = null) =>
        Write("error", category, message, detail);

    public IReadOnlyList<OperationLogRecord> ReadRecent(int maxCount = 200)
    {
        var items = new List<OperationLogRecord>();
        lock (_sync)
        {
            if (!File.Exists(_logFilePath))
                return items;

            var lines = File.ReadAllLines(_logFilePath);
            for (var i = lines.Length - 1; i >= 0 && items.Count < maxCount; i--)
            {
                try
                {
                    var rec = JsonSerializer.Deserialize<OperationLogRecord>(lines[i]);
                    if (rec is not null)
                        items.Add(rec);
                }
                catch
                {
                    // Skip malformed line without throwing
                }
            }
        }
        return items;
    }

    private void Write(string level, string category, string message, string? detail)
    {
        var record = new OperationLogRecord(DateTimeOffset.UtcNow, level, category, message, detail);
        var line = JsonSerializer.Serialize(record) + Environment.NewLine;

        lock (_sync)
        {
            File.AppendAllText(_logFilePath, line);
        }
    }
}
