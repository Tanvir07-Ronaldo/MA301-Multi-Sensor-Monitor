using System;
using System.Collections.Generic;
using System.Numerics;
using System.Windows.Forms;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace MA301_Live_Monitor
{
    public enum AnalysisMode { FFT, Spectrogram }

    // Analysis window . FFT or Spectrogram . own PlotModel . reads sensor.ZBuf live
    public partial class AnalysisWindow : Form
    {
        Sensor sensor;
        AnalysisMode mode;
        Timer refreshTimer;
        PlotModel myModel;
        LineSeries fftSeries;
        HeatMapSeries specSeries;
        List<double[]> specRows = new List<double[]>();

        const int SR = 100;

        public AnalysisWindow(Sensor s, AnalysisMode m)
        {
            InitializeComponent();
            sensor = s;
            mode = m;
            this.Text = (m == AnalysisMode.FFT ? "FFT Analysis - " : "Spectrogram - ") + s.Location + " (" + s.IpString + ")";

            myModel = new PlotModel { Title = this.Text, TitleFontSize = 10 };

            if (m == AnalysisMode.FFT)
            {
                myModel.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "Frequency [Hz]", Minimum = 0, Maximum = SR / 2.0, MajorGridlineStyle = LineStyle.Dot });
                myModel.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "Magnitude", MajorGridlineStyle = LineStyle.Dot });
                fftSeries = new LineSeries { Color = OxyColors.DarkRed, StrokeThickness = 1 };
                myModel.Series.Add(fftSeries);
            }
            else
            {
                myModel.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "Frequency [Hz]" });
                myModel.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = "Time" });
                myModel.Axes.Add(new LinearColorAxis { Position = AxisPosition.Right, Palette = OxyPalettes.Jet(100), Minimum = 0, Maximum = 50 });
                specSeries = new HeatMapSeries
                {
                    X0 = 0,
                    X1 = SR / 2.0,
                    Y0 = 0,
                    Y1 = Sensor.SPEC_ROWS,
                    Interpolate = true,
                    Data = new double[Sensor.FFT_SIZE / 2, Sensor.SPEC_ROWS]
                };
                myModel.Series.Add(specSeries);
            }

            plotMain.Model = myModel;

            refreshTimer = new Timer { Interval = 250 };
            refreshTimer.Tick += (a, b) => Update();// auto
            refreshTimer.Start();
        }

        void Update()
        {
            if (sensor.ZBuf.Count < Sensor.FFT_SIZE) return;
            double[] buf;
            lock (sensor.ZBuf) buf = sensor.ZBuf.ToArray();

            // detrend . remove DC offset (mean) . seismic standard
            double mean = 0;
            for (int i = 0; i < buf.Length; i++) mean += buf[i];
            mean /= buf.Length;
            for (int i = 0; i < buf.Length; i++) buf[i] -= mean;

            // hann window . reduces spectral leakage
            for (int i = 0; i < buf.Length; i++)
                buf[i] *= 0.5 * (1 - Math.Cos(2 * Math.PI * i / (buf.Length - 1)));

            double[] mag = Fft(buf);

            if (mode == AnalysisMode.FFT)
            {
                fftSeries.Points.Clear();
                double df = SR / (double)Sensor.FFT_SIZE;
                // skip bin 0 (DC) . start from i=1
                for (int i = 1; i < mag.Length; i++) fftSeries.Points.Add(new DataPoint(i * df, mag[i]));
            }
            else
            {
                // zero out bin 0 for spectrogram too . prevents DC bleed
                mag[0] = 0;
                specRows.Add(mag);
                while (specRows.Count > Sensor.SPEC_ROWS) specRows.RemoveAt(0);
                int W = Sensor.FFT_SIZE / 2;
                int H = Sensor.SPEC_ROWS;
                double[,] grid = new double[W, H];
                for (int y = 0; y < specRows.Count; y++)
                    for (int x = 0; x < W && x < specRows[y].Length; x++)
                        grid[x, y] = specRows[y][x];
                specSeries.Data = grid;
            }
            myModel.InvalidatePlot(true);
        }

        // cooley tukey radix 2 fft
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

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            refreshTimer?.Stop();
            base.OnFormClosing(e);
        }
    }
}