using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO.Ports;

namespace PrimeWeighSystem
{
    /// <summary>
    /// Port Settings Form - Configure serial port for weighing scale
    /// </summary>
    public partial class PortSettingsForm : Form
    {
        private SerialPortHelper serialPortHelper;
        private ComboBox cmbPortName;
        private ComboBox cmbBaudRate;
        private ComboBox cmbParity;
        private ComboBox cmbDataBits;
        private ComboBox cmbStopBits;
        private Button btnConnect;
        private Button btnDisconnect;
        private Button btnTest;
        private Button btnClose;
        private Label lblStatus;
        private Label lblPortName;
        private Label lblBaudRate;
        private Label lblParity;
        private Label lblDataBits;
        private Label lblStopBits;
        private Label lblTitle;
        private TextBox txtTestWeight;

        public PortSettingsForm(SerialPortHelper portHelper)
        {
            this.serialPortHelper = portHelper;
            InitializeComponent();
            LoadAvailablePorts();
            UpdateConnectionStatus();
        }

        private void InitializeComponent()
        {
            this.cmbPortName = new ComboBox();
            this.cmbBaudRate = new ComboBox();
            this.cmbParity = new ComboBox();
            this.cmbDataBits = new ComboBox();
            this.cmbStopBits = new ComboBox();
            this.btnConnect = new Button();
            this.btnDisconnect = new Button();
            this.btnTest = new Button();
            this.btnClose = new Button();
            this.lblStatus = new Label();
            this.lblPortName = new Label();
            this.lblBaudRate = new Label();
            this.lblParity = new Label();
            this.lblDataBits = new Label();
            this.lblStopBits = new Label();
            this.lblTitle = new Label();
            this.txtTestWeight = new TextBox();

            this.SuspendLayout();

            // 
            // PortSettingsForm
            // 
            this.ClientSize = new Size(500, 550);
            this.Text = "Port Settings - Weighing Scale";
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 240, 245);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new Font("Arial", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(25, 55, 109);
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Size = new Size(460, 30);
            this.lblTitle.Text = "Serial Port Configuration";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblPortName
            // 
            this.lblPortName.Location = new Point(40, 70);
            this.lblPortName.Size = new Size(120, 25);
            this.lblPortName.Text = "Port Name:";
            this.lblPortName.Font = new Font("Arial", 10F);
            this.lblPortName.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // cmbPortName
            // 
            this.cmbPortName.Location = new Point(170, 70);
            this.cmbPortName.Size = new Size(200, 25);
            this.cmbPortName.Font = new Font("Arial", 10F);
            this.cmbPortName.DropDownStyle = ComboBoxStyle.DropDownList;

            // 
            // lblBaudRate
            // 
            this.lblBaudRate.Location = new Point(40, 110);
            this.lblBaudRate.Size = new Size(120, 25);
            this.lblBaudRate.Text = "Baud Rate:";
            this.lblBaudRate.Font = new Font("Arial", 10F);
            this.lblBaudRate.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // cmbBaudRate
            // 
            this.cmbBaudRate.Location = new Point(170, 110);
            this.cmbBaudRate.Size = new Size(200, 25);
            this.cmbBaudRate.Font = new Font("Arial", 10F);
            this.cmbBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBaudRate.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            this.cmbBaudRate.SelectedIndex = 0;

            // 
            // lblParity
            // 
            this.lblParity.Location = new Point(40, 150);
            this.lblParity.Size = new Size(120, 25);
            this.lblParity.Text = "Parity:";
            this.lblParity.Font = new Font("Arial", 10F);
            this.lblParity.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // cmbParity
            // 
            this.cmbParity.Location = new Point(170, 150);
            this.cmbParity.Size = new Size(200, 25);
            this.cmbParity.Font = new Font("Arial", 10F);
            this.cmbParity.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbParity.Items.AddRange(new object[] { "None", "Even", "Odd", "Mark", "Space" });
            this.cmbParity.SelectedIndex = 0;

            // 
            // lblDataBits
            // 
            this.lblDataBits.Location = new Point(40, 190);
            this.lblDataBits.Size = new Size(120, 25);
            this.lblDataBits.Text = "Data Bits:";
            this.lblDataBits.Font = new Font("Arial", 10F);
            this.lblDataBits.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // cmbDataBits
            // 
            this.cmbDataBits.Location = new Point(170, 190);
            this.cmbDataBits.Size = new Size(200, 25);
            this.cmbDataBits.Font = new Font("Arial", 10F);
            this.cmbDataBits.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDataBits.Items.AddRange(new object[] { "7", "8" });
            this.cmbDataBits.SelectedIndex = 1;

            // 
            // lblStopBits
            // 
            this.lblStopBits.Location = new Point(40, 230);
            this.lblStopBits.Size = new Size(120, 25);
            this.lblStopBits.Text = "Stop Bits:";
            this.lblStopBits.Font = new Font("Arial", 10F);
            this.lblStopBits.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // cmbStopBits
            // 
            this.cmbStopBits.Location = new Point(170, 230);
            this.cmbStopBits.Size = new Size(200, 25);
            this.cmbStopBits.Font = new Font("Arial", 10F);
            this.cmbStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbStopBits.Items.AddRange(new object[] { "One", "Two" });
            this.cmbStopBits.SelectedIndex = 0;

            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = Color.FromArgb(46, 204, 113);
            this.btnConnect.FlatStyle = FlatStyle.Flat;
            this.btnConnect.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnConnect.ForeColor = Color.White;
            this.btnConnect.Location = new Point(40, 280);
            this.btnConnect.Size = new Size(120, 40);
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new EventHandler(this.btnConnect_Click);

            // 
            // btnDisconnect
            // 
            this.btnDisconnect.BackColor = Color.FromArgb(231, 76, 60);
            this.btnDisconnect.FlatStyle = FlatStyle.Flat;
            this.btnDisconnect.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnDisconnect.ForeColor = Color.White;
            this.btnDisconnect.Location = new Point(180, 280);
            this.btnDisconnect.Size = new Size(120, 40);
            this.btnDisconnect.Text = "Disconnect";
            this.btnDisconnect.UseVisualStyleBackColor = false;
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.Click += new EventHandler(this.btnDisconnect_Click);

            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = false;
            this.lblStatus.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.lblStatus.ForeColor = Color.FromArgb(231, 76, 60);
            this.lblStatus.Location = new Point(40, 340);
            this.lblStatus.Size = new Size(420, 30);
            this.lblStatus.Text = "Status: Disconnected";
            this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            // Test Weight Section
            Label lblTest = new Label();
            lblTest.Location = new Point(40, 390);
            lblTest.Size = new Size(420, 25);
            lblTest.Text = "Test Weight Reading (Simulated):";
            lblTest.Font = new Font("Arial", 10F, FontStyle.Bold);
            lblTest.TextAlign = ContentAlignment.MiddleLeft;
            this.Controls.Add(lblTest);

            // 
            // txtTestWeight
            // 
            this.txtTestWeight.Location = new Point(40, 420);
            this.txtTestWeight.Size = new Size(150, 25);
            this.txtTestWeight.Font = new Font("Arial", 10F);
            this.txtTestWeight.Text = "150.50";

            // 
            // btnTest
            // 
            this.btnTest.BackColor = Color.FromArgb(241, 196, 15);
            this.btnTest.FlatStyle = FlatStyle.Flat;
            this.btnTest.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnTest.ForeColor = Color.White;
            this.btnTest.Location = new Point(210, 418);
            this.btnTest.Size = new Size(160, 30);
            this.btnTest.Text = "Simulate Weight";
            this.btnTest.UseVisualStyleBackColor = false;
            this.btnTest.Click += new EventHandler(this.btnTest_Click);

            // 
            // btnClose
            // 
            this.btnClose.BackColor = Color.FromArgb(127, 140, 141);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.Location = new Point(180, 475);
            this.btnClose.Size = new Size(140, 40);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new EventHandler(this.btnClose_Click);

            // Add controls to form
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblPortName);
            this.Controls.Add(this.cmbPortName);
            this.Controls.Add(this.lblBaudRate);
            this.Controls.Add(this.cmbBaudRate);
            this.Controls.Add(this.lblParity);
            this.Controls.Add(this.cmbParity);
            this.Controls.Add(this.lblDataBits);
            this.Controls.Add(this.cmbDataBits);
            this.Controls.Add(this.lblStopBits);
            this.Controls.Add(this.cmbStopBits);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.btnDisconnect);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.txtTestWeight);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.btnClose);

            this.ResumeLayout(false);
        }

        private void LoadAvailablePorts()
        {
            try
            {
                string[] ports = SerialPortHelper.GetAvailablePorts();
                cmbPortName.Items.Clear();
                
                if (ports.Length > 0)
                {
                    cmbPortName.Items.AddRange(ports);
                    cmbPortName.SelectedIndex = 0;
                }
                else
                {
                    cmbPortName.Items.Add("No Ports Available");
                    cmbPortName.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading ports: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPortName.SelectedItem?.ToString() == "No Ports Available")
                {
                    MessageBox.Show("No serial ports available on this system.\n" +
                                  "You can use the 'Simulate Weight' feature for testing.", 
                                  "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string portName = cmbPortName.SelectedItem?.ToString();
                int baudRate = int.Parse(cmbBaudRate.SelectedItem?.ToString());
                Parity parity = (Parity)Enum.Parse(typeof(Parity), cmbParity.SelectedItem?.ToString());
                int dataBits = int.Parse(cmbDataBits.SelectedItem?.ToString());
                StopBits stopBits = (StopBits)Enum.Parse(typeof(StopBits), cmbStopBits.SelectedItem?.ToString());

                serialPortHelper.OpenPort(portName, baudRate, parity, dataBits, stopBits);
                
                UpdateConnectionStatus();
                MessageBox.Show("Serial port connected successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error connecting to port: {ex.Message}\n\n" +
                              "Note: You can use the 'Simulate Weight' feature for testing without a physical scale.", 
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                serialPortHelper.ClosePort();
                UpdateConnectionStatus();
                MessageBox.Show("Serial port disconnected successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error disconnecting port: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            try
            {
                if (double.TryParse(txtTestWeight.Text, out double testWeight))
                {
                    serialPortHelper.SimulateWeightReading(testWeight);
                    MessageBox.Show($"Simulated weight reading sent: {testWeight} kg", "Test", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Please enter a valid weight value", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error testing: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateConnectionStatus()
        {
            if (serialPortHelper.IsConnected)
            {
                lblStatus.Text = "Status: Connected";
                lblStatus.ForeColor = Color.FromArgb(46, 204, 113);
                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
            }
            else
            {
                lblStatus.Text = "Status: Disconnected";
                lblStatus.ForeColor = Color.FromArgb(231, 76, 60);
                btnConnect.Enabled = true;
                btnDisconnect.Enabled = false;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
