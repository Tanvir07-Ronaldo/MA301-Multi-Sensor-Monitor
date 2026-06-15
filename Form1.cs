using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Numerics;//fft
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using OxyPlot;//chart library
using OxyPlot.Axes;
using OxyPlot.Series;

namespace MA301_Live_Monitor
{
    public partial class Form1 : Form
    {
        // UDP . single socket , route by source ip
        UdpClient udp;
        const int LOCAL_PORT = 1204;
        bool listening = false;

        // Devices . any number , user adds via Add Device button
        List<Sensor> sensors = new List<Sensor>();
        Dictionary<string, Sensor> byIp = new Dictionary<string, Sensor>();

        // Constants
        const double SCALE = 3802.4;//gal conversion
        const int MAX_POINTS = 6000;//60sec window at 100sps
        const int SR = 100;//sample rate

        // currently selected sensor (or null)
        Sensor Selected => (gridDevices.CurrentRow != null && gridDevices.CurrentRow.Index < sensors.Count) ? sensors[gridDevices.CurrentRow.Index] : null;

        public Form1()
        {
            InitializeComponent();
            BuildGrid();
            OpenSocket();
            Log("System", "MA301 Multi Sensor Monitor started", Color.Black);
        }

        // grid column
        void BuildGrid()
        {
            gridDevices.AutoGenerateColumns = false;
            gridDevices.Columns.Clear();

            AddCol("Device", "Device", 100);
            AddCol("Status", "Status", 90);
            AddCol("Location", "Location", 90);
            AddCol("Address", "Address", 120);
            AddCol("Port", "Port", 60);
            AddCol("Date", "Date", 90);
            AddCol("Time", "Time", 75);
            AddCol("RxRate", "Rx Rate", 85);
            AddCol("TxRate", "Tx Rate", 75);
            AddCol("BytesReceived", "Bytes Received", 105);
            AddCol("BytesSent", "Bytes Sent", 90);

            gridDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDevices.MultiSelect = false;
            gridDevices.RowHeadersVisible = false;
            gridDevices.AllowUserToAddRows = false;
            gridDevices.AllowUserToDeleteRows = false;
            gridDevices.AllowUserToResizeRows = false;
            gridDevices.ReadOnly = true;
            gridDevices.BackgroundColor = Color.White;
            gridDevices.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            gridDevices.DefaultCellStyle.SelectionForeColor = Color.White;
            gridDevices.CellDoubleClick += (a, b) => OpenWaveform();
            gridDevices.SelectionChanged += (a, b) => UpdateBottomBar();
        }

