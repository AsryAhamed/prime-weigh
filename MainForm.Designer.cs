using System;
using System.Drawing;
using System.Windows.Forms;

namespace PrimeWeighSystem
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI Controls
        private Label lblHeader;
        private Label lblDateTime;
        private Label lblWeightDisplay;
        private Panel pnlHeader;
        private Panel pnlWeightDisplay;
        private Panel pnlButtons;
        private Panel pnlInputFields;

        // Input Controls
        private DateTimePicker dtpEntryDate;
        private TextBox txtEntryNo;
        private TextBox txtVehicleNo;
        private ComboBox cmbItem;
        private ComboBox cmbCustomer;
        private DateTimePicker dtpInTime;
        private DateTimePicker dtpInDate;
        private TextBox txtFirstWeight;
        private TextBox txtSecondWeight;
        private TextBox txtNetWeight;
        private TextBox txtRemarks;
        private ComboBox cmbOperationType;
        private CheckBox chkDoubleWeighing;

        // Labels
        private Label lblEntryDate;
        private Label lblEntryNo;
        private Label lblVehicleNo;
        private Label lblItem;
        private Label lblCustomer;
        private Label lblInTime;
        private Label lblInDate;
        private Label lblFirstWeight;
        private Label lblSecondWeight;
        private Label lblNetWeight;
        private Label lblRemarks;
        private Label lblOperationType;

        // Buttons
        private Button btnSave;
        private Button btnPrint;
        private Button btnDelete;
        private Button btnClear;
        private Button btnExit;
        private Button btnDatabase;
        private Button btnReports;
        private Button btnOptions;
        private Button btnChangePassword;
        private Button btnPortSet;
        private Button btnDeveloperOption;
        private Button btnSearch;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            
            // Initialize all controls
            this.pnlHeader = new Panel();
            this.lblHeader = new Label();
            this.lblDateTime = new Label();
            this.pnlWeightDisplay = new Panel();
            this.lblWeightDisplay = new Label();
            this.pnlButtons = new Panel();
            this.pnlInputFields = new Panel();

            // Initialize input controls
            this.lblEntryDate = new Label();
            this.dtpEntryDate = new DateTimePicker();
            this.lblEntryNo = new Label();
            this.txtEntryNo = new TextBox();
            this.btnSearch = new Button();
            this.lblVehicleNo = new Label();
            this.txtVehicleNo = new TextBox();
            this.lblItem = new Label();
            this.cmbItem = new ComboBox();
            this.lblCustomer = new Label();
            this.cmbCustomer = new ComboBox();
            this.lblInTime = new Label();
            this.dtpInTime = new DateTimePicker();
            this.lblInDate = new Label();
            this.dtpInDate = new DateTimePicker();
            this.lblFirstWeight = new Label();
            this.txtFirstWeight = new TextBox();
            this.lblSecondWeight = new Label();
            this.txtSecondWeight = new TextBox();
            this.lblNetWeight = new Label();
            this.txtNetWeight = new TextBox();
            this.lblRemarks = new Label();
            this.txtRemarks = new TextBox();
            this.lblOperationType = new Label();
            this.cmbOperationType = new ComboBox();
            this.chkDoubleWeighing = new CheckBox();

            // Initialize buttons
            this.btnSave = new Button();
            this.btnPrint = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            this.btnExit = new Button();
            this.btnDatabase = new Button();
            this.btnReports = new Button();
            this.btnOptions = new Button();
            this.btnChangePassword = new Button();
            this.btnPortSet = new Button();
            this.btnDeveloperOption = new Button();

            this.SuspendLayout();

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1400, 850);
            this.BackColor = Color.FromArgb(240, 240, 245);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "PRIME WEIGH PC DATA MANAGEMENT SYSTEM";
            this.FormClosing += new FormClosingEventHandler(this.MainForm_FormClosing);

            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = Color.FromArgb(25, 55, 109);
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Size = new Size(1400, 80);
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Controls.Add(this.lblDateTime);

            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = false;
            this.lblHeader.Font = new Font("Arial", 22F, FontStyle.Bold);
            this.lblHeader.ForeColor = Color.White;
            this.lblHeader.Location = new Point(20, 15);
            this.lblHeader.Size = new Size(800, 40);
            this.lblHeader.Text = "PRIME WEIGH PC DATA MANAGEMENT SYSTEM";
            this.lblHeader.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // lblDateTime
            // 
            this.lblDateTime.AutoSize = false;
            this.lblDateTime.Font = new Font("Arial", 11F, FontStyle.Regular);
            this.lblDateTime.ForeColor = Color.White;
            this.lblDateTime.Location = new Point(900, 25);
            this.lblDateTime.Size = new Size(480, 30);
            this.lblDateTime.Text = "Date and Time";
            this.lblDateTime.TextAlign = ContentAlignment.MiddleRight;

            // 
            // pnlWeightDisplay
            // 
            this.pnlWeightDisplay.BackColor = Color.Black;
            this.pnlWeightDisplay.BorderStyle = BorderStyle.Fixed3D;
            this.pnlWeightDisplay.Location = new Point(20, 100);
            this.pnlWeightDisplay.Size = new Size(400, 100);
            this.pnlWeightDisplay.Controls.Add(this.lblWeightDisplay);

            // 
            // lblWeightDisplay
            // 
            this.lblWeightDisplay.AutoSize = false;
            this.lblWeightDisplay.Font = new Font("Digital-7", 48F, FontStyle.Bold);
            this.lblWeightDisplay.ForeColor = Color.Lime;
            this.lblWeightDisplay.Location = new Point(10, 10);
            this.lblWeightDisplay.Size = new Size(380, 80);
            this.lblWeightDisplay.Text = "0.00";
            this.lblWeightDisplay.TextAlign = ContentAlignment.MiddleRight;

            // 
            // pnlButtons (Top Menu Buttons)
            // 
            this.pnlButtons.BackColor = Color.FromArgb(230, 230, 235);
            this.pnlButtons.Location = new Point(20, 220);
            this.pnlButtons.Size = new Size(1360, 60);

            // Menu Buttons
            int btnX = 10;
            int btnY = 10;
            int btnWidth = 130;
            int btnHeight = 40;
            int btnSpacing = 10;

            // 
            // btnDatabase
            // 
            this.btnDatabase.BackColor = Color.FromArgb(52, 152, 219);
            this.btnDatabase.FlatStyle = FlatStyle.Flat;
            this.btnDatabase.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnDatabase.ForeColor = Color.White;
            this.btnDatabase.Location = new Point(btnX, btnY);
            this.btnDatabase.Size = new Size(btnWidth, btnHeight);
            this.btnDatabase.Text = "Database";
            this.btnDatabase.UseVisualStyleBackColor = false;
            this.btnDatabase.Click += new EventHandler(this.btnDatabase_Click);
            this.pnlButtons.Controls.Add(this.btnDatabase);
            btnX += btnWidth + btnSpacing;

            // 
            // btnReports
            // 
            this.btnReports.BackColor = Color.FromArgb(52, 152, 219);
            this.btnReports.FlatStyle = FlatStyle.Flat;
            this.btnReports.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnReports.ForeColor = Color.White;
            this.btnReports.Location = new Point(btnX, btnY);
            this.btnReports.Size = new Size(btnWidth, btnHeight);
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new EventHandler(this.btnReports_Click);
            this.pnlButtons.Controls.Add(this.btnReports);
            btnX += btnWidth + btnSpacing;

            // 
            // btnOptions
            // 
            this.btnOptions.BackColor = Color.FromArgb(52, 152, 219);
            this.btnOptions.FlatStyle = FlatStyle.Flat;
            this.btnOptions.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnOptions.ForeColor = Color.White;
            this.btnOptions.Location = new Point(btnX, btnY);
            this.btnOptions.Size = new Size(btnWidth, btnHeight);
            this.btnOptions.Text = "Options";
            this.btnOptions.UseVisualStyleBackColor = false;
            this.btnOptions.Click += new EventHandler(this.btnOptions_Click);
            this.pnlButtons.Controls.Add(this.btnOptions);
            btnX += btnWidth + btnSpacing;

            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BackColor = Color.FromArgb(52, 152, 219);
            this.btnChangePassword.FlatStyle = FlatStyle.Flat;
            this.btnChangePassword.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnChangePassword.ForeColor = Color.White;
            this.btnChangePassword.Location = new Point(btnX, btnY);
            this.btnChangePassword.Size = new Size(150, btnHeight);
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new EventHandler(this.btnChangePassword_Click);
            this.pnlButtons.Controls.Add(this.btnChangePassword);
            btnX += 150 + btnSpacing;

            // 
            // btnPortSet
            // 
            this.btnPortSet.BackColor = Color.FromArgb(52, 152, 219);
            this.btnPortSet.FlatStyle = FlatStyle.Flat;
            this.btnPortSet.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnPortSet.ForeColor = Color.White;
            this.btnPortSet.Location = new Point(btnX, btnY);
            this.btnPortSet.Size = new Size(btnWidth, btnHeight);
            this.btnPortSet.Text = "Port Set";
            this.btnPortSet.UseVisualStyleBackColor = false;
            this.btnPortSet.Click += new EventHandler(this.btnPortSet_Click);
            this.pnlButtons.Controls.Add(this.btnPortSet);
            btnX += btnWidth + btnSpacing;

            // 
            // btnDeveloperOption
            // 
            this.btnDeveloperOption.BackColor = Color.FromArgb(52, 152, 219);
            this.btnDeveloperOption.FlatStyle = FlatStyle.Flat;
            this.btnDeveloperOption.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnDeveloperOption.ForeColor = Color.White;
            this.btnDeveloperOption.Location = new Point(btnX, btnY);
            this.btnDeveloperOption.Size = new Size(160, btnHeight);
            this.btnDeveloperOption.Text = "Developer Option";
            this.btnDeveloperOption.UseVisualStyleBackColor = false;
            this.btnDeveloperOption.Click += new EventHandler(this.btnDeveloperOption_Click);
            this.pnlButtons.Controls.Add(this.btnDeveloperOption);

            // 
            // pnlInputFields
            // 
            this.pnlInputFields.BackColor = Color.White;
            this.pnlInputFields.BorderStyle = BorderStyle.FixedSingle;
            this.pnlInputFields.Location = new Point(20, 300);
            this.pnlInputFields.Size = new Size(1360, 460);

            // Add input fields to panel
            int labelX = 30;
            int controlX = 200;
            int currentY = 20;
            int rowHeight = 40;
            int controlWidth = 250;
            int labelWidth = 150;

            // Entry Date
            this.lblEntryDate.Location = new Point(labelX, currentY);
            this.lblEntryDate.Size = new Size(labelWidth, 25);
            this.lblEntryDate.Text = "Entry Date:";
            this.lblEntryDate.Font = new Font("Arial", 10F, FontStyle.Regular);
            this.lblEntryDate.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlInputFields.Controls.Add(this.lblEntryDate);

            this.dtpEntryDate.Location = new Point(controlX, currentY);
            this.dtpEntryDate.Size = new Size(controlWidth, 25);
            this.dtpEntryDate.Font = new Font("Arial", 10F);
            this.dtpEntryDate.Format = DateTimePickerFormat.Short;
            this.pnlInputFields.Controls.Add(this.dtpEntryDate);
            currentY += rowHeight;

            // Entry No
            this.lblEntryNo.Location = new Point(labelX, currentY);
            this.lblEntryNo.Size = new Size(labelWidth, 25);
            this.lblEntryNo.Text = "Entry No:";
            this.lblEntryNo.Font = new Font("Arial", 10F, FontStyle.Regular);
            this.lblEntryNo.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlInputFields.Controls.Add(this.lblEntryNo);

            this.txtEntryNo.Location = new Point(controlX, currentY);
            this.txtEntryNo.Size = new Size(180, 25);
            this.txtEntryNo.Font = new Font("Arial", 10F);
            this.pnlInputFields.Controls.Add(this.txtEntryNo);

            this.btnSearch.Location = new Point(controlX + 190, currentY - 2);
            this.btnSearch.Size = new Size(60, 28);
            this.btnSearch.Text = "Search";
            this.btnSearch.Font = new Font("Arial", 9F, FontStyle.Bold);
            this.btnSearch.BackColor = Color.FromArgb(155, 89, 182);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.Click += new EventHandler(this.btnSearch_Click);
            this.pnlInputFields.Controls.Add(this.btnSearch);
            currentY += rowHeight;

            // Vehicle No
            this.lblVehicleNo.Location = new Point(labelX, currentY);
            this.lblVehicleNo.Size = new Size(labelWidth, 25);
            this.lblVehicleNo.Text = "Vehicle No:";
            this.lblVehicleNo.Font = new Font("Arial", 10F, FontStyle.Regular);
            this.lblVehicleNo.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlInputFields.Controls.Add(this.lblVehicleNo);

            this.txtVehicleNo.Location = new Point(controlX, currentY);
            this.txtVehicleNo.Size = new Size(controlWidth, 25);
            this.txtVehicleNo.Font = new Font("Arial", 10F);
            this.pnlInputFields.Controls.Add(this.txtVehicleNo);
            currentY += rowHeight;

            // Item
            this.lblItem.Location = new Point(labelX, currentY);
            this.lblItem.Size = new Size(labelWidth, 25);
            this.lblItem.Text = "Item:";
            this.lblItem.Font = new Font("Arial", 10F, FontStyle.Regular);
            this.lblItem.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlInputFields.Controls.Add(this.lblItem);

            this.cmbItem.Location = new Point(controlX, currentY);
            this.cmbItem.Size = new Size(controlWidth, 25);
            this.cmbItem.Font = new Font("Arial", 10F);
            this.cmbItem.DropDownStyle = ComboBoxStyle.DropDownList;
            this.pnlInputFields.Controls.Add(this.cmbItem);
            currentY += rowHeight;

            // Customer
            this.lblCustomer.Location = new Point(labelX, currentY);
            this.lblCustomer.Size = new Size(labelWidth, 25);
            this.lblCustomer.Text = "Customer:";
            this.lblCustomer.Font = new Font("Arial", 10F, FontStyle.Regular);
            this.lblCustomer.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlInputFields.Controls.Add(this.lblCustomer);

            this.cmbCustomer.Location = new Point(controlX, currentY);
            this.cmbCustomer.Size = new Size(controlWidth, 25);
            this.cmbCustomer.Font = new Font("Arial", 10F);
            this.cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            this.pnlInputFields.Controls.Add(this.cmbCustomer);
            currentY += rowHeight;

            // In Date
            this.lblInDate.Location = new Point(labelX, currentY);
            this.lblInDate.Size = new Size(labelWidth, 25);
            this.lblInDate.Text = "In Date:";
            this.lblInDate.Font = new Font("Arial", 10F, FontStyle.Regular);
            this.lblInDate.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlInputFields.Controls.Add(this.lblInDate);

            this.dtpInDate.Location = new Point(controlX, currentY);
            this.dtpInDate.Size = new Size(controlWidth, 25);
            this.dtpInDate.Font = new Font("Arial", 10F);
            this.dtpInDate.Format = DateTimePickerFormat.Short;
            this.pnlInputFields.Controls.Add(this.dtpInDate);
            currentY += rowHeight;

            // In Time
            this.lblInTime.Location = new Point(labelX, currentY);
            this.lblInTime.Size = new Size(labelWidth, 25);
            this.lblInTime.Text = "In Time:";
            this.lblInTime.Font = new Font("Arial", 10F, FontStyle.Regular);
            this.lblInTime.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlInputFields.Controls.Add(this.lblInTime);

            this.dtpInTime.Location = new Point(controlX, currentY);
            this.dtpInTime.Size = new Size(controlWidth, 25);
            this.dtpInTime.Font = new Font("Arial", 10F);
            this.dtpInTime.Format = DateTimePickerFormat.Time;
            this.dtpInTime.ShowUpDown = true;
            this.pnlInputFields.Controls.Add(this.dtpInTime);

            // Second column of fields
            int labelX2 = 700;
            int controlX2 = 870;
            int currentY2 = 20;

            // Operation Type
            this.lblOperationType.Location = new Point(labelX2, currentY2);
            this.lblOperationType.Size = new Size(labelWidth, 25);
            this.lblOperationType.Text = "Operation Type:";
            this.lblOperationType.Font = new Font("Arial", 10F, FontStyle.Regular);
            this.lblOperationType.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlInputFields.Controls.Add(this.lblOperationType);

            this.cmbOperationType.Location = new Point(controlX2, currentY2);
            this.cmbOperationType.Size = new Size(controlWidth, 25);
            this.cmbOperationType.Font = new Font("Arial", 10F);
            this.cmbOperationType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbOperationType.Items.AddRange(new object[] { "First Weighing", "Second Weighing" });
            this.cmbOperationType.SelectedIndexChanged += new EventHandler(this.cmbOperationType_SelectedIndexChanged);
            this.pnlInputFields.Controls.Add(this.cmbOperationType);
            currentY2 += rowHeight;

            // First Weight
            this.lblFirstWeight.Location = new Point(labelX2, currentY2);
            this.lblFirstWeight.Size = new Size(labelWidth, 25);
            this.lblFirstWeight.Text = "First Weight (kg):";
            this.lblFirstWeight.Font = new Font("Arial", 10F, FontStyle.Regular);
            this.lblFirstWeight.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlInputFields.Controls.Add(this.lblFirstWeight);

            this.txtFirstWeight.Location = new Point(controlX2, currentY2);
            this.txtFirstWeight.Size = new Size(controlWidth, 25);
            this.txtFirstWeight.Font = new Font("Arial", 10F);
            this.pnlInputFields.Controls.Add(this.txtFirstWeight);
            currentY2 += rowHeight;

            // Second Weight
            this.lblSecondWeight.Location = new Point(labelX2, currentY2);
            this.lblSecondWeight.Size = new Size(labelWidth, 25);
            this.lblSecondWeight.Text = "Second Weight (kg):";
            this.lblSecondWeight.Font = new Font("Arial", 10F, FontStyle.Regular);
            this.lblSecondWeight.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlInputFields.Controls.Add(this.lblSecondWeight);

            this.txtSecondWeight.Location = new Point(controlX2, currentY2);
            this.txtSecondWeight.Size = new Size(controlWidth, 25);
            this.txtSecondWeight.Font = new Font("Arial", 10F);
            this.txtSecondWeight.Enabled = false;
            this.txtSecondWeight.TextChanged += new EventHandler(this.txtSecondWeight_TextChanged);
            this.pnlInputFields.Controls.Add(this.txtSecondWeight);
            currentY2 += rowHeight;

            // Net Weight
            this.lblNetWeight.Location = new Point(labelX2, currentY2);
            this.lblNetWeight.Size = new Size(labelWidth, 25);
            this.lblNetWeight.Text = "Net Weight (kg):";
            this.lblNetWeight.Font = new Font("Arial", 10F, FontStyle.Regular);
            this.lblNetWeight.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlInputFields.Controls.Add(this.lblNetWeight);

            this.txtNetWeight.Location = new Point(controlX2, currentY2);
            this.txtNetWeight.Size = new Size(controlWidth, 25);
            this.txtNetWeight.Font = new Font("Arial", 10F);
            this.txtNetWeight.ReadOnly = true;
            this.txtNetWeight.BackColor = Color.FromArgb(240, 240, 240);
            this.pnlInputFields.Controls.Add(this.txtNetWeight);
            currentY2 += rowHeight;

            // Double Weighing Checkbox
            this.chkDoubleWeighing.Location = new Point(controlX2, currentY2);
            this.chkDoubleWeighing.Size = new Size(controlWidth, 25);
            this.chkDoubleWeighing.Text = "Enable Double Weighing";
            this.chkDoubleWeighing.Font = new Font("Arial", 10F, FontStyle.Regular);
            this.chkDoubleWeighing.CheckedChanged += new EventHandler(this.chkDoubleWeighing_CheckedChanged);
            this.pnlInputFields.Controls.Add(this.chkDoubleWeighing);
            currentY2 += rowHeight;

            // Remarks
            this.lblRemarks.Location = new Point(labelX2, currentY2);
            this.lblRemarks.Size = new Size(labelWidth, 25);
            this.lblRemarks.Text = "Remarks:";
            this.lblRemarks.Font = new Font("Arial", 10F, FontStyle.Regular);
            this.lblRemarks.TextAlign = ContentAlignment.MiddleLeft;
            this.pnlInputFields.Controls.Add(this.lblRemarks);

            this.txtRemarks.Location = new Point(controlX2, currentY2);
            this.txtRemarks.Size = new Size(controlWidth, 80);
            this.txtRemarks.Font = new Font("Arial", 10F);
            this.txtRemarks.Multiline = true;
            this.txtRemarks.ScrollBars = ScrollBars.Vertical;
            this.pnlInputFields.Controls.Add(this.txtRemarks);

            // Action Buttons Panel
            Panel pnlActionButtons = new Panel();
            pnlActionButtons.Location = new Point(30, 370);
            pnlActionButtons.Size = new Size(1300, 60);
            pnlActionButtons.BackColor = Color.Transparent;
            this.pnlInputFields.Controls.Add(pnlActionButtons);

            int actionBtnX = 0;
            int actionBtnY = 0;
            int actionBtnWidth = 120;
            int actionBtnHeight = 45;
            int actionBtnSpacing = 15;

            // 
            // btnSave
            // 
            this.btnSave.BackColor = Color.FromArgb(46, 204, 113);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(actionBtnX, actionBtnY);
            this.btnSave.Size = new Size(actionBtnWidth, actionBtnHeight);
            this.btnSave.Text = "SAVE";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new EventHandler(this.btnSave_Click);
            pnlActionButtons.Controls.Add(this.btnSave);
            actionBtnX += actionBtnWidth + actionBtnSpacing;

            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = Color.FromArgb(52, 152, 219);
            this.btnPrint.FlatStyle = FlatStyle.Flat;
            this.btnPrint.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnPrint.ForeColor = Color.White;
            this.btnPrint.Location = new Point(actionBtnX, actionBtnY);
            this.btnPrint.Size = new Size(actionBtnWidth, actionBtnHeight);
            this.btnPrint.Text = "PRINT";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new EventHandler(this.btnPrint_Click);
            pnlActionButtons.Controls.Add(this.btnPrint);
            actionBtnX += actionBtnWidth + actionBtnSpacing;

            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.Location = new Point(actionBtnX, actionBtnY);
            this.btnDelete.Size = new Size(actionBtnWidth, actionBtnHeight);
            this.btnDelete.Text = "DELETE";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);
            pnlActionButtons.Controls.Add(this.btnDelete);
            actionBtnX += actionBtnWidth + actionBtnSpacing;

            // 
            // btnClear
            // 
            this.btnClear.BackColor = Color.FromArgb(241, 196, 15);
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnClear.ForeColor = Color.White;
            this.btnClear.Location = new Point(actionBtnX, actionBtnY);
            this.btnClear.Size = new Size(actionBtnWidth, actionBtnHeight);
            this.btnClear.Text = "CLEAR";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new EventHandler(this.btnClear_Click);
            pnlActionButtons.Controls.Add(this.btnClear);
            actionBtnX += actionBtnWidth + actionBtnSpacing;

            // 
            // btnExit
            // 
            this.btnExit.BackColor = Color.FromArgb(127, 140, 141);
            this.btnExit.FlatStyle = FlatStyle.Flat;
            this.btnExit.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnExit.ForeColor = Color.White;
            this.btnExit.Location = new Point(actionBtnX, actionBtnY);
            this.btnExit.Size = new Size(actionBtnWidth, actionBtnHeight);
            this.btnExit.Text = "EXIT";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new EventHandler(this.btnExit_Click);
            pnlActionButtons.Controls.Add(this.btnExit);

            // Add all panels to form
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlWeightDisplay);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.pnlInputFields);

            this.ResumeLayout(false);
        }

        #endregion
    }
}
