// ----------------------------------------------------------------------------
// Файл: MainWindow.Designer.cs  (DESIGNER-FRIENDLY + View Light/Dark)
// Цель: чтобы Visual Studio WinForms Designer открывался и макет был как на скрине.
// ВАЖНО: В InitializeComponent нет циклов, нет helper-методов, нет var.
// ----------------------------------------------------------------------------

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PrecisionPressureController.UI.Main
{
    partial class MainWindow
    {
        private IContainer components = null;

        // =========================
        // ROOT
        // =========================
        private TableLayoutPanel rootLayout;

        // =========================
        // MENU
        // =========================
        private MenuStrip menuMain;
        private ToolStripMenuItem menuFile;
        private ToolStripMenuItem menuFileNewSession;
        private ToolStripMenuItem menuFileOpenSession;
        private ToolStripSeparator menuFileSeparator1;
        private ToolStripMenuItem menuFileSaveSession;
        private ToolStripMenuItem menuFileSaveSessionAs;
        private ToolStripSeparator menuFileSeparator2;
        private ToolStripMenuItem menuFileExport;
        private ToolStripMenuItem menuFileExportTable;
        private ToolStripMenuItem menuFileExportGraphImage;
        private ToolStripSeparator menuFileSeparator3;
        private ToolStripMenuItem menuFileRecentSessions;
        private ToolStripMenuItem menuFileRecentSessionsItem1;
        private ToolStripMenuItem menuFileRecentSessionsItem2;
        private ToolStripMenuItem menuFileRecentSessionsItem3;
        private ToolStripSeparator menuFileRecentSessionsSeparator;
        private ToolStripMenuItem menuFileRecentSessionsClearList;
        private ToolStripSeparator menuFileSeparator4;
        private ToolStripMenuItem menuFileSessionConfiguration;
        private ToolStripSeparator menuFileSeparator5;
        private ToolStripMenuItem menuFileExit;
        private ToolStripMenuItem menuSettings;
        private ToolStripMenuItem menuSettingsPreferences;
        private ToolStripMenuItem menuDevice;
        private ToolStripMenuItem menuDeviceConnect;
        private ToolStripMenuItem menuDeviceQuickConnect;
        private ToolStripMenuItem menuDeviceDisconnect;
        private ToolStripSeparator menuDeviceSeparator1;
        private ToolStripMenuItem menuDeviceInfo;
        private ToolStripMenuItem menuView;
        private ToolStripMenuItem menuViewThemeToggle;
        private ToolStripMenuItem menuHelp;
        private ToolStripMenuItem menuHelpAboutDACTools;
        private ToolStripSeparator menuHelpSeparator1;
        private ToolStripMenuItem menuHelpAboutAlicat;
        private ToolStripLabel toolStripVersion;

        // =========================
        // STATUS BAR
        // =========================
        private Panel panelStatusBar;
        private TableLayoutPanel statusLayout;
        private FlowLayoutPanel statusConnPanel;
        private Label lblStatusDot;
        private Label lblConnectionStatus;
        private FlowLayoutPanel statusCenterPanel;
        private Label lblBaudRate;
        private Label lblStatusSeparator;
        private Label lblLastUpdate;
        private PictureBox picLogo;

        // =========================
        // TOOLBAR
        // =========================
        private Panel panelToolbar;
        private FlowLayoutPanel toolbarFlow;
        private Label lblToolbarControl;
        private Button btnPause;
        private Button btnPurge;
        private Button btnTare;
        private Label lblToolbarWindows;
        private Button btnGraph;
        private Button btnTable;
        private Button btnTerminal;

        // =========================
        // CONTENT
        // =========================
        private TableLayoutPanel layoutContent;

        // Pressure cards
        private GroupBox cardCurrent;
        private Label lblCurrentValue;
        private Label lblCurrentUnit;
        private Panel panelCurrentRate;
        private FlowLayoutPanel flowCurrentRate;
        private Label lblCurrentRateLabel;
        private Label lblCurrentRate;

        private GroupBox cardTarget;
        private Label lblTargetValue;
        private Label lblTargetUnit;
        private Panel panelTargetStatus;
        private FlowLayoutPanel flowTargetStatus;
        private Label lblTargetStatusLabel;
        private Label lblTargetStatus;

        // Set Target section
        private GroupBox sectionSetTarget;
        private TableLayoutPanel setTargetRow;
        private TextBox txtTargetInput;
        private Label lblTargetInputUnit;
        private Button btnGoToTarget;

        // Pressure Control section
        private GroupBox sectionPressureControl;
        private TableLayoutPanel pressureControlColumns;
        private TableLayoutPanel panelIncrement;
        private Panel panelAdjust;
        private Label lblIncrementLabel;
        private TextBox txtIncrement;
        private TableLayoutPanel incrementButtonsRow;
        private Button btnIncrementMinus;
        private Button btnIncrementPlus;

        private Label lblAdjustPressureLabel;
        private Button btnIncrease;
        private Button btnDecrease;

        // System Settings panel
        private GroupBox panelSystemSettings;
        private TableLayoutPanel systemSettingsStack;

        private Panel settingRampSpeed;
        private TableLayoutPanel settingRampSpeedRow;
        private Panel stripRampSpeed;
        private Label lblRampSpeedLabel;
        private Label lblRampSpeedValue;

        private Panel settingMaxPressure;
        private TableLayoutPanel settingMaxPressureRow;
        private Panel stripMaxPressure;
        private Label lblMaxPressureLabel;
        private Label lblMaxPressureValue;

        private Panel settingMinPressure;
        private TableLayoutPanel settingMinPressureRow;
        private Panel stripMinPressure;
        private Label lblMinPressureLabel;
        private Label lblMinPressureValue;

        private Panel settingMaxIncrement;
        private TableLayoutPanel settingMaxIncrementRow;
        private Panel stripMaxIncrement;
        private Label lblMaxIncrementLabel;
        private Label lblMaxIncrementValue;

        private Panel settingMinIncrement;
        private TableLayoutPanel settingMinIncrementRow;
        private Panel stripMinIncrement;
        private Label lblMinIncrementLabel;
        private Label lblMinIncrementValue;

        // Status Info panel
        private GroupBox panelStatusInfo;
        private RichTextBox lblStatusInfoText;

        // Spacers
        private Panel spacerLeftGap1;

        // =========================
        // THEME FIELDS
        // =========================
        private bool isDarkTheme = true; // По умолчанию темная тема

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuMain = new MenuStrip();
            menuFile = new ToolStripMenuItem();
            menuFileNewSession = new ToolStripMenuItem();
            menuFileOpenSession = new ToolStripMenuItem();
            menuFileSeparator1 = new ToolStripSeparator();
            menuFileSaveSession = new ToolStripMenuItem();
            menuFileSaveSessionAs = new ToolStripMenuItem();
            menuFileSeparator2 = new ToolStripSeparator();
            menuFileExport = new ToolStripMenuItem();
            menuFileExportTable = new ToolStripMenuItem();
            menuFileExportGraphImage = new ToolStripMenuItem();
            menuFileSeparator3 = new ToolStripSeparator();
            menuFileRecentSessions = new ToolStripMenuItem();
            menuFileRecentSessionsItem1 = new ToolStripMenuItem();
            menuFileRecentSessionsItem2 = new ToolStripMenuItem();
            menuFileRecentSessionsItem3 = new ToolStripMenuItem();
            menuFileRecentSessionsSeparator = new ToolStripSeparator();
            menuFileRecentSessionsClearList = new ToolStripMenuItem();
            menuFileSeparator4 = new ToolStripSeparator();
            menuFileSessionConfiguration = new ToolStripMenuItem();
            menuFileSeparator5 = new ToolStripSeparator();
            menuFileExit = new ToolStripMenuItem();
            menuSettings = new ToolStripMenuItem();
            menuSettingsPreferences = new ToolStripMenuItem();
            menuDevice = new ToolStripMenuItem();
            menuDeviceConnect = new ToolStripMenuItem();
            menuDeviceQuickConnect = new ToolStripMenuItem();
            menuDeviceDisconnect = new ToolStripMenuItem();
            menuDeviceSeparator1 = new ToolStripSeparator();
            menuDeviceInfo = new ToolStripMenuItem();
            menuView = new ToolStripMenuItem();
            menuViewThemeToggle = new ToolStripMenuItem();
            menuHelp = new ToolStripMenuItem();
            menuHelpAboutDACTools = new ToolStripMenuItem();
            menuHelpSeparator1 = new ToolStripSeparator();
            menuHelpAboutAlicat = new ToolStripMenuItem();
            toolStripVersion = new ToolStripLabel();
            rootLayout = new TableLayoutPanel();
            panelStatusBar = new Panel();
            statusLayout = new TableLayoutPanel();
            statusConnPanel = new FlowLayoutPanel();
            lblStatusDot = new Label();
            lblConnectionStatus = new Label();
            statusCenterPanel = new FlowLayoutPanel();
            lblBaudRate = new Label();
            lblStatusSeparator = new Label();
            lblLastUpdate = new Label();
            picLogo = new PictureBox();
            panelToolbar = new Panel();
            toolbarFlow = new FlowLayoutPanel();
            lblToolbarControl = new Label();
            btnPause = new Button();
            btnPurge = new Button();
            btnTare = new Button();
            lblToolbarWindows = new Label();
            btnGraph = new Button();
            btnTable = new Button();
            btnTerminal = new Button();
            layoutContent = new TableLayoutPanel();
            cardCurrent = new GroupBox();
            panelCurrentRate = new Panel();
            flowCurrentRate = new FlowLayoutPanel();
            lblCurrentRateLabel = new Label();
            lblCurrentRate = new Label();
            lblCurrentUnit = new Label();
            lblCurrentValue = new Label();
            cardTarget = new GroupBox();
            panelTargetStatus = new Panel();
            flowTargetStatus = new FlowLayoutPanel();
            lblTargetStatusLabel = new Label();
            lblTargetStatus = new Label();
            lblTargetUnit = new Label();
            lblTargetValue = new Label();
            sectionSetTarget = new GroupBox();
            setTargetRow = new TableLayoutPanel();
            txtTargetInput = new TextBox();
            lblTargetInputUnit = new Label();
            btnGoToTarget = new Button();
            sectionPressureControl = new GroupBox();
            pressureControlColumns = new TableLayoutPanel();
            panelIncrement = new TableLayoutPanel();
            panelAdjust = new Panel();
            btnDecrease = new Button();
            btnIncrease = new Button();
            lblAdjustPressureLabel = new Label();
            lblIncrementLabel = new Label();
            txtIncrement = new TextBox();
            incrementButtonsRow = new TableLayoutPanel();
            btnIncrementMinus = new Button();
            btnIncrementPlus = new Button();
            panelSystemSettings = new GroupBox();
            systemSettingsStack = new TableLayoutPanel();
            settingRampSpeed = new Panel();
            settingRampSpeedRow = new TableLayoutPanel();
            stripRampSpeed = new Panel();
            lblRampSpeedLabel = new Label();
            lblRampSpeedValue = new Label();
            settingMaxPressure = new Panel();
            settingMaxPressureRow = new TableLayoutPanel();
            stripMaxPressure = new Panel();
            lblMaxPressureLabel = new Label();
            lblMaxPressureValue = new Label();
            settingMaxIncrement = new Panel();
            settingMaxIncrementRow = new TableLayoutPanel();
            stripMaxIncrement = new Panel();
            lblMaxIncrementLabel = new Label();
            lblMaxIncrementValue = new Label();
            panelStatusInfo = new GroupBox();
            lblStatusInfoText = new RichTextBox();
            settingMinPressure = new Panel();
            settingMinPressureRow = new TableLayoutPanel();
            stripMinPressure = new Panel();
            lblMinPressureLabel = new Label();
            lblMinPressureValue = new Label();
            settingMinIncrement = new Panel();
            settingMinIncrementRow = new TableLayoutPanel();
            stripMinIncrement = new Panel();
            lblMinIncrementLabel = new Label();
            lblMinIncrementValue = new Label();
            menuMain.SuspendLayout();
            rootLayout.SuspendLayout();
            panelStatusBar.SuspendLayout();
            statusLayout.SuspendLayout();
            statusConnPanel.SuspendLayout();
            statusCenterPanel.SuspendLayout();
            ((ISupportInitialize)picLogo).BeginInit();
            panelToolbar.SuspendLayout();
            toolbarFlow.SuspendLayout();
            layoutContent.SuspendLayout();
            cardCurrent.SuspendLayout();
            panelCurrentRate.SuspendLayout();
            flowCurrentRate.SuspendLayout();
            cardTarget.SuspendLayout();
            panelTargetStatus.SuspendLayout();
            flowTargetStatus.SuspendLayout();
            sectionSetTarget.SuspendLayout();
            setTargetRow.SuspendLayout();
            sectionPressureControl.SuspendLayout();
            pressureControlColumns.SuspendLayout();
            panelIncrement.SuspendLayout();
            panelAdjust.SuspendLayout();
            incrementButtonsRow.SuspendLayout();
            panelSystemSettings.SuspendLayout();
            systemSettingsStack.SuspendLayout();
            settingRampSpeed.SuspendLayout();
            settingRampSpeedRow.SuspendLayout();
            settingMaxPressure.SuspendLayout();
            settingMaxPressureRow.SuspendLayout();
            settingMaxIncrement.SuspendLayout();
            settingMaxIncrementRow.SuspendLayout();
            panelStatusInfo.SuspendLayout();
            settingMinPressure.SuspendLayout();
            settingMinPressureRow.SuspendLayout();
            settingMinIncrement.SuspendLayout();
            settingMinIncrementRow.SuspendLayout();
            SuspendLayout();
            // 
            // menuMain
            // 
            menuMain.AutoSize = false;
            menuMain.BackColor = Color.FromArgb(245, 245, 245);
            menuMain.Items.AddRange(new ToolStripItem[] { menuFile, menuSettings, menuDevice, menuView, menuHelp, toolStripVersion });
            menuMain.Location = new Point(0, 0);
            menuMain.Name = "menuMain";
            menuMain.Padding = new Padding(8, 6, 8, 6);
            menuMain.Size = new Size(1284, 35);
            menuMain.TabIndex = 0;
            // 
            // menuFile
            // 
            menuFile.DropDownItems.AddRange(new ToolStripItem[] {
                menuFileNewSession,
                menuFileOpenSession,
                menuFileSeparator1,
                menuFileSaveSession,
                menuFileSaveSessionAs,
                menuFileSeparator2,
                menuFileExport,
                menuFileSeparator3,
                menuFileRecentSessions,
                menuFileSeparator4,
                menuFileSessionConfiguration,
                menuFileSeparator5,
                menuFileExit
            });
            menuFile.Name = "menuFile";
            menuFile.Size = new Size(37, 23);
            menuFile.Text = "File";
            // 
            // menuFileNewSession
            // 
            menuFileNewSession.Name = "menuFileNewSession";
            menuFileNewSession.ShortcutKeys = Keys.Control | Keys.N;
            menuFileNewSession.Size = new Size(220, 22);
            menuFileNewSession.Text = "New Session";
            // 
            // menuFileOpenSession
            // 
            menuFileOpenSession.Name = "menuFileOpenSession";
            menuFileOpenSession.ShortcutKeys = Keys.Control | Keys.O;
            menuFileOpenSession.Size = new Size(220, 22);
            menuFileOpenSession.Text = "Open Session...";
            // 
            // menuFileSeparator1
            // 
            menuFileSeparator1.Name = "menuFileSeparator1";
            menuFileSeparator1.Size = new Size(217, 6);
            // 
            // menuFileSaveSession
            // 
            menuFileSaveSession.Name = "menuFileSaveSession";
            menuFileSaveSession.ShortcutKeys = Keys.Control | Keys.S;
            menuFileSaveSession.Size = new Size(220, 22);
            menuFileSaveSession.Text = "Save Session";
            // 
            // menuFileSaveSessionAs
            // 
            menuFileSaveSessionAs.Name = "menuFileSaveSessionAs";
            menuFileSaveSessionAs.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            menuFileSaveSessionAs.Size = new Size(220, 22);
            menuFileSaveSessionAs.Text = "Save Session As...";
            // 
            // menuFileSeparator2
            // 
            menuFileSeparator2.Name = "menuFileSeparator2";
            menuFileSeparator2.Size = new Size(217, 6);
            // 
            // menuFileExport
            // 
            menuFileExport.DropDownItems.AddRange(new ToolStripItem[] {
                menuFileExportTable,
                menuFileExportGraphImage
            });
            menuFileExport.Name = "menuFileExport";
            menuFileExport.Size = new Size(220, 22);
            menuFileExport.Text = "Export";
            // 
            // menuFileExportTable
            // 
            menuFileExportTable.Name = "menuFileExportTable";
            menuFileExportTable.ShortcutKeys = Keys.Control | Keys.E;
            menuFileExportTable.Size = new Size(200, 22);
            menuFileExportTable.Text = "Table (CSV)...";
            // 
            // menuFileExportGraphImage
            // 
            menuFileExportGraphImage.Name = "menuFileExportGraphImage";
            menuFileExportGraphImage.ShortcutKeys = Keys.Control | Keys.Shift | Keys.G;
            menuFileExportGraphImage.Size = new Size(200, 22);
            menuFileExportGraphImage.Text = "LineChart(PNG/SVG)...";
            //
            // menuFileSeparator3
            // 
            menuFileSeparator3.Name = "menuFileSeparator3";
            menuFileSeparator3.Size = new Size(217, 6);
            // 
            // menuFileRecentSessions
            // 
            menuFileRecentSessions.DropDownItems.AddRange(new ToolStripItem[] {
                menuFileRecentSessionsItem1,
                menuFileRecentSessionsItem2,
                menuFileRecentSessionsItem3,
                menuFileRecentSessionsSeparator,
                menuFileRecentSessionsClearList
            });
            menuFileRecentSessions.Name = "menuFileRecentSessions";
            menuFileRecentSessions.Size = new Size(220, 22);
            menuFileRecentSessions.Text = "Recent Sessions";
            // 
            // menuFileRecentSessionsItem1
            // 
            menuFileRecentSessionsItem1.Name = "menuFileRecentSessionsItem1";
            menuFileRecentSessionsItem1.Size = new Size(200, 22);
            menuFileRecentSessionsItem1.Text = "Session_2025-01-05_14-30.als";
            menuFileRecentSessionsItem1.Visible = false;
            // 
            // menuFileRecentSessionsItem2
            // 
            menuFileRecentSessionsItem2.Name = "menuFileRecentSessionsItem2";
            menuFileRecentSessionsItem2.Size = new Size(200, 22);
            menuFileRecentSessionsItem2.Text = "Session_2025-01-05_10-15.als";
            menuFileRecentSessionsItem2.Visible = false;
            // 
            // menuFileRecentSessionsItem3
            // 
            menuFileRecentSessionsItem3.Name = "menuFileRecentSessionsItem3";
            menuFileRecentSessionsItem3.Size = new Size(200, 22);
            menuFileRecentSessionsItem3.Text = "Session_2025-01-04_16-45.als";
            menuFileRecentSessionsItem3.Visible = false;
            // 
            // menuFileRecentSessionsSeparator
            // 
            menuFileRecentSessionsSeparator.Name = "menuFileRecentSessionsSeparator";
            menuFileRecentSessionsSeparator.Size = new Size(197, 6);
            // 
            // menuFileRecentSessionsClearList
            // 
            menuFileRecentSessionsClearList.Name = "menuFileRecentSessionsClearList";
            menuFileRecentSessionsClearList.Size = new Size(200, 22);
            menuFileRecentSessionsClearList.Text = "Clear Recent List";
            // 
            // menuFileSeparator4
            // 
            menuFileSeparator4.Name = "menuFileSeparator4";
            menuFileSeparator4.Size = new Size(217, 6);
            // 
            // menuFileSessionConfiguration
            // 
            menuFileSessionConfiguration.Name = "menuFileSessionConfiguration";
            menuFileSessionConfiguration.ShortcutKeys = Keys.Alt | Keys.Enter;
            menuFileSessionConfiguration.Size = new Size(220, 22);
            menuFileSessionConfiguration.Text = "Session Configuration...";
            // 
            // menuFileSeparator5
            // 
            menuFileSeparator5.Name = "menuFileSeparator5";
            menuFileSeparator5.Size = new Size(217, 6);
            // 
            // menuFileExit
            // 
            menuFileExit.Name = "menuFileExit";
            menuFileExit.ShortcutKeys = Keys.Alt | Keys.F4;
            menuFileExit.Size = new Size(220, 22);
            menuFileExit.Text = "Exit";
            // 
            // menuSettings
            // 
            menuSettings.DropDownItems.AddRange(new ToolStripItem[] { menuSettingsPreferences });
            menuSettings.Name = "menuSettings";
            menuSettings.Size = new Size(61, 23);
            menuSettings.Text = "Settings";
            // 
            // menuSettingsPreferences
            // 
            menuSettingsPreferences.Name = "menuSettingsPreferences";
            menuSettingsPreferences.ShortcutKeys = Keys.Control | Keys.Oemcomma;
            menuSettingsPreferences.Size = new Size(245, 22);
            menuSettingsPreferences.Text = "Preferences...";
            // 
            // menuDevice
            // 
            menuDevice.DropDownItems.AddRange(new ToolStripItem[] { menuDeviceConnect, menuDeviceQuickConnect, menuDeviceDisconnect, menuDeviceSeparator1, menuDeviceInfo });
            menuDevice.Name = "menuDevice";
            menuDevice.Size = new Size(54, 23);
            menuDevice.Text = "Device";
            // 
            // menuDeviceConnect
            // 
            menuDeviceConnect.Name = "menuDeviceConnect";
            menuDeviceConnect.ShortcutKeys = Keys.Control | Keys.K;
            menuDeviceConnect.Size = new Size(232, 22);
            menuDeviceConnect.Text = "Connect...";
            // 
            // menuDeviceQuickConnect
            // 
            menuDeviceQuickConnect.Name = "menuDeviceQuickConnect";
            menuDeviceQuickConnect.ShortcutKeys = Keys.F5;
            menuDeviceQuickConnect.Size = new Size(232, 22);
            menuDeviceQuickConnect.Text = "Quick Connect";
            // 
            // menuDeviceDisconnect
            // 
            menuDeviceDisconnect.Name = "menuDeviceDisconnect";
            menuDeviceDisconnect.ShortcutKeys = Keys.Control | Keys.D;
            menuDeviceDisconnect.Size = new Size(232, 22);
            menuDeviceDisconnect.Text = "Disconnect";
            // 
            // menuDeviceSeparator1
            // 
            menuDeviceSeparator1.Name = "menuDeviceSeparator1";
            menuDeviceSeparator1.Size = new Size(229, 6);
            // 
            // menuDeviceInfo
            // 
            menuDeviceInfo.Name = "menuDeviceInfo";
            menuDeviceInfo.Size = new Size(232, 22);
            menuDeviceInfo.Text = "Device Info...";
            // 
            // menuView
            // 
            menuView.DropDownItems.AddRange(new ToolStripItem[] { menuViewThemeToggle });
            menuView.Name = "menuView";
            menuView.Size = new Size(44, 23);
            menuView.Text = "View";
            // 
            // menuViewThemeToggle
            // 
            menuViewThemeToggle.Checked = true;
            menuViewThemeToggle.CheckState = CheckState.Checked;
            menuViewThemeToggle.Name = "menuViewThemeToggle";
            menuViewThemeToggle.Size = new Size(120, 22);
            menuViewThemeToggle.Text = "Light"; // По умолчанию Dark тема, показываем "Light" для переключения
            menuViewThemeToggle.Click += MenuViewThemeToggle_Click;
            // 
            // menuHelp
            // 
            menuHelp.DropDownItems.AddRange(new ToolStripItem[] { menuHelpAboutDACTools, menuHelpSeparator1, menuHelpAboutAlicat });
            menuHelp.Name = "menuHelp";
            menuHelp.Size = new Size(44, 23);
            menuHelp.Text = "Help";
            // 
            // menuHelpAboutDACTools
            // 
            menuHelpAboutDACTools.Name = "menuHelpAboutDACTools";
            menuHelpAboutDACTools.Size = new Size(205, 22);
            menuHelpAboutDACTools.Text = "About DACTools...";
            // 
            // menuHelpSeparator1
            // 
            menuHelpSeparator1.Name = "menuHelpSeparator1";
            menuHelpSeparator1.Size = new Size(202, 6);
            // 
            // menuHelpAboutAlicat
            // 
            menuHelpAboutAlicat.Name = "menuHelpAboutAlicat";
            menuHelpAboutAlicat.Size = new Size(205, 22);
            menuHelpAboutAlicat.Text = "About Precision Pressure Controller...";
            // 
            // toolStripVersion
            // 
            toolStripVersion.Alignment = ToolStripItemAlignment.Right;
            toolStripVersion.ForeColor = Color.Gray;
            toolStripVersion.Name = "toolStripVersion";
            toolStripVersion.Size = new Size(72, 20);
            toolStripVersion.Text = "version 1.2.0";
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(panelStatusBar, 0, 0);
            rootLayout.Controls.Add(panelToolbar, 0, 1);
            rootLayout.Controls.Add(layoutContent, 0, 2);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Location = new Point(0, 35);
            rootLayout.Margin = new Padding(0);
            rootLayout.Name = "rootLayout";
            rootLayout.RowCount = 3;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.Size = new Size(1284, 746);
            rootLayout.TabIndex = 0;
            //
            // panelStatusBar
            //
            panelStatusBar.BackColor = Color.FromArgb(232, 244, 248);
            panelStatusBar.Controls.Add(statusLayout);
            panelStatusBar.Dock = DockStyle.Fill;
            panelStatusBar.Location = new Point(0, 0);
            panelStatusBar.Margin = new Padding(0, 0, 0, 5);
            panelStatusBar.Name = "panelStatusBar";
            panelStatusBar.Padding = new Padding(16, 0, 16, 0);
            panelStatusBar.Size = new Size(1284, 45);
            panelStatusBar.TabIndex = 0;
            //
            // statusLayout - 3 columns: 25% | 50% | 25%
            //
            statusLayout.ColumnCount = 3;
            statusLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statusLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            statusLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statusLayout.Controls.Add(statusConnPanel, 0, 0);
            statusLayout.Controls.Add(statusCenterPanel, 1, 0);
            statusLayout.Controls.Add(picLogo, 2, 0);
            statusLayout.Dock = DockStyle.Fill;
            statusLayout.Location = new Point(16, 0);
            statusLayout.Margin = new Padding(0);
            statusLayout.Name = "statusLayout";
            statusLayout.RowCount = 1;
            statusLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            statusLayout.Size = new Size(1252, 50);
            statusLayout.TabIndex = 0;
            //
            // statusConnPanel - left: ● Connected (COM3)
            //
            statusConnPanel.AutoSize = true;
            statusConnPanel.Controls.Add(lblStatusDot);
            statusConnPanel.Controls.Add(lblConnectionStatus);
            statusConnPanel.Dock = DockStyle.Fill;
            statusConnPanel.Location = new Point(0, 0);
            statusConnPanel.Margin = new Padding(0);
            statusConnPanel.Name = "statusConnPanel";
            statusConnPanel.Size = new Size(313, 50);
            statusConnPanel.TabIndex = 0;
            statusConnPanel.WrapContents = false;
            //
            // lblStatusDot
            //
            lblStatusDot.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblStatusDot.Location = new Point(0, 0);
            lblStatusDot.Margin = new Padding(0, 0, 6, 0);
            lblStatusDot.Name = "lblStatusDot";
            lblStatusDot.Size = new Size(36, 50);
            lblStatusDot.TabIndex = 0;
            lblStatusDot.Text = "\u25CF";
            lblStatusDot.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblConnectionStatus
            //
            lblConnectionStatus.Font = new Font("Segoe UI", 11F);
            lblConnectionStatus.Location = new Point(32, 0);
            lblConnectionStatus.Margin = new Padding(0);
            lblConnectionStatus.Name = "lblConnectionStatus";
            lblConnectionStatus.Size = new Size(200, 50);
            lblConnectionStatus.TabIndex = 1;
            lblConnectionStatus.Text = "Disconnected";
            lblConnectionStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // statusCenterPanel - center: Baud · Last update
            //
            statusCenterPanel.Anchor = AnchorStyles.None;
            statusCenterPanel.Controls.Add(lblBaudRate);
            statusCenterPanel.Controls.Add(lblStatusSeparator);
            statusCenterPanel.Controls.Add(lblLastUpdate);
            statusCenterPanel.Location = new Point(400, 0);
            statusCenterPanel.Margin = new Padding(0);
            statusCenterPanel.Name = "statusCenterPanel";
            statusCenterPanel.Size = new Size(300, 50);
            statusCenterPanel.TabIndex = 1;
            statusCenterPanel.WrapContents = false;
            //
            // lblBaudRate
            //
            lblBaudRate.Font = new Font("Segoe UI", 11F);
            lblBaudRate.Location = new Point(0, 0);
            lblBaudRate.Margin = new Padding(0);
            lblBaudRate.Name = "lblBaudRate";
            lblBaudRate.Size = new Size(100, 50);
            lblBaudRate.TabIndex = 0;
            lblBaudRate.Text = "19200 baud";
            lblBaudRate.TextAlign = ContentAlignment.MiddleCenter;
            lblBaudRate.Click += lblBaudRate_Click;
            //
            // lblStatusSeparator
            //
            lblStatusSeparator.Font = new Font("Segoe UI", 11F);
            lblStatusSeparator.Location = new Point(90, 0);
            lblStatusSeparator.Margin = new Padding(8, 0, 8, 0);
            lblStatusSeparator.Name = "lblStatusSeparator";
            lblStatusSeparator.Size = new Size(14, 50);
            lblStatusSeparator.TabIndex = 1;
            lblStatusSeparator.Text = "\u00B7";
            lblStatusSeparator.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblLastUpdate
            //
            lblLastUpdate.Font = new Font("Segoe UI", 11F);
            lblLastUpdate.Location = new Point(120, 0);
            lblLastUpdate.Margin = new Padding(0);
            lblLastUpdate.Name = "lblLastUpdate";
            lblLastUpdate.Size = new Size(160, 50);
            lblLastUpdate.TabIndex = 2;
            lblLastUpdate.Text = "Updated 0.5s ago";
            lblLastUpdate.TextAlign = ContentAlignment.MiddleCenter;
            //
            // picLogo
            //
            picLogo.Anchor = AnchorStyles.Right;
            picLogo.Location = new Point(1072, 3);
            picLogo.Margin = new Padding(0);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(180, 45);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 2;
            picLogo.TabStop = false;
            // 
            // panelToolbar
            // 
            panelToolbar.BackColor = Color.White;
            panelToolbar.Controls.Add(toolbarFlow);
            panelToolbar.Dock = DockStyle.Fill;
            panelToolbar.Location = new Point(0, 50);
            panelToolbar.Margin = new Padding(0);
            panelToolbar.Name = "panelToolbar";
            panelToolbar.Padding = new Padding(16, 0, 16, 0);
            panelToolbar.Size = new Size(1284, 45);
            panelToolbar.TabIndex = 1;
            // 
            // toolbarFlow
            // 
            toolbarFlow.Controls.Add(lblToolbarControl);
            toolbarFlow.Controls.Add(btnPause);
            toolbarFlow.Controls.Add(btnPurge);
            toolbarFlow.Controls.Add(btnTare);
            toolbarFlow.Controls.Add(lblToolbarWindows);
            toolbarFlow.Controls.Add(btnGraph);
            toolbarFlow.Controls.Add(btnTable);
            toolbarFlow.Controls.Add(btnTerminal);
            toolbarFlow.Dock = DockStyle.Fill;
            toolbarFlow.Location = new Point(16, 0);
            toolbarFlow.Margin = new Padding(0);
            toolbarFlow.Name = "toolbarFlow";
            toolbarFlow.Size = new Size(1252, 45);
            toolbarFlow.TabIndex = 0;
            toolbarFlow.WrapContents = false;
            // 
            // lblToolbarControl
            // 
            lblToolbarControl.AutoSize = true;
            lblToolbarControl.Font = new Font("Segoe UI", 9F);
            lblToolbarControl.Location = new Point(0, 13);
            lblToolbarControl.Margin = new Padding(0, 13, 8, 0);
            lblToolbarControl.Name = "lblToolbarControl";
            lblToolbarControl.Size = new Size(50, 15);
            lblToolbarControl.TabIndex = 0;
            lblToolbarControl.Text = "Control:";
            // 
            // btnPause
            // 
            btnPause.FlatStyle = FlatStyle.Flat;
            btnPause.Font = new Font("Segoe UI", 9F);
            btnPause.Location = new Point(58, 0);
            btnPause.Margin = new Padding(0, 0, 8, 0);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(100, 45);
            btnPause.TabIndex = 1;
            btnPause.Text = "Pause";
            // 
            // btnPurge
            // 
            btnPurge.FlatStyle = FlatStyle.Flat;
            btnPurge.Font = new Font("Segoe UI", 9F);
            btnPurge.Location = new Point(166, 0);
            btnPurge.Margin = new Padding(0, 0, 8, 0);
            btnPurge.Name = "btnPurge";
            btnPurge.Size = new Size(100, 45);
            btnPurge.TabIndex = 2;
            btnPurge.Text = "Purge";
            //
            // btnTare
            //
            btnTare.FlatStyle = FlatStyle.Flat;
            btnTare.Font = new Font("Segoe UI", 9F);
            btnTare.Location = new Point(274, 0);
            btnTare.Margin = new Padding(0, 0, 8, 0);
            btnTare.Name = "btnTare";
            btnTare.Size = new Size(100, 45);
            btnTare.TabIndex = 3;
            btnTare.Text = "Tare";
            //
            // lblToolbarWindows
            //
            lblToolbarWindows.AutoSize = true;
            lblToolbarWindows.Font = new Font("Segoe UI", 9F);
            lblToolbarWindows.Location = new Point(382, 13);
            lblToolbarWindows.Margin = new Padding(0, 13, 10, 0);
            lblToolbarWindows.Name = "lblToolbarWindows";
            lblToolbarWindows.Size = new Size(59, 15);
            lblToolbarWindows.TabIndex = 4;
            lblToolbarWindows.Text = "Windows:";
            //
            // btnGraph
            //
            btnGraph.FlatStyle = FlatStyle.Flat;
            btnGraph.Font = new Font("Segoe UI", 9F);
            btnGraph.Location = new Point(451, 0);
            btnGraph.Margin = new Padding(0, 0, 6, 0);
            btnGraph.Name = "btnGraph";
            btnGraph.Size = new Size(80, 45);
            btnGraph.TabIndex = 5;
            btnGraph.Text = "Graph";
            //
            // btnTable
            //
            btnTable.FlatStyle = FlatStyle.Flat;
            btnTable.Font = new Font("Segoe UI", 9F);
            btnTable.Location = new Point(537, 0);
            btnTable.Margin = new Padding(0, 0, 6, 0);
            btnTable.Name = "btnTable";
            btnTable.Size = new Size(80, 45);
            btnTable.TabIndex = 6;
            btnTable.Text = "Table";
            //
            // btnTerminal
            //
            btnTerminal.FlatStyle = FlatStyle.Flat;
            btnTerminal.Font = new Font("Segoe UI", 9F);
            btnTerminal.Location = new Point(623, 0);
            btnTerminal.Margin = new Padding(0);
            btnTerminal.Name = "btnTerminal";
            btnTerminal.Size = new Size(80, 45);
            btnTerminal.TabIndex = 7;
            btnTerminal.Text = "Terminal";
            //
            // layoutContent
            //
            layoutContent.BackColor = Color.White;
            layoutContent.ColumnCount = 3;
            layoutContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            layoutContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            layoutContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            layoutContent.Controls.Add(cardCurrent, 0, 0);
            layoutContent.Controls.Add(cardTarget, 1, 0);
            layoutContent.Controls.Add(panelSystemSettings, 2, 0);
            layoutContent.Controls.Add(sectionSetTarget, 0, 1);
            layoutContent.SetColumnSpan(sectionSetTarget, 2);
            layoutContent.Controls.Add(panelStatusInfo, 2, 1);
            layoutContent.SetRowSpan(panelStatusInfo, 2);
            layoutContent.Controls.Add(sectionPressureControl, 0, 2);
            layoutContent.SetColumnSpan(sectionPressureControl, 2);
            layoutContent.Dock = DockStyle.Fill;
            layoutContent.Location = new Point(0, 95);
            layoutContent.Margin = new Padding(0);
            layoutContent.Name = "layoutContent";
            layoutContent.Padding = new Padding(20);
            layoutContent.RowCount = 3;
            layoutContent.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            layoutContent.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            layoutContent.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            layoutContent.Size = new Size(1284, 651);
            layoutContent.TabIndex = 2;
            //
            // cardCurrent
            //
            cardCurrent.BackColor = Color.FromArgb(250, 250, 250);
            cardCurrent.Controls.Add(panelCurrentRate);
            cardCurrent.Controls.Add(lblCurrentUnit);
            cardCurrent.Controls.Add(lblCurrentValue);
            cardCurrent.Dock = DockStyle.Fill;
            cardCurrent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            cardCurrent.Location = new Point(20, 20);
            cardCurrent.Margin = new Padding(0, 0, 5, 5);
            cardCurrent.Name = "cardCurrent";
            cardCurrent.Padding = new Padding(20, 5, 20, 10);
            cardCurrent.Size = new Size(400, 240);
            cardCurrent.TabIndex = 0;
            cardCurrent.Text = "CURRENT PRESSURE";
            //
            // panelCurrentRate - container for centered Rate row
            //
            panelCurrentRate.Controls.Add(flowCurrentRate);
            panelCurrentRate.Dock = DockStyle.Top;
            panelCurrentRate.Location = new Point(0, 155);
            panelCurrentRate.Margin = new Padding(0);
            panelCurrentRate.Name = "panelCurrentRate";
            panelCurrentRate.Size = new Size(398, 25);
            panelCurrentRate.TabIndex = 0;
            //
            // flowCurrentRate - centered "Rate:" + value
            //
            flowCurrentRate.Anchor = AnchorStyles.None;
            flowCurrentRate.AutoSize = true;
            flowCurrentRate.Controls.Add(lblCurrentRateLabel);
            flowCurrentRate.Controls.Add(lblCurrentRate);
            flowCurrentRate.Location = new Point(100, 0);
            flowCurrentRate.Margin = new Padding(0);
            flowCurrentRate.Name = "flowCurrentRate";
            flowCurrentRate.Size = new Size(200, 25);
            flowCurrentRate.TabIndex = 0;
            flowCurrentRate.WrapContents = false;
            //
            // lblCurrentRateLabel - fixed "Rate:" label
            //
            lblCurrentRateLabel.AutoSize = true;
            lblCurrentRateLabel.Font = new Font("Segoe UI", 12F);
            lblCurrentRateLabel.Location = new Point(0, 0);
            lblCurrentRateLabel.Margin = new Padding(0, 0, 4, 0);
            lblCurrentRateLabel.Name = "lblCurrentRateLabel";
            lblCurrentRateLabel.Size = new Size(46, 25);
            lblCurrentRateLabel.TabIndex = 0;
            lblCurrentRateLabel.Text = "Rate:";
            lblCurrentRateLabel.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblCurrentRate - dynamic value
            //
            lblCurrentRate.AutoSize = true;
            lblCurrentRate.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCurrentRate.Location = new Point(50, 0);
            lblCurrentRate.Margin = new Padding(0);
            lblCurrentRate.Name = "lblCurrentRate";
            lblCurrentRate.Size = new Size(150, 25);
            lblCurrentRate.TabIndex = 1;
            lblCurrentRate.Text = "→ 0.0 PSIG/s";
            lblCurrentRate.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblCurrentUnit
            //
            lblCurrentUnit.Dock = DockStyle.Top;
            lblCurrentUnit.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblCurrentUnit.Location = new Point(0, 120);
            lblCurrentUnit.Name = "lblCurrentUnit";
            lblCurrentUnit.Size = new Size(398, 35);
            lblCurrentUnit.TabIndex = 1;
            lblCurrentUnit.Text = "PSIG";
            lblCurrentUnit.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblCurrentValue
            //
            lblCurrentValue.Dock = DockStyle.Top;
            lblCurrentValue.Font = new Font("Segoe UI", 60F, FontStyle.Bold);
            lblCurrentValue.Location = new Point(0, 30);
            lblCurrentValue.Name = "lblCurrentValue";
            lblCurrentValue.Size = new Size(398, 90);
            lblCurrentValue.TabIndex = 2;
            lblCurrentValue.Text = "0.0";
            lblCurrentValue.TextAlign = ContentAlignment.MiddleCenter;
            //
            // cardTarget
            //
            cardTarget.BackColor = Color.FromArgb(250, 250, 250);
            cardTarget.Controls.Add(panelTargetStatus);
            cardTarget.Controls.Add(lblTargetUnit);
            cardTarget.Controls.Add(lblTargetValue);
            cardTarget.Dock = DockStyle.Fill;
            cardTarget.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            cardTarget.Location = new Point(440, 20);
            cardTarget.Margin = new Padding(5, 0, 5, 5);
            cardTarget.Name = "cardTarget";
            cardTarget.Padding = new Padding(20, 5, 20, 10);
            cardTarget.Size = new Size(400, 240);
            cardTarget.TabIndex = 2;
            cardTarget.Text = "TARGET PRESSURE";
            //
            // panelTargetStatus - container for centered Status row
            //
            panelTargetStatus.Controls.Add(flowTargetStatus);
            panelTargetStatus.Dock = DockStyle.Top;
            panelTargetStatus.Location = new Point(0, 155);
            panelTargetStatus.Margin = new Padding(0);
            panelTargetStatus.Name = "panelTargetStatus";
            panelTargetStatus.Size = new Size(398, 25);
            panelTargetStatus.TabIndex = 0;
            //
            // flowTargetStatus - centered "Status:" + value
            //
            flowTargetStatus.Anchor = AnchorStyles.None;
            flowTargetStatus.AutoSize = true;
            flowTargetStatus.Controls.Add(lblTargetStatusLabel);
            flowTargetStatus.Controls.Add(lblTargetStatus);
            flowTargetStatus.Location = new Point(100, 0);
            flowTargetStatus.Margin = new Padding(0);
            flowTargetStatus.Name = "flowTargetStatus";
            flowTargetStatus.Size = new Size(200, 25);
            flowTargetStatus.TabIndex = 0;
            flowTargetStatus.WrapContents = false;
            //
            // lblTargetStatusLabel - fixed "Status:" label
            //
            lblTargetStatusLabel.AutoSize = true;
            lblTargetStatusLabel.Font = new Font("Segoe UI", 12F);
            lblTargetStatusLabel.Location = new Point(0, 0);
            lblTargetStatusLabel.Margin = new Padding(0, 0, 4, 0);
            lblTargetStatusLabel.Name = "lblTargetStatusLabel";
            lblTargetStatusLabel.Size = new Size(60, 25);
            lblTargetStatusLabel.TabIndex = 0;
            lblTargetStatusLabel.Text = "Status:";
            lblTargetStatusLabel.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblTargetStatus - dynamic value
            //
            lblTargetStatus.AutoSize = true;
            lblTargetStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTargetStatus.Location = new Point(64, 0);
            lblTargetStatus.Margin = new Padding(0);
            lblTargetStatus.Name = "lblTargetStatus";
            lblTargetStatus.Size = new Size(150, 25);
            lblTargetStatus.TabIndex = 1;
            lblTargetStatus.Text = "At target";
            lblTargetStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTargetUnit
            //
            lblTargetUnit.Dock = DockStyle.Top;
            lblTargetUnit.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTargetUnit.Location = new Point(0, 120);
            lblTargetUnit.Name = "lblTargetUnit";
            lblTargetUnit.Size = new Size(398, 35);
            lblTargetUnit.TabIndex = 1;
            lblTargetUnit.Text = "PSIG";
            lblTargetUnit.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblTargetValue
            //
            lblTargetValue.Dock = DockStyle.Top;
            lblTargetValue.Font = new Font("Segoe UI", 60F, FontStyle.Bold);
            lblTargetValue.Location = new Point(0, 30);
            lblTargetValue.Name = "lblTargetValue";
            lblTargetValue.Size = new Size(398, 90);
            lblTargetValue.TabIndex = 2;
            lblTargetValue.Text = "0.0";
            lblTargetValue.TextAlign = ContentAlignment.MiddleCenter;
            //
            // sectionSetTarget
            //
            sectionSetTarget.BackColor = Color.FromArgb(250, 250, 250);
            sectionSetTarget.Controls.Add(setTargetRow);
            sectionSetTarget.Dock = DockStyle.Fill;
            sectionSetTarget.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            sectionSetTarget.Location = new Point(20, 260);
            sectionSetTarget.Margin = new Padding(0, 5, 5, 5);
            sectionSetTarget.Name = "sectionSetTarget";
            sectionSetTarget.Padding = new Padding(18, 5, 18, 10);
            sectionSetTarget.Size = new Size(820, 136);
            sectionSetTarget.TabIndex = 2;
            sectionSetTarget.Text = "Set Target Pressure";
            // 
            // setTargetRow
            // 
            setTargetRow.ColumnCount = 3;
            setTargetRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            setTargetRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            setTargetRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            setTargetRow.Controls.Add(txtTargetInput, 0, 1);
            setTargetRow.Controls.Add(lblTargetInputUnit, 1, 1);
            setTargetRow.Controls.Add(btnGoToTarget, 2, 1);
            setTargetRow.Dock = DockStyle.Fill;
            setTargetRow.Location = new Point(18, 25);
            setTargetRow.Margin = new Padding(0);
            setTargetRow.Name = "setTargetRow";
            setTargetRow.RowCount = 3;
            setTargetRow.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            setTargetRow.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            setTargetRow.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            setTargetRow.Size = new Size(782, 50);
            setTargetRow.TabIndex = 0;
            // 
            // txtTargetInput
            // 
            txtTargetInput.Dock = DockStyle.Fill;
            txtTargetInput.Font = new Font("Courier New", 12F);
            txtTargetInput.Location = new Point(3, 3);
            txtTargetInput.Name = "txtTargetInput";
            txtTargetInput.Size = new Size(521, 26);
            txtTargetInput.TabIndex = 0;
            // 
            // lblTargetInputUnit
            //
            lblTargetInputUnit.Dock = DockStyle.Fill;
            lblTargetInputUnit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTargetInputUnit.Location = new Point(537, 0);
            lblTargetInputUnit.Margin = new Padding(10, 0, 0, 0);
            lblTargetInputUnit.Name = "lblTargetInputUnit";
            lblTargetInputUnit.Size = new Size(60, 50);
            lblTargetInputUnit.TabIndex = 1;
            lblTargetInputUnit.Text = "PSIG";
            lblTargetInputUnit.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnGoToTarget
            //
            btnGoToTarget.Dock = DockStyle.Fill;
            btnGoToTarget.FlatStyle = FlatStyle.Flat;
            btnGoToTarget.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGoToTarget.Location = new Point(615, 3);
            btnGoToTarget.Name = "btnGoToTarget";
            btnGoToTarget.Size = new Size(164, 44);
            btnGoToTarget.TabIndex = 3;
            btnGoToTarget.Text = "🎯  Go to Target";
            //
            // sectionPressureControl
            //
            sectionPressureControl.BackColor = Color.FromArgb(250, 250, 250);
            sectionPressureControl.Controls.Add(pressureControlColumns);
            sectionPressureControl.Dock = DockStyle.Fill;
            sectionPressureControl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            sectionPressureControl.Location = new Point(20, 396);
            sectionPressureControl.Margin = new Padding(0, 5, 5, 0);
            sectionPressureControl.Name = "sectionPressureControl";
            sectionPressureControl.Padding = new Padding(18, 5, 18, 10);
            sectionPressureControl.Size = new Size(820, 215);
            sectionPressureControl.TabIndex = 4;
            sectionPressureControl.Text = "Pressure Control";
            //
            // pressureControlColumns - 2 columns layout
            //
            pressureControlColumns.ColumnCount = 3;
            pressureControlColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pressureControlColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            pressureControlColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pressureControlColumns.Controls.Add(panelIncrement, 0, 0);
            pressureControlColumns.Controls.Add(panelAdjust, 2, 0);
            pressureControlColumns.Dock = DockStyle.Fill;
            pressureControlColumns.Location = new Point(18, 45);
            pressureControlColumns.Margin = new Padding(0);
            pressureControlColumns.Name = "pressureControlColumns";
            pressureControlColumns.RowCount = 1;
            pressureControlColumns.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pressureControlColumns.Size = new Size(782, 155);
            pressureControlColumns.TabIndex = 0;
            //
            // panelIncrement - left column (vertical centered stack)
            //
            panelIncrement.ColumnCount = 1;
            panelIncrement.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panelIncrement.RowCount = 5;
            panelIncrement.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            panelIncrement.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            panelIncrement.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            panelIncrement.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panelIncrement.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            panelIncrement.Controls.Add(lblIncrementLabel, 0, 1);
            panelIncrement.Controls.Add(txtIncrement, 0, 2);
            panelIncrement.Controls.Add(incrementButtonsRow, 0, 3);
            panelIncrement.Dock = DockStyle.Fill;
            panelIncrement.Location = new Point(0, 0);
            panelIncrement.Margin = new Padding(0);
            panelIncrement.Name = "panelIncrement";
            panelIncrement.Size = new Size(381, 155);
            panelIncrement.TabIndex = 0;
            //
            // panelAdjust - right column
            //
            panelAdjust.Controls.Add(btnDecrease);
            panelAdjust.Controls.Add(btnIncrease);
            panelAdjust.Controls.Add(lblAdjustPressureLabel);
            panelAdjust.Dock = DockStyle.Fill;
            panelAdjust.Location = new Point(401, 0);
            panelAdjust.Margin = new Padding(0);
            panelAdjust.Name = "panelAdjust";
            panelAdjust.Padding = new Padding(0);
            panelAdjust.Size = new Size(381, 155);
            panelAdjust.TabIndex = 1;
            //
            // btnDecrease
            //
            btnDecrease.Dock = DockStyle.Top;
            btnDecrease.FlatStyle = FlatStyle.Flat;
            btnDecrease.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDecrease.Location = new Point(0, 75);
            btnDecrease.Margin = new Padding(0);
            btnDecrease.Name = "btnDecrease";
            btnDecrease.Size = new Size(381, 50);
            btnDecrease.TabIndex = 0;
            btnDecrease.Text = "▼  Decrease (-5.0 PSIG)";
            //
            // btnIncrease
            //
            btnIncrease.Dock = DockStyle.Top;
            btnIncrease.FlatStyle = FlatStyle.Flat;
            btnIncrease.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnIncrease.Location = new Point(0, 25);
            btnIncrease.Margin = new Padding(0, 0, 0, 0);
            btnIncrease.Name = "btnIncrease";
            btnIncrease.Size = new Size(381, 50);
            btnIncrease.TabIndex = 1;
            btnIncrease.Text = "▲  Increase (+5.0 PSIG)";
            //
            // lblAdjustPressureLabel
            //
            lblAdjustPressureLabel.Dock = DockStyle.Top;
            lblAdjustPressureLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAdjustPressureLabel.Location = new Point(0, 0);
            lblAdjustPressureLabel.Margin = new Padding(0);
            lblAdjustPressureLabel.Name = "lblAdjustPressureLabel";
            lblAdjustPressureLabel.Size = new Size(381, 25);
            lblAdjustPressureLabel.TabIndex = 2;
            lblAdjustPressureLabel.Text = "Adjust Pressure:";
            lblAdjustPressureLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblIncrementLabel
            //
            lblIncrementLabel.Dock = DockStyle.Fill;
            lblIncrementLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblIncrementLabel.Location = new Point(0, 0);
            lblIncrementLabel.Margin = new Padding(0);
            lblIncrementLabel.Name = "lblIncrementLabel";
            lblIncrementLabel.Size = new Size(381, 25);
            lblIncrementLabel.TabIndex = 0;
            lblIncrementLabel.Text = "Increment (PSIG)";
            lblIncrementLabel.TextAlign = ContentAlignment.BottomCenter;
            //
            // txtIncrement
            //
            txtIncrement.Anchor = AnchorStyles.None;
            txtIncrement.Font = new Font("Courier New", 14F, FontStyle.Bold);
            txtIncrement.Location = new Point(115, 0);
            txtIncrement.Name = "txtIncrement";
            txtIncrement.Size = new Size(150, 29);
            txtIncrement.TabIndex = 1;
            txtIncrement.Text = "5.0";
            txtIncrement.TextAlign = HorizontalAlignment.Center;
            //
            // incrementButtonsRow
            //
            incrementButtonsRow.ColumnCount = 3;
            incrementButtonsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            incrementButtonsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 10F));
            incrementButtonsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            incrementButtonsRow.Controls.Add(btnIncrementMinus, 0, 0);
            incrementButtonsRow.Controls.Add(btnIncrementPlus, 2, 0);
            incrementButtonsRow.Dock = DockStyle.Fill;
            incrementButtonsRow.Location = new Point(0, 0);
            incrementButtonsRow.Margin = new Padding(40, 0, 40, 0);
            incrementButtonsRow.Name = "incrementButtonsRow";
            incrementButtonsRow.RowCount = 1;
            incrementButtonsRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            incrementButtonsRow.Size = new Size(301, 40);
            incrementButtonsRow.TabIndex = 2;
            //
            // btnIncrementMinus
            //
            btnIncrementMinus.Dock = DockStyle.Fill;
            btnIncrementMinus.FlatStyle = FlatStyle.Flat;
            btnIncrementMinus.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnIncrementMinus.Location = new Point(0, 0);
            btnIncrementMinus.Margin = new Padding(0);
            btnIncrementMinus.Name = "btnIncrementMinus";
            btnIncrementMinus.Size = new Size(145, 40);
            btnIncrementMinus.TabIndex = 0;
            btnIncrementMinus.Text = "−";
            //
            // btnIncrementPlus
            //
            btnIncrementPlus.Dock = DockStyle.Fill;
            btnIncrementPlus.FlatStyle = FlatStyle.Flat;
            btnIncrementPlus.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnIncrementPlus.Location = new Point(155, 0);
            btnIncrementPlus.Margin = new Padding(0);
            btnIncrementPlus.Name = "btnIncrementPlus";
            btnIncrementPlus.Size = new Size(146, 40);
            btnIncrementPlus.TabIndex = 1;
            btnIncrementPlus.Text = "+";
            //
            // panelSystemSettings
            //
            panelSystemSettings.BackColor = Color.FromArgb(250, 250, 250);
            panelSystemSettings.Controls.Add(systemSettingsStack);
            panelSystemSettings.Dock = DockStyle.Fill;
            panelSystemSettings.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            panelSystemSettings.Location = new Point(860, 20);
            panelSystemSettings.Margin = new Padding(5, 0, 0, 5);
            panelSystemSettings.Name = "panelSystemSettings";
            panelSystemSettings.Padding = new Padding(16);
            panelSystemSettings.Size = new Size(400, 240);
            panelSystemSettings.TabIndex = 0;
            panelSystemSettings.Text = "System Settings";
            // 
            // systemSettingsStack
            // 
            systemSettingsStack.ColumnCount = 1;
            systemSettingsStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            systemSettingsStack.Controls.Add(settingRampSpeed, 0, 0);
            systemSettingsStack.Controls.Add(settingMaxPressure, 0, 1);
            systemSettingsStack.Controls.Add(settingMaxIncrement, 0, 2);
            systemSettingsStack.Dock = DockStyle.Fill;
            systemSettingsStack.Location = new Point(16, 44);
            systemSettingsStack.Margin = new Padding(0);
            systemSettingsStack.Name = "systemSettingsStack";
            systemSettingsStack.RowCount = 3;
            systemSettingsStack.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            systemSettingsStack.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            systemSettingsStack.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            systemSettingsStack.Size = new Size(366, 178);
            systemSettingsStack.TabIndex = 0;
            // 
            // settingRampSpeed
            // 
            settingRampSpeed.BorderStyle = BorderStyle.FixedSingle;
            settingRampSpeed.Controls.Add(settingRampSpeedRow);
            settingRampSpeed.Dock = DockStyle.Fill;
            settingRampSpeed.Location = new Point(0, 0);
            settingRampSpeed.Margin = new Padding(0, 0, 0, 10);
            settingRampSpeed.Name = "settingRampSpeed";
            settingRampSpeed.Size = new Size(366, 49);
            settingRampSpeed.TabIndex = 0;
            // 
            // settingRampSpeedRow
            // 
            settingRampSpeedRow.ColumnCount = 3;
            settingRampSpeedRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 4F));
            settingRampSpeedRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            settingRampSpeedRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            settingRampSpeedRow.Controls.Add(stripRampSpeed, 0, 0);
            settingRampSpeedRow.Controls.Add(lblRampSpeedLabel, 1, 0);
            settingRampSpeedRow.Controls.Add(lblRampSpeedValue, 2, 0);
            settingRampSpeedRow.Dock = DockStyle.Fill;
            settingRampSpeedRow.Location = new Point(0, 0);
            settingRampSpeedRow.Margin = new Padding(0);
            settingRampSpeedRow.Name = "settingRampSpeedRow";
            settingRampSpeedRow.RowCount = 1;
            settingRampSpeedRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            settingRampSpeedRow.Size = new Size(364, 47);
            settingRampSpeedRow.TabIndex = 0;
            // 
            // stripRampSpeed
            // 
            stripRampSpeed.Dock = DockStyle.Fill;
            stripRampSpeed.Location = new Point(0, 0);
            stripRampSpeed.Margin = new Padding(0);
            stripRampSpeed.Name = "stripRampSpeed";
            stripRampSpeed.Size = new Size(4, 47);
            stripRampSpeed.TabIndex = 0;
            // 
            // lblRampSpeedLabel
            // 
            lblRampSpeedLabel.Dock = DockStyle.Fill;
            lblRampSpeedLabel.Font = new Font("Segoe UI", 10F);
            lblRampSpeedLabel.Location = new Point(16, 0);
            lblRampSpeedLabel.Margin = new Padding(12, 0, 0, 0);
            lblRampSpeedLabel.Name = "lblRampSpeedLabel";
            lblRampSpeedLabel.Size = new Size(222, 47);
            lblRampSpeedLabel.TabIndex = 1;
            lblRampSpeedLabel.Text = "Ramp Speed";
            lblRampSpeedLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblRampSpeedValue
            //
            lblRampSpeedValue.Dock = DockStyle.Fill;
            lblRampSpeedValue.Font = new Font("Courier New", 10F, FontStyle.Bold);
            lblRampSpeedValue.Location = new Point(238, 0);
            lblRampSpeedValue.Margin = new Padding(0, 0, 12, 0);
            lblRampSpeedValue.Name = "lblRampSpeedValue";
            lblRampSpeedValue.Size = new Size(114, 47);
            lblRampSpeedValue.TabIndex = 2;
            lblRampSpeedValue.Text = "PSIG/s";
            lblRampSpeedValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // settingMaxPressure
            // 
            settingMaxPressure.BorderStyle = BorderStyle.FixedSingle;
            settingMaxPressure.Controls.Add(settingMaxPressureRow);
            settingMaxPressure.Dock = DockStyle.Fill;
            settingMaxPressure.Location = new Point(0, 59);
            settingMaxPressure.Margin = new Padding(0, 0, 0, 10);
            settingMaxPressure.Name = "settingMaxPressure";
            settingMaxPressure.Size = new Size(366, 49);
            settingMaxPressure.TabIndex = 1;
            // 
            // settingMaxPressureRow
            // 
            settingMaxPressureRow.ColumnCount = 3;
            settingMaxPressureRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 4F));
            settingMaxPressureRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            settingMaxPressureRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            settingMaxPressureRow.Controls.Add(stripMaxPressure, 0, 0);
            settingMaxPressureRow.Controls.Add(lblMaxPressureLabel, 1, 0);
            settingMaxPressureRow.Controls.Add(lblMaxPressureValue, 2, 0);
            settingMaxPressureRow.Dock = DockStyle.Fill;
            settingMaxPressureRow.Location = new Point(0, 0);
            settingMaxPressureRow.Margin = new Padding(0);
            settingMaxPressureRow.Name = "settingMaxPressureRow";
            settingMaxPressureRow.RowCount = 1;
            settingMaxPressureRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            settingMaxPressureRow.Size = new Size(364, 47);
            settingMaxPressureRow.TabIndex = 0;
            //
            // stripMaxPressure
            //
            stripMaxPressure.Dock = DockStyle.Fill;
            stripMaxPressure.Location = new Point(0, 0);
            stripMaxPressure.Margin = new Padding(0);
            stripMaxPressure.Name = "stripMaxPressure";
            stripMaxPressure.Size = new Size(4, 47);
            stripMaxPressure.TabIndex = 0;
            //
            // lblMaxPressureLabel
            //
            lblMaxPressureLabel.Dock = DockStyle.Fill;
            lblMaxPressureLabel.Font = new Font("Segoe UI", 10F);
            lblMaxPressureLabel.Location = new Point(16, 0);
            lblMaxPressureLabel.Margin = new Padding(12, 0, 0, 0);
            lblMaxPressureLabel.Name = "lblMaxPressureLabel";
            lblMaxPressureLabel.Size = new Size(222, 47);
            lblMaxPressureLabel.TabIndex = 1;
            lblMaxPressureLabel.Text = "Max Pressure";
            lblMaxPressureLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblMaxPressureValue
            //
            lblMaxPressureValue.Dock = DockStyle.Fill;
            lblMaxPressureValue.Font = new Font("Courier New", 10F, FontStyle.Bold);
            lblMaxPressureValue.Location = new Point(238, 0);
            lblMaxPressureValue.Margin = new Padding(0, 0, 12, 0);
            lblMaxPressureValue.Name = "lblMaxPressureValue";
            lblMaxPressureValue.Size = new Size(114, 47);
            lblMaxPressureValue.TabIndex = 2;
            lblMaxPressureValue.Text = "200 PSIG";
            lblMaxPressureValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // settingMaxIncrement
            // 
            settingMaxIncrement.BorderStyle = BorderStyle.FixedSingle;
            settingMaxIncrement.Controls.Add(settingMaxIncrementRow);
            settingMaxIncrement.Dock = DockStyle.Fill;
            settingMaxIncrement.Location = new Point(0, 118);
            settingMaxIncrement.Margin = new Padding(0, 0, 0, 10);
            settingMaxIncrement.Name = "settingMaxIncrement";
            settingMaxIncrement.Size = new Size(366, 50);
            settingMaxIncrement.TabIndex = 3;
            // 
            // settingMaxIncrementRow
            // 
            settingMaxIncrementRow.ColumnCount = 3;
            settingMaxIncrementRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 4F));
            settingMaxIncrementRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            settingMaxIncrementRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            settingMaxIncrementRow.Controls.Add(stripMaxIncrement, 0, 0);
            settingMaxIncrementRow.Controls.Add(lblMaxIncrementLabel, 1, 0);
            settingMaxIncrementRow.Controls.Add(lblMaxIncrementValue, 2, 0);
            settingMaxIncrementRow.Dock = DockStyle.Fill;
            settingMaxIncrementRow.Location = new Point(0, 0);
            settingMaxIncrementRow.Margin = new Padding(0);
            settingMaxIncrementRow.Name = "settingMaxIncrementRow";
            settingMaxIncrementRow.RowCount = 1;
            settingMaxIncrementRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            settingMaxIncrementRow.Size = new Size(364, 48);
            settingMaxIncrementRow.TabIndex = 0;
            //
            // stripMaxIncrement
            //
            stripMaxIncrement.Dock = DockStyle.Fill;
            stripMaxIncrement.Location = new Point(0, 0);
            stripMaxIncrement.Margin = new Padding(0);
            stripMaxIncrement.Name = "stripMaxIncrement";
            stripMaxIncrement.Size = new Size(4, 48);
            stripMaxIncrement.TabIndex = 0;
            //
            // lblMaxIncrementLabel
            //
            lblMaxIncrementLabel.Dock = DockStyle.Fill;
            lblMaxIncrementLabel.Font = new Font("Segoe UI", 10F);
            lblMaxIncrementLabel.Location = new Point(16, 0);
            lblMaxIncrementLabel.Margin = new Padding(12, 0, 0, 0);
            lblMaxIncrementLabel.Name = "lblMaxIncrementLabel";
            lblMaxIncrementLabel.Size = new Size(222, 48);
            lblMaxIncrementLabel.TabIndex = 1;
            lblMaxIncrementLabel.Text = "Max Increment";
            lblMaxIncrementLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblMaxIncrementValue
            //
            lblMaxIncrementValue.Dock = DockStyle.Fill;
            lblMaxIncrementValue.Font = new Font("Courier New", 10F, FontStyle.Bold);
            lblMaxIncrementValue.Location = new Point(238, 0);
            lblMaxIncrementValue.Margin = new Padding(0, 0, 12, 0);
            lblMaxIncrementValue.Name = "lblMaxIncrementValue";
            lblMaxIncrementValue.Size = new Size(114, 48);
            lblMaxIncrementValue.TabIndex = 2;
            lblMaxIncrementValue.Text = "20 PSIG";
            lblMaxIncrementValue.TextAlign = ContentAlignment.MiddleRight;
            //
            // panelStatusInfo
            //
            panelStatusInfo.BackColor = Color.FromArgb(227, 242, 253);
            panelStatusInfo.Controls.Add(lblStatusInfoText);
            panelStatusInfo.Dock = DockStyle.Fill;
            panelStatusInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            panelStatusInfo.Location = new Point(860, 260);
            panelStatusInfo.Margin = new Padding(5, 5, 0, 0);
            panelStatusInfo.Name = "panelStatusInfo";
            panelStatusInfo.Padding = new Padding(16);
            panelStatusInfo.Size = new Size(400, 351);
            panelStatusInfo.TabIndex = 2;
            panelStatusInfo.Text = "Status Information";
            // 
            // lblStatusInfoText
            // 
            lblStatusInfoText.BackColor = Color.FromArgb(227, 242, 253);
            lblStatusInfoText.BorderStyle = BorderStyle.None;
            lblStatusInfoText.Dock = DockStyle.Fill;
            lblStatusInfoText.Font = new Font("Segoe UI", 9F);
            lblStatusInfoText.Location = new Point(16, 42);
            lblStatusInfoText.Name = "lblStatusInfoText";
            lblStatusInfoText.ReadOnly = true;
            lblStatusInfoText.Size = new Size(366, 291);
            lblStatusInfoText.TabIndex = 0;
            lblStatusInfoText.Text = "• Controller is running\n• Pressure increasing\n• Systems operational\n• Last update: 0.5s ago";
            //
            // settingMinPressure
            // 
            settingMinPressure.BorderStyle = BorderStyle.FixedSingle;
            settingMinPressure.Controls.Add(settingMinPressureRow);
            settingMinPressure.Dock = DockStyle.Fill;
            settingMinPressure.Location = new Point(0, 96);
            settingMinPressure.Margin = new Padding(0, 0, 0, 10);
            settingMinPressure.Name = "settingMinPressure";
            settingMinPressure.Size = new Size(366, 38);
            settingMinPressure.TabIndex = 2;
            // 
            // settingMinPressureRow
            // 
            settingMinPressureRow.ColumnCount = 3;
            settingMinPressureRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 4F));
            settingMinPressureRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            settingMinPressureRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            settingMinPressureRow.Controls.Add(stripMinPressure, 0, 0);
            settingMinPressureRow.Controls.Add(lblMinPressureLabel, 1, 0);
            settingMinPressureRow.Controls.Add(lblMinPressureValue, 2, 0);
            settingMinPressureRow.Dock = DockStyle.Fill;
            settingMinPressureRow.Location = new Point(0, 0);
            settingMinPressureRow.Margin = new Padding(0);
            settingMinPressureRow.Name = "settingMinPressureRow";
            settingMinPressureRow.RowCount = 1;
            settingMinPressureRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            settingMinPressureRow.Size = new Size(364, 36);
            settingMinPressureRow.TabIndex = 0;
            // 
            // stripMinPressure
            // 
            stripMinPressure.Dock = DockStyle.Fill;
            stripMinPressure.Location = new Point(0, 0);
            stripMinPressure.Margin = new Padding(0);
            stripMinPressure.Name = "stripMinPressure";
            stripMinPressure.Size = new Size(4, 36);
            stripMinPressure.TabIndex = 0;
            // 
            // lblMinPressureLabel
            // 
            lblMinPressureLabel.Dock = DockStyle.Fill;
            lblMinPressureLabel.Font = new Font("Segoe UI", 10F);
            lblMinPressureLabel.Location = new Point(16, 0);
            lblMinPressureLabel.Margin = new Padding(12, 0, 0, 0);
            lblMinPressureLabel.Name = "lblMinPressureLabel";
            lblMinPressureLabel.Size = new Size(222, 36);
            lblMinPressureLabel.TabIndex = 1;
            lblMinPressureLabel.Text = "Min Pressure";
            lblMinPressureLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblMinPressureValue
            // 
            lblMinPressureValue.Dock = DockStyle.Fill;
            lblMinPressureValue.Font = new Font("Courier New", 10F, FontStyle.Bold);
            lblMinPressureValue.Location = new Point(238, 0);
            lblMinPressureValue.Margin = new Padding(0, 0, 12, 0);
            lblMinPressureValue.Name = "lblMinPressureValue";
            lblMinPressureValue.Size = new Size(114, 36);
            lblMinPressureValue.TabIndex = 2;
            lblMinPressureValue.Text = "0 PSIG";
            lblMinPressureValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // settingMinIncrement
            // 
            settingMinIncrement.BorderStyle = BorderStyle.FixedSingle;
            settingMinIncrement.Controls.Add(settingMinIncrementRow);
            settingMinIncrement.Dock = DockStyle.Fill;
            settingMinIncrement.Location = new Point(0, 192);
            settingMinIncrement.Margin = new Padding(0);
            settingMinIncrement.Name = "settingMinIncrement";
            settingMinIncrement.Size = new Size(366, 38);
            settingMinIncrement.TabIndex = 4;
            // 
            // settingMinIncrementRow
            // 
            settingMinIncrementRow.ColumnCount = 3;
            settingMinIncrementRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 4F));
            settingMinIncrementRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            settingMinIncrementRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            settingMinIncrementRow.Controls.Add(stripMinIncrement, 0, 0);
            settingMinIncrementRow.Controls.Add(lblMinIncrementLabel, 1, 0);
            settingMinIncrementRow.Controls.Add(lblMinIncrementValue, 2, 0);
            settingMinIncrementRow.Dock = DockStyle.Fill;
            settingMinIncrementRow.Location = new Point(0, 0);
            settingMinIncrementRow.Margin = new Padding(0);
            settingMinIncrementRow.Name = "settingMinIncrementRow";
            settingMinIncrementRow.RowCount = 1;
            settingMinIncrementRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            settingMinIncrementRow.Size = new Size(364, 36);
            settingMinIncrementRow.TabIndex = 0;
            // 
            // stripMinIncrement
            // 
            stripMinIncrement.Dock = DockStyle.Fill;
            stripMinIncrement.Location = new Point(0, 0);
            stripMinIncrement.Margin = new Padding(0);
            stripMinIncrement.Name = "stripMinIncrement";
            stripMinIncrement.Size = new Size(4, 36);
            stripMinIncrement.TabIndex = 0;
            // 
            // lblMinIncrementLabel
            // 
            lblMinIncrementLabel.Dock = DockStyle.Fill;
            lblMinIncrementLabel.Font = new Font("Segoe UI", 10F);
            lblMinIncrementLabel.Location = new Point(16, 0);
            lblMinIncrementLabel.Margin = new Padding(12, 0, 0, 0);
            lblMinIncrementLabel.Name = "lblMinIncrementLabel";
            lblMinIncrementLabel.Size = new Size(222, 36);
            lblMinIncrementLabel.TabIndex = 1;
            lblMinIncrementLabel.Text = "Min Increment";
            lblMinIncrementLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblMinIncrementValue
            // 
            lblMinIncrementValue.Dock = DockStyle.Fill;
            lblMinIncrementValue.Font = new Font("Courier New", 10F, FontStyle.Bold);
            lblMinIncrementValue.Location = new Point(238, 0);
            lblMinIncrementValue.Margin = new Padding(0, 0, 12, 0);
            lblMinIncrementValue.Name = "lblMinIncrementValue";
            lblMinIncrementValue.Size = new Size(114, 36);
            lblMinIncrementValue.TabIndex = 2;
            lblMinIncrementValue.Text = "0.1 PSIG";
            lblMinIncrementValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // MainWindow
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(1284, 781);
            Controls.Add(rootLayout);
            Controls.Add(menuMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuMain;
            MaximizeBox = false;
            MaximumSize = new Size(1300, 820);
            MinimumSize = new Size(1300, 820);
            Name = "MainWindow";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Precision Pressure Controller";
            menuMain.ResumeLayout(false);
            menuMain.PerformLayout();
            rootLayout.ResumeLayout(false);
            panelStatusBar.ResumeLayout(false);
            statusLayout.ResumeLayout(false);
            statusLayout.PerformLayout();
            statusConnPanel.ResumeLayout(false);
            statusConnPanel.PerformLayout();
            statusCenterPanel.ResumeLayout(false);
            statusCenterPanel.PerformLayout();
            ((ISupportInitialize)picLogo).EndInit();
            panelToolbar.ResumeLayout(false);
            toolbarFlow.ResumeLayout(false);
            toolbarFlow.PerformLayout();
            layoutContent.ResumeLayout(false);
            cardCurrent.ResumeLayout(false);
            panelCurrentRate.ResumeLayout(false);
            flowCurrentRate.ResumeLayout(false);
            flowCurrentRate.PerformLayout();
            cardTarget.ResumeLayout(false);
            panelTargetStatus.ResumeLayout(false);
            flowTargetStatus.ResumeLayout(false);
            flowTargetStatus.PerformLayout();
            sectionSetTarget.ResumeLayout(false);
            setTargetRow.ResumeLayout(false);
            setTargetRow.PerformLayout();
            sectionPressureControl.ResumeLayout(false);
            pressureControlColumns.ResumeLayout(false);
            panelIncrement.ResumeLayout(false);
            panelIncrement.PerformLayout();
            panelAdjust.ResumeLayout(false);
            incrementButtonsRow.ResumeLayout(false);
            panelSystemSettings.ResumeLayout(false);
            systemSettingsStack.ResumeLayout(false);
            settingRampSpeed.ResumeLayout(false);
            settingRampSpeedRow.ResumeLayout(false);
            settingMaxPressure.ResumeLayout(false);
            settingMaxPressureRow.ResumeLayout(false);
            settingMaxIncrement.ResumeLayout(false);
            settingMaxIncrementRow.ResumeLayout(false);
            panelStatusInfo.ResumeLayout(false);
            settingMinPressure.ResumeLayout(false);
            settingMinPressureRow.ResumeLayout(false);
            settingMinIncrement.ResumeLayout(false);
            settingMinIncrementRow.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
} 