using System;
using System.Windows.Forms;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace MA301_Live_Monitor
{
    // Separate window . shows HGE/HGN/HGZ of one sensor . own PlotModels
    public partial class WaveformWindow : Form
    {
        Sensor sensor;
        Timer refreshTimer;
        PlotModel myE, myN, myZ;
        LineSeries seE, seN, seZ;
        const int MAX_POINTS = 6000;

        public WaveformWindow(Sensor s)
        {
            InitializeComponent();
            sensor = s;
            this.Text = "Waveform - " + s.Location + " (" + s.IpString + ":" + s.Port + ")";

            myE = NewChart("HGE [gal]"); seE = (LineSeries)myE.Series[0]; plotE.Model = myE;
            myN = NewChart("HGN [gal]"); seN = (LineSeries)myN.Series[0]; plotN.Model = myN;
            myZ = NewChart("HGZ [gal]"); seZ = (LineSeries)myZ.Series[0]; plotZ.Model = myZ;

            refreshTimer = new Timer { Interval = 200 };
            refreshTimer.Tick += (a, b) => SyncFromSensor();
            refreshTimer.Start();
        }

        // copy points from sensor's master series to this window's series
        void SyncFromSensor()
        {
            CopyPoints(sensor.SE, seE);
            CopyPoints(sensor.SN, seN);
            CopyPoints(sensor.SZ, seZ);
            myE.InvalidatePlot(true);
            myN.InvalidatePlot(true);
            myZ.InvalidatePlot(true);
        }

        void CopyPoints(LineSeries src, LineSeries dst)
        {
            if (src == null) return;
            dst.Points.Clear();
            // snapshot to avoid race with parser thread
            var snap = src.Points.ToArray();
            foreach (var p in snap) dst.Points.Add(p);
            while (dst.Points.Count > MAX_POINTS) dst.Points.RemoveAt(0);
        }

        PlotModel NewChart(string label)
        {
            var m = new PlotModel { PlotAreaBorderColor = OxyColors.Gray };
            m.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, MajorGridlineStyle = LineStyle.Dot, MajorGridlineColor = OxyColors.LightGray, FontSize = 9 });
            m.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = label, TitleFontSize = 10, MajorGridlineStyle = LineStyle.Dot, MajorGridlineColor = OxyColors.LightGray, FontSize = 9 });
            m.Series.Add(new LineSeries { Color = OxyColors.Black, StrokeThickness = 0.8 });
            return m;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            refreshTimer?.Stop();
            base.OnFormClosing(e);
        }
    }
}
