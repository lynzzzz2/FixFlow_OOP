using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class RepairJobForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Label lblRepairID = null!;
        private TextBox txtRepairID = null!;
        private Label lblDevice = null!;
        private Label lblReportedProblem = null!;
        private TextBox txtReportedProblem = null!;
        private Label lblRepairStatus = null!;
        private DataGridView dgvRepairJobs = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RepairJobForm));
            lblRepairID = new Label();
            txtRepairID = new TextBox();
            lblDevice = new Label();
            lblReportedProblem = new Label();
            txtReportedProblem = new TextBox();
            lblRepairStatus = new Label();
            dgvRepairJobs = new DataGridView();
            dgvRepairJobID = new DataGridViewTextBoxColumn();
            dgvCustomer = new DataGridViewTextBoxColumn();
            dgvDevice = new DataGridViewTextBoxColumn();
            dgvAssignedTechnician = new DataGridViewTextBoxColumn();
            dgvDateReceived = new DataGridViewTextBoxColumn();
            dgvRepairStatus = new DataGridViewTextBoxColumn();
            pnlSidebar = new Panel();
            lblFixFlow = new Label();
            btnDashboard = new Button();
            btnCustomers = new Button();
            btnDevices = new Button();
            btnRepairJobs = new Button();
            btnPayments = new Button();
            btnHistory = new Button();
            pnlRepairJobTitle = new Panel();
            lblRepairJobTL = new Label();
            btnUpdate = new Button();
            btnClear = new Button();
            btnSaveDetails = new Button();
            btnCreate = new Button();
            lblAssignedTechnician = new Label();
            lblDateReceived = new Label();
            lblRepairNotes = new Label();
            txtRepairNotes = new TextBox();
            lblDiagnosis = new Label();
            txtDiagnosis = new TextBox();
            cboDeviceType = new ComboBox();
            cboAssignedTechnician = new ComboBox();
            cboDevice = new ComboBox();
            dtpDateReceived = new DateTimePicker();
            pnlRepairJobDetails = new Panel();
            lblJobStatus = new Label();
            cboRepairStatus = new ComboBox();
            btnUpdateStatus = new Button();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRepairJobs).BeginInit();
            pnlSidebar.SuspendLayout();
            pnlRepairJobTitle.SuspendLayout();
            pnlRepairJobDetails.SuspendLayout();
            SuspendLayout();
            // 
            // lblRepairID
            // 
            lblRepairID.AutoSize = true;
            lblRepairID.BackColor = Color.Transparent;
            lblRepairID.Font = new Font("Copperplate Gothic Bold", 12F);
            lblRepairID.ForeColor = Color.DarkBlue;
            lblRepairID.Location = new Point(8, 18);
            lblRepairID.Name = "lblRepairID";
            lblRepairID.Size = new Size(115, 23);
            lblRepairID.TabIndex = 1;
            lblRepairID.Text = "Repair ID";
            lblRepairID.Click += lblRepairID_Click;
            // 
            // txtRepairID
            // 
            txtRepairID.Location = new Point(125, 11);
            txtRepairID.Name = "txtRepairID";
            txtRepairID.ReadOnly = true;
            txtRepairID.Size = new Size(200, 30);
            txtRepairID.TabIndex = 2;
            txtRepairID.TextChanged += txtRepairID_TextChanged;
            // 
            // lblDevice
            // 
            lblDevice.AutoSize = true;
            lblDevice.BackColor = Color.Transparent;
            lblDevice.Font = new Font("Copperplate Gothic Bold", 12F);
            lblDevice.ForeColor = Color.DarkBlue;
            lblDevice.Location = new Point(30, 49);
            lblDevice.Name = "lblDevice";
            lblDevice.Size = new Size(86, 23);
            lblDevice.TabIndex = 3;
            lblDevice.Text = "Device Type";
            lblDevice.Click += lblDevice_Click;
            // 
            // lblReportedProblem
            // 
            lblReportedProblem.AutoSize = true;
            lblReportedProblem.BackColor = Color.Transparent;
            lblReportedProblem.Font = new Font("Copperplate Gothic Bold", 12F);
            lblReportedProblem.ForeColor = Color.DarkBlue;
            lblReportedProblem.Location = new Point(30, 90);
            lblReportedProblem.Name = "lblReportedProblem";
            lblReportedProblem.Size = new Size(220, 23);
            lblReportedProblem.TabIndex = 5;
            lblReportedProblem.Text = "Reported Problem";
            lblReportedProblem.Click += lblReportedProblem_Click;
            // 
            // txtReportedProblem
            // 
            txtReportedProblem.Location = new Point(232, 87);
            txtReportedProblem.Multiline = true;
            txtReportedProblem.Name = "txtReportedProblem";
            txtReportedProblem.Size = new Size(485, 25);
            txtReportedProblem.TabIndex = 6;
            txtReportedProblem.TextChanged += txtReportedProblem_TextChanged;
            // 
            // lblRepairStatus
            // 
            lblRepairStatus.AutoSize = true;
            lblRepairStatus.BackColor = Color.Transparent;
            lblRepairStatus.Font = new Font("Copperplate Gothic Bold", 12F);
            lblRepairStatus.ForeColor = Color.DarkBlue;
            lblRepairStatus.Location = new Point(30, 121);
            lblRepairStatus.Name = "lblRepairStatus";
            lblRepairStatus.Size = new Size(167, 23);
            lblRepairStatus.TabIndex = 7;
            lblRepairStatus.Text = "Device";
            lblRepairStatus.Click += lblRepairStatus_Click;
            // 
            // dgvRepairJobs
            // 
            dgvRepairJobs.AllowUserToAddRows = false;
            dgvRepairJobs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRepairJobs.ColumnHeadersHeight = 29;
            dgvRepairJobs.Columns.AddRange(new DataGridViewColumn[] { dgvRepairJobID, dgvCustomer, dgvDevice, dgvAssignedTechnician, dgvDateReceived, dgvRepairStatus });
            dgvRepairJobs.Location = new Point(283, 412);
            dgvRepairJobs.Name = "dgvRepairJobs";
            dgvRepairJobs.ReadOnly = true;
            dgvRepairJobs.RowHeadersVisible = false;
            dgvRepairJobs.RowHeadersWidth = 51;
            dgvRepairJobs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRepairJobs.Size = new Size(714, 152);
            dgvRepairJobs.TabIndex = 9;
            dgvRepairJobs.CellContentClick += dgvRepairJobs_CellContentClick;
            // 
            // dgvRepairJobID
            // 
            dgvRepairJobID.HeaderText = "Repair ID";
            dgvRepairJobID.MinimumWidth = 6;
            dgvRepairJobID.Name = "dgvRepairJobID";
            dgvRepairJobID.ReadOnly = true;
            // 
            // dgvCustomer
            // 
            dgvCustomer.HeaderText = "Customer";
            dgvCustomer.MinimumWidth = 6;
            dgvCustomer.Name = "dgvCustomer";
            dgvCustomer.ReadOnly = true;
            // 
            // dgvDevice
            // 
            dgvDevice.HeaderText = "Device";
            dgvDevice.MinimumWidth = 6;
            dgvDevice.Name = "dgvDevice";
            dgvDevice.ReadOnly = true;
            // 
            // dgvAssignedTechnician
            // 
            dgvAssignedTechnician.HeaderText = "Technician";
            dgvAssignedTechnician.MinimumWidth = 6;
            dgvAssignedTechnician.Name = "dgvAssignedTechnician";
            dgvAssignedTechnician.ReadOnly = true;
            // 
            // dgvDateReceived
            // 
            dgvDateReceived.HeaderText = "Date Received";
            dgvDateReceived.MinimumWidth = 6;
            dgvDateReceived.Name = "dgvDateReceived";
            dgvDateReceived.ReadOnly = true;
            // 
            // dgvRepairStatus
            // 
            dgvRepairStatus.HeaderText = "Status";
            dgvRepairStatus.MinimumWidth = 6;
            dgvRepairStatus.Name = "dgvRepairStatus";
            dgvRepairStatus.ReadOnly = true;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(0, 0, 64);
            pnlSidebar.Controls.Add(lblFixFlow);
            pnlSidebar.Controls.Add(btnDashboard);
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
            pnlSidebar.TabIndex = 17;
            pnlSidebar.Paint += pnlSidebar_Paint;
            // 
            // lblFixFlow
            // 
            lblFixFlow.AutoSize = true;
            lblFixFlow.BackColor = Color.FromArgb(0, 0, 64);
            lblFixFlow.Font = new Font("Copperplate Gothic Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFixFlow.ForeColor = Color.White;
            lblFixFlow.Location = new Point(26, 26);
            lblFixFlow.Name = "lblFixFlow";
            lblFixFlow.Size = new Size(176, 38);
            lblFixFlow.TabIndex = 21;
            lblFixFlow.Text = "FixFlow";
            lblFixFlow.Click += lblFixFlow_Click;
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
            btnDashboard.Size = new Size(233, 34);
            btnDashboard.TabIndex = 15;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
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
            btnCustomers.Size = new Size(233, 34);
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
            btnDevices.Size = new Size(233, 34);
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
            btnRepairJobs.Size = new Size(233, 34);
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
            btnPayments.Size = new Size(233, 34);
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
            btnHistory.Size = new Size(233, 34);
            btnHistory.TabIndex = 13;
            btnHistory.Text = "History";
            btnHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnHistory.UseVisualStyleBackColor = false;
            btnHistory.Click += btnHistory_Click;
            // 
            // pnlRepairJobTitle
            // 
            pnlRepairJobTitle.BackColor = Color.FromArgb(0, 0, 64);
            pnlRepairJobTitle.Controls.Add(lblRepairJobTL);
            pnlRepairJobTitle.Location = new Point(245, 12);
            pnlRepairJobTitle.Name = "pnlRepairJobTitle";
            pnlRepairJobTitle.Size = new Size(805, 59);
            pnlRepairJobTitle.TabIndex = 18;
            pnlRepairJobTitle.Paint += pnlRepairJobTitle_Paint;
            // 
            // lblRepairJobTL
            // 
            lblRepairJobTL.AutoSize = true;
            lblRepairJobTL.BackColor = Color.FromArgb(0, 0, 64);
            lblRepairJobTL.Font = new Font("Copperplate Gothic Bold", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepairJobTL.ForeColor = Color.White;
            lblRepairJobTL.Location = new Point(38, 11);
            lblRepairJobTL.Name = "lblRepairJobTL";
            lblRepairJobTL.Size = new Size(519, 41);
            lblRepairJobTL.TabIndex = 16;
            lblRepairJobTL.Text = "Repair Job Management";
            lblRepairJobTL.Click += lblRepairJobTL_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.WhiteSmoke;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Copperplate Gothic Bold", 12F);
            btnUpdate.ForeColor = Color.DarkBlue;
            btnUpdate.Location = new Point(429, 359);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 35);
            btnUpdate.TabIndex = 20;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.WhiteSmoke;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Copperplate Gothic Bold", 12F);
            btnClear.ForeColor = Color.DarkBlue;
            btnClear.Location = new Point(869, 359);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(128, 35);
            btnClear.TabIndex = 22;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSaveDetails
            // 
            btnSaveDetails.BackColor = Color.WhiteSmoke;
            btnSaveDetails.FlatStyle = FlatStyle.Flat;
            btnSaveDetails.Font = new Font("Copperplate Gothic Bold", 12F);
            btnSaveDetails.ForeColor = Color.DarkBlue;
            btnSaveDetails.Location = new Point(575, 359);
            btnSaveDetails.Name = "btnSaveDetails";
            btnSaveDetails.Size = new Size(120, 35);
            btnSaveDetails.TabIndex = 27;
            btnSaveDetails.Text = "Save";
            btnSaveDetails.UseVisualStyleBackColor = false;
            btnSaveDetails.Click += btnSaveDetails_Click;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.WhiteSmoke;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Copperplate Gothic Bold", 12F);
            btnCreate.ForeColor = Color.DarkBlue;
            btnCreate.Location = new Point(283, 359);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(140, 35);
            btnCreate.TabIndex = 28;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // lblAssignedTechnician
            // 
            lblAssignedTechnician.AutoSize = true;
            lblAssignedTechnician.BackColor = Color.Transparent;
            lblAssignedTechnician.Font = new Font("Copperplate Gothic Bold", 12F);
            lblAssignedTechnician.ForeColor = Color.DarkBlue;
            lblAssignedTechnician.Location = new Point(351, 49);
            lblAssignedTechnician.Name = "lblAssignedTechnician";
            lblAssignedTechnician.Size = new Size(242, 23);
            lblAssignedTechnician.TabIndex = 23;
            lblAssignedTechnician.Text = "Assigned Technician";
            lblAssignedTechnician.Click += lblAssignedTechnician_Click;
            // 
            // lblDateReceived
            // 
            lblDateReceived.AutoSize = true;
            lblDateReceived.BackColor = Color.Transparent;
            lblDateReceived.Font = new Font("Copperplate Gothic Bold", 12F);
            lblDateReceived.ForeColor = Color.DarkBlue;
            lblDateReceived.Location = new Point(351, 18);
            lblDateReceived.Name = "lblDateReceived";
            lblDateReceived.Size = new Size(172, 23);
            lblDateReceived.TabIndex = 25;
            lblDateReceived.Text = "Date Received";
            lblDateReceived.Click += lblDateReceived_Click;
            // 
            // lblRepairNotes
            // 
            lblRepairNotes.AutoSize = true;
            lblRepairNotes.BackColor = Color.Transparent;
            lblRepairNotes.Font = new Font("Copperplate Gothic Bold", 12F);
            lblRepairNotes.ForeColor = Color.DarkBlue;
            lblRepairNotes.Location = new Point(325, 322);
            lblRepairNotes.Name = "lblRepairNotes";
            lblRepairNotes.Size = new Size(158, 23);
            lblRepairNotes.TabIndex = 29;
            lblRepairNotes.Text = "Repair Notes";
            lblRepairNotes.Click += lblRepairNotes_Click;
            // 
            // txtRepairNotes
            // 
            txtRepairNotes.Location = new Point(488, 319);
            txtRepairNotes.Multiline = true;
            txtRepairNotes.Name = "txtRepairNotes";
            txtRepairNotes.Size = new Size(450, 25);
            txtRepairNotes.TabIndex = 30;
            txtRepairNotes.TextChanged += txtRepairNotes_TextChanged;
            // 
            // lblDiagnosis
            // 
            lblDiagnosis.AutoSize = true;
            lblDiagnosis.BackColor = Color.Transparent;
            lblDiagnosis.Font = new Font("Copperplate Gothic Bold", 12F);
            lblDiagnosis.ForeColor = Color.DarkBlue;
            lblDiagnosis.Location = new Point(325, 291);
            lblDiagnosis.Name = "lblDiagnosis";
            lblDiagnosis.Size = new Size(120, 23);
            lblDiagnosis.TabIndex = 31;
            lblDiagnosis.Text = "Diagnosis";
            lblDiagnosis.Click += lblDiagnosis_Click;
            // 
            // txtDiagnosis
            // 
            txtDiagnosis.Location = new Point(488, 288);
            txtDiagnosis.Multiline = true;
            txtDiagnosis.Name = "txtDiagnosis";
            txtDiagnosis.Size = new Size(450, 25);
            txtDiagnosis.TabIndex = 32;
            txtDiagnosis.TextChanged += txtDiagnosis_TextChanged;
            // 
            // cboDeviceType
            // 
            cboDeviceType.FormattingEnabled = true;
            cboDeviceType.Location = new Point(232, 42);
            cboDeviceType.Name = "cboDeviceType";
            cboDeviceType.Size = new Size(110, 31);
            cboDeviceType.TabIndex = 35;
            cboDeviceType.SelectedIndexChanged += cboDeviceType_SelectedIndexChanged;
            // 
            // cboAssignedTechnician
            // 
            cboAssignedTechnician.FormattingEnabled = true;
            cboAssignedTechnician.Location = new Point(552, 46);
            cboAssignedTechnician.Name = "cboAssignedTechnician";
            cboAssignedTechnician.Size = new Size(200, 31);
            cboAssignedTechnician.TabIndex = 36;
            cboAssignedTechnician.SelectedIndexChanged += cboAssignedTechnician_SelectedIndexChanged;
            // 
            // cboDevice
            // 
            cboDevice.FormattingEnabled = true;
            cboDevice.Location = new Point(232, 118);
            cboDevice.Name = "cboDevice";
            cboDevice.Size = new Size(485, 31);
            cboDevice.TabIndex = 37;
            cboDevice.SelectedIndexChanged += cboDevice_SelectedIndexChanged;
            // 
            // dtpDateReceived
            // 
            dtpDateReceived.Location = new Point(552, 15);
            dtpDateReceived.Name = "dtpDateReceived";
            dtpDateReceived.Size = new Size(200, 30);
            dtpDateReceived.TabIndex = 38;
            dtpDateReceived.ValueChanged += dtpDateReceived_ValueChanged;
            // 
            // lblJobStatus
            // 
            lblJobStatus.AutoSize = true;
            lblJobStatus.BackColor = Color.Transparent;
            lblJobStatus.Font = new Font("Copperplate Gothic Bold", 12F);
            lblJobStatus.ForeColor = Color.DarkBlue;
            lblJobStatus.Location = new Point(30, 160);
            lblJobStatus.Name = "lblJobStatus";
            lblJobStatus.Size = new Size(134, 18);
            lblJobStatus.TabIndex = 41;
            lblJobStatus.Text = "Repair Status";
            // 
            // cboRepairStatus
            // 
            cboRepairStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRepairStatus.FormattingEnabled = true;
            cboRepairStatus.Location = new Point(232, 155);
            cboRepairStatus.Name = "cboRepairStatus";
            cboRepairStatus.Size = new Size(280, 31);
            cboRepairStatus.TabIndex = 42;
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.BackColor = Color.WhiteSmoke;
            btnUpdateStatus.FlatStyle = FlatStyle.Flat;
            btnUpdateStatus.Font = new Font("Copperplate Gothic Bold", 12F);
            btnUpdateStatus.ForeColor = Color.DarkBlue;
            btnUpdateStatus.Location = new Point(525, 153);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(190, 35);
            btnUpdateStatus.TabIndex = 43;
            btnUpdateStatus.Text = "Update Status";
            btnUpdateStatus.UseVisualStyleBackColor = false;
            btnUpdateStatus.Click += btnUpdateStatus_Click;
            // 
            // pnlRepairJobDetails
            // 
            pnlRepairJobDetails.BackColor = Color.Transparent;
            pnlRepairJobDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlRepairJobDetails.Controls.Add(btnUpdateStatus);
            pnlRepairJobDetails.Controls.Add(cboRepairStatus);
            pnlRepairJobDetails.Controls.Add(lblJobStatus);
            pnlRepairJobDetails.Controls.Add(dtpDateReceived);
            pnlRepairJobDetails.Controls.Add(lblDateReceived);
            pnlRepairJobDetails.Controls.Add(cboDevice);
            pnlRepairJobDetails.Controls.Add(lblRepairStatus);
            pnlRepairJobDetails.Controls.Add(cboAssignedTechnician);
            pnlRepairJobDetails.Controls.Add(txtReportedProblem);
            pnlRepairJobDetails.Controls.Add(cboDeviceType);
            pnlRepairJobDetails.Controls.Add(lblReportedProblem);
            pnlRepairJobDetails.Controls.Add(lblDevice);
            pnlRepairJobDetails.Controls.Add(txtRepairID);
            pnlRepairJobDetails.Controls.Add(lblRepairID);
            pnlRepairJobDetails.Controls.Add(lblAssignedTechnician);
            pnlRepairJobDetails.Location = new Point(259, 84);
            pnlRepairJobDetails.Name = "pnlRepairJobDetails";
            pnlRepairJobDetails.Size = new Size(766, 192);
            pnlRepairJobDetails.TabIndex = 39;
            pnlRepairJobDetails.Paint += pnlRepairJobDetails_Paint;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(0, 0, 64);
            btnExit.Dock = DockStyle.Bottom;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Copperplate Gothic Bold", 12F);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(0, 557);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(250, 34);
            btnExit.TabIndex = 14;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // RepairJobForm
            // 
            BackColor = Color.FromArgb(245, 247, 250);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1034, 591);
            Controls.Add(lblRepairNotes);
            Controls.Add(txtRepairNotes);
            Controls.Add(lblDiagnosis);
            Controls.Add(txtDiagnosis);
            Controls.Add(btnUpdate);
            Controls.Add(btnClear);
            Controls.Add(pnlSidebar);
            Controls.Add(dgvRepairJobs);
            Controls.Add(pnlRepairJobTitle);
            Controls.Add(btnSaveDetails);
            Controls.Add(btnCreate);
            Controls.Add(pnlRepairJobDetails);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(800, 500);
            Name = "RepairJobForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Repair Jobs | FixFlow";
            Load += RepairJobForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRepairJobs).EndInit();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlRepairJobTitle.ResumeLayout(false);
            pnlRepairJobTitle.PerformLayout();
            pnlRepairJobDetails.ResumeLayout(false);
            pnlRepairJobDetails.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private Panel pnlSidebar;
        private Label lblFixFlow;
        private Button btnDashboard;
        private Button btnCustomers;
        private Button btnDevices;
        private Button btnRepairJobs;
        private Button btnPayments;
        private Button btnHistory;
        private Panel pnlRepairJobTitle;
        private Label lblRepairJobTL;
        private Button btnUpdate;
        private Button btnClear;
        private Button btnSaveDetails;
        private Button btnCreate;
        private Label lblAssignedTechnician;
        private Label lblDateReceived;
        private Label lblRepairNotes;
        private TextBox txtRepairNotes;
        private Label lblDiagnosis;
        private TextBox txtDiagnosis;
        private DataGridViewTextBoxColumn dgvRepairJobID;
        private DataGridViewTextBoxColumn dgvCustomer;
        private DataGridViewTextBoxColumn dgvDevice;
        private DataGridViewTextBoxColumn dgvAssignedTechnician;
        private DataGridViewTextBoxColumn dgvDateReceived;
        private DataGridViewTextBoxColumn dgvRepairStatus;
        private ComboBox cboDeviceType;
        private ComboBox cboAssignedTechnician;
        private ComboBox cboDevice;
        private DateTimePicker dtpDateReceived;
        private Panel pnlRepairJobDetails;
        private Label lblJobStatus;
        private ComboBox cboRepairStatus;
        private Button btnUpdateStatus;
        private Button btnExit;
    }
}
