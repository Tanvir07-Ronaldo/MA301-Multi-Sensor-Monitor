namespace MA301_Live_Monitor
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Designer code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // menu strip
            this.menuMain = new System.Windows.Forms.MenuStrip();
            this.miFile = new System.Windows.Forms.ToolStripMenuItem();
            this.miFExit = new System.Windows.Forms.ToolStripMenuItem();
            this.miMeasurement = new System.Windows.Forms.ToolStripMenuItem();
            this.miMStart = new System.Windows.Forms.ToolStripMenuItem();
            this.miMStop = new System.Windows.Forms.ToolStripMenuItem();
            this.miMPause = new System.Windows.Forms.ToolStripMenuItem();
            this.miMStartAll = new System.Windows.Forms.ToolStripMenuItem();
            this.miMStopAll = new System.Windows.Forms.ToolStripMenuItem();
            this.miAnalysis = new System.Windows.Forms.ToolStripMenuItem();
            this.miAFft = new System.Windows.Forms.ToolStripMenuItem();
            this.miASpec = new System.Windows.Forms.ToolStripMenuItem();
            this.miAExportCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.miAExportMs = new System.Windows.Forms.ToolStripMenuItem();
            this.miView = new System.Windows.Forms.ToolStripMenuItem();
            this.miVWave = new System.Windows.Forms.ToolStripMenuItem();
            this.miHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.miHAbout = new System.Windows.Forms.ToolStripMenuItem();

            // toolbar buttons
            this.btnAddDevice = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnStartAll = new System.Windows.Forms.Button();
            this.btnStopAll = new System.Windows.Forms.Button();
            this.btnConfig = new System.Windows.Forms.Button();
            this.btnRemoveDevice = new System.Windows.Forms.Button();
            this.lblClock = new System.Windows.Forms.Label();
            this.clockTimer = new System.Windows.Forms.Timer(this.components);

            // grid + log
            this.gridDevices = new System.Windows.Forms.DataGridView();
            this.lstLog = new System.Windows.Forms.ListView();
            this.colTs = new System.Windows.Forms.ColumnHeader();
            this.colSrc = new System.Windows.Forms.ColumnHeader();
            this.colMsg = new System.Windows.Forms.ColumnHeader();

            // bottom bar
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblBottomStatus = new System.Windows.Forms.Label();
            this.lblBottomCount = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.gridDevices)).BeginInit();
            this.SuspendLayout();

            // === MENU STRIP ===
            this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.miFile, this.miMeasurement, this.miAnalysis, this.miView, this.miHelp });
            this.menuMain.Location = new System.Drawing.Point(0, 0);
            this.menuMain.Name = "menuMain";
            this.menuMain.Size = new System.Drawing.Size(1200, 24);

            this.miFile.Text = "File";
            this.miFile.DropDownItems.Add(this.miFExit);
            this.miFExit.Text = "Exit";
            this.miFExit.Click += new System.EventHandler(this.miExit_Click);

            this.miMeasurement.Text = "Measurement";
            this.miMeasurement.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.miMStart, this.miMStop, this.miMPause, this.miMStartAll, this.miMStopAll });
            this.miMStart.Text = "Start";
            this.miMStart.Click += new System.EventHandler(this.miMStart_Click);
            this.miMStop.Text = "Stop";
            this.miMStop.Click += new System.EventHandler(this.miMStop_Click);
            this.miMPause.Text = "Pause";
            this.miMPause.Click += new System.EventHandler(this.miMPause_Click);
            this.miMStartAll.Text = "Start All";
            this.miMStartAll.Click += new System.EventHandler(this.miMStartAll_Click);
            this.miMStopAll.Text = "Stop All";
            this.miMStopAll.Click += new System.EventHandler(this.miMStopAll_Click);

            this.miAnalysis.Text = "Analysis";
            this.miAnalysis.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.miAFft, this.miASpec, this.miAExportCsv, this.miAExportMs });
            this.miAFft.Text = "FFT Analysis";
            this.miAFft.Click += new System.EventHandler(this.miAFft_Click);
            this.miASpec.Text = "Spectrogram";
            this.miASpec.Click += new System.EventHandler(this.miASpec_Click);
            this.miAExportCsv.Text = "Export CSV";
            this.miAExportCsv.Click += new System.EventHandler(this.miAExportCsv_Click);
            this.miAExportMs.Text = "Export MiniSEED";
            this.miAExportMs.Click += new System.EventHandler(this.miAExportMs_Click);

            this.miView.Text = "View Window";
            this.miView.DropDownItems.Add(this.miVWave);
            this.miVWave.Text = "Waveform";
            this.miVWave.Click += new System.EventHandler(this.miVWave_Click);

            this.miHelp.Text = "Help";
            this.miHelp.DropDownItems.Add(this.miHAbout);
            this.miHAbout.Text = "About";
            this.miHAbout.Click += new System.EventHandler(this.miHAbout_Click);

            // === TOOLBAR BUTTONS (y = 30, just under menu) ===
            int y = 30;
            ToolBtn(this.btnAddDevice, "+ Add Device", 10, y, 110, this.btnAddDevice_Click);
            ToolBtn(this.btnStart, "\u25B7 Start", 125, y, 75, this.btnStart_Click);
            ToolBtn(this.btnStop, "\u25A1 Stop", 205, y, 75, this.btnStop_Click);
            ToolBtn(this.btnPause, "\u2759\u2759 Pause", 285, y, 80, this.btnPause_Click);
            ToolBtn(this.btnStartAll, "\u25B7\u25B7 Start All", 370, y, 95, this.btnStartAll_Click);
            ToolBtn(this.btnStopAll, "\u25A1\u25A1 Stop All", 470, y, 95, this.btnStopAll_Click);
            ToolBtn(this.btnConfig, "\u2699 Configuration", 575, y, 120, this.btnConfig_Click);
            ToolBtn(this.btnRemoveDevice, "\u2716 Remove Device", 700, y, 130, this.btnRemoveDevice_Click);

            this.lblClock.AutoSize = true;
            this.lblClock.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblClock.ForeColor = System.Drawing.Color.Black;
            this.lblClock.BackColor = System.Drawing.Color.White;
            this.lblClock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblClock.Padding = new System.Windows.Forms.Padding(8, 5, 8, 5);
            this.lblClock.Location = new System.Drawing.Point(1080, y + 2);
            this.lblClock.Text = "00:00:00";

            this.clockTimer.Enabled = true;
            this.clockTimer.Interval = 1000;
            this.clockTimer.Tick += new System.EventHandler(this.clockTimer_Tick);

            // === DEVICE GRID ===
            this.gridDevices.Location = new System.Drawing.Point(0, 70);
            this.gridDevices.Size = new System.Drawing.Size(1200, 220);
            this.gridDevices.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.gridDevices.Name = "gridDevices";
            this.gridDevices.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.gridDevices.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Gainsboro;
            this.gridDevices.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.gridDevices.EnableHeadersVisualStyles = false;

            // === LOG ===
            this.lstLog.Location = new System.Drawing.Point(0, 295);
            this.lstLog.Size = new System.Drawing.Size(1200, 240);
            this.lstLog.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lstLog.View = System.Windows.Forms.View.Details;
            this.lstLog.FullRowSelect = true;
            this.lstLog.GridLines = false;
            this.lstLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstLog.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this.colTs, this.colSrc, this.colMsg });
            this.colTs.Text = "Timestamp"; this.colTs.Width = 150;
            this.colSrc.Text = "Source"; this.colSrc.Width = 110;
            this.colMsg.Text = "Message"; this.colMsg.Width = 920;

            // === BOTTOM STATUS BAR ===
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Height = 24;
            this.pnlBottom.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.lblBottomStatus.AutoSize = true;
            this.lblBottomStatus.Location = new System.Drawing.Point(10, 4);
            this.lblBottomStatus.Text = "No device";

            this.lblBottomCount.AutoSize = true;
            this.lblBottomCount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblBottomCount.Location = new System.Drawing.Point(1000, 4);
            this.lblBottomCount.Text = "Devices: 0 | Measuring: 0";

            this.pnlBottom.Controls.Add(this.lblBottomStatus);
            this.pnlBottom.Controls.Add(this.lblBottomCount);

            // === FORM ===
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 560);
            this.MainMenuStrip = this.menuMain;

            this.Controls.Add(this.lstLog);
            this.Controls.Add(this.gridDevices);
            this.Controls.Add(this.btnAddDevice);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnStartAll);
            this.Controls.Add(this.btnStopAll);
            this.Controls.Add(this.btnConfig);
            this.Controls.Add(this.btnRemoveDevice);
            this.Controls.Add(this.lblClock);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.menuMain);

            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.Name = "Form1";
            this.Text = "MA301 Multi Sensor Monitor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.gridDevices)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // helper . style a toolbar button
        private void ToolBtn(System.Windows.Forms.Button b, string text, int x, int y, int w, System.EventHandler h)
        {
            b.Text = text;
            b.Location = new System.Drawing.Point(x, y);
            b.Size = new System.Drawing.Size(w, 32);
            b.BackColor = System.Drawing.Color.WhiteSmoke;
            b.FlatStyle = System.Windows.Forms.FlatStyle.System;
            b.UseVisualStyleBackColor = false;
            b.Click += h;
        }

        #endregion

        // menu
        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem miFile, miFExit;
        private System.Windows.Forms.ToolStripMenuItem miMeasurement, miMStart, miMStop, miMPause, miMStartAll, miMStopAll;
        private System.Windows.Forms.ToolStripMenuItem miAnalysis, miAFft, miASpec, miAExportCsv, miAExportMs;
        private System.Windows.Forms.ToolStripMenuItem miView, miVWave;
        private System.Windows.Forms.ToolStripMenuItem miHelp, miHAbout;

        // toolbar
        private System.Windows.Forms.Button btnAddDevice, btnStart, btnStop, btnPause, btnStartAll, btnStopAll, btnConfig, btnRemoveDevice;
        private System.Windows.Forms.Label lblClock;
        private System.Windows.Forms.Timer clockTimer;

        // grid + log
        private System.Windows.Forms.DataGridView gridDevices;
        private System.Windows.Forms.ListView lstLog;
        private System.Windows.Forms.ColumnHeader colTs, colSrc, colMsg;

        // bottom
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblBottomStatus, lblBottomCount;
    }
}
