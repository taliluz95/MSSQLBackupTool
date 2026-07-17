using System.Diagnostics;
using MSSQLBackupTool.Models;
using MSSQLBackupTool.Services;

namespace MSSQLBackupTool;

public partial class MainForm : Form
{
    private readonly Dictionary<string, DatabaseItem> _databases = new(StringComparer.OrdinalIgnoreCase);
    private readonly SettingsService _settingsService = new();
    private bool _backupInProgress;
    private DateTime? _nextBackupAt;
    private bool _isLoadingSettings;

    public MainForm()
    {
        InitializeComponent();
        LoadSettingsIntoUi();
        WireAutoSaveEvents();
    }

    private void LoadSettingsIntoUi()
    {
        _isLoadingSettings = true;
        try
        {
            var settings = _settingsService.Load();

            txtServer.Text = settings.Server;
            chkWindowsAuth.Checked = settings.WindowsAuth;
            txtUsername.Text = settings.Username;
            txtBackupFolder.Text = settings.BackupFolder;
            chkCompressZip.Checked = settings.CompressZip;
            chkDeleteAfterZip.Checked = settings.CompressZip && settings.DeleteAfterZip;
            chkOpenFolderOnCompletion.Checked = settings.OpenFolderOnCompletion;
            numMinutes.Value = Math.Clamp(settings.IntervalMinutes, (int)numMinutes.Minimum, (int)numMinutes.Maximum);
        }
        finally
        {
            _isLoadingSettings = false;
        }
    }

    private void WireAutoSaveEvents()
    {
        // Saved automatically on every interaction — the password field is
        // deliberately excluded (never persisted to disk).
        txtServer.TextChanged += (_, _) => SaveCurrentSettings();
        chkWindowsAuth.CheckedChanged += (_, _) => SaveCurrentSettings();
        txtUsername.TextChanged += (_, _) => SaveCurrentSettings();
        txtBackupFolder.TextChanged += (_, _) => SaveCurrentSettings();
        chkCompressZip.CheckedChanged += (_, _) => SaveCurrentSettings();
        chkDeleteAfterZip.CheckedChanged += (_, _) => SaveCurrentSettings();
        chkOpenFolderOnCompletion.CheckedChanged += (_, _) => SaveCurrentSettings();
        numMinutes.ValueChanged += (_, _) => SaveCurrentSettings();
    }

    private void SaveCurrentSettings()
    {
        if (_isLoadingSettings) return; // don't resave while we're still populating the UI from disk

        var settings = new AppSettings
        {
            Server = txtServer.Text.Trim(),
            WindowsAuth = chkWindowsAuth.Checked,
            Username = txtUsername.Text.Trim(),
            BackupFolder = txtBackupFolder.Text.Trim(),
            CompressZip = chkCompressZip.Checked,
            DeleteAfterZip = chkDeleteAfterZip.Checked,
            OpenFolderOnCompletion = chkOpenFolderOnCompletion.Checked,
            IntervalMinutes = (int)numMinutes.Value
        };

        _settingsService.Save(settings);
    }

    private void ChkWindowsAuth_CheckedChanged(object? sender, EventArgs e)
    {
        bool sqlAuth = !chkWindowsAuth.Checked;
        txtUsername.Enabled = sqlAuth;
        txtPassword.Enabled = sqlAuth;
    }

    private void ChkCompressZip_CheckedChanged(object? sender, EventArgs e)
    {
        bool enabled = chkCompressZip.Checked;
        chkDeleteAfterZip.Enabled = enabled;
        if (!enabled) chkDeleteAfterZip.Checked = false;
    }

