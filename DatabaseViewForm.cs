using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace PrimeWeighSystem
{
    /// <summary>
    /// Database View Form - Displays all weighing entries in a grid
    /// </summary>
    public partial class DatabaseViewForm : Form
    {
        private DatabaseHelper dbHelper;
        private DataGridView dgvEntries;
        private Button btnRefresh;
        private Button btnClose;
        private Label lblTitle;

        public DatabaseViewForm(DatabaseHelper databaseHelper)
        {
            this.dbHelper = databaseHelper;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.dgvEntries = new DataGridView();
            this.btnRefresh = new Button();
            this.btnClose = new Button();
            this.lblTitle = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvEntries)).BeginInit();
            this.SuspendLayout();

            // 
            // DatabaseViewForm
            // 
            this.ClientSize = new Size(1200, 600);
            this.Text = "Database - All Weighing Entries";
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
            this.lblTitle.Text = "All Weighing Entries";

            // 
            // dgvEntries
            // 
            this.dgvEntries.AllowUserToAddRows = false;
            this.dgvEntries.AllowUserToDeleteRows = false;
            this.dgvEntries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEntries.BackgroundColor = Color.White;
            this.dgvEntries.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEntries.Location = new Point(20, 70);
            this.dgvEntries.MultiSelect = false;
            this.dgvEntries.ReadOnly = true;
            this.dgvEntries.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEntries.Size = new Size(1160, 460);
            this.dgvEntries.Font = new Font("Arial", 9F);

            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = Color.FromArgb(52, 152, 219);
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.Location = new Point(920, 545);
            this.btnRefresh.Size = new Size(120, 35);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new EventHandler(this.btnRefresh_Click);

            // 
            // btnClose
            // 
            this.btnClose.BackColor = Color.FromArgb(127, 140, 141);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.Location = new Point(1060, 545);
            this.btnClose.Size = new Size(120, 35);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new EventHandler(this.btnClose_Click);

            // Add controls to form
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvEntries);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnClose);

            ((System.ComponentModel.ISupportInitialize)(this.dgvEntries)).EndInit();
            this.ResumeLayout(false);
        }

        private void LoadData()
        {
            try
            {
                DataTable dt = dbHelper.GetAllWeighingEntries();
                dgvEntries.DataSource = dt;

                // Format columns
                if (dgvEntries.Columns.Count > 0)
                {
                    dgvEntries.Columns["EntryID"].Width = 60;
                    dgvEntries.Columns["EntryDate"].Width = 100;
                    dgvEntries.Columns["EntryNo"].Width = 80;
                    dgvEntries.Columns["VehicleNo"].Width = 100;
                    dgvEntries.Columns["CreatedAt"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
