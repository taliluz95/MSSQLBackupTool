namespace MSSQLBackupTool.Models;

public class DatabaseItem
{
    public string Name { get; set; } = string.Empty;
    public double SizeMb { get; set; }
    public DateTime? LastBackup { get; set; }
    public string Status { get; set; } = "Idle";
}