    private void BtnBrowseFolder_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog { SelectedPath = txtBackupFolder.Text };
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            txtBackupFolder.Text = dlg.SelectedPath;
        }
    }

    private void BtnOpenDirectory_Click(object? sender, EventArgs e)
    {
        var path = txtBackupFolder.Text.Trim();

        if (string.IsNullOrWhiteSpace(path))
        {
            MessageBox.Show("Please specify a backup folder first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Directory.CreateDirectory(path); // create if it doesn't exist yet, so there's something to open
            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            Log($"ERROR opening directory: {ex.Message}");
            MessageBox.Show($"Could not open directory:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnSelectAll_Click(object? sender, EventArgs e)
    {
        foreach (ListViewItem item in listViewDatabases.Items) item.Checked = true;
    }

    private void BtnSelectNone_Click(object? sender, EventArgs e)
    {
        foreach (ListViewItem item in listViewDatabases.Items) item.Checked = false;
    }

    private SqlConnectionSettings GetConnectionSettings() => new()
    {
        Server = txtServer.Text.Trim(),
        WindowsAuth = chkWindowsAuth.Checked,
        Username = txtUsername.Text.Trim(),
        Password = txtPassword.Text
    };

    private async void BtnFetchDatabases_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtServer.Text))
        {
            MessageBox.Show("Please enter a server name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnFetchDatabases.Enabled = false;
        Log("Connecting and fetching databases...");

        try
        {
            var service = new SqlBackupService(GetConnectionSettings());
            var dbs = await service.GetDatabasesAsync();

            _databases.Clear();
            listViewDatabases.Items.Clear();

            foreach (var db in dbs)
            {
                _databases[db.Name] = db;
                AddOrUpdateListViewItem(db);
            }

            Log($"Fetched {dbs.Count} database(s).");
        }
        catch (Exception ex)
        {
            Log($"ERROR fetching databases: {ex.Message}");
            MessageBox.Show($"Failed to fetch databases:\n{ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnFetchDatabases.Enabled = true;
        }
    }

    private void AddOrUpdateListViewItem(DatabaseItem db)
    {
        var existing = listViewDatabases.Items.Cast<ListViewItem>().FirstOrDefault(i => i.Text == db.Name);
        if (existing == null)
        {
            var item = new ListViewItem(db.Name);
            item.SubItems.Add(db.SizeMb.ToString("N1"));
            item.SubItems.Add(db.LastBackup?.ToString("yyyy-MM-dd HH:mm") ?? "Never");
            item.SubItems.Add(db.Status);
            listViewDatabases.Items.Add(item);
        }
        else
        {
            existing.SubItems[1].Text = db.SizeMb.ToString("N1");
            existing.SubItems[2].Text = db.LastBackup?.ToString("yyyy-MM-dd HH:mm") ?? "Never";
            existing.SubItems[3].Text = db.Status;
        }
    }

    private void SetDbStatus(string dbName, string status)
    {
        if (_databases.TryGetValue(dbName, out var db))
        {
            db.Status = status;
        }

        var item = listViewDatabases.Items.Cast<ListViewItem>().FirstOrDefault(i => i.Text == dbName);
        if (item != null)
        {
            item.SubItems[3].Text = status;
        }
    }

    private void BtnStartTimer_Click(object? sender, EventArgs e)
    {
        backupTimer.Interval = (int)numMinutes.Value * 60 * 1000;
        backupTimer.Start();
        countdownTimer.Start();
        _nextBackupAt = DateTime.Now.AddMinutes((double)numMinutes.Value);

        btnStartTimer.Enabled = false;
        btnStopTimer.Enabled = true;
        numMinutes.Enabled = false;
        lblTimerStatus.Text = $"Auto-backup: running every {numMinutes.Value} min";
        UpdateCountdownLabel();
        Log($"Auto-backup started, interval = {numMinutes.Value} minute(s).");
    }

    private void BtnStopTimer_Click(object? sender, EventArgs e)
    {
        backupTimer.Stop();
        countdownTimer.Stop();
        _nextBackupAt = null;

        btnStartTimer.Enabled = true;
        btnStopTimer.Enabled = false;
        numMinutes.Enabled = true;
        lblTimerStatus.Text = "Auto-backup: stopped";
        lblNextBackupCountdown.Text = "";
        Log("Auto-backup stopped.");
    }

    private void CountdownTimer_Tick(object? sender, EventArgs e)
    {
        UpdateCountdownLabel();
    }

    private void UpdateCountdownLabel()
    {
        if (_nextBackupAt == null)
        {
            lblNextBackupCountdown.Text = "";
            return;
        }

        var remaining = _nextBackupAt.Value - DateTime.Now;
        if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;

        lblNextBackupCountdown.Text = remaining.Hours > 0
            ? $"Next backup in: {(int)remaining.TotalHours:D2}:{remaining.Minutes:D2}:{remaining.Seconds:D2}"
            : $"Next backup in: {remaining.Minutes:D2}:{remaining.Seconds:D2}";
    }

    private async void BackupTimer_Tick(object? sender, EventArgs e)
    {
        _nextBackupAt = DateTime.Now.AddMinutes((double)numMinutes.Value);
        Log("Scheduled backup triggered.");
        await RunBackupForCheckedItemsAsync();
    }

    private async void BtnBackupNow_Click(object? sender, EventArgs e)
    {
        await RunBackupForCheckedItemsAsync();
    }

    private async Task RunBackupForCheckedItemsAsync()
    {
        if (_backupInProgress)
        {
            Log("Backup already in progress, skipping this trigger.");
            return;
        }

        var checkedDbs = listViewDatabases.Items.Cast<ListViewItem>()
            .Where(i => i.Checked)
            .Select(i => i.Text)
            .ToList();

        if (checkedDbs.Count == 0)
        {
            Log("No databases selected. Nothing to back up.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtBackupFolder.Text))
        {
            MessageBox.Show("Please specify a backup folder.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _backupInProgress = true;
        btnBackupNow.Enabled = false;
        IProgress<string> progress = new Progress<string>(Log);

        // Each run gets its own timestamped subfolder, e.g. C:\SqlBackups\Backup_20260717_143000
        string runTimestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string runFolder = Path.Combine(txtBackupFolder.Text, $"Backup_{runTimestamp}");

        try
        {
            Directory.CreateDirectory(runFolder);
            Log($"Backing up {checkedDbs.Count} database(s) into '{runFolder}'...");

            foreach (var dbName in checkedDbs)
            {
                SetDbStatus(dbName, "Queued");
            }

            var sqlService = new SqlBackupService(GetConnectionSettings());

            bool allSucceeded = true;
            foreach (var dbName in checkedDbs)
            {
                bool ok = await BackupSingleDatabaseAsync(dbName, runFolder, sqlService, progress);
                allSucceeded &= ok;
            }

            if (!Directory.EnumerateFileSystemEntries(runFolder).Any())
            {
                Log("No backup files were produced; skipping compression.");
                return;
            }

            if (chkCompressZip.Checked)
            {
                string zipPath = runFolder + ".zip";
                var compressionService = new CompressionService();

                progress.Report($"Compressing backup folder '{Path.GetFileName(runFolder)}'...");
                var result = await compressionService.CompressDirectoryToZipAsync(runFolder, zipPath, progress);

                if (result.Success)
                {
                    Log($"Backup folder compressed to: {zipPath}");

                    if (chkDeleteAfterZip.Checked)
                    {
                        try
                        {
                            Directory.Delete(runFolder, recursive: true);
                            Log("Deleted original backup folder after successful compression.");
                        }
                        catch (Exception delEx)
                        {
                            Log($"WARNING: could not delete original backup folder: {delEx.Message}");
                        }
                    }
                }
                else
                {
                    Log($"Compression FAILED, original backup files retained: {result.Message}");
                }
            }

            Log(allSucceeded ? "All backups completed successfully." : "Backup run finished with one or more errors — check the log above.");

            if (chkOpenFolderOnCompletion.Checked)
            {
                OpenFolderInExplorer(txtBackupFolder.Text.Trim());
            }
        }
        finally
        {
            _backupInProgress = false;
            btnBackupNow.Enabled = true;
        }
    }

    private void OpenFolderInExplorer(string path)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            Directory.CreateDirectory(path);
            Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Log($"WARNING: could not open backup folder: {ex.Message}");
        }
    }

    /// <summary>
    /// Backs up a single database into the given run folder. Returns true on success.
    /// </summary>
    private async Task<bool> BackupSingleDatabaseAsync(
        string dbName,
        string runFolder,
        SqlBackupService sqlService,
        IProgress<string> progress)
    {
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string bakFileName = $"{dbName}_{timestamp}.bak";
        string bakPath = Path.Combine(runFolder, bakFileName);

        try
        {
            SetDbStatus(dbName, "Backing up...");
            await sqlService.BackupDatabaseAsync(dbName, bakPath, progress);
            SetDbStatus(dbName, "Backup done");

            if (_databases.TryGetValue(dbName, out var db))
            {
                db.LastBackup = DateTime.Now;
                AddOrUpdateListViewItem(db);
            }

            return true;
        }
        catch (Exception ex)
        {
            SetDbStatus(dbName, "FAILED");
            progress.Report($"[{dbName}] ERROR: {ex.Message}");
            return false;
        }
    }

    private void LnkClearLog_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        txtLog.Clear();
    }

    private void BtnSaveSettings_Click(object? sender, EventArgs e)
    {
        SaveCurrentSettings();
        Log("Settings saved.");
    }

    private void Log(string message)
    {
        // Prefer the "%" symbol over the word "percent" in everything we log,
        // including messages relayed verbatim from SQL Server's BACKUP STATS output.
        message = message.Replace("percent", "%", StringComparison.OrdinalIgnoreCase);

        void DoLog()
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }

        if (txtLog.InvokeRequired)
        {
            txtLog.Invoke(DoLog);
        }
        else
        {
            DoLog();
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_backupInProgress)
        {
            var result = MessageBox.Show(
                "A backup is currently in progress. Are you sure you want to exit?",
                "Backup in progress",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
