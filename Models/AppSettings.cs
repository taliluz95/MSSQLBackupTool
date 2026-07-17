namespace MSSQLBackupTool.Models;

/// <summary>
/// User-configurable settings that get persisted to disk so the form
/// re-populates itself the next time the app is launched.
///
/// Note: the SQL password is intentionally NOT persisted here — storing it in
/// plain text on disk is a bad default. Everything else the user fills in is saved.
/// </summary>
public class AppSettings
{
    public string Server { get; set; } = @"localhost\SQLEXPRESS";
    public bool WindowsAuth { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string BackupFolder { get; set; } = @"C:\SqlBackups";
    public bool CompressZip { get; set; }
    public bool DeleteAfterZip { get; set; }
    public bool OpenFolderOnCompletion { get; set; }
    public int IntervalMinutes { get; set; } = 60;
}
