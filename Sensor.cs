using System;
using System.Collections.Generic;
using System.Net;
using OxyPlot;
using OxyPlot.Series;

namespace MA301_Live_Monitor
{
    // One sensor device . shown as one row in main DataGridView
    public class Sensor
    {
        public string Location;//user tag like Lab-A
        public IPEndPoint EndPoint;//target sensor ip:port
        public string Status = "Stopped";//Measuring / Stopped / Paused
        public bool Running;
        public bool Paused;
        public bool TimeoutLogged;//prevent log spam
        public DateTime LastPacketTime = DateTime.Now;

        // Counters
        public int Packets;
        public long BytesReceived;
        public long BytesSent;
        public double RxRateKbs;//updated every sec
        public double TxRateKbs;
        public long LastBytesReceived;
        public long LastBytesSent;

        // Waveform plot models (kept alive even if window closed , so data is continuous)
        public PlotModel ME, MN, MZ;
        public LineSeries SE, SN, SZ;

        // Analysis plot models (FFT + Spectrogram)
        public PlotModel MFft, MSpec;
        public LineSeries SFft;
        public HeatMapSeries HSpec;

        // FFT/Spectrogram buffers
        public const int FFT_SIZE = 512;
        public const int SPEC_ROWS = 100;
        public List<double> ZBuf = new List<double>();
        public List<double[]> SpecRows = new List<double[]>();

        // Time axis counter (samples)
        public double T = 0;

        // CSV/MiniSEED export buffer (all samples since start)
        public List<double> AllX = new List<double>();
        public List<double> AllY = new List<double>();
        public List<double> AllZ = new List<double>();
        public DateTime StartTime;

        public Sensor(string location, IPEndPoint ep)
        {
            Location = location;
            EndPoint = ep;
        }

        public string IpString => EndPoint.Address.ToString();
        public int Port => EndPoint.Port;
    }
}