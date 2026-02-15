using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace PrimeWeighSystem
{
    /// <summary>
    /// Reports Form - Generate and view reports
    /// </summary>
    public partial class ReportsForm : Form
    {
        private DatabaseHelper dbHelper;
        private DataGridView dgvReport;
        private DateTimePicker dtpFromDate;
        private DateTimePicker dtpToDate;
        private Button btnGenerate;
        private Button btnPrint;
        private Button btnExport;
        private Button btnClose;
        private Label lblTitle;
        private Label lblFromDate;
        private Label lblToDate;
        private ComboBox cmbReportType;
        private Label lblReportType;

        public ReportsForm(DatabaseHelper databaseHelper)
        {
            this.dbHelper = databaseHelper;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.dgvReport = new DataGridView();
            this.dtpFromDate = new DateTimePicker();
            this.dtpToDate = new DateTimePicker();
            this.btnGenerate = new Button();
            this.btnPrint = new Button();
            this.btnExport = new Button();
            this.btnClose = new Button();
            this.lblTitle = new Label();
            this.lblFromDate = new Label();
            this.lblToDate = new Label();
            this.cmbReportType = new ComboBox();
            this.lblReportType = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();

            // 
            // ReportsForm
            // 
            this.ClientSize = new Size(1200, 700);
            this.Text = "Reports - Weighing System";
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 240, 245);

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new Font("Arial", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(25, 55, 109);
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Size = new Size(400, 30);
            this.lblTitle.Text = "Weighing Reports";

            // 
            // lblReportType
            // 
            this.lblReportType.Location = new Point(20, 70);
            this.lblReportType.Size = new Size(100, 25);
            this.lblReportType.Text = "Report Type:";
            this.lblReportType.Font = new Font("Arial", 10F);
            this.lblReportType.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // cmbReportType
            // 
            this.cmbReportType.Location = new Point(130, 70);
            this.cmbReportType.Size = new Size(200, 25);
            this.cmbReportType.Font = new Font("Arial", 10F);
            this.cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbReportType.Items.AddRange(new object[] { 
                "All Entries", 
                "Date Range Report", 
                "Vehicle-wise Report", 
                "Item-wise Report",
                "Customer-wise Report"
            });
            this.cmbReportType.SelectedIndex = 0;

            // 
            // lblFromDate
            // 
            this.lblFromDate.Location = new Point(350, 70);
            this.lblFromDate.Size = new Size(80, 25);
            this.lblFromDate.Text = "From Date:";
            this.lblFromDate.Font = new Font("Arial", 10F);
            this.lblFromDate.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Location = new Point(440, 70);
            this.dtpFromDate.Size = new Size(150, 25);
            this.dtpFromDate.Font = new Font("Arial", 10F);
            this.dtpFromDate.Format = DateTimePickerFormat.Short;

            // 
            // lblToDate
            // 
            this.lblToDate.Location = new Point(610, 70);
            this.lblToDate.Size = new Size(60, 25);
            this.lblToDate.Text = "To Date:";
            this.lblToDate.Font = new Font("Arial", 10F);
            this.lblToDate.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // dtpToDate
            // 
            this.dtpToDate.Location = new Point(680, 70);
            this.dtpToDate.Size = new Size(150, 25);
            this.dtpToDate.Font = new Font("Arial", 10F);
            this.dtpToDate.Format = DateTimePickerFormat.Short;
            this.dtpToDate.Value = DateTime.Now;

            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = Color.FromArgb(46, 204, 113);
            this.btnGenerate.FlatStyle = FlatStyle.Flat;
            this.btnGenerate.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnGenerate.ForeColor = Color.White;
            this.btnGenerate.Location = new Point(860, 68);
            this.btnGenerate.Size = new Size(120, 30);
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new EventHandler(this.btnGenerate_Click);

            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.BackgroundColor = Color.White;
            this.dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Location = new Point(20, 120);
            this.dgvReport.MultiSelect = false;
            this.dgvReport.ReadOnly = true;
            this.dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.Size = new Size(1160, 510);
            this.dgvReport.Font = new Font("Arial", 9F);

            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = Color.FromArgb(52, 152, 219);
            this.btnPrint.FlatStyle = FlatStyle.Flat;
            this.btnPrint.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnPrint.ForeColor = Color.White;
            this.btnPrint.Location = new Point(800, 645);
            this.btnPrint.Size = new Size(120, 35);
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new EventHandler(this.btnPrint_Click);

            // 
            // btnExport
            // 
            this.btnExport.BackColor = Color.FromArgb(241, 196, 15);
            this.btnExport.FlatStyle = FlatStyle.Flat;
            this.btnExport.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnExport.ForeColor = Color.White;
            this.btnExport.Location = new Point(940, 645);
            this.btnExport.Size = new Size(120, 35);
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new EventHandler(this.btnExport_Click);

            // 
            // btnClose
            // 
            this.btnClose.BackColor = Color.FromArgb(127, 140, 141);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.Location = new Point(1060, 645);
            this.btnClose.Size = new Size(120, 35);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new EventHandler(this.btnClose_Click);

            // Add controls to form
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblReportType);
            this.Controls.Add(this.cmbReportType);
            this.Controls.Add(this.lblFromDate);
            this.Controls.Add(this.dtpFromDate);
            this.Controls.Add(this.lblToDate);
            this.Controls.Add(this.dtpToDate);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnClose);

            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);

            // Set default dates
            dtpFromDate.Value = DateTime.Now.AddDays(-30);
            dtpToDate.Value = DateTime.Now;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dbHelper.GetAllWeighingEntries();
                
                // Filter based on report type
                string reportType = cmbReportType.SelectedItem?.ToString();
                
                if (reportType == "Date Range Report")
                {
                    // Filter by date range
                    string fromDate = dtpFromDate.Value.ToString("yyyy-MM-dd");
                    string toDate = dtpToDate.Value.ToString("yyyy-MM-dd");
                    
                    DataView dv = dt.DefaultView;
                    dv.RowFilter = $"EntryDate >= '{fromDate}' AND EntryDate <= '{toDate}'";
                    dt = dv.ToTable();
                }
                
                dgvReport.DataSource = dt;

                // Format columns
                if (dgvReport.Columns.Count > 0 && dgvReport.Columns.Contains("CreatedAt"))
                {
                    dgvReport.Columns["CreatedAt"].Visible = false;
                }

                MessageBox.Show($"Report generated successfully!\nTotal Entries: {dt.Rows.Count}", 
                    "Report Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Print functionality - Connect to your printer", "Print", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Export to CSV functionality - Save report data", "Export", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                // TODO: Implement CSV export
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
