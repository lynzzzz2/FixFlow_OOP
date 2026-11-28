using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class PaymentForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Label lblRepairJob = null!;
        private Label lblCustomer = null!;
        private TextBox txtCustomer = null!;
        private Label lblDevice = null!;
        private TextBox txtDevice = null!;
        private Label lblCurrentStatus = null!;
        private TextBox txtCurrentStatus = null!;
        private DataGridView dgvPayments = null!;
        private Button btnAdd = null!;
        private Button btnClear = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PaymentForm));
            lblRepairJob = new Label();
            lblCustomer = new Label();
            txtCustomer = new TextBox();
            lblDevice = new Label();
            txtDevice = new TextBox();
            lblCurrentStatus = new Label();
            txtCurrentStatus = new TextBox();
            dgvPayments = new DataGridView();
            dgvPaymentID = new DataGridViewTextBoxColumn();
            dgvPaymentDate = new DataGridViewTextBoxColumn();
            dgvAmount = new DataGridViewTextBoxColumn();
            dgvPaymentMethod = new DataGridViewTextBoxColumn();
            btnAdd = new Button();
            btnClear = new Button();
            btnSaveCost = new Button();
            btnRelease = new Button();
            pnlPaymentTitle = new Panel();
            lblPaymentTL = new Label();
            pnlSidebar = new Panel();
            btnDashboard = new Button();
            lblTitle = new Label();
            btnCustomers = new Button();
            btnDevices = new Button();
            btnRepairJobs = new Button();
            btnPayments = new Button();
            btnHistory = new Button();
            btnExit = new Button();
            cboRepairJob = new ComboBox();
            pnlPaymentSelection = new Panel();
            lblPartsCost = new Label();
            txtPartsCost = new TextBox();
            cboPaymentMethod = new ComboBox();
            txtAmountPaid = new TextBox();
            lblAmountPaid = new Label();
            lblPaymentMethod = new Label();
            lblLaborCost = new Label();
            txtLaborCost = new TextBox();
            pnlPaymentEntry = new Panel();
            dtpPaymentDate = new DateTimePicker();
            lblPaymentDate = new Label();
            txtRemainingBalance = new TextBox();
            lblTotalPaidSoFar = new Label();
            txtTotalCost = new TextBox();
            lblTotalCost = new Label();
            txtTotalPaidSoFar = new TextBox();
            lblRemainingBalance = new Label();
            txtPaymentStatus = new TextBox();
            lblPaymentStatus = new Label();
            lblPartsCost0 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            pnlPaymentTitle.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlPaymentSelection.SuspendLayout();
            pnlPaymentEntry.SuspendLayout();
            SuspendLayout();
            // 
            // lblRepairJob
            // 
            lblRepairJob.AutoSize = true;
            lblRepairJob.BackColor = Color.Transparent;
            lblRepairJob.Font = new Font("Copperplate Gothic Bold", 12F);
            lblRepairJob.ForeColor = Color.DarkBlue;
            lblRepairJob.Location = new Point(4, 8);
            lblRepairJob.Name = "lblRepairJob";
            lblRepairJob.Size = new Size(104, 18);
            lblRepairJob.TabIndex = 1;
            lblRepairJob.Text = "Repair Job";
            lblRepairJob.Click += lblRepairJob_Click;
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.BackColor = Color.Transparent;
            lblCustomer.Font = new Font("Copperplate Gothic Bold", 12F);
            lblCustomer.ForeColor = Color.DarkBlue;
            lblCustomer.Location = new Point(4, 39);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Click += lblCustomer_Click;
            lblCustomer.Size = new Size(96, 18);
            lblCustomer.TabIndex = 3;
            lblCustomer.Text = "Customer";
            // 
            // txtCustomer
            // 
            txtCustomer.Location = new Point(167, 37);
            txtCustomer.Name = "txtCustomer";
            txtCustomer.TextChanged += txtCustomer_TextChanged;
            txtCustomer.ReadOnly = true;
            txtCustomer.Size = new Size(200, 25);
            txtCustomer.TabIndex = 4;
            // 
            // lblDevice
            // 
            lblDevice.AutoSize = true;
            lblDevice.BackColor = Color.Transparent;
            lblDevice.Font = new Font("Copperplate Gothic Bold", 12F);
            lblDevice.ForeColor = Color.DarkBlue;
            lblDevice.Location = new Point(4, 71);
            lblDevice.Name = "lblDevice";
            lblDevice.Click += lblDevice_Click;
            lblDevice.Size = new Size(67, 18);
            lblDevice.TabIndex = 5;
            lblDevice.Text = "Device";
            // 
            // txtDevice
            // 
            txtDevice.Location = new Point(167, 68);
            txtDevice.Name = "txtDevice";
            txtDevice.TextChanged += txtDevice_TextChanged;
            txtDevice.ReadOnly = true;
            txtDevice.Size = new Size(200, 25);
            txtDevice.TabIndex = 6;
            // 
            // lblCurrentStatus
            // 
            lblCurrentStatus.AutoSize = true;
            lblCurrentStatus.BackColor = Color.Transparent;
            lblCurrentStatus.Font = new Font("Copperplate Gothic Bold", 12F);
            lblCurrentStatus.ForeColor = Color.DarkBlue;
            lblCurrentStatus.Location = new Point(4, 101);
            lblCurrentStatus.Name = "lblCurrentStatus";
            lblCurrentStatus.Click += lblCurrentStatus_Click;
            lblCurrentStatus.Size = new Size(151, 18);
            lblCurrentStatus.TabIndex = 7;
            lblCurrentStatus.Text = "Current Status";
            // 
            // txtCurrentStatus
            // 
            txtCurrentStatus.Location = new Point(167, 99);
            txtCurrentStatus.Name = "txtCurrentStatus";
            txtCurrentStatus.TextChanged += txtCurrentStatus_TextChanged;
            txtCurrentStatus.ReadOnly = true;
            txtCurrentStatus.Size = new Size(200, 25);
            txtCurrentStatus.TabIndex = 8;
            // 
            // dgvPayments
            // 
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.Columns.AddRange(new DataGridViewColumn[] { dgvPaymentID, dgvPaymentDate, dgvAmount, dgvPaymentMethod });
            dgvPayments.Location = new Point(285, 386);
            dgvPayments.Name = "dgvPayments";
            dgvPayments.CellContentClick += dgvPayments_CellContentClick;
            dgvPayments.ReadOnly = true;
            dgvPayments.RowHeadersVisible = false;
            dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.Size = new Size(717, 178);
            dgvPayments.TabIndex = 9;
            // 
            // dgvPaymentID
            // 
            dgvPaymentID.HeaderText = "Payment ID";
            dgvPaymentID.Name = "dgvPaymentID";
            dgvPaymentID.ReadOnly = true;
            // 
            // dgvPaymentDate
            // 
            dgvPaymentDate.HeaderText = "Date";
            dgvPaymentDate.Name = "dgvPaymentDate";
            dgvPaymentDate.ReadOnly = true;
            // 
            // dgvAmount
            // 
            dgvAmount.HeaderText = "Amount";
            dgvAmount.Name = "dgvAmount";
            dgvAmount.ReadOnly = true;
            // 
            // dgvPaymentMethod
            // 
            dgvPaymentMethod.HeaderText = "Method";
            dgvPaymentMethod.Name = "dgvPaymentMethod";
            dgvPaymentMethod.ReadOnly = true;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.WhiteSmoke;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Copperplate Gothic Bold", 12F);
            btnAdd.ForeColor = Color.DarkBlue;
            btnAdd.Location = new Point(854, 279);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(148, 35);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Record";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.WhiteSmoke;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Copperplate Gothic Bold", 12F);
            btnClear.ForeColor = Color.DarkBlue;
            btnClear.Location = new Point(874, 339);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(128, 35);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSaveCost
            // 
            btnSaveCost.BackColor = Color.WhiteSmoke;
            btnSaveCost.FlatStyle = FlatStyle.Flat;
            btnSaveCost.Font = new Font("Copperplate Gothic Bold", 12F);
            btnSaveCost.ForeColor = Color.DarkBlue;
            btnSaveCost.Location = new Point(675, 279);
            btnSaveCost.Name = "btnSaveCost";
            btnSaveCost.Click += btnSaveCost_Click;
            btnSaveCost.Size = new Size(166, 35);
            btnSaveCost.TabIndex = 14;
            btnSaveCost.Text = "Save Cost";
            btnSaveCost.UseVisualStyleBackColor = false;
            // 
            // btnRelease
            // 
            btnRelease.BackColor = Color.WhiteSmoke;
            btnRelease.FlatStyle = FlatStyle.Flat;
            btnRelease.Font = new Font("Copperplate Gothic Bold", 12F);
            btnRelease.ForeColor = Color.DarkBlue;
            btnRelease.Location = new Point(675, 339);
            btnRelease.Name = "btnRelease";
            btnRelease.Size = new Size(150, 35);
            btnRelease.TabIndex = 15;
            btnRelease.Text = "Release";
            btnRelease.UseVisualStyleBackColor = false;
            btnRelease.Click += btnRelease_Click;
            // 
            // pnlPaymentTitle
            // 
            pnlPaymentTitle.BackColor = Color.FromArgb(0, 0, 64);
            pnlPaymentTitle.Controls.Add(lblPaymentTL);
            pnlPaymentTitle.Location = new Point(247, 12);
            pnlPaymentTitle.Name = "pnlPaymentTitle";
            pnlPaymentTitle.Paint += pnlPaymentTitle_Paint;
            pnlPaymentTitle.Size = new Size(795, 59);
            pnlPaymentTitle.TabIndex = 18;
            // 
            // lblPaymentTL
            // 
            lblPaymentTL.AutoSize = true;
            lblPaymentTL.BackColor = Color.FromArgb(0, 0, 64);
            lblPaymentTL.Font = new Font("Copperplate Gothic Bold", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPaymentTL.ForeColor = Color.White;
            lblPaymentTL.Location = new Point(38, 11);
            lblPaymentTL.Name = "lblPaymentTL";
            lblPaymentTL.Click += lblPaymentTL_Click;
            lblPaymentTL.Size = new Size(373, 33);
            lblPaymentTL.TabIndex = 16;
            lblPaymentTL.Text = "Payment Management";
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(0, 0, 64);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(lblTitle);
            pnlSidebar.Controls.Add(btnCustomers);
            pnlSidebar.Controls.Add(btnDevices);
            pnlSidebar.Controls.Add(btnRepairJobs);
            pnlSidebar.Controls.Add(btnPayments);
            pnlSidebar.Controls.Add(btnHistory);
            pnlSidebar.Controls.Add(btnExit);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(250, 591);
            pnlSidebar.TabIndex = 19;
            pnlSidebar.Paint += pnlSidebar_Paint;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(0, 0, 64);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Copperplate Gothic Bold", 12F);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(14, 102);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(234, 34);
            btnDashboard.TabIndex = 15;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.FromArgb(0, 0, 64);
            lblTitle.Font = new Font("Copperplate Gothic Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(26, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Click += lblTitle_Click;
            lblTitle.Size = new Size(139, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "FixFlow";
            // 
            // btnCustomers
            // 
            btnCustomers.BackColor = Color.FromArgb(0, 0, 64);
            btnCustomers.FlatAppearance.BorderSize = 0;
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.Font = new Font("Copperplate Gothic Bold", 12F);
            btnCustomers.ForeColor = Color.White;
            btnCustomers.Location = new Point(14, 142);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(234, 34);
            btnCustomers.TabIndex = 9;
            btnCustomers.Text = "Customers";
            btnCustomers.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomers.UseVisualStyleBackColor = false;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnDevices
            // 
            btnDevices.BackColor = Color.FromArgb(0, 0, 64);
            btnDevices.FlatAppearance.BorderSize = 0;
            btnDevices.FlatStyle = FlatStyle.Flat;
            btnDevices.Font = new Font("Copperplate Gothic Bold", 12F);
            btnDevices.ForeColor = Color.White;
            btnDevices.Location = new Point(14, 182);
            btnDevices.Name = "btnDevices";
            btnDevices.Size = new Size(234, 34);
            btnDevices.TabIndex = 10;
            btnDevices.Text = "Devices";
            btnDevices.TextAlign = ContentAlignment.MiddleLeft;
            btnDevices.UseVisualStyleBackColor = false;
            btnDevices.Click += btnDevices_Click;
            // 
            // btnRepairJobs
            // 
            btnRepairJobs.BackColor = Color.FromArgb(0, 0, 64);
            btnRepairJobs.FlatAppearance.BorderSize = 0;
            btnRepairJobs.FlatStyle = FlatStyle.Flat;
            btnRepairJobs.Font = new Font("Copperplate Gothic Bold", 12F);
            btnRepairJobs.ForeColor = Color.White;
            btnRepairJobs.Location = new Point(14, 222);
            btnRepairJobs.Name = "btnRepairJobs";
            btnRepairJobs.Size = new Size(234, 34);
            btnRepairJobs.TabIndex = 11;
            btnRepairJobs.Text = "Repair Jobs";
            btnRepairJobs.TextAlign = ContentAlignment.MiddleLeft;
            btnRepairJobs.UseVisualStyleBackColor = false;
            btnRepairJobs.Click += btnRepairJobs_Click;
            // 
            // btnPayments
            // 
            btnPayments.BackColor = Color.FromArgb(0, 0, 64);
            btnPayments.FlatAppearance.BorderSize = 0;
            btnPayments.FlatStyle = FlatStyle.Flat;
            btnPayments.Font = new Font("Copperplate Gothic Bold", 12F);
            btnPayments.ForeColor = Color.White;
            btnPayments.Location = new Point(14, 262);
            btnPayments.Name = "btnPayments";
            btnPayments.Size = new Size(234, 34);
            btnPayments.TabIndex = 12;
            btnPayments.Text = "Payments";
            btnPayments.TextAlign = ContentAlignment.MiddleLeft;
            btnPayments.UseVisualStyleBackColor = false;
            btnPayments.Click += btnPayments_Click;
            // 
            // btnHistory
            // 
            btnHistory.BackColor = Color.FromArgb(0, 0, 64);
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Copperplate Gothic Bold", 12F);
            btnHistory.ForeColor = Color.White;
            btnHistory.Location = new Point(14, 302);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(234, 34);
            btnHistory.TabIndex = 13;
            btnHistory.Text = "History";
            btnHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnHistory.UseVisualStyleBackColor = false;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(0, 0, 64);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Copperplate Gothic Bold", 12F);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(14, 530);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(214, 34);
            btnExit.TabIndex = 14;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // cboRepairJob
            // 
            cboRepairJob.FormattingEnabled = true;
            cboRepairJob.Location = new Point(166, 6);
            cboRepairJob.Name = "cboRepairJob";
            cboRepairJob.SelectedIndexChanged += cboRepairJob_SelectedIndexChanged;
            cboRepairJob.Size = new Size(200, 25);
            cboRepairJob.TabIndex = 20;
            // 
            // pnlPaymentSelection
            // 
            pnlPaymentSelection.BackColor = Color.Transparent;
            pnlPaymentSelection.BorderStyle = BorderStyle.FixedSingle;
            pnlPaymentSelection.Controls.Add(lblDevice);
            pnlPaymentSelection.Controls.Add(txtDevice);
            pnlPaymentSelection.Controls.Add(cboRepairJob);
            pnlPaymentSelection.Controls.Add(txtCurrentStatus);
            pnlPaymentSelection.Controls.Add(lblCurrentStatus);
            pnlPaymentSelection.Controls.Add(lblRepairJob);
            pnlPaymentSelection.Controls.Add(lblCustomer);
            pnlPaymentSelection.Controls.Add(txtCustomer);
            pnlPaymentSelection.Location = new Point(256, 78);
            pnlPaymentSelection.Name = "pnlPaymentSelection";
            pnlPaymentSelection.Size = new Size(383, 138);
            pnlPaymentSelection.TabIndex = 21;
            pnlPaymentSelection.Paint += pnlPaymentSelection_Paint;
            // 
            // lblPartsCost
            // 
            lblPartsCost.AutoSize = true;
            lblPartsCost.BackColor = Color.Transparent;
            lblPartsCost.Font = new Font("Copperplate Gothic Bold", 12F);
            lblPartsCost.ForeColor = Color.DarkBlue;
            lblPartsCost.Location = new Point(5, 43);
            lblPartsCost.Name = "lblPartsCost";
            lblPartsCost.Click += lblPartsCost_Click;
            lblPartsCost.Size = new Size(108, 18);
            lblPartsCost.TabIndex = 24;
            lblPartsCost.Text = "Parts Cost";
            // 
            // txtPartsCost
            // 
            txtPartsCost.Location = new Point(169, 37);
            txtPartsCost.Name = "txtPartsCost";
            txtPartsCost.TextChanged += txtPartsCost_TextChanged;
            txtPartsCost.Size = new Size(200, 25);
            txtPartsCost.TabIndex = 25;
            // 
            // cboPaymentMethod
            // 
            cboPaymentMethod.FormattingEnabled = true;
            cboPaymentMethod.Location = new Point(168, 98);
            cboPaymentMethod.Name = "cboPaymentMethod";
            cboPaymentMethod.SelectedIndexChanged += cboPaymentMethod_SelectedIndexChanged;
            cboPaymentMethod.Size = new Size(200, 25);
            cboPaymentMethod.TabIndex = 28;
            // 
            // txtAmountPaid
            // 
            txtAmountPaid.Location = new Point(169, 68);
            txtAmountPaid.Name = "txtAmountPaid";
            txtAmountPaid.TextChanged += txtAmountPaid_TextChanged;
            txtAmountPaid.Size = new Size(200, 25);
            txtAmountPaid.TabIndex = 27;
            // 
            // lblAmountPaid
            // 
            lblAmountPaid.AutoSize = true;
            lblAmountPaid.BackColor = Color.Transparent;
            lblAmountPaid.Font = new Font("Copperplate Gothic Bold", 12F);
            lblAmountPaid.ForeColor = Color.DarkBlue;
            lblAmountPaid.Location = new Point(5, 74);
            lblAmountPaid.Name = "lblAmountPaid";
            lblAmountPaid.Click += lblAmountPaid_Click;
            lblAmountPaid.Size = new Size(120, 18);
            lblAmountPaid.TabIndex = 26;
            lblAmountPaid.Text = "Amount Paid";
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.BackColor = Color.Transparent;
            lblPaymentMethod.Font = new Font("Copperplate Gothic Bold", 12F);
            lblPaymentMethod.ForeColor = Color.DarkBlue;
            lblPaymentMethod.Location = new Point(5, 104);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Click += lblPaymentMethod_Click;
            lblPaymentMethod.Size = new Size(157, 18);
            lblPaymentMethod.TabIndex = 21;
            lblPaymentMethod.Text = "Payment Method";
            // 
            // lblLaborCost
            // 
            lblLaborCost.AutoSize = true;
            lblLaborCost.BackColor = Color.Transparent;
            lblLaborCost.Font = new Font("Copperplate Gothic Bold", 12F);
            lblLaborCost.ForeColor = Color.DarkBlue;
            lblLaborCost.Location = new Point(5, 12);
            lblLaborCost.Name = "lblLaborCost";
            lblLaborCost.Click += lblLaborCost_Click;
            lblLaborCost.Size = new Size(110, 18);
            lblLaborCost.TabIndex = 22;
            lblLaborCost.Text = "Labor Cost";
            // 
            // txtLaborCost
            // 
            txtLaborCost.Location = new Point(169, 6);
            txtLaborCost.Name = "txtLaborCost";
            txtLaborCost.TextChanged += txtLaborCost_TextChanged;
            txtLaborCost.Size = new Size(200, 25);
            txtLaborCost.TabIndex = 23;
            // 
            // pnlPaymentEntry
            // 
            pnlPaymentEntry.BackColor = Color.Transparent;
            pnlPaymentEntry.BorderStyle = BorderStyle.FixedSingle;
            pnlPaymentEntry.Controls.Add(dtpPaymentDate);
            pnlPaymentEntry.Controls.Add(lblPaymentDate);
            pnlPaymentEntry.Controls.Add(txtAmountPaid);
            pnlPaymentEntry.Controls.Add(lblPartsCost);
            pnlPaymentEntry.Controls.Add(txtLaborCost);
            pnlPaymentEntry.Controls.Add(lblLaborCost);
            pnlPaymentEntry.Controls.Add(txtPartsCost);
            pnlPaymentEntry.Controls.Add(lblPaymentMethod);
            pnlPaymentEntry.Controls.Add(lblAmountPaid);
            pnlPaymentEntry.Controls.Add(cboPaymentMethod);
            pnlPaymentEntry.Location = new Point(645, 78);
            pnlPaymentEntry.Name = "pnlPaymentEntry";
            pnlPaymentEntry.Size = new Size(383, 165);
            pnlPaymentEntry.TabIndex = 29;
            pnlPaymentEntry.Paint += pnlPaymentEntry_Paint;
            // 
            // dtpPaymentDate
            // 
            dtpPaymentDate.Location = new Point(168, 129);
            dtpPaymentDate.Name = "dtpPaymentDate";
            dtpPaymentDate.ValueChanged += dtpPaymentDate_ValueChanged;
            dtpPaymentDate.Size = new Size(200, 25);
            dtpPaymentDate.TabIndex = 30;
            // 
            // lblPaymentDate
            // 
            lblPaymentDate.AutoSize = true;
            lblPaymentDate.BackColor = Color.Transparent;
            lblPaymentDate.Font = new Font("Copperplate Gothic Bold", 12F);
            lblPaymentDate.ForeColor = Color.DarkBlue;
            lblPaymentDate.Location = new Point(5, 135);
            lblPaymentDate.Name = "lblPaymentDate";
            lblPaymentDate.Click += lblPaymentDate_Click;
            lblPaymentDate.Size = new Size(132, 18);
            lblPaymentDate.TabIndex = 29;
            lblPaymentDate.Text = "Payment Date";
            // 
            // txtRemainingBalance
            // 
            txtRemainingBalance.Location = new Point(461, 316);
            txtRemainingBalance.Name = "txtRemainingBalance";
            txtRemainingBalance.TextChanged += txtRemainingBalance_TextChanged;
            txtRemainingBalance.Size = new Size(200, 25);
            txtRemainingBalance.TabIndex = 35;
            // 
            // lblTotalPaidSoFar
            // 
            lblTotalPaidSoFar.AutoSize = true;
            lblTotalPaidSoFar.BackColor = Color.Transparent;
            lblTotalPaidSoFar.Font = new Font("Copperplate Gothic Bold", 12F);
            lblTotalPaidSoFar.ForeColor = Color.DarkBlue;
            lblTotalPaidSoFar.Location = new Point(263, 288);
            lblTotalPaidSoFar.Name = "lblTotalPaidSoFar";
            lblTotalPaidSoFar.Click += lblTotalPaidSoFar_Click;
            lblTotalPaidSoFar.Size = new Size(167, 18);
            lblTotalPaidSoFar.TabIndex = 32;
            lblTotalPaidSoFar.Text = "Total Paid So Far";
            // 
            // txtTotalCost
            // 
            txtTotalCost.Location = new Point(461, 254);
            txtTotalCost.Name = "txtTotalCost";
            txtTotalCost.TextChanged += txtTotalCost_TextChanged;
            txtTotalCost.Size = new Size(200, 25);
            txtTotalCost.TabIndex = 31;
            // 
            // lblTotalCost
            // 
            lblTotalCost.AutoSize = true;
            lblTotalCost.BackColor = Color.Transparent;
            lblTotalCost.Font = new Font("Copperplate Gothic Bold", 12F);
            lblTotalCost.ForeColor = Color.DarkBlue;
            lblTotalCost.Location = new Point(263, 257);
            lblTotalCost.Name = "lblTotalCost";
            lblTotalCost.Click += lblTotalCost_Click;
            lblTotalCost.Size = new Size(106, 18);
            lblTotalCost.TabIndex = 30;
            lblTotalCost.Text = "Total Cost";
            // 
            // txtTotalPaidSoFar
            // 
            txtTotalPaidSoFar.Location = new Point(461, 285);
            txtTotalPaidSoFar.Name = "txtTotalPaidSoFar";
            txtTotalPaidSoFar.TextChanged += txtTotalPaidSoFar_TextChanged;
            txtTotalPaidSoFar.Size = new Size(200, 25);
            txtTotalPaidSoFar.TabIndex = 33;
            // 
            // lblRemainingBalance
            // 
            lblRemainingBalance.AutoSize = true;
            lblRemainingBalance.BackColor = Color.Transparent;
            lblRemainingBalance.Font = new Font("Copperplate Gothic Bold", 12F);
            lblRemainingBalance.ForeColor = Color.DarkBlue;
            lblRemainingBalance.Location = new Point(263, 319);
            lblRemainingBalance.Name = "lblRemainingBalance";
            lblRemainingBalance.Click += lblRemainingBalance_Click;
            lblRemainingBalance.Size = new Size(182, 18);
            lblRemainingBalance.TabIndex = 34;
            lblRemainingBalance.Text = "Remaining Balance";
            // 
            // txtPaymentStatus
            // 
            txtPaymentStatus.Location = new Point(461, 349);
            txtPaymentStatus.Name = "txtPaymentStatus";
            txtPaymentStatus.TextChanged += txtPaymentStatus_TextChanged;
            txtPaymentStatus.Size = new Size(200, 25);
            txtPaymentStatus.TabIndex = 37;
            // 
            // lblPaymentStatus
            // 
            lblPaymentStatus.AutoSize = true;
            lblPaymentStatus.BackColor = Color.Transparent;
            lblPaymentStatus.Font = new Font("Copperplate Gothic Bold", 12F);
            lblPaymentStatus.ForeColor = Color.DarkBlue;
            lblPaymentStatus.Location = new Point(263, 352);
            lblPaymentStatus.Name = "lblPaymentStatus";
            lblPaymentStatus.Click += lblPaymentStatus_Click;
            lblPaymentStatus.Size = new Size(151, 18);
            lblPaymentStatus.TabIndex = 36;
            lblPaymentStatus.Text = "Payment Status";
            // 
            // lblPartsCost0
            // 
            lblPartsCost0.AutoSize = true;
            lblPartsCost0.BackColor = Color.Transparent;
            lblPartsCost0.Font = new Font("Copperplate Gothic Bold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPartsCost0.ForeColor = Color.DarkBlue;
            lblPartsCost0.Location = new Point(252, 222);
            lblPartsCost0.Name = "lblPartsCost0";
            lblPartsCost0.Click += lblPartsCost0_Click;
            lblPartsCost0.Size = new Size(121, 26);
            lblPartsCost0.TabIndex = 38;
            lblPartsCost0.Text = "Results";
            // 
            // PaymentForm
            // 
            BackColor = Color.FromArgb(245, 247, 250);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1034, 591);
            Controls.Add(lblPartsCost0);
            Controls.Add(txtPaymentStatus);
            Controls.Add(lblPaymentStatus);
            Controls.Add(txtRemainingBalance);
            Controls.Add(lblTotalPaidSoFar);
            Controls.Add(txtTotalCost);
            Controls.Add(lblTotalCost);
            Controls.Add(txtTotalPaidSoFar);
            Controls.Add(lblRemainingBalance);
            Controls.Add(pnlPaymentEntry);
            Controls.Add(pnlPaymentSelection);
            Controls.Add(pnlSidebar);
            Controls.Add(dgvPayments);
            Controls.Add(btnAdd);
            Controls.Add(btnClear);
            Controls.Add(btnSaveCost);
            Controls.Add(btnRelease);
            Controls.Add(pnlPaymentTitle);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(800, 500);
            Name = "PaymentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            Load += PaymentForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            pnlPaymentTitle.ResumeLayout(false);
            pnlPaymentTitle.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlPaymentSelection.ResumeLayout(false);
            pnlPaymentSelection.PerformLayout();
            pnlPaymentEntry.ResumeLayout(false);
            pnlPaymentEntry.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private Panel pnlPaymentTitle;
        private Label lblPaymentTL;
        private Panel pnlSidebar;
        private Button btnDashboard;
        private Label lblTitle;
        private Button btnCustomers;
        private Button btnDevices;
        private Button btnRepairJobs;
        private Button btnPayments;
        private Button btnHistory;
        private Button btnExit;
        private Button btnSaveCost;
        private Button btnRelease;
        private ComboBox cboRepairJob;
        private Panel pnlPaymentSelection;
        private Label lblPartsCost;
        private TextBox txtPartsCost;
        private ComboBox cboPaymentMethod;
        private TextBox txtAmountPaid;
        private Label lblAmountPaid;
        private Label lblPaymentMethod;
        private Label lblLaborCost;
        private TextBox txtLaborCost;
        private Panel pnlPaymentEntry;
        private DataGridViewTextBoxColumn dgvPaymentID;
        private DataGridViewTextBoxColumn dgvPaymentDate;
        private DataGridViewTextBoxColumn dgvAmount;
        private DataGridViewTextBoxColumn dgvPaymentMethod;
        private DateTimePicker dtpPaymentDate;
        private Label lblPaymentDate;
        private TextBox txtRemainingBalance;
        private Label lblTotalPaidSoFar;
        private TextBox txtTotalCost;
        private Label lblTotalCost;
        private TextBox txtTotalPaidSoFar;
        private Label lblRemainingBalance;
        private TextBox txtPaymentStatus;
        private Label lblPaymentStatus;
        private Label lblPartsCost0;
    }
}
