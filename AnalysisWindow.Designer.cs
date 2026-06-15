namespace MA301_Live_Monitor
{
    partial class AnalysisWindow
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.plotMain = new OxyPlot.WindowsForms.PlotView();
            this.SuspendLayout();

            this.plotMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plotMain.Name = "plotMain";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.plotMain);
            this.Text = "Analysis";
            this.ResumeLayout(false);
        }

        private OxyPlot.WindowsForms.PlotView plotMain;
    }
}
