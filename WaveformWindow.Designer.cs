namespace MA301_Live_Monitor
{
    partial class WaveformWindow
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.plotE = new OxyPlot.WindowsForms.PlotView();
            this.plotN = new OxyPlot.WindowsForms.PlotView();
            this.plotZ = new OxyPlot.WindowsForms.PlotView();
            this.SuspendLayout();

            this.plotE.Dock = System.Windows.Forms.DockStyle.Top;
            this.plotE.Height = 220;
            this.plotE.Name = "plotE";

            this.plotN.Dock = System.Windows.Forms.DockStyle.Top;
            this.plotN.Height = 220;
            this.plotN.Name = "plotN";

            this.plotZ.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plotZ.Name = "plotZ";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            // add z first (fills) , then n on top of z , then e on top
            this.Controls.Add(this.plotZ);
            this.Controls.Add(this.plotN);
            this.Controls.Add(this.plotE);
            this.Text = "Waveform";
            this.ResumeLayout(false);
        }

        private OxyPlot.WindowsForms.PlotView plotE;
        private OxyPlot.WindowsForms.PlotView plotN;
        private OxyPlot.WindowsForms.PlotView plotZ;
    }
}
