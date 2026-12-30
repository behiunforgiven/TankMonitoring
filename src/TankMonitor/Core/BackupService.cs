using System.IO;
using TankMonitor.Data;

namespace TankMonitor.Core;

/// <summary>Performs online daily SQLite backups with configurable retention rotation.</summary>
public static class BackupService
{
    public static string RunBackup(Db db, string backupDir, int retentionDays)
    {
        Directory.CreateDirectory(backupDir);
        var stamp = DateTime.Now.ToString("yyyy-MM-dd");
        var dest = Path.Combine(backupDir, $"tankmonitor-{stamp}.db");
        db.BackupTo(dest);

        if (retentionDays > 0)
        {
            var cutoff = DateTime.Now.AddDays(-retentionDays);
            foreach (var file in Directory.GetFiles(backupDir, "tankmonitor-*.db"))
            {
                try
                {
                    if (File.GetLastWriteTime(file) < cutoff)
                        File.Delete(file);
                }
                catch { /* ignore locked old backup files */ }
            }
        }
        return dest;
    }

    public static bool NeedsDailyBackup(string backupDir)
    {
        if (string.IsNullOrWhiteSpace(backupDir)) return false;
        var todayFile = Path.Combine(backupDir, $"tankmonitor-{DateTime.Now:yyyy-MM-dd}.db");
        return !File.Exists(todayFile);
    }
}
