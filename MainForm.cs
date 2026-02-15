using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;

namespace PrimeWeighSystem
{
    /// <summary>
    /// Main Form for Prime Weigh PC Data Management System
    /// Handles all UI interactions and business logic
    /// </summary>
    public partial class MainForm : Form
    {
        private DatabaseHelper dbHelper;
        private SerialPortHelper serialPortHelper;
        private Timer clockTimer;
        private WeighingEntry currentEntry;
        private bool isEditMode = false;

        public MainForm()
        {
            InitializeComponent();
            InitializeSystem();
        }

        /// <summary>
        /// Initialize system components
        /// </summary>
        private void InitializeSystem()
        {
            try
            {
                // Initialize database helper
                dbHelper = new DatabaseHelper();

                // Initialize serial port helper
                serialPortHelper = new SerialPortHelper();
                serialPortHelper.WeightDataReceived += SerialPortHelper_WeightDataReceived;

                // Load master data into combo boxes
                LoadMasterData();

                // Set next entry number
                txtEntryNo.Text = dbHelper.GetNextEntryNo();

                // Set default dates and times
                dtpEntryDate.Value = DateTime.Now;
                dtpInDate.Value = DateTime.Now;
                dtpInTime.Value = DateTime.Now;

                // Start clock timer
                StartClockTimer();

                // Set default operation type
                cmbOperationType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing system: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load master data (Items and Customers) into combo boxes
        /// </summary>
        private void LoadMasterData()
        {
            try
            {
                // Load items
                cmbItem.Items.Clear();
                var items = dbHelper.GetAllItems();
                foreach (var item in items)
                {
                    cmbItem.Items.Add(item);
                }

                // Load customers
                cmbCustomer.Items.Clear();
                var customers = dbHelper.GetAllCustomers();
                foreach (var customer in customers)
                {
                    cmbCustomer.Items.Add(customer);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading master data: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Start clock timer to display current date and time
        /// </summary>
        private void StartClockTimer()
        {
            clockTimer = new Timer();
            clockTimer.Interval = 1000; // Update every second
            clockTimer.Tick += ClockTimer_Tick;
            clockTimer.Start();
            
            // Initial update
            UpdateDateTime();
        }

        /// <summary>
        /// Clock timer tick event - updates date/time display
        /// </summary>
        private void ClockTimer_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }

        /// <summary>
        /// Update date and time label
        /// </summary>
        private void UpdateDateTime()
        {
            lblDateTime.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy hh:mm:ss tt");
        }

        /// <summary>
        /// Event handler for weight data received from scale
        /// </summary>
        private void SerialPortHelper_WeightDataReceived(object sender, WeightDataEventArgs e)
        {
            // Update UI from serial port thread (thread-safe)
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateWeightDisplay(e.Weight)));
            }
            else
            {
                UpdateWeightDisplay(e.Weight);
            }
        }

        /// <summary>
        /// Update weight display and first weight field
        /// </summary>
        private void UpdateWeightDisplay(double weight)
        {
            // Update large weight display
            lblWeightDisplay.Text = weight.ToString("0.00");

            // Auto-fill first weight based on operation type
            if (cmbOperationType.SelectedItem?.ToString() == "First Weighing")
            {
                txtFirstWeight.Text = weight.ToString("0.00");
            }
            else if (cmbOperationType.SelectedItem?.ToString() == "Second Weighing")
            {
                txtSecondWeight.Text = weight.ToString("0.00");
                CalculateNetWeight();
            }
        }

        /// <summary>
        /// Calculate net weight (Second Weight - First Weight)
        /// </summary>
        private void CalculateNetWeight()
        {
            try
            {
                if (double.TryParse(txtFirstWeight.Text, out double firstWeight) &&
                    double.TryParse(txtSecondWeight.Text, out double secondWeight))
                {
                    double netWeight = Math.Abs(secondWeight - firstWeight);
                    txtNetWeight.Text = netWeight.ToString("0.00");
                }
            }
            catch
            {
                txtNetWeight.Text = "0.00";
            }
        }

        /// <summary>
        /// Save button click event - Save or Update weighing entry
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (!ValidateInput())
                {
                    return;
                }

                // Create weighing entry object
                WeighingEntry entry = new WeighingEntry
                {
                    EntryDate = dtpEntryDate.Value.ToString("yyyy-MM-dd"),
                    EntryNo = txtEntryNo.Text.Trim(),
                    VehicleNo = txtVehicleNo.Text.Trim(),
                    Item = cmbItem.SelectedItem?.ToString() ?? "",
                    Customer = cmbCustomer.SelectedItem?.ToString() ?? "",
                    InTime = dtpInTime.Value.ToString("HH:mm:ss"),
                    InDate = dtpInDate.Value.ToString("yyyy-MM-dd"),
                    FirstWeight = double.Parse(txtFirstWeight.Text),
                    SecondWeight = string.IsNullOrEmpty(txtSecondWeight.Text) ? (double?)null : double.Parse(txtSecondWeight.Text),
                    NetWeight = string.IsNullOrEmpty(txtNetWeight.Text) ? (double?)null : double.Parse(txtNetWeight.Text),
                    Remarks = txtRemarks.Text.Trim(),
                    OperationType = cmbOperationType.SelectedItem?.ToString() ?? "First Weighing"
                };

                // Save or update based on mode
                if (isEditMode && currentEntry != null)
                {
                    entry.EntryID = currentEntry.EntryID;
                    dbHelper.UpdateWeighingEntry(entry);
                    MessageBox.Show("Weighing entry updated successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    dbHelper.SaveWeighingEntry(entry);
                    MessageBox.Show("Weighing entry saved successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Clear form and reset
                ClearForm();
                isEditMode = false;
                currentEntry = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving entry: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Validate input fields before saving
        /// </summary>
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtEntryNo.Text))
            {
                MessageBox.Show("Please enter Entry Number", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEntryNo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtVehicleNo.Text))
            {
                MessageBox.Show("Please enter Vehicle Number", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtVehicleNo.Focus();
                return false;
            }

            if (cmbItem.SelectedItem == null)
            {
                MessageBox.Show("Please select an Item", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbItem.Focus();
                return false;
            }

            if (cmbCustomer.SelectedItem == null)
            {
                MessageBox.Show("Please select a Customer", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCustomer.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFirstWeight.Text))
            {
                MessageBox.Show("Please enter First Weight", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstWeight.Focus();
                return false;
            }

            if (!double.TryParse(txtFirstWeight.Text, out _))
            {
                MessageBox.Show("First Weight must be a valid number", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstWeight.Focus();
                return false;
            }

            // Validate second weight if double weighing is enabled
            if (chkDoubleWeighing.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtSecondWeight.Text))
                {
                    MessageBox.Show("Please enter Second Weight for double weighing", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSecondWeight.Focus();
                    return false;
                }

                if (!double.TryParse(txtSecondWeight.Text, out _))
                {
                    MessageBox.Show("Second Weight must be a valid number", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSecondWeight.Focus();
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Clear all input fields
        /// </summary>
        private void ClearForm()
        {
            txtEntryNo.Text = dbHelper.GetNextEntryNo();
            txtVehicleNo.Clear();
            cmbItem.SelectedIndex = -1;
            cmbCustomer.SelectedIndex = -1;
            dtpEntryDate.Value = DateTime.Now;
            dtpInDate.Value = DateTime.Now;
            dtpInTime.Value = DateTime.Now;
            txtFirstWeight.Clear();
            txtSecondWeight.Clear();
            txtNetWeight.Clear();
            txtRemarks.Clear();
            cmbOperationType.SelectedIndex = 0;
            chkDoubleWeighing.Checked = false;
            lblWeightDisplay.Text = "0.00";
        }

        /// <summary>
        /// Clear button click event
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            isEditMode = false;
            currentEntry = null;
        }

        /// <summary>
        /// Delete button click event
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentEntry == null || !isEditMode)
                {
                    MessageBox.Show("Please load an entry to delete", "Information", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var result = MessageBox.Show("Are you sure you want to delete this entry?", "Confirm Delete", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    dbHelper.DeleteWeighingEntry(currentEntry.EntryID);
                    MessageBox.Show("Entry deleted successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    isEditMode = false;
                    currentEntry = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting entry: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Print button click event
        /// </summary>
        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                // Simple print dialog - can be enhanced with custom print layout
                MessageBox.Show("Print functionality - Connect to your printer\n" +
                               "This would generate a weight slip with all entry details", 
                               "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // TODO: Implement actual printing logic with PrintDocument
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error printing: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Exit button click event
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        /// <summary>
        /// Database button click event - View all entries
        /// </summary>
        private void btnDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseViewForm dbForm = new DatabaseViewForm(dbHelper);
                dbForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening database: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Reports button click event
        /// </summary>
        private void btnReports_Click(object sender, EventArgs e)
        {
            try
            {
                ReportsForm reportsForm = new ReportsForm(dbHelper);
                reportsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening reports: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Port Set button click event - Configure serial port
        /// </summary>
        private void btnPortSet_Click(object sender, EventArgs e)
        {
            try
            {
                PortSettingsForm portForm = new PortSettingsForm(serialPortHelper);
                portForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening port settings: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Options button click event
        /// </summary>
        private void btnOptions_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Options configuration - Master data management", "Options", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Change Password button click event
        /// </summary>
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Password change functionality", "Change Password", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Developer Option button click event
        /// </summary>
        private void btnDeveloperOption_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Developer options - Advanced settings", "Developer Option", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Double weighing checkbox changed event
        /// </summary>
        private void chkDoubleWeighing_CheckedChanged(object sender, EventArgs e)
        {
            txtSecondWeight.Enabled = chkDoubleWeighing.Checked;
            if (!chkDoubleWeighing.Checked)
            {
                txtSecondWeight.Clear();
                txtNetWeight.Clear();
            }
        }

        /// <summary>
        /// Second weight text changed - auto calculate net weight
        /// </summary>
        private void txtSecondWeight_TextChanged(object sender, EventArgs e)
        {
            CalculateNetWeight();
        }

        /// <summary>
        /// Operation type changed event
        /// </summary>
        private void cmbOperationType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Adjust UI based on operation type
            if (cmbOperationType.SelectedItem?.ToString() == "Second Weighing")
            {
                // Load existing entry for second weighing
                // Enable second weight field
                txtSecondWeight.Enabled = true;
                chkDoubleWeighing.Checked = true;
            }
        }

        /// <summary>
        /// Form closing event - cleanup resources
        /// </summary>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                clockTimer?.Stop();
                clockTimer?.Dispose();
                serialPortHelper?.Dispose();
            }
            catch { }
        }

        /// <summary>
        /// Search entry by entry number
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string entryNo = txtEntryNo.Text.Trim();
                if (string.IsNullOrEmpty(entryNo))
                {
                    MessageBox.Show("Please enter Entry Number to search", "Information", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                WeighingEntry entry = dbHelper.GetWeighingEntryByNo(entryNo);
                if (entry != null)
                {
                    LoadEntryToForm(entry);
                    isEditMode = true;
                    currentEntry = entry;
                    MessageBox.Show("Entry loaded successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Entry not found!", "Information", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching entry: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load entry data to form fields
        /// </summary>
        private void LoadEntryToForm(WeighingEntry entry)
        {
            txtEntryNo.Text = entry.EntryNo;
            txtVehicleNo.Text = entry.VehicleNo;
            cmbItem.SelectedItem = entry.Item;
            cmbCustomer.SelectedItem = entry.Customer;
            dtpEntryDate.Value = DateTime.Parse(entry.EntryDate);
            dtpInDate.Value = DateTime.Parse(entry.InDate);
            dtpInTime.Value = DateTime.Parse("2000-01-01 " + entry.InTime);
            txtFirstWeight.Text = entry.FirstWeight.ToString("0.00");
            txtSecondWeight.Text = entry.SecondWeight?.ToString("0.00") ?? "";
            txtNetWeight.Text = entry.NetWeight?.ToString("0.00") ?? "";
            txtRemarks.Text = entry.Remarks;
            cmbOperationType.SelectedItem = entry.OperationType;

            if (entry.SecondWeight.HasValue)
            {
                chkDoubleWeighing.Checked = true;
            }
        }
    }
}
