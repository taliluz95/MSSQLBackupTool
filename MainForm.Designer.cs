namespace MSSQLBackupTool;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private GroupBox grpConnection = null!;
    private Label lblServer = null!;
    private TextBox txtServer = null!;
    private CheckBox chkWindowsAuth = null!;
    private Label lblUsername = null!;
    private TextBox txtUsername = null!;
    private Label lblPassword = null!;
    private TextBox txtPassword = null!;
    private Button btnFetchDatabases = null!;
    private Button btnSaveSettings = null!;

    private GroupBox grpDatabases = null!;
    private ListView listViewDatabases = null!;
    private ColumnHeader colDbName = null!;
    private ColumnHeader colSizeMb = null!;
    private ColumnHeader colLastBackup = null!;
    private ColumnHeader colStatus = null!;
    private Button btnSelectAll = null!;
    private Button btnSelectNone = null!;

    private GroupBox grpBackupOptions = null!;
    private Label lblBackupFolder = null!;
    private TextBox txtBackupFolder = null!;
    private Button btnBrowseFolder = null!;
    private Button btnOpenDirectory = null!;
    private CheckBox chkCompressZip = null!;
    private CheckBox chkDeleteAfterZip = null!;
    private CheckBox chkOpenFolderOnCompletion = null!;

    private GroupBox grpSchedule = null!;
    private Label lblInterval = null!;
    private NumericUpDown numMinutes = null!;
    private Button btnStartTimer = null!;
    private Button btnStopTimer = null!;
    private Label lblTimerStatus = null!;
    private Label lblNextBackupCountdown = null!;
    private Button btnBackupNow = null!;

    private GroupBox grpLog = null!;
    private TextBox txtLog = null!;
    private LinkLabel lnkClearLog = null!;

    private System.Windows.Forms.Timer backupTimer = null!;
    private System.Windows.Forms.Timer countdownTimer = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        grpConnection = new GroupBox();
        lblServer = new Label();
        txtServer = new TextBox();
        chkWindowsAuth = new CheckBox();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        btnFetchDatabases = new Button();
        btnSaveSettings = new Button();

        grpDatabases = new GroupBox();
        listViewDatabases = new ListView();
        colDbName = new ColumnHeader();
        colSizeMb = new ColumnHeader();
        colLastBackup = new ColumnHeader();
        colStatus = new ColumnHeader();
        btnSelectAll = new Button();
        btnSelectNone = new Button();

        grpBackupOptions = new GroupBox();
        lblBackupFolder = new Label();
        txtBackupFolder = new TextBox();
        btnBrowseFolder = new Button();
        btnOpenDirectory = new Button();
        chkCompressZip = new CheckBox();
        chkDeleteAfterZip = new CheckBox();
        chkOpenFolderOnCompletion = new CheckBox();

        grpSchedule = new GroupBox();
        lblInterval = new Label();
        numMinutes = new NumericUpDown();
        btnStartTimer = new Button();
        btnStopTimer = new Button();
        lblTimerStatus = new Label();
        lblNextBackupCountdown = new Label();
        btnBackupNow = new Button();

        grpLog = new GroupBox();
        txtLog = new TextBox();
        lnkClearLog = new LinkLabel();

        backupTimer = new System.Windows.Forms.Timer(components);
        countdownTimer = new System.Windows.Forms.Timer(components);

        SuspendLayout();

        // grpConnection
        grpConnection.Text = "SQL Server Connection";
        grpConnection.Location = new Point(12, 12);
        grpConnection.Size = new Size(960, 90);

        lblServer.Text = "Server:";
        lblServer.Location = new Point(15, 28);
        lblServer.AutoSize = true;

        txtServer.Location = new Point(70, 25);
        txtServer.Size = new Size(200, 23);
        txtServer.Text = @"localhost\SQLEXPRESS";

        chkWindowsAuth.Text = "Windows Auth";
        chkWindowsAuth.Location = new Point(290, 26);
        chkWindowsAuth.AutoSize = true;
        chkWindowsAuth.Checked = true;
        chkWindowsAuth.CheckedChanged += ChkWindowsAuth_CheckedChanged;

        lblUsername.Text = "User:";
        lblUsername.Location = new Point(420, 28);
        lblUsername.AutoSize = true;

        txtUsername.Location = new Point(460, 25);
        txtUsername.Size = new Size(120, 23);
        txtUsername.Enabled = false;

        lblPassword.Text = "Password:";
        lblPassword.Location = new Point(600, 28);
        lblPassword.AutoSize = true;

        txtPassword.Location = new Point(665, 25);
        txtPassword.Size = new Size(120, 23);
        txtPassword.PasswordChar = '*';
        txtPassword.Enabled = false;

        btnFetchDatabases.Text = "Fetch Databases";
        btnFetchDatabases.Location = new Point(800, 24);
        btnFetchDatabases.Size = new Size(140, 27);
        btnFetchDatabases.Click += BtnFetchDatabases_Click;

        btnSaveSettings.Text = "Save Settings";
        btnSaveSettings.Location = new Point(800, 56);
        btnSaveSettings.Size = new Size(140, 27);
        btnSaveSettings.Click += BtnSaveSettings_Click;

        grpConnection.Controls.AddRange(new Control[]
        {
            lblServer, txtServer, chkWindowsAuth, lblUsername, txtUsername,
            lblPassword, txtPassword, btnFetchDatabases, btnSaveSettings
        });

        // grpDatabases
        grpDatabases.Text = "Databases";
        grpDatabases.Location = new Point(12, 110);
        grpDatabases.Size = new Size(960, 300);

        listViewDatabases.Location = new Point(15, 25);
        listViewDatabases.Size = new Size(930, 230);
        listViewDatabases.View = View.Details;
        listViewDatabases.CheckBoxes = true;
        listViewDatabases.FullRowSelect = true;
        listViewDatabases.GridLines = true;

        colDbName.Text = "Database Name";
        colDbName.Width = 350;
        colSizeMb.Text = "Size (MB)";
        colSizeMb.Width = 150;
        colLastBackup.Text = "Last Backup";
        colLastBackup.Width = 200;
        colStatus.Text = "Status";
        colStatus.Width = 220;
        listViewDatabases.Columns.AddRange(new ColumnHeader[] { colDbName, colSizeMb, colLastBackup, colStatus });

        btnSelectAll.Text = "Select All";
        btnSelectAll.Location = new Point(15, 262);
        btnSelectAll.Size = new Size(100, 27);
        btnSelectAll.Click += BtnSelectAll_Click;

        btnSelectNone.Text = "Select None";
        btnSelectNone.Location = new Point(125, 262);
        btnSelectNone.Size = new Size(100, 27);
        btnSelectNone.Click += BtnSelectNone_Click;

        grpDatabases.Controls.AddRange(new Control[] { listViewDatabases, btnSelectAll, btnSelectNone });

        // grpBackupOptions
        grpBackupOptions.Text = "Backup Options";
        grpBackupOptions.Location = new Point(12, 420);
        grpBackupOptions.Size = new Size(960, 150);

        lblBackupFolder.Text = "Backup Folder:";
        lblBackupFolder.Location = new Point(15, 28);
        lblBackupFolder.AutoSize = true;

        txtBackupFolder.Location = new Point(120, 25);
        txtBackupFolder.Size = new Size(500, 23);
        txtBackupFolder.Text = @"C:\SqlBackups";

        btnBrowseFolder.Text = "Browse...";
        btnBrowseFolder.Location = new Point(630, 24);
        btnBrowseFolder.Size = new Size(90, 27);
        btnBrowseFolder.Click += BtnBrowseFolder_Click;

        btnOpenDirectory.Text = "Open Directory";
        btnOpenDirectory.Location = new Point(730, 24);
        btnOpenDirectory.Size = new Size(120, 27);
        btnOpenDirectory.Click += BtnOpenDirectory_Click;

        chkCompressZip.Text = "Compress the backup folder into .zip after all backups finish";
        chkCompressZip.Location = new Point(15, 60);
        chkCompressZip.AutoSize = true;
        chkCompressZip.CheckedChanged += ChkCompressZip_CheckedChanged;

        chkDeleteAfterZip.Text = "Delete original .bak files after successful compression";
        chkDeleteAfterZip.Location = new Point(15, 90);
        chkDeleteAfterZip.AutoSize = true;
        chkDeleteAfterZip.Enabled = false;

        chkOpenFolderOnCompletion.Text = "Open backup folder upon completion";
        chkOpenFolderOnCompletion.Location = new Point(15, 118);
        chkOpenFolderOnCompletion.AutoSize = true;

        grpBackupOptions.Controls.AddRange(new Control[]
        {
            lblBackupFolder, txtBackupFolder, btnBrowseFolder, btnOpenDirectory,
            chkCompressZip, chkDeleteAfterZip, chkOpenFolderOnCompletion
        });

        // grpSchedule
        grpSchedule.Text = "Schedule";
        grpSchedule.Location = new Point(12, 580);
        grpSchedule.Size = new Size(960, 105);

        lblInterval.Text = "Run every (minutes):";
        lblInterval.Location = new Point(15, 30);
        lblInterval.AutoSize = true;

        numMinutes.Location = new Point(160, 27);
        numMinutes.Size = new Size(80, 23);
        numMinutes.Minimum = 1;
        numMinutes.Maximum = 1440;
        numMinutes.Value = 60;

        btnStartTimer.Text = "Start Auto-Backup";
        btnStartTimer.Location = new Point(260, 26);
        btnStartTimer.Size = new Size(150, 27);
        btnStartTimer.Click += BtnStartTimer_Click;

        btnStopTimer.Text = "Stop Auto-Backup";
        btnStopTimer.Location = new Point(420, 26);
        btnStopTimer.Size = new Size(150, 27);
        btnStopTimer.Enabled = false;
        btnStopTimer.Click += BtnStopTimer_Click;

        lblTimerStatus.Text = "Auto-backup: stopped";
        lblTimerStatus.Location = new Point(15, 62);
        lblTimerStatus.AutoSize = true;

        lblNextBackupCountdown.Text = "";
        lblNextBackupCountdown.Location = new Point(590, 30);
        lblNextBackupCountdown.AutoSize = true;
        lblNextBackupCountdown.Font = new Font(lblNextBackupCountdown.Font, FontStyle.Bold);

        btnBackupNow.Text = "Backup Selected Now";
        btnBackupNow.Location = new Point(790, 26);
        btnBackupNow.Size = new Size(150, 27);
        btnBackupNow.Click += BtnBackupNow_Click;

        grpSchedule.Controls.AddRange(new Control[]
        {
            lblInterval, numMinutes, btnStartTimer, btnStopTimer, lblTimerStatus, lblNextBackupCountdown, btnBackupNow
        });

        backupTimer.Interval = 60 * 60 * 1000;
        backupTimer.Tick += BackupTimer_Tick;

        countdownTimer.Interval = 1000;
        countdownTimer.Tick += CountdownTimer_Tick;

        // grpLog
        grpLog.Text = "Log";
        grpLog.Location = new Point(12, 695);
        grpLog.Size = new Size(960, 280);

        txtLog.Location = new Point(15, 46);
        txtLog.Size = new Size(930, 220);
        txtLog.Multiline = true;
        txtLog.ScrollBars = ScrollBars.Vertical;
        txtLog.ReadOnly = true;
        txtLog.Font = new Font("Consolas", 8.5f);

        lnkClearLog.Text = "Clear Log";
        lnkClearLog.Location = new Point(880, 22);
        lnkClearLog.AutoSize = true;
        lnkClearLog.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lnkClearLog.LinkColor = Color.Blue;
        lnkClearLog.LinkClicked += LnkClearLog_LinkClicked;

        grpLog.Controls.Add(txtLog);
        grpLog.Controls.Add(lnkClearLog);

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 986);
        Controls.Add(grpConnection);
        Controls.Add(grpDatabases);
        Controls.Add(grpBackupOptions);
        Controls.Add(grpSchedule);
        Controls.Add(grpLog);
        MinimumSize = new Size(1000, 1025);
        Text = "SQL Server Backup Tool";
        FormClosing += MainForm_FormClosing;
        ResumeLayout(false);
    }
}
