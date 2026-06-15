namespace MA301_Live_Monitor
{
    partial class AddDeviceForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lbl1.Text = "Location:";
            this.lbl1.Location = new System.Drawing.Point(20, 22);
            this.lbl1.AutoSize = true;

            this.lbl2.Text = "Sensor IP:";
            this.lbl2.Location = new System.Drawing.Point(20, 55);
            this.lbl2.AutoSize = true;

            this.lbl3.Text = "Port:";
            this.lbl3.Location = new System.Drawing.Point(20, 88);
            this.lbl3.AutoSize = true;

            this.txtLocation.Location = new System.Drawing.Point(110, 19);
            this.txtLocation.Size = new System.Drawing.Size(180, 23);

            this.txtIP.Location = new System.Drawing.Point(110, 52);
            this.txtIP.Size = new System.Drawing.Size(180, 23);

            this.txtPort.Location = new System.Drawing.Point(110, 85);
            this.txtPort.Size = new System.Drawing.Size(80, 23);

            this.btnOK.Text = "OK";
            this.btnOK.BackColor = System.Drawing.Color.LightGreen;
            this.btnOK.Location = new System.Drawing.Point(110, 125);
            this.btnOK.Size = new System.Drawing.Size(85, 30);
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);

            this.btnCancel.Text = "Cancel";
            this.btnCancel.Location = new System.Drawing.Point(205, 125);
            this.btnCancel.Size = new System.Drawing.Size(85, 30);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(310, 170);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.lbl3);
            this.Controls.Add(this.txtLocation);
            this.Controls.Add(this.txtIP);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Device";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lbl1, lbl2, lbl3;
        private System.Windows.Forms.TextBox txtLocation, txtIP, txtPort;
        private System.Windows.Forms.Button btnOK, btnCancel;
    }
}
