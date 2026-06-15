using System;
using System.Net;
using System.Windows.Forms;

namespace MA301_Live_Monitor
{
    // Dialog to add a new sensor . returns Location, IP, Port
    public partial class AddDeviceForm : Form
    {
        public string LocationOut;
        public IPAddress IpOut;
        public int PortOut;

        public AddDeviceForm()
        {
            InitializeComponent();
            txtLocation.Text = "Lab-A";
            txtIP.Text = "192.168.0.101";
            txtPort.Text = "1202";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLocation.Text)) { MessageBox.Show("Enter location"); return; }
            if (!IPAddress.TryParse(txtIP.Text.Trim(), out IPAddress ip)) { MessageBox.Show("Invalid IP"); return; }
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535) { MessageBox.Show("Invalid Port"); return; }

            LocationOut = txtLocation.Text.Trim();
            IpOut = ip;
            PortOut = port;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