        void AddCol(string name, string header, int width)
        {
            gridDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                Width = width,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });
        }

        //  socket 
        void OpenSocket()
        {
            try
            {
                udp = new UdpClient(new IPEndPoint(IPAddress.Any, LOCAL_PORT));
                udp.Client.ReceiveTimeout = 500;
                listening = true;
                Task.Run(() => Receive());
                Log("System", "Listening on port " + LOCAL_PORT, Color.Gray);
            }
            catch (Exception ex)
            {
                Log("System", "Socket open fail: " + ex.Message, Color.Red);
                MessageBox.Show("Cannot bind port " + LOCAL_PORT + ".\n" + ex.Message);
            }
        }

      
        // MENU HANDLERS
  

        // File menu
        private void miExit_Click(object sender, EventArgs e) => Close();

        // Measurement menu
        private void miMStart_Click(object sender, EventArgs e) => btnStart_Click(sender, e);
        private void miMStop_Click(object sender, EventArgs e) => btnStop_Click(sender, e);
        private void miMPause_Click(object sender, EventArgs e) => btnPause_Click(sender, e);
        private void miMStartAll_Click(object sender, EventArgs e) => btnStartAll_Click(sender, e);
        private void miMStopAll_Click(object sender, EventArgs e) => btnStopAll_Click(sender, e);

        // Analysis menu
        private void miAFft_Click(object sender, EventArgs e) => OpenAnalysis(AnalysisMode.FFT);
        private void miASpec_Click(object sender, EventArgs e) => OpenAnalysis(AnalysisMode.Spectrogram);
        private void miAExportCsv_Click(object sender, EventArgs e) => ExportCsv();
        private void miAExportMs_Click(object sender, EventArgs e) => ExportMiniSeed();

        // View Window menu
        private void miVWave_Click(object sender, EventArgs e) => OpenWaveform();

        // Help menu
        private void miHAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("MA301 Multi Sensor Monitor\nDOIT Co. , Daejeon\nBuilt by Tanvir", "About");
        }

  
        // TOOLBAR BUTTONS
        

        private void btnAddDevice_Click(object sender, EventArgs e)
        {
            using (var dlg = new AddDeviceForm())
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                if (sensors.Any(x => x.IpString == dlg.IpOut.ToString()))
                {
                    MessageBox.Show("Device with this IP already added");
                    return;
                }

                var s = new Sensor(dlg.LocationOut, new IPEndPoint(dlg.IpOut, dlg.PortOut));
                BuildSensorModels(s);
                sensors.Add(s);
                byIp[s.IpString] = s;
                AddRow(s);
                Log("System", "Device added: " + s.Location + " " + s.IpString + ":" + s.Port, Color.Gray);
                UpdateBottomBar();
                
            }
        }

        private void btnRemoveDevice_Click(object sender, EventArgs e)
        {
            var s = Selected;
            if (s == null) { MessageBox.Show("Select a device first"); return; }
            if (s.Running) StopSensor(s);

            byIp.Remove(s.IpString);
            int idx = sensors.IndexOf(s);
            sensors.RemoveAt(idx);
            gridDevices.Rows.RemoveAt(idx);
            Log("System", "Device removed: " + s.Location, Color.Gray);
            UpdateBottomBar();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            var s = Selected;
            if (s == null) { MessageBox.Show("Select a device first"); return; }
            StartSensor(s);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            var s = Selected;
            if (s == null) { MessageBox.Show("Select a device first"); return; }
            StopSensor(s);
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            var s = Selected;
            if (s == null) { MessageBox.Show("Select a device first"); return; }
            if (!s.Running) { MessageBox.Show("Not running"); return; }
            s.Paused = !s.Paused;
            s.Status = s.Paused ? "Paused" : "Measuring";
            Log(s.Location, "Measurement " + (s.Paused ? "paused" : "resumed"), s.Paused ? Color.DarkOrange : Color.Green);
            RefreshGrid();
        }

        private void btnStartAll_Click(object sender, EventArgs e)
        {
            foreach (var s in sensors) if (!s.Running) StartSensor(s);
        }

        private void btnStopAll_Click(object sender, EventArgs e)
        {
            foreach (var s in sensors) if (s.Running) StopSensor(s);
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            var s = Selected;
            if (s == null) { MessageBox.Show("Select a device first"); return; }
            string msg = "Set this PC as the sensor's data target?\nThe sensor will be told to send data to this PC.";
            if (MessageBox.Show(msg, "Configuration", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            string myIP = GetLocalIP();
            byte[] ipBytes = IPAddress.Parse(myIP).GetAddressBytes();
            byte[] cmd = { 0x4C, 0x42, ipBytes[0], ipBytes[1], ipBytes[2], ipBytes[3], 0x30, 0x30 };
            try
            {
                using (var u = new UdpClient()) u.Send(cmd, 8, s.EndPoint);
                s.BytesSent += 8;
                Log(s.Location, "Target set to " + myIP, Color.Gray);
                MessageBox.Show("Sensor will now send data to " + myIP);
            }
            catch (Exception ex) { Log(s.Location, "Config err: " + ex.Message, Color.Red); }
        }

        // SENSOR START/STOP
        

        void BuildSensorModels(Sensor s)
        {
            s.ME = NewChart("HGE [gal]"); s.SE = (LineSeries)s.ME.Series[0];
            s.MN = NewChart("HGN [gal]"); s.SN = (LineSeries)s.MN.Series[0];
            s.MZ = NewChart("HGZ [gal]"); s.SZ = (LineSeries)s.MZ.Series[0];

            // FFT model
            s.MFft = new PlotModel { Title = "FFT - " + s.Location, TitleFontSize = 10 };
            s.MFft.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "Frequency [Hz]", Minimum = 0, Maximum = SR / 2.0, MajorGridlineStyle = LineStyle.Dot });
            s.MFft.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "Magnitude", MajorGridlineStyle = LineStyle.Dot });
            s.SFft = new LineSeries { Color = OxyColors.DarkRed, StrokeThickness = 1 };
            s.MFft.Series.Add(s.SFft);

            // Spectrogram model
            s.MSpec = new PlotModel { Title = "Spectrogram - " + s.Location, TitleFontSize = 10 };
            s.MSpec.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "Frequency [Hz]" });
            s.MSpec.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "Time (newer ->)" });
            s.MSpec.Axes.Add(new LinearColorAxis { Position = AxisPosition.Right, Palette = OxyPalettes.Jet(100), Minimum = 0, Maximum = 50 });
            s.HSpec = new HeatMapSeries
            {
                X0 = 0,
                X1 = SR / 2.0,
                Y0 = 0,
                Y1 = Sensor.SPEC_ROWS,
                Interpolate = true,
                Data = new double[Sensor.FFT_SIZE / 2, Sensor.SPEC_ROWS]
            };
            s.MSpec.Series.Add(s.HSpec);
        }

        PlotModel NewChart(string label)
        {
            var m = new PlotModel { PlotAreaBorderColor = OxyColors.Gray };
            m.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, MajorGridlineStyle = LineStyle.Dot, MajorGridlineColor = OxyColors.LightGray, FontSize = 9 });
            m.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = label, TitleFontSize = 10, MajorGridlineStyle = LineStyle.Dot, MajorGridlineColor = OxyColors.LightGray, FontSize = 9 });
            m.Series.Add(new LineSeries { Color = OxyColors.Black, StrokeThickness = 0.8 });
            return m;
        }

        void StartSensor(Sensor s)
        {
            if (s.Running) { Log(s.Location, "Already running", Color.DarkOrange); return; }
            try
            {
                // SAMPLE 100sps
                udp.Send(new byte[] { 0x49, 0x32, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30 }, 8, s.EndPoint);
                s.BytesSent += 8;
                Thread.Sleep(200);
                // START
                udp.Send(new byte[] { 0x53, 0x30, 0x31, 0x30, 0x30, 0x30, 0x30, 0x30 }, 8, s.EndPoint);
                s.BytesSent += 8;

                s.Running = true;
                s.Paused = false;
                s.TimeoutLogged = false;
                s.LastPacketTime = DateTime.Now;
                s.Status = "Measuring";
                s.StartTime = DateTime.Now;
                s.AllX.Clear(); s.AllY.Clear(); s.AllZ.Clear();
                Log(s.Location, "Measurement started IP:" + s.IpString + " Port:" + s.Port, Color.Green);
                RefreshGrid();
                UpdateBottomBar();
            }
            catch (Exception ex) { Log(s.Location, "Start err: " + ex.Message, Color.Red); }
        }

        void StopSensor(Sensor s)
        {
            if (!s.Running) return;
            try
            {
                udp?.Send(new byte[] { 0x45, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30 }, 8, s.EndPoint);
                s.BytesSent += 8;
                Thread.Sleep(150);
                s.Running = false;
                s.Paused = false;
                s.Status = "Stopped";
                Log(s.Location, "Measurement stopped", Color.DarkOrange);
                RefreshGrid();
                UpdateBottomBar();
            }
            catch (Exception ex) { Log(s.Location, "Stop err: " + ex.Message, Color.Red); }
        }

        string GetLocalIP()
        {
            using (var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0))
            {
                s.Connect("8.8.8.8", 80);
                return ((IPEndPoint)s.LocalEndPoint).Address.ToString();
            }
        }

        
        // UDP RECEIVE + PARSE
      

        void Receive()
        {
            var ep = new IPEndPoint(IPAddress.Any, 0);
            while (listening)
            {
                try
                {
                    byte[] data = udp.Receive(ref ep);
                    string srcIp = ep.Address.ToString();

                    if (!byIp.TryGetValue(srcIp, out Sensor s)) continue;
                    if (!s.Running || s.Paused) continue;

                    s.Packets++;
                    s.BytesReceived += data.Length;
                    s.LastPacketTime = DateTime.Now;

                    if (data.Length >= 1220 && data[0] == 'O' && data[4] == 'S')
                        Parse(s, data);
                }
                catch (SocketException) { }
                catch (Exception ex)
                {
                    this.BeginInvoke(new Action(() => Log("System", "Recv: " + ex.Message, Color.Red)));
                }
            }
        }

        void Parse(Sensor s, byte[] f)
        {
            int[] X = new int[100], Y = new int[100], Z = new int[100];

            for (int i = 0; i < 100; i++)
            {
                int o = 20 + i * 4;
                X[i] = (f[o] << 24) | (f[o + 1] << 16) | (f[o + 2] << 8) | f[o + 3];
                o = 420 + i * 4;
                Y[i] = (f[o] << 24) | (f[o + 1] << 16) | (f[o + 2] << 8) | f[o + 3];
                o = 820 + i * 4;
                Z[i] = (f[o] << 24) | (f[o + 1] << 16) | (f[o + 2] << 8) | f[o + 3];
            }

            double[] xg = X.Select(v => v / SCALE).ToArray();
            double[] yg = Y.Select(v => v / SCALE).ToArray();
            double[] zg = Z.Select(v => v / SCALE).ToArray();

            // export buffer
            s.AllX.AddRange(xg);
            s.AllY.AddRange(yg);
            s.AllZ.AddRange(zg);

            // fft buffer (rolling last FFT_SIZE samples of Z)
            s.ZBuf.AddRange(zg);
            while (s.ZBuf.Count > Sensor.FFT_SIZE) s.ZBuf.RemoveAt(0);

            double[] mag = null;
            if (s.ZBuf.Count == Sensor.FFT_SIZE) mag = Fft(s.ZBuf.ToArray());

            // push samples to plot series + fft/spec . InvalidatePlot is done by window refresh timer
            this.BeginInvoke(new Action(() =>
            {
                for (int i = 0; i < 100; i++)
                {
                    s.SE.Points.Add(new DataPoint(s.T, xg[i]));
                    s.SN.Points.Add(new DataPoint(s.T, yg[i]));
                    s.SZ.Points.Add(new DataPoint(s.T, zg[i]));
                    s.T++;
                }
                while (s.SE.Points.Count > MAX_POINTS) s.SE.Points.RemoveAt(0);
                while (s.SN.Points.Count > MAX_POINTS) s.SN.Points.RemoveAt(0);
                while (s.SZ.Points.Count > MAX_POINTS) s.SZ.Points.RemoveAt(0);

                if (mag != null)
                {
                    // fft series
                    s.SFft.Points.Clear();
                    double df = SR / (double)Sensor.FFT_SIZE;
                    for (int i = 0; i < mag.Length; i++) s.SFft.Points.Add(new DataPoint(i * df, mag[i]));

                    // spectrogram
                    s.SpecRows.Add(mag);
                    while (s.SpecRows.Count > Sensor.SPEC_ROWS) s.SpecRows.RemoveAt(0);
                    int W = Sensor.FFT_SIZE / 2;
                    int H = Sensor.SPEC_ROWS;
                    double[,] grid = new double[W, H];
                    for (int y = 0; y < s.SpecRows.Count; y++)
                        for (int x = 0; x < W && x < s.SpecRows[y].Length; x++)
                            grid[x, y] = s.SpecRows[y][x];
                    s.HSpec.Data = grid;
                }
            }));
        }

        //simple cooley tukey radix 2 fft . returns magnitude of first half
        static double[] Fft(double[] x)
        {
            int n = x.Length;
            Complex[] a = new Complex[n];
            for (int i = 0; i < n; i++) a[i] = new Complex(x[i], 0);

            for (int i = 1, j = 0; i < n; i++)
            {
                int bit = n >> 1;
                for (; (j & bit) != 0; bit >>= 1) j ^= bit;
                j ^= bit;
                if (i < j) { var t = a[i]; a[i] = a[j]; a[j] = t; }
            }

            for (int len = 2; len <= n; len <<= 1)
            {
                double ang = -2 * Math.PI / len;
                Complex wlen = new Complex(Math.Cos(ang), Math.Sin(ang));
                for (int i = 0; i < n; i += len)
                {
                    Complex w = Complex.One;
                    for (int k = 0; k < len / 2; k++)
                    {
                        Complex u = a[i + k];
                        Complex v = a[i + k + len / 2] * w;
                        a[i + k] = u + v;
                        a[i + k + len / 2] = u - v;
                        w *= wlen;
                    }
                }
            }

            double[] mag = new double[n / 2];
            for (int i = 0; i < n / 2; i++) mag[i] = a[i].Magnitude;
            return mag;
        }

      // ANALYSIS / VIEW WINDOWS
       

        void OpenWaveform()
        {
            var s = Selected;
            if (s == null) { MessageBox.Show("Select a device first"); return; }
            new WaveformWindow(s).Show(this);
        }

        void OpenAnalysis(AnalysisMode m)
        {
            var s = Selected;
            if (s == null) { MessageBox.Show("Select a device first"); return; }
            new AnalysisWindow(s, m).Show(this);
        }

       
        // EXPORTS
       

        void ExportCsv()
        {
            var s = Selected;
            if (s == null) { MessageBox.Show("Select a device first"); return; }
            if (s.AllZ.Count == 0) { MessageBox.Show("No data recorded yet"); return; }

            using (var dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = s.Location + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                using (var w = new StreamWriter(dlg.FileName))
                {
                    w.WriteLine("# MA301 Export . Location=" + s.Location + " IP=" + s.IpString + " StartTime=" + s.StartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    w.WriteLine("sample,time_sec,HGE_gal,HGN_gal,HGZ_gal");
                    int n = Math.Min(s.AllX.Count, Math.Min(s.AllY.Count, s.AllZ.Count));
                    for (int i = 0; i < n; i++)
                        w.WriteLine(i + "," + (i / (double)SR).ToString("F3") + "," + s.AllX[i].ToString("F4") + "," + s.AllY[i].ToString("F4") + "," + s.AllZ[i].ToString("F4"));
                }
                Log(s.Location, "CSV exported: " + dlg.FileName, Color.Blue);
            }
        }

        // MiniSEED export . writes a temp CSV then suggests user run ms2convert.py
        // (same Python bridge approach as boss's production codebase)
        void ExportMiniSeed()
        {
            var s = Selected;
            if (s == null) { MessageBox.Show("Select a device first"); return; }
            if (s.AllZ.Count == 0) { MessageBox.Show("No data recorded yet"); return; }

            using (var dlg = new SaveFileDialog { Filter = "MiniSEED|*.mseed", FileName = s.Location + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".mseed" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;

                // write temp csv for python bridge (boss uses ms2convert.py + obspy)
                string tmpCsv = Path.ChangeExtension(dlg.FileName, ".tmp.csv");
                using (var w = new StreamWriter(tmpCsv))
                {
                    w.WriteLine("HGE,HGN,HGZ");
                    int n = Math.Min(s.AllX.Count, Math.Min(s.AllY.Count, s.AllZ.Count));
                    for (int i = 0; i < n; i++)
                        w.WriteLine(s.AllX[i] + "," + s.AllY[i] + "," + s.AllZ[i]);
                }
                Log(s.Location, "MiniSEED stage 1 done . CSV: " + tmpCsv, Color.Blue);
                MessageBox.Show("Stage 1 complete.\nRun ms2convert.py on:\n" + tmpCsv + "\n\nNetwork=TS Station=DO Location=B SR=100Hz");
            }
        }

        // GRID + STATUS UI
        

        void AddRow(Sensor s)
        {
            int idx = gridDevices.Rows.Add(
                "● MA301PLUS",
                s.Status,
                s.Location,
                s.IpString,
                s.Port.ToString(),
                "",
                "",
                "0",
                "0",
                "0",
                "0"
            );
            ColorRow(gridDevices.Rows[idx], s);
        }

        void ColorRow(DataGridViewRow row, Sensor s)
        {
            Color dot = s.Running ? (s.Paused ? Color.DarkOrange : Color.Green) : Color.Gray;
            row.Cells["Device"].Style.ForeColor = dot;
            row.Cells["Status"].Style.ForeColor = dot;
            row.Cells["Status"].Style.Font = new Font(gridDevices.Font, FontStyle.Bold);
        }

        void RefreshGrid()
        {
            if (this.InvokeRequired) { this.BeginInvoke(new Action(RefreshGrid)); return; }

            for (int i = 0; i < sensors.Count; i++)
            {
                var s = sensors[i];
                var row = gridDevices.Rows[i];
                row.Cells["Device"].Value = "● MA301PLUS";
                row.Cells["Status"].Value = s.Status;
                row.Cells["Location"].Value = s.Location;
                row.Cells["Address"].Value = s.IpString;
                row.Cells["Port"].Value = s.Port.ToString();
                row.Cells["Date"].Value = s.Running ? DateTime.Now.ToString("yyyy-MM-dd") : "";
                row.Cells["Time"].Value = s.Running ? DateTime.Now.ToString("HH:mm:ss") : "";
                row.Cells["RxRate"].Value = s.RxRateKbs.ToString("F1") + " KB/s";
                row.Cells["TxRate"].Value = s.TxRateKbs.ToString("F0") + " B/s";
                row.Cells["BytesReceived"].Value = FormatBytes(s.BytesReceived);
                row.Cells["BytesSent"].Value = FormatBytes(s.BytesSent);
                ColorRow(row, s);
            }
        }

        static string FormatBytes(long b)
        {
            if (b < 1024) return b + " B";
            if (b < 1024 * 1024) return (b / 1024.0).ToString("F1") + " KB";
            return (b / 1024.0 / 1024.0).ToString("F2") + " MB";
        }

        void UpdateBottomBar()
        {
            int n = sensors.Count;
            int m = sensors.Count(x => x.Running && !x.Paused);
            lblBottomStatus.Text = (Selected == null ? "No device selected" : (Selected.Running ? "Device measuring" : "Device not measuring"));
            lblBottomCount.Text = "Devices: " + n + " | Measuring: " + m;
        }

  
        // TIMERS . rate calc + clock + grid refresh
        

        private void clockTimer_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss");

            // calc rx/tx rate per second
            foreach (var s in sensors)
            {
                long deltaRx = s.BytesReceived - s.LastBytesReceived;
                long deltaTx = s.BytesSent - s.LastBytesSent;
                s.RxRateKbs = deltaRx / 1024.0;
                s.TxRateKbs = deltaTx;
                s.LastBytesReceived = s.BytesReceived;
                s.LastBytesSent = s.BytesSent;

                // auto warning if no packets in 10 sec while running . log only once
                if (s.Running && !s.Paused && s.Packets > 0
                    && (DateTime.Now - s.LastPacketTime).TotalSeconds > 10
                    && !s.TimeoutLogged)
                {
                    Log(s.Location, "Stream slow . no packets for 10s", Color.DarkGoldenrod);
                    s.TimeoutLogged = true;
                }
                // reset timeout flag once data resumes
                if (s.Running && (DateTime.Now - s.LastPacketTime).TotalSeconds < 2)
                {
                    s.TimeoutLogged = false;
                }
            }
            RefreshGrid();
            UpdateBottomBar();
        }

        // LOG (colored)
       

        void Log(string source, string message, Color msgColor)
        {
            if (this.InvokeRequired) { this.BeginInvoke(new Action(() => Log(source, message, msgColor))); return; }

            var item = new ListViewItem(new[]
            {
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                source,
                message
            });
            item.UseItemStyleForSubItems = false;
            item.SubItems[2].ForeColor = msgColor;
            lstLog.Items.Add(item);
            item.EnsureVisible();

            while (lstLog.Items.Count > 200) lstLog.Items.RemoveAt(0);
        }

      
        // CLEANUP
        

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            listening = false;
            foreach (var s in sensors)
            {
                if (s.Running)
                {
                    try { udp?.Send(new byte[] { 0x45, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30 }, 8, s.EndPoint); }
                    catch { }
                }
            }
            Thread.Sleep(200);
            try { udp?.Close(); } catch { }
            base.OnFormClosing(e);
        }
    }
}