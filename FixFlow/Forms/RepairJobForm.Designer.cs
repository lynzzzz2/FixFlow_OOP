using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class RepairJobForm
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            toolTip1 = new ToolTip(components);
            btnCreate = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            btnUpdateStatus = new Button();
            btnSaveDetails = new Button();
            pnlSidebar = new Panel();
            lblFixFlow = new Label();
            lblSidebarSubtitle = new Label();
            lblSidebarMenu = new Label();
            btnDashboard = new Button();
            btnCustomers = new Button();
            btnDevices = new Button();
            btnRepairJobs = new Button();
            btnPayments = new Button();
            btnHistory = new Button();
            btnExit = new Button();
            pnlRepairJobTitle = new Panel();
            lblRepairJobTL = new Label();
            lblPageSubtitle = new Label();
            pnlTitleLine = new Panel();
            pnlContent = new Panel();
            tlpRoot = new TableLayoutPanel();
            tlpTwoCardsJobs = new TableLayoutPanel();
            cardJobDetails = new CardPanel();
            lblJobDetailsTitle = new Label();
            lblJobDetailsSubtitle = new Label();
            tlpStackJobDetails = new TableLayoutPanel();
            tlpFieldsJob = new TableLayoutPanel();
            tlpCellDeviceType = new TableLayoutPanel();
            lblDevice = new Label();
            cboDeviceType = new ComboBox();
            lblHintDeviceType = new Label();
            tlpCellDevice = new TableLayoutPanel();
            lblRepairStatus = new Label();
            cboDevice = new ComboBox();
            tlpCellAssignedTechnician = new TableLayoutPanel();
            lblAssignedTechnician = new Label();
            cboAssignedTechnician = new ComboBox();
            tlpCellDateReceived = new TableLayoutPanel();
            lblDateReceived = new Label();
            dtpDateReceived = new DateTimePicker();
            tlpCellReportedProblem = new TableLayoutPanel();
            lblReportedProblem = new Label();
            txtReportedProblem = new TextBox();
            flpButtonsJob = new FlowLayoutPanel();
            cardDiagnosisStatus = new CardPanel();
            lblDiagnosisStatusTitle = new Label();
            lblDiagnosisStatusSubtitle = new Label();
            tlpStackDiagnosisStatus = new TableLayoutPanel();
            tlpFieldsDetail = new TableLayoutPanel();
            tlpCellRepairID = new TableLayoutPanel();
            lblRepairID = new Label();
            txtRepairID = new TextBox();
            lblHintRepairID = new Label();
            tlpCellStatus = new TableLayoutPanel();
            lblJobStatus = new Label();
            tlpStatusRow = new TableLayoutPanel();
            cboRepairStatus = new ComboBox();
            tlpCellDiagnosis = new TableLayoutPanel();
            lblDiagnosis = new Label();
            txtDiagnosis = new TextBox();
            tlpCellRepairNotes = new TableLayoutPanel();
            lblRepairNotes = new Label();
            txtRepairNotes = new TextBox();
            flpButtonsDetail = new FlowLayoutPanel();
            cardRepairJobs = new CardPanel();
            lblRepairJobsTitle = new Label();
            lblRepairJobsSubtitle = new Label();
            dgvRepairJobs = new DataGridView();
            dgvRepairJobID = new DataGridViewTextBoxColumn();
            dgvCustomer = new DataGridViewTextBoxColumn();
            dgvDevice = new DataGridViewTextBoxColumn();
            dgvAssignedTechnician = new DataGridViewTextBoxColumn();
            dgvDateReceived = new DataGridViewTextBoxColumn();
            dgvRepairStatus = new DataGridViewTextBoxColumn();
            pnlSidebar.SuspendLayout();
            pnlRepairJobTitle.SuspendLayout();
            pnlContent.SuspendLayout();
            tlpRoot.SuspendLayout();
            tlpTwoCardsJobs.SuspendLayout();
            cardJobDetails.SuspendLayout();
            tlpStackJobDetails.SuspendLayout();
            tlpFieldsJob.SuspendLayout();
            tlpCellDeviceType.SuspendLayout();
            tlpCellDevice.SuspendLayout();
            tlpCellAssignedTechnician.SuspendLayout();
            tlpCellDateReceived.SuspendLayout();
            tlpCellReportedProblem.SuspendLayout();
            flpButtonsJob.SuspendLayout();
            cardDiagnosisStatus.SuspendLayout();
            tlpStackDiagnosisStatus.SuspendLayout();
            tlpFieldsDetail.SuspendLayout();
            tlpCellRepairID.SuspendLayout();
            tlpCellStatus.SuspendLayout();
            tlpStatusRow.SuspendLayout();
            tlpCellDiagnosis.SuspendLayout();
            tlpCellRepairNotes.SuspendLayout();
            flpButtonsDetail.SuspendLayout();
            cardRepairJobs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRepairJobs).BeginInit();
            SuspendLayout();
            // 
            // toolTip1
            // 
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 400;
            toolTip1.ReshowDelay = 200;
            // 
            // btnCreate
            // 
            btnCreate.AutoSize = true;
            btnCreate.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCreate.BackColor = Color.FromArgb(37, 99, 235);
            btnCreate.Cursor = Cursors.Hand;
            btnCreate.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            btnCreate.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnCreate.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(0, 0);
            btnCreate.Margin = new Padding(0, 0, 10, 0);
            btnCreate.MinimumSize = new Size(100, 38);
            btnCreate.Name = "btnCreate";
            btnCreate.Padding = new Padding(12, 4, 12, 4);
            btnCreate.Size = new Size(100, 43);
            btnCreate.TabIndex = 0;
            btnCreate.Text = "Create";
            btnCreate.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnCreate, "Create a NEW repair job from the boxes above");
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.AutoSize = true;
            btnUpdate.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnUpdate.BackColor = Color.White;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnUpdate.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.FromArgb(51, 65, 85);
            btnUpdate.Location = new Point(110, 0);
            btnUpdate.Margin = new Padding(0, 0, 10, 0);
            btnUpdate.MinimumSize = new Size(100, 38);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Padding = new Padding(12, 4, 12, 4);
            btnUpdate.Size = new Size(102, 43);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update";
            btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnUpdate, "Save changes to the job selected in the table");
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnClear
            // 
            btnClear.AutoSize = true;
            btnClear.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnClear.BackColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClear.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.FromArgb(51, 65, 85);
            btnClear.Location = new Point(0, 43);
            btnClear.Margin = new Padding(0, 0, 10, 0);
            btnClear.MinimumSize = new Size(100, 38);
            btnClear.Name = "btnClear";
            btnClear.Padding = new Padding(12, 4, 12, 4);
            btnClear.Size = new Size(100, 43);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear";
            btnClear.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnClear, "Empty all the boxes to start over");
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.AutoSize = true;
            btnUpdateStatus.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnUpdateStatus.BackColor = Color.FromArgb(37, 99, 235);
            btnUpdateStatus.Cursor = Cursors.Hand;
            btnUpdateStatus.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            btnUpdateStatus.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnUpdateStatus.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnUpdateStatus.FlatStyle = FlatStyle.Flat;
            btnUpdateStatus.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdateStatus.ForeColor = Color.White;
            btnUpdateStatus.Location = new Point(-11, 0);
            btnUpdateStatus.Margin = new Padding(0);
            btnUpdateStatus.MinimumSize = new Size(100, 38);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Padding = new Padding(12, 4, 12, 4);
            btnUpdateStatus.Size = new Size(154, 43);
            btnUpdateStatus.TabIndex = 1;
            btnUpdateStatus.Text = "Update Status";
            btnUpdateStatus.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnUpdateStatus, "Move the selected job to the status shown on the left");
            btnUpdateStatus.UseVisualStyleBackColor = false;
            btnUpdateStatus.Click += btnUpdateStatus_Click;
            // 
            // btnSaveDetails
            // 
            btnSaveDetails.AutoSize = true;
            btnSaveDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSaveDetails.BackColor = Color.FromArgb(37, 99, 235);
            btnSaveDetails.Cursor = Cursors.Hand;
            btnSaveDetails.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            btnSaveDetails.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnSaveDetails.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnSaveDetails.FlatStyle = FlatStyle.Flat;
            btnSaveDetails.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveDetails.ForeColor = Color.White;
            btnSaveDetails.Location = new Point(0, 0);
            btnSaveDetails.Margin = new Padding(0, 0, 10, 0);
            btnSaveDetails.MinimumSize = new Size(100, 38);
            btnSaveDetails.Name = "btnSaveDetails";
            btnSaveDetails.Padding = new Padding(12, 4, 12, 4);
            btnSaveDetails.Size = new Size(100, 43);
            btnSaveDetails.TabIndex = 0;
            btnSaveDetails.Text = "Save";
            btnSaveDetails.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnSaveDetails, "Save the diagnosis and repair notes for the selected job");
            btnSaveDetails.UseVisualStyleBackColor = false;
            btnSaveDetails.Click += btnSaveDetails_Click;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebar.Controls.Add(lblFixFlow);
            pnlSidebar.Controls.Add(lblSidebarSubtitle);
            pnlSidebar.Controls.Add(lblSidebarMenu);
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
            pnlSidebar.Padding = new Padding(12, 0, 12, 20);
            pnlSidebar.Size = new Size(236, 591);
            pnlSidebar.TabIndex = 2;
            pnlSidebar.Paint += pnlSidebar_Paint;
            // 
            // lblFixFlow
            // 
            lblFixFlow.AutoSize = true;
            lblFixFlow.BackColor = Color.Transparent;
            lblFixFlow.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFixFlow.ForeColor = Color.White;
            lblFixFlow.Location = new Point(22, 20);
            lblFixFlow.Name = "lblFixFlow";
            lblFixFlow.Size = new Size(139, 47);
            lblFixFlow.TabIndex = 0;
            lblFixFlow.Text = "FixFlow";
            lblFixFlow.Click += lblFixFlow_Click;
            // 
            // lblSidebarSubtitle
            // 
            lblSidebarSubtitle.AutoSize = true;
            lblSidebarSubtitle.BackColor = Color.Transparent;
            lblSidebarSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSidebarSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSidebarSubtitle.Location = new Point(25, 62);
            lblSidebarSubtitle.Name = "lblSidebarSubtitle";
            lblSidebarSubtitle.Size = new Size(144, 20);
            lblSidebarSubtitle.TabIndex = 1;
            lblSidebarSubtitle.Text = "Repair Management";
            // 
            // lblSidebarMenu
            // 
            lblSidebarMenu.AutoSize = true;
            lblSidebarMenu.BackColor = Color.Transparent;
            lblSidebarMenu.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSidebarMenu.ForeColor = Color.FromArgb(148, 163, 184);
            lblSidebarMenu.Location = new Point(25, 100);
            lblSidebarMenu.Name = "lblSidebarMenu";
            lblSidebarMenu.Size = new Size(50, 19);
            lblSidebarMenu.TabIndex = 2;
            lblSidebarMenu.Text = "MENU";
            // 
            // btnDashboard
            // 
            btnDashboard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnDashboard.BackColor = Color.FromArgb(15, 23, 42);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 41, 59);
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.FromArgb(203, 213, 225);
            btnDashboard.Location = new Point(12, 122);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(14, 0, 0, 0);
            btnDashboard.Size = new Size(212, 44);
            btnDashboard.TabIndex = 3;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnCustomers.BackColor = Color.FromArgb(15, 23, 42);
            btnCustomers.Cursor = Cursors.Hand;
            btnCustomers.FlatAppearance.BorderSize = 0;
            btnCustomers.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 41, 59);
            btnCustomers.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCustomers.ForeColor = Color.FromArgb(203, 213, 225);
            btnCustomers.Location = new Point(12, 172);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Padding = new Padding(14, 0, 0, 0);
            btnCustomers.Size = new Size(212, 44);
            btnCustomers.TabIndex = 4;
            btnCustomers.Text = "Customers";
            btnCustomers.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomers.UseVisualStyleBackColor = false;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnDevices
            // 
            btnDevices.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnDevices.BackColor = Color.FromArgb(15, 23, 42);
            btnDevices.Cursor = Cursors.Hand;
            btnDevices.FlatAppearance.BorderSize = 0;
            btnDevices.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 41, 59);
            btnDevices.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnDevices.FlatStyle = FlatStyle.Flat;
            btnDevices.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDevices.ForeColor = Color.FromArgb(203, 213, 225);
            btnDevices.Location = new Point(12, 222);
            btnDevices.Name = "btnDevices";
            btnDevices.Padding = new Padding(14, 0, 0, 0);
            btnDevices.Size = new Size(212, 44);
            btnDevices.TabIndex = 5;
            btnDevices.Text = "Devices";
            btnDevices.TextAlign = ContentAlignment.MiddleLeft;
            btnDevices.UseVisualStyleBackColor = false;
            btnDevices.Click += btnDevices_Click;
            // 
            // btnRepairJobs
            // 
            btnRepairJobs.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnRepairJobs.BackColor = Color.FromArgb(37, 99, 235);
            btnRepairJobs.Cursor = Cursors.Hand;
            btnRepairJobs.FlatAppearance.BorderSize = 0;
            btnRepairJobs.FlatAppearance.MouseDownBackColor = Color.FromArgb(37, 99, 235);
            btnRepairJobs.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnRepairJobs.FlatStyle = FlatStyle.Flat;
            btnRepairJobs.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRepairJobs.ForeColor = Color.White;
            btnRepairJobs.Location = new Point(12, 272);
            btnRepairJobs.Name = "btnRepairJobs";
            btnRepairJobs.Padding = new Padding(14, 0, 0, 0);
            btnRepairJobs.Size = new Size(212, 44);
            btnRepairJobs.TabIndex = 6;
            btnRepairJobs.Text = "Repair Jobs";
            btnRepairJobs.TextAlign = ContentAlignment.MiddleLeft;
            btnRepairJobs.UseVisualStyleBackColor = false;
            btnRepairJobs.Click += btnRepairJobs_Click;
            // 
            // btnPayments
            // 
            btnPayments.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnPayments.BackColor = Color.FromArgb(15, 23, 42);
            btnPayments.Cursor = Cursors.Hand;
            btnPayments.FlatAppearance.BorderSize = 0;
            btnPayments.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 41, 59);
            btnPayments.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnPayments.FlatStyle = FlatStyle.Flat;
            btnPayments.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPayments.ForeColor = Color.FromArgb(203, 213, 225);
            btnPayments.Location = new Point(12, 322);
            btnPayments.Name = "btnPayments";
            btnPayments.Padding = new Padding(14, 0, 0, 0);
            btnPayments.Size = new Size(212, 44);
            btnPayments.TabIndex = 7;
            btnPayments.Text = "Payments";
            btnPayments.TextAlign = ContentAlignment.MiddleLeft;
            btnPayments.UseVisualStyleBackColor = false;
            btnPayments.Click += btnPayments_Click;
            // 
            // btnHistory
            // 
            btnHistory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnHistory.BackColor = Color.FromArgb(15, 23, 42);
            btnHistory.Cursor = Cursors.Hand;
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 41, 59);
            btnHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHistory.ForeColor = Color.FromArgb(203, 213, 225);
            btnHistory.Location = new Point(12, 372);
            btnHistory.Name = "btnHistory";
            btnHistory.Padding = new Padding(14, 0, 0, 0);
            btnHistory.Size = new Size(212, 44);
            btnHistory.TabIndex = 8;
            btnHistory.Text = "History";
            btnHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnHistory.UseVisualStyleBackColor = false;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(15, 23, 42);
            btnExit.Cursor = Cursors.Hand;
            btnExit.Dock = DockStyle.Bottom;
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(71, 85, 105);
            btnExit.FlatAppearance.MouseDownBackColor = Color.FromArgb(127, 29, 29);
            btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(127, 29, 29);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.FromArgb(252, 165, 165);
            btnExit.Location = new Point(12, 527);
            btnExit.Name = "btnExit";
            btnExit.Padding = new Padding(14, 0, 0, 0);
            btnExit.Size = new Size(212, 44);
            btnExit.TabIndex = 9;
            btnExit.Text = "Exit";
            btnExit.TextAlign = ContentAlignment.MiddleLeft;
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // pnlRepairJobTitle
            // 
            pnlRepairJobTitle.BackColor = Color.White;
            pnlRepairJobTitle.Controls.Add(lblRepairJobTL);
            pnlRepairJobTitle.Controls.Add(lblPageSubtitle);
            pnlRepairJobTitle.Controls.Add(pnlTitleLine);
            pnlRepairJobTitle.Dock = DockStyle.Top;
            pnlRepairJobTitle.Location = new Point(236, 0);
            pnlRepairJobTitle.Name = "pnlRepairJobTitle";
            pnlRepairJobTitle.Size = new Size(798, 84);
            pnlRepairJobTitle.TabIndex = 1;
            pnlRepairJobTitle.Paint += pnlRepairJobTitle_Paint;
            // 
            // lblRepairJobTL
            // 
            lblRepairJobTL.AutoSize = true;
            lblRepairJobTL.BackColor = Color.Transparent;
            lblRepairJobTL.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepairJobTL.ForeColor = Color.FromArgb(15, 23, 42);
            lblRepairJobTL.Location = new Point(28, 12);
            lblRepairJobTL.Name = "lblRepairJobTL";
            lblRepairJobTL.Size = new Size(353, 41);
            lblRepairJobTL.TabIndex = 0;
            lblRepairJobTL.Text = "Repair Job Management";
            lblRepairJobTL.Click += lblRepairJobTL_Click;
            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.BackColor = Color.Transparent;
            lblPageSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPageSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblPageSubtitle.Location = new Point(30, 50);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(618, 23);
            lblPageSubtitle.TabIndex = 1;
            lblPageSubtitle.Text = "Create a repair job for a device, then record the diagnosis and update its status.";
            // 
            // pnlTitleLine
            // 
            pnlTitleLine.BackColor = Color.FromArgb(226, 232, 240);
            pnlTitleLine.Dock = DockStyle.Bottom;
            pnlTitleLine.Location = new Point(0, 83);
            pnlTitleLine.Name = "pnlTitleLine";
            pnlTitleLine.Size = new Size(798, 1);
            pnlTitleLine.TabIndex = 2;
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.AutoScrollMinSize = new Size(760, 600);
            pnlContent.BackColor = Color.FromArgb(241, 245, 249);
            pnlContent.Controls.Add(tlpRoot);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(236, 84);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(798, 507);
            pnlContent.TabIndex = 0;
            // 
            // tlpRoot
            // 
            tlpRoot.BackColor = Color.FromArgb(241, 245, 249);
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(tlpTwoCardsJobs, 0, 0);
            tlpRoot.Controls.Add(cardRepairJobs, 0, 1);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.Padding = new Padding(24, 20, 24, 8);
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle());
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(777, 600);
            tlpRoot.TabIndex = 0;
            // 
            // tlpTwoCardsJobs
            // 
            tlpTwoCardsJobs.AutoSize = true;
            tlpTwoCardsJobs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpTwoCardsJobs.BackColor = Color.Transparent;
            tlpTwoCardsJobs.ColumnCount = 2;
            tlpTwoCardsJobs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTwoCardsJobs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTwoCardsJobs.Controls.Add(cardJobDetails, 0, 0);
            tlpTwoCardsJobs.Controls.Add(cardDiagnosisStatus, 1, 0);
            tlpTwoCardsJobs.Dock = DockStyle.Fill;
            tlpTwoCardsJobs.Location = new Point(24, 20);
            tlpTwoCardsJobs.Margin = new Padding(0);
            tlpTwoCardsJobs.Name = "tlpTwoCardsJobs";
            tlpTwoCardsJobs.RowCount = 1;
            tlpTwoCardsJobs.RowStyles.Add(new RowStyle());
            tlpTwoCardsJobs.Size = new Size(729, 535);
            tlpTwoCardsJobs.TabIndex = 0;
            // 
            // cardJobDetails
            // 
            cardJobDetails.AutoSize = true;
            cardJobDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardJobDetails.BackColor = Color.Transparent;
            cardJobDetails.ColumnCount = 1;
            cardJobDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardJobDetails.Controls.Add(lblJobDetailsTitle, 0, 0);
            cardJobDetails.Controls.Add(lblJobDetailsSubtitle, 0, 1);
            cardJobDetails.Controls.Add(tlpStackJobDetails, 0, 2);
            cardJobDetails.Dock = DockStyle.Fill;
            cardJobDetails.Location = new Point(0, 0);
            cardJobDetails.Margin = new Padding(0, 0, 8, 16);
            cardJobDetails.Name = "cardJobDetails";
            cardJobDetails.Padding = new Padding(20, 16, 20, 16);
            cardJobDetails.RowCount = 3;
            cardJobDetails.RowStyles.Add(new RowStyle());
            cardJobDetails.RowStyles.Add(new RowStyle());
            cardJobDetails.RowStyles.Add(new RowStyle());
            cardJobDetails.Size = new Size(356, 519);
            cardJobDetails.TabIndex = 0;
            // 
            // lblJobDetailsTitle
            // 
            lblJobDetailsTitle.Anchor = AnchorStyles.Left;
            lblJobDetailsTitle.AutoSize = true;
            lblJobDetailsTitle.BackColor = Color.Transparent;
            lblJobDetailsTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJobDetailsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblJobDetailsTitle.Location = new Point(20, 16);
            lblJobDetailsTitle.Margin = new Padding(0, 0, 0, 2);
            lblJobDetailsTitle.Name = "lblJobDetailsTitle";
            lblJobDetailsTitle.Size = new Size(134, 30);
            lblJobDetailsTitle.TabIndex = 0;
            lblJobDetailsTitle.Text = "1. Job details";
            // 
            // lblJobDetailsSubtitle
            // 
            lblJobDetailsSubtitle.Anchor = AnchorStyles.Left;
            lblJobDetailsSubtitle.AutoSize = true;
            lblJobDetailsSubtitle.BackColor = Color.Transparent;
            lblJobDetailsSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJobDetailsSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblJobDetailsSubtitle.Location = new Point(20, 48);
            lblJobDetailsSubtitle.Margin = new Padding(0, 0, 0, 14);
            lblJobDetailsSubtitle.Name = "lblJobDetailsSubtitle";
            lblJobDetailsSubtitle.Size = new Size(296, 42);
            lblJobDetailsSubtitle.TabIndex = 1;
            lblJobDetailsSubtitle.Text = "Pick the device and technician to create a job.";
            // 
            // tlpStackJobDetails
            // 
            tlpStackJobDetails.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpStackJobDetails.AutoSize = true;
            tlpStackJobDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpStackJobDetails.BackColor = Color.Transparent;
            tlpStackJobDetails.ColumnCount = 1;
            tlpStackJobDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStackJobDetails.Controls.Add(tlpFieldsJob, 0, 0);
            tlpStackJobDetails.Controls.Add(flpButtonsJob, 0, 1);
            tlpStackJobDetails.Location = new Point(20, 104);
            tlpStackJobDetails.Margin = new Padding(0);
            tlpStackJobDetails.Name = "tlpStackJobDetails";
            tlpStackJobDetails.RowCount = 2;
            tlpStackJobDetails.RowStyles.Add(new RowStyle());
            tlpStackJobDetails.RowStyles.Add(new RowStyle());
            tlpStackJobDetails.Size = new Size(316, 399);
            tlpStackJobDetails.TabIndex = 2;
            // 
            // tlpFieldsJob
            // 
            tlpFieldsJob.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpFieldsJob.AutoSize = true;
            tlpFieldsJob.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFieldsJob.BackColor = Color.Transparent;
            tlpFieldsJob.ColumnCount = 2;
            tlpFieldsJob.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFieldsJob.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFieldsJob.Controls.Add(tlpCellDeviceType, 0, 0);
            tlpFieldsJob.Controls.Add(tlpCellDevice, 1, 0);
            tlpFieldsJob.Controls.Add(tlpCellAssignedTechnician, 0, 1);
            tlpFieldsJob.Controls.Add(tlpCellDateReceived, 1, 1);
            tlpFieldsJob.Controls.Add(tlpCellReportedProblem, 0, 2);
            tlpFieldsJob.Location = new Point(0, 0);
            tlpFieldsJob.Margin = new Padding(0);
            tlpFieldsJob.Name = "tlpFieldsJob";
            tlpFieldsJob.RowCount = 3;
            tlpFieldsJob.RowStyles.Add(new RowStyle());
            tlpFieldsJob.RowStyles.Add(new RowStyle());
            tlpFieldsJob.RowStyles.Add(new RowStyle());
            tlpFieldsJob.Size = new Size(316, 309);
            tlpFieldsJob.TabIndex = 0;
            // 
            // tlpCellDeviceType
            // 
            tlpCellDeviceType.AutoSize = true;
            tlpCellDeviceType.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellDeviceType.BackColor = Color.Transparent;
            tlpCellDeviceType.ColumnCount = 1;
            tlpCellDeviceType.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellDeviceType.Controls.Add(lblDevice, 0, 0);
            tlpCellDeviceType.Controls.Add(cboDeviceType, 0, 1);
            tlpCellDeviceType.Controls.Add(lblHintDeviceType, 0, 2);
            tlpCellDeviceType.Dock = DockStyle.Fill;
            tlpCellDeviceType.Location = new Point(0, 0);
            tlpCellDeviceType.Margin = new Padding(0, 0, 16, 12);
            tlpCellDeviceType.Name = "tlpCellDeviceType";
            tlpCellDeviceType.RowCount = 3;
            tlpCellDeviceType.RowStyles.Add(new RowStyle());
            tlpCellDeviceType.RowStyles.Add(new RowStyle());
            tlpCellDeviceType.RowStyles.Add(new RowStyle());
            tlpCellDeviceType.Size = new Size(142, 99);
            tlpCellDeviceType.TabIndex = 0;
            // 
            // lblDevice
            // 
            lblDevice.Anchor = AnchorStyles.Left;
            lblDevice.AutoSize = true;
            lblDevice.BackColor = Color.Transparent;
            lblDevice.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDevice.ForeColor = Color.FromArgb(51, 65, 85);
            lblDevice.Location = new Point(0, 0);
            lblDevice.Margin = new Padding(0, 0, 0, 4);
            lblDevice.Name = "lblDevice";
            lblDevice.Size = new Size(98, 21);
            lblDevice.TabIndex = 0;
            lblDevice.Text = "Device Type";
            lblDevice.Click += lblDevice_Click;
            // 
            // cboDeviceType
            // 
            cboDeviceType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboDeviceType.DropDownWidth = 380;
            cboDeviceType.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboDeviceType.FormattingEnabled = true;
            cboDeviceType.Location = new Point(0, 25);
            cboDeviceType.Margin = new Padding(0);
            cboDeviceType.Name = "cboDeviceType";
            cboDeviceType.Size = new Size(142, 31);
            cboDeviceType.TabIndex = 1;
            cboDeviceType.SelectedIndexChanged += cboDeviceType_SelectedIndexChanged;
            // 
            // lblHintDeviceType
            // 
            lblHintDeviceType.Anchor = AnchorStyles.Left;
            lblHintDeviceType.AutoSize = true;
            lblHintDeviceType.BackColor = Color.Transparent;
            lblHintDeviceType.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHintDeviceType.ForeColor = Color.FromArgb(100, 116, 139);
            lblHintDeviceType.Location = new Point(0, 59);
            lblHintDeviceType.Margin = new Padding(0, 3, 0, 0);
            lblHintDeviceType.Name = "lblHintDeviceType";
            lblHintDeviceType.Size = new Size(124, 40);
            lblHintDeviceType.TabIndex = 2;
            lblHintDeviceType.Text = "Filters the device list";
            // 
            // tlpCellDevice
            // 
            tlpCellDevice.AutoSize = true;
            tlpCellDevice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellDevice.BackColor = Color.Transparent;
            tlpCellDevice.ColumnCount = 1;
            tlpCellDevice.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellDevice.Controls.Add(lblRepairStatus, 0, 0);
            tlpCellDevice.Controls.Add(cboDevice, 0, 1);
            tlpCellDevice.Dock = DockStyle.Fill;
            tlpCellDevice.Location = new Point(158, 0);
            tlpCellDevice.Margin = new Padding(0, 0, 16, 12);
            tlpCellDevice.Name = "tlpCellDevice";
            tlpCellDevice.RowCount = 2;
            tlpCellDevice.RowStyles.Add(new RowStyle());
            tlpCellDevice.RowStyles.Add(new RowStyle());
            tlpCellDevice.Size = new Size(142, 99);
            tlpCellDevice.TabIndex = 1;
            // 
            // lblRepairStatus
            // 
            lblRepairStatus.Anchor = AnchorStyles.Left;
            lblRepairStatus.AutoSize = true;
            lblRepairStatus.BackColor = Color.Transparent;
            lblRepairStatus.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepairStatus.ForeColor = Color.FromArgb(51, 65, 85);
            lblRepairStatus.Location = new Point(0, 0);
            lblRepairStatus.Margin = new Padding(0, 0, 0, 4);
            lblRepairStatus.Name = "lblRepairStatus";
            lblRepairStatus.Size = new Size(70, 21);
            lblRepairStatus.TabIndex = 0;
            lblRepairStatus.Text = "Device *";
            lblRepairStatus.Click += lblRepairStatus_Click;
            // 
            // cboDevice
            // 
            cboDevice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboDevice.DropDownWidth = 380;
            cboDevice.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboDevice.FormattingEnabled = true;
            cboDevice.Location = new Point(0, 46);
            cboDevice.Margin = new Padding(0);
            cboDevice.Name = "cboDevice";
            cboDevice.Size = new Size(142, 31);
            cboDevice.TabIndex = 1;
            cboDevice.SelectedIndexChanged += cboDevice_SelectedIndexChanged;
            // 
            // tlpCellAssignedTechnician
            // 
            tlpCellAssignedTechnician.AutoSize = true;
            tlpCellAssignedTechnician.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellAssignedTechnician.BackColor = Color.Transparent;
            tlpCellAssignedTechnician.ColumnCount = 1;
            tlpCellAssignedTechnician.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellAssignedTechnician.Controls.Add(lblAssignedTechnician, 0, 0);
            tlpCellAssignedTechnician.Controls.Add(cboAssignedTechnician, 0, 1);
            tlpCellAssignedTechnician.Dock = DockStyle.Fill;
            tlpCellAssignedTechnician.Location = new Point(0, 111);
            tlpCellAssignedTechnician.Margin = new Padding(0, 0, 16, 12);
            tlpCellAssignedTechnician.Name = "tlpCellAssignedTechnician";
            tlpCellAssignedTechnician.RowCount = 2;
            tlpCellAssignedTechnician.RowStyles.Add(new RowStyle());
            tlpCellAssignedTechnician.RowStyles.Add(new RowStyle());
            tlpCellAssignedTechnician.Size = new Size(142, 77);
            tlpCellAssignedTechnician.TabIndex = 2;
            // 
            // lblAssignedTechnician
            // 
            lblAssignedTechnician.Anchor = AnchorStyles.Left;
            lblAssignedTechnician.AutoSize = true;
            lblAssignedTechnician.BackColor = Color.Transparent;
            lblAssignedTechnician.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAssignedTechnician.ForeColor = Color.FromArgb(51, 65, 85);
            lblAssignedTechnician.Location = new Point(0, 0);
            lblAssignedTechnician.Margin = new Padding(0, 0, 0, 4);
            lblAssignedTechnician.Name = "lblAssignedTechnician";
            lblAssignedTechnician.Size = new Size(96, 42);
            lblAssignedTechnician.TabIndex = 0;
            lblAssignedTechnician.Text = "Assigned Technician *";
            lblAssignedTechnician.Click += lblAssignedTechnician_Click;
            // 
            // cboAssignedTechnician
            // 
            cboAssignedTechnician.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboAssignedTechnician.DropDownWidth = 380;
            cboAssignedTechnician.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboAssignedTechnician.FormattingEnabled = true;
            cboAssignedTechnician.Location = new Point(0, 46);
            cboAssignedTechnician.Margin = new Padding(0);
            cboAssignedTechnician.Name = "cboAssignedTechnician";
            cboAssignedTechnician.Size = new Size(142, 31);
            cboAssignedTechnician.TabIndex = 1;
            cboAssignedTechnician.SelectedIndexChanged += cboAssignedTechnician_SelectedIndexChanged;
            // 
            // tlpCellDateReceived
            // 
            tlpCellDateReceived.AutoSize = true;
            tlpCellDateReceived.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellDateReceived.BackColor = Color.Transparent;
            tlpCellDateReceived.ColumnCount = 1;
            tlpCellDateReceived.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellDateReceived.Controls.Add(lblDateReceived, 0, 0);
            tlpCellDateReceived.Controls.Add(dtpDateReceived, 0, 1);
            tlpCellDateReceived.Dock = DockStyle.Fill;
            tlpCellDateReceived.Location = new Point(158, 111);
            tlpCellDateReceived.Margin = new Padding(0, 0, 16, 12);
            tlpCellDateReceived.Name = "tlpCellDateReceived";
            tlpCellDateReceived.RowCount = 2;
            tlpCellDateReceived.RowStyles.Add(new RowStyle());
            tlpCellDateReceived.RowStyles.Add(new RowStyle());
            tlpCellDateReceived.Size = new Size(142, 77);
            tlpCellDateReceived.TabIndex = 3;
            // 
            // lblDateReceived
            // 
            lblDateReceived.Anchor = AnchorStyles.Left;
            lblDateReceived.AutoSize = true;
            lblDateReceived.BackColor = Color.Transparent;
            lblDateReceived.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDateReceived.ForeColor = Color.FromArgb(51, 65, 85);
            lblDateReceived.Location = new Point(0, 0);
            lblDateReceived.Margin = new Padding(0, 0, 0, 4);
            lblDateReceived.Name = "lblDateReceived";
            lblDateReceived.Size = new Size(126, 21);
            lblDateReceived.TabIndex = 0;
            lblDateReceived.Text = "Date Received *";
            lblDateReceived.Click += lblDateReceived_Click;
            // 
            // dtpDateReceived
            // 
            dtpDateReceived.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpDateReceived.CustomFormat = "MMMM d, yyyy";
            dtpDateReceived.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDateReceived.Format = DateTimePickerFormat.Custom;
            dtpDateReceived.Location = new Point(0, 35);
            dtpDateReceived.Margin = new Padding(0);
            dtpDateReceived.Name = "dtpDateReceived";
            dtpDateReceived.Size = new Size(142, 31);
            dtpDateReceived.TabIndex = 1;
            dtpDateReceived.ValueChanged += dtpDateReceived_ValueChanged;
            // 
            // tlpCellReportedProblem
            // 
            tlpCellReportedProblem.AutoSize = true;
            tlpCellReportedProblem.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellReportedProblem.BackColor = Color.Transparent;
            tlpCellReportedProblem.ColumnCount = 1;
            tlpFieldsJob.SetColumnSpan(tlpCellReportedProblem, 2);
            tlpCellReportedProblem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellReportedProblem.Controls.Add(lblReportedProblem, 0, 0);
            tlpCellReportedProblem.Controls.Add(txtReportedProblem, 0, 1);
            tlpCellReportedProblem.Dock = DockStyle.Fill;
            tlpCellReportedProblem.Location = new Point(0, 200);
            tlpCellReportedProblem.Margin = new Padding(0, 0, 16, 12);
            tlpCellReportedProblem.Name = "tlpCellReportedProblem";
            tlpCellReportedProblem.RowCount = 2;
            tlpCellReportedProblem.RowStyles.Add(new RowStyle());
            tlpCellReportedProblem.RowStyles.Add(new RowStyle());
            tlpCellReportedProblem.Size = new Size(300, 97);
            tlpCellReportedProblem.TabIndex = 4;
            // 
            // lblReportedProblem
            // 
            lblReportedProblem.Anchor = AnchorStyles.Left;
            lblReportedProblem.AutoSize = true;
            lblReportedProblem.BackColor = Color.Transparent;
            lblReportedProblem.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReportedProblem.ForeColor = Color.FromArgb(51, 65, 85);
            lblReportedProblem.Location = new Point(0, 0);
            lblReportedProblem.Margin = new Padding(0, 0, 0, 4);
            lblReportedProblem.Name = "lblReportedProblem";
            lblReportedProblem.Size = new Size(146, 21);
            lblReportedProblem.TabIndex = 0;
            lblReportedProblem.Text = "Reported Problem";
            lblReportedProblem.Click += lblReportedProblem_Click;
            // 
            // txtReportedProblem
            // 
            txtReportedProblem.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtReportedProblem.BackColor = Color.White;
            txtReportedProblem.BorderStyle = BorderStyle.FixedSingle;
            txtReportedProblem.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtReportedProblem.ForeColor = Color.FromArgb(15, 23, 42);
            txtReportedProblem.Location = new Point(0, 25);
            txtReportedProblem.Margin = new Padding(0);
            txtReportedProblem.MinimumSize = new Size(0, 72);
            txtReportedProblem.Multiline = true;
            txtReportedProblem.Name = "txtReportedProblem";
            txtReportedProblem.PlaceholderText = "Describe what is wrong with the device";
            txtReportedProblem.ScrollBars = ScrollBars.Vertical;
            txtReportedProblem.Size = new Size(300, 72);
            txtReportedProblem.TabIndex = 1;
            txtReportedProblem.TextChanged += txtReportedProblem_TextChanged;
            // 
            // flpButtonsJob
            // 
            flpButtonsJob.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flpButtonsJob.AutoSize = true;
            flpButtonsJob.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpButtonsJob.BackColor = Color.Transparent;
            flpButtonsJob.Controls.Add(btnCreate);
            flpButtonsJob.Controls.Add(btnUpdate);
            flpButtonsJob.Controls.Add(btnClear);
            flpButtonsJob.Location = new Point(0, 313);
            flpButtonsJob.Margin = new Padding(0, 4, 0, 0);
            flpButtonsJob.Name = "flpButtonsJob";
            flpButtonsJob.Size = new Size(316, 86);
            flpButtonsJob.TabIndex = 1;
            // 
            // cardDiagnosisStatus
            // 
            cardDiagnosisStatus.AutoSize = true;
            cardDiagnosisStatus.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardDiagnosisStatus.BackColor = Color.Transparent;
            cardDiagnosisStatus.ColumnCount = 1;
            cardDiagnosisStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardDiagnosisStatus.Controls.Add(lblDiagnosisStatusTitle, 0, 0);
            cardDiagnosisStatus.Controls.Add(lblDiagnosisStatusSubtitle, 0, 1);
            cardDiagnosisStatus.Controls.Add(tlpStackDiagnosisStatus, 0, 2);
            cardDiagnosisStatus.Dock = DockStyle.Fill;
            cardDiagnosisStatus.Location = new Point(372, 0);
            cardDiagnosisStatus.Margin = new Padding(8, 0, 0, 16);
            cardDiagnosisStatus.Name = "cardDiagnosisStatus";
            cardDiagnosisStatus.Padding = new Padding(20, 16, 20, 16);
            cardDiagnosisStatus.RowCount = 3;
            cardDiagnosisStatus.RowStyles.Add(new RowStyle());
            cardDiagnosisStatus.RowStyles.Add(new RowStyle());
            cardDiagnosisStatus.RowStyles.Add(new RowStyle());
            cardDiagnosisStatus.Size = new Size(357, 519);
            cardDiagnosisStatus.TabIndex = 1;
            // 
            // lblDiagnosisStatusTitle
            // 
            lblDiagnosisStatusTitle.Anchor = AnchorStyles.Left;
            lblDiagnosisStatusTitle.AutoSize = true;
            lblDiagnosisStatusTitle.BackColor = Color.Transparent;
            lblDiagnosisStatusTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDiagnosisStatusTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblDiagnosisStatusTitle.Location = new Point(20, 16);
            lblDiagnosisStatusTitle.Margin = new Padding(0, 0, 0, 2);
            lblDiagnosisStatusTitle.Name = "lblDiagnosisStatusTitle";
            lblDiagnosisStatusTitle.Size = new Size(233, 30);
            lblDiagnosisStatusTitle.TabIndex = 0;
            lblDiagnosisStatusTitle.Text = "2. Diagnosis and status";
            // 
            // lblDiagnosisStatusSubtitle
            // 
            lblDiagnosisStatusSubtitle.Anchor = AnchorStyles.Left;
            lblDiagnosisStatusSubtitle.AutoSize = true;
            lblDiagnosisStatusSubtitle.BackColor = Color.Transparent;
            lblDiagnosisStatusSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDiagnosisStatusSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblDiagnosisStatusSubtitle.Location = new Point(20, 48);
            lblDiagnosisStatusSubtitle.Margin = new Padding(0, 0, 0, 14);
            lblDiagnosisStatusSubtitle.Name = "lblDiagnosisStatusSubtitle";
            lblDiagnosisStatusSubtitle.Size = new Size(204, 21);
            lblDiagnosisStatusSubtitle.TabIndex = 1;
            lblDiagnosisStatusSubtitle.Text = "Select a job in the table first.";
            // 
            // tlpStackDiagnosisStatus
            // 
            tlpStackDiagnosisStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpStackDiagnosisStatus.AutoSize = true;
            tlpStackDiagnosisStatus.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpStackDiagnosisStatus.BackColor = Color.Transparent;
            tlpStackDiagnosisStatus.ColumnCount = 1;
            tlpStackDiagnosisStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStackDiagnosisStatus.Controls.Add(tlpFieldsDetail, 0, 0);
            tlpStackDiagnosisStatus.Controls.Add(flpButtonsDetail, 0, 1);
            tlpStackDiagnosisStatus.Location = new Point(20, 159);
            tlpStackDiagnosisStatus.Margin = new Padding(0);
            tlpStackDiagnosisStatus.Name = "tlpStackDiagnosisStatus";
            tlpStackDiagnosisStatus.RowCount = 2;
            tlpStackDiagnosisStatus.RowStyles.Add(new RowStyle());
            tlpStackDiagnosisStatus.RowStyles.Add(new RowStyle());
            tlpStackDiagnosisStatus.Size = new Size(317, 267);
            tlpStackDiagnosisStatus.TabIndex = 2;
            // 
            // tlpFieldsDetail
            // 
            tlpFieldsDetail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpFieldsDetail.AutoSize = true;
            tlpFieldsDetail.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFieldsDetail.BackColor = Color.Transparent;
            tlpFieldsDetail.ColumnCount = 2;
            tlpFieldsDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFieldsDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFieldsDetail.Controls.Add(tlpCellRepairID, 0, 0);
            tlpFieldsDetail.Controls.Add(tlpCellStatus, 1, 0);
            tlpFieldsDetail.Controls.Add(tlpCellDiagnosis, 0, 1);
            tlpFieldsDetail.Controls.Add(tlpCellRepairNotes, 1, 1);
            tlpFieldsDetail.Location = new Point(0, 0);
            tlpFieldsDetail.Margin = new Padding(0);
            tlpFieldsDetail.Name = "tlpFieldsDetail";
            tlpFieldsDetail.RowCount = 2;
            tlpFieldsDetail.RowStyles.Add(new RowStyle());
            tlpFieldsDetail.RowStyles.Add(new RowStyle());
            tlpFieldsDetail.Size = new Size(317, 220);
            tlpFieldsDetail.TabIndex = 0;
            // 
            // tlpCellRepairID
            // 
            tlpCellRepairID.AutoSize = true;
            tlpCellRepairID.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellRepairID.BackColor = Color.Transparent;
            tlpCellRepairID.ColumnCount = 1;
            tlpCellRepairID.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellRepairID.Controls.Add(lblRepairID, 0, 0);
            tlpCellRepairID.Controls.Add(txtRepairID, 0, 1);
            tlpCellRepairID.Controls.Add(lblHintRepairID, 0, 2);
            tlpCellRepairID.Dock = DockStyle.Fill;
            tlpCellRepairID.Location = new Point(0, 0);
            tlpCellRepairID.Margin = new Padding(0, 0, 16, 12);
            tlpCellRepairID.Name = "tlpCellRepairID";
            tlpCellRepairID.RowCount = 3;
            tlpCellRepairID.RowStyles.Add(new RowStyle());
            tlpCellRepairID.RowStyles.Add(new RowStyle());
            tlpCellRepairID.RowStyles.Add(new RowStyle());
            tlpCellRepairID.Size = new Size(142, 99);
            tlpCellRepairID.TabIndex = 0;
            // 
            // lblRepairID
            // 
            lblRepairID.Anchor = AnchorStyles.Left;
            lblRepairID.AutoSize = true;
            lblRepairID.BackColor = Color.Transparent;
            lblRepairID.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepairID.ForeColor = Color.FromArgb(51, 65, 85);
            lblRepairID.Location = new Point(0, 0);
            lblRepairID.Margin = new Padding(0, 0, 0, 4);
            lblRepairID.Name = "lblRepairID";
            lblRepairID.Size = new Size(77, 21);
            lblRepairID.TabIndex = 0;
            lblRepairID.Text = "Repair ID";
            lblRepairID.Click += lblRepairID_Click;
            // 
            // txtRepairID
            // 
            txtRepairID.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtRepairID.BackColor = Color.White;
            txtRepairID.BorderStyle = BorderStyle.FixedSingle;
            txtRepairID.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRepairID.ForeColor = Color.FromArgb(15, 23, 42);
            txtRepairID.Location = new Point(0, 25);
            txtRepairID.Margin = new Padding(0);
            txtRepairID.Name = "txtRepairID";
            txtRepairID.ReadOnly = true;
            txtRepairID.Size = new Size(142, 31);
            txtRepairID.TabIndex = 1;
            txtRepairID.TabStop = false;
            txtRepairID.TextChanged += txtRepairID_TextChanged;
            // 
            // lblHintRepairID
            // 
            lblHintRepairID.Anchor = AnchorStyles.Left;
            lblHintRepairID.AutoSize = true;
            lblHintRepairID.BackColor = Color.Transparent;
            lblHintRepairID.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHintRepairID.ForeColor = Color.FromArgb(100, 116, 139);
            lblHintRepairID.Location = new Point(0, 59);
            lblHintRepairID.Margin = new Padding(0, 3, 0, 0);
            lblHintRepairID.Name = "lblHintRepairID";
            lblHintRepairID.Size = new Size(96, 40);
            lblHintRepairID.TabIndex = 2;
            lblHintRepairID.Text = "Selected job (automatic)";
            // 
            // tlpCellStatus
            // 
            tlpCellStatus.AutoSize = true;
            tlpCellStatus.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellStatus.BackColor = Color.Transparent;
            tlpCellStatus.ColumnCount = 1;
            tlpCellStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellStatus.Controls.Add(lblJobStatus, 0, 0);
            tlpCellStatus.Controls.Add(tlpStatusRow, 0, 1);
            tlpCellStatus.Dock = DockStyle.Fill;
            tlpCellStatus.Location = new Point(158, 0);
            tlpCellStatus.Margin = new Padding(0, 0, 16, 12);
            tlpCellStatus.Name = "tlpCellStatus";
            tlpCellStatus.RowCount = 2;
            tlpCellStatus.RowStyles.Add(new RowStyle());
            tlpCellStatus.RowStyles.Add(new RowStyle());
            tlpCellStatus.Size = new Size(143, 99);
            tlpCellStatus.TabIndex = 1;
            // 
            // lblJobStatus
            // 
            lblJobStatus.Anchor = AnchorStyles.Left;
            lblJobStatus.AutoSize = true;
            lblJobStatus.BackColor = Color.Transparent;
            lblJobStatus.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJobStatus.ForeColor = Color.FromArgb(51, 65, 85);
            lblJobStatus.Location = new Point(0, 0);
            lblJobStatus.Margin = new Padding(0, 0, 0, 4);
            lblJobStatus.Name = "lblJobStatus";
            lblJobStatus.Size = new Size(106, 21);
            lblJobStatus.TabIndex = 0;
            lblJobStatus.Text = "Repair Status";
            // 
            // tlpStatusRow
            // 
            tlpStatusRow.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpStatusRow.AutoSize = true;
            tlpStatusRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpStatusRow.BackColor = Color.Transparent;
            tlpStatusRow.ColumnCount = 2;
            tlpStatusRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStatusRow.ColumnStyles.Add(new ColumnStyle());
            tlpStatusRow.Controls.Add(cboRepairStatus, 0, 0);
            tlpStatusRow.Controls.Add(btnUpdateStatus, 1, 0);
            tlpStatusRow.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tlpStatusRow.Location = new Point(0, 40);
            tlpStatusRow.Margin = new Padding(0);
            tlpStatusRow.Name = "tlpStatusRow";
            tlpStatusRow.RowCount = 1;
            tlpStatusRow.RowStyles.Add(new RowStyle());
            tlpStatusRow.Size = new Size(143, 43);
            tlpStatusRow.TabIndex = 1;
            // 
            // cboRepairStatus
            // 
            cboRepairStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboRepairStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRepairStatus.DropDownWidth = 380;
            cboRepairStatus.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRepairStatus.FormattingEnabled = true;
            cboRepairStatus.Location = new Point(0, 6);
            cboRepairStatus.Margin = new Padding(0, 0, 8, 0);
            cboRepairStatus.Name = "cboRepairStatus";
            cboRepairStatus.Size = new Size(1, 31);
            cboRepairStatus.TabIndex = 0;
            // 
            // tlpCellDiagnosis
            // 
            tlpCellDiagnosis.AutoSize = true;
            tlpCellDiagnosis.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellDiagnosis.BackColor = Color.Transparent;
            tlpCellDiagnosis.ColumnCount = 1;
            tlpCellDiagnosis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellDiagnosis.Controls.Add(lblDiagnosis, 0, 0);
            tlpCellDiagnosis.Controls.Add(txtDiagnosis, 0, 1);
            tlpCellDiagnosis.Dock = DockStyle.Fill;
            tlpCellDiagnosis.Location = new Point(0, 111);
            tlpCellDiagnosis.Margin = new Padding(0, 0, 16, 12);
            tlpCellDiagnosis.Name = "tlpCellDiagnosis";
            tlpCellDiagnosis.RowCount = 2;
            tlpCellDiagnosis.RowStyles.Add(new RowStyle());
            tlpCellDiagnosis.RowStyles.Add(new RowStyle());
            tlpCellDiagnosis.Size = new Size(142, 97);
            tlpCellDiagnosis.TabIndex = 2;
            // 
            // lblDiagnosis
            // 
            lblDiagnosis.Anchor = AnchorStyles.Left;
            lblDiagnosis.AutoSize = true;
            lblDiagnosis.BackColor = Color.Transparent;
            lblDiagnosis.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDiagnosis.ForeColor = Color.FromArgb(51, 65, 85);
            lblDiagnosis.Location = new Point(0, 0);
            lblDiagnosis.Margin = new Padding(0, 0, 0, 4);
            lblDiagnosis.Name = "lblDiagnosis";
            lblDiagnosis.Size = new Size(80, 21);
            lblDiagnosis.TabIndex = 0;
            lblDiagnosis.Text = "Diagnosis";
            lblDiagnosis.Click += lblDiagnosis_Click;
            // 
            // txtDiagnosis
            // 
            txtDiagnosis.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDiagnosis.BackColor = Color.White;
            txtDiagnosis.BorderStyle = BorderStyle.FixedSingle;
            txtDiagnosis.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDiagnosis.ForeColor = Color.FromArgb(15, 23, 42);
            txtDiagnosis.Location = new Point(0, 25);
            txtDiagnosis.Margin = new Padding(0);
            txtDiagnosis.MinimumSize = new Size(0, 72);
            txtDiagnosis.Multiline = true;
            txtDiagnosis.Name = "txtDiagnosis";
            txtDiagnosis.PlaceholderText = "What did you find?";
            txtDiagnosis.ScrollBars = ScrollBars.Vertical;
            txtDiagnosis.Size = new Size(142, 72);
            txtDiagnosis.TabIndex = 1;
            txtDiagnosis.TextChanged += txtDiagnosis_TextChanged;
            // 
            // tlpCellRepairNotes
            // 
            tlpCellRepairNotes.AutoSize = true;
            tlpCellRepairNotes.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellRepairNotes.BackColor = Color.Transparent;
            tlpCellRepairNotes.ColumnCount = 1;
            tlpCellRepairNotes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellRepairNotes.Controls.Add(lblRepairNotes, 0, 0);
            tlpCellRepairNotes.Controls.Add(txtRepairNotes, 0, 1);
            tlpCellRepairNotes.Dock = DockStyle.Fill;
            tlpCellRepairNotes.Location = new Point(158, 111);
            tlpCellRepairNotes.Margin = new Padding(0, 0, 16, 12);
            tlpCellRepairNotes.Name = "tlpCellRepairNotes";
            tlpCellRepairNotes.RowCount = 2;
            tlpCellRepairNotes.RowStyles.Add(new RowStyle());
            tlpCellRepairNotes.RowStyles.Add(new RowStyle());
            tlpCellRepairNotes.Size = new Size(143, 97);
            tlpCellRepairNotes.TabIndex = 3;
            // 
            // lblRepairNotes
            // 
            lblRepairNotes.Anchor = AnchorStyles.Left;
            lblRepairNotes.AutoSize = true;
            lblRepairNotes.BackColor = Color.Transparent;
            lblRepairNotes.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepairNotes.ForeColor = Color.FromArgb(51, 65, 85);
            lblRepairNotes.Location = new Point(0, 0);
            lblRepairNotes.Margin = new Padding(0, 0, 0, 4);
            lblRepairNotes.Name = "lblRepairNotes";
            lblRepairNotes.Size = new Size(105, 21);
            lblRepairNotes.TabIndex = 0;
            lblRepairNotes.Text = "Repair Notes";
            lblRepairNotes.Click += lblRepairNotes_Click;
            // 
            // txtRepairNotes
            // 
            txtRepairNotes.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtRepairNotes.BackColor = Color.White;
            txtRepairNotes.BorderStyle = BorderStyle.FixedSingle;
            txtRepairNotes.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRepairNotes.ForeColor = Color.FromArgb(15, 23, 42);
            txtRepairNotes.Location = new Point(0, 25);
            txtRepairNotes.Margin = new Padding(0);
            txtRepairNotes.MinimumSize = new Size(0, 72);
            txtRepairNotes.Multiline = true;
            txtRepairNotes.Name = "txtRepairNotes";
            txtRepairNotes.PlaceholderText = "What was done?";
            txtRepairNotes.ScrollBars = ScrollBars.Vertical;
            txtRepairNotes.Size = new Size(143, 72);
            txtRepairNotes.TabIndex = 1;
            txtRepairNotes.TextChanged += txtRepairNotes_TextChanged;
            // 
            // flpButtonsDetail
            // 
            flpButtonsDetail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flpButtonsDetail.AutoSize = true;
            flpButtonsDetail.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpButtonsDetail.BackColor = Color.Transparent;
            flpButtonsDetail.Controls.Add(btnSaveDetails);
            flpButtonsDetail.Location = new Point(0, 224);
            flpButtonsDetail.Margin = new Padding(0, 4, 0, 0);
            flpButtonsDetail.Name = "flpButtonsDetail";
            flpButtonsDetail.Size = new Size(317, 43);
            flpButtonsDetail.TabIndex = 1;
            // 
            // cardRepairJobs
            // 
            cardRepairJobs.BackColor = Color.Transparent;
            cardRepairJobs.ColumnCount = 1;
            cardRepairJobs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardRepairJobs.Controls.Add(lblRepairJobsTitle, 0, 0);
            cardRepairJobs.Controls.Add(lblRepairJobsSubtitle, 0, 1);
            cardRepairJobs.Controls.Add(dgvRepairJobs, 0, 2);
            cardRepairJobs.Dock = DockStyle.Fill;
            cardRepairJobs.Location = new Point(24, 555);
            cardRepairJobs.Margin = new Padding(0, 0, 0, 16);
            cardRepairJobs.MinimumSize = new Size(0, 260);
            cardRepairJobs.Name = "cardRepairJobs";
            cardRepairJobs.Padding = new Padding(20, 16, 20, 16);
            cardRepairJobs.RowCount = 3;
            cardRepairJobs.RowStyles.Add(new RowStyle());
            cardRepairJobs.RowStyles.Add(new RowStyle());
            cardRepairJobs.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardRepairJobs.Size = new Size(729, 260);
            cardRepairJobs.TabIndex = 1;
            // 
            // lblRepairJobsTitle
            // 
            lblRepairJobsTitle.Anchor = AnchorStyles.Left;
            lblRepairJobsTitle.AutoSize = true;
            lblRepairJobsTitle.BackColor = Color.Transparent;
            lblRepairJobsTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepairJobsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRepairJobsTitle.Location = new Point(20, 16);
            lblRepairJobsTitle.Margin = new Padding(0, 0, 0, 2);
            lblRepairJobsTitle.Name = "lblRepairJobsTitle";
            lblRepairJobsTitle.Size = new Size(119, 30);
            lblRepairJobsTitle.TabIndex = 0;
            lblRepairJobsTitle.Text = "Repair jobs";
            // 
            // lblRepairJobsSubtitle
            // 
            lblRepairJobsSubtitle.Anchor = AnchorStyles.Left;
            lblRepairJobsSubtitle.AutoSize = true;
            lblRepairJobsSubtitle.BackColor = Color.Transparent;
            lblRepairJobsSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepairJobsSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblRepairJobsSubtitle.Location = new Point(20, 48);
            lblRepairJobsSubtitle.Margin = new Padding(0, 0, 0, 14);
            lblRepairJobsSubtitle.Name = "lblRepairJobsSubtitle";
            lblRepairJobsSubtitle.Size = new Size(345, 21);
            lblRepairJobsSubtitle.TabIndex = 1;
            lblRepairJobsSubtitle.Text = "Click a row to load that job into the boxes above.";
            // 
            // dgvRepairJobs
            // 
            dgvRepairJobs.AllowUserToAddRows = false;
            dgvRepairJobs.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvRepairJobs.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRepairJobs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRepairJobs.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dgvRepairJobs.BackgroundColor = Color.White;
            dgvRepairJobs.BorderStyle = BorderStyle.None;
            dgvRepairJobs.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRepairJobs.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.Padding = new Padding(8, 9, 8, 9);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRepairJobs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRepairJobs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRepairJobs.Columns.AddRange(new DataGridViewColumn[] { dgvRepairJobID, dgvCustomer, dgvDevice, dgvAssignedTechnician, dgvDateReceived, dgvRepairStatus });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.Padding = new Padding(8);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvRepairJobs.DefaultCellStyle = dataGridViewCellStyle3;
            dgvRepairJobs.Dock = DockStyle.Fill;
            dgvRepairJobs.EnableHeadersVisualStyles = false;
            dgvRepairJobs.GridColor = Color.FromArgb(226, 232, 240);
            dgvRepairJobs.Location = new Point(20, 83);
            dgvRepairJobs.Margin = new Padding(0);
            dgvRepairJobs.MultiSelect = false;
            dgvRepairJobs.Name = "dgvRepairJobs";
            dgvRepairJobs.ReadOnly = true;
            dgvRepairJobs.RowHeadersVisible = false;
            dgvRepairJobs.RowHeadersWidth = 51;
            dgvRepairJobs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRepairJobs.Size = new Size(689, 161);
            dgvRepairJobs.TabIndex = 2;
            dgvRepairJobs.CellContentClick += dgvRepairJobs_CellContentClick;
            // 
            // dgvRepairJobID
            // 
            dgvRepairJobID.FillWeight = 45F;
            dgvRepairJobID.HeaderText = "Repair ID";
            dgvRepairJobID.MinimumWidth = 55;
            dgvRepairJobID.Name = "dgvRepairJobID";
            dgvRepairJobID.ReadOnly = true;
            // 
            // dgvCustomer
            // 
            dgvCustomer.FillWeight = 110F;
            dgvCustomer.HeaderText = "Customer";
            dgvCustomer.MinimumWidth = 55;
            dgvCustomer.Name = "dgvCustomer";
            dgvCustomer.ReadOnly = true;
            // 
            // dgvDevice
            // 
            dgvDevice.FillWeight = 110F;
            dgvDevice.HeaderText = "Device";
            dgvDevice.MinimumWidth = 55;
            dgvDevice.Name = "dgvDevice";
            dgvDevice.ReadOnly = true;
            // 
            // dgvAssignedTechnician
            // 
            dgvAssignedTechnician.FillWeight = 110F;
            dgvAssignedTechnician.HeaderText = "Technician";
            dgvAssignedTechnician.MinimumWidth = 55;
            dgvAssignedTechnician.Name = "dgvAssignedTechnician";
            dgvAssignedTechnician.ReadOnly = true;
            // 
            // dgvDateReceived
            // 
            dgvDateReceived.FillWeight = 85F;
            dgvDateReceived.HeaderText = "Date Received";
            dgvDateReceived.MinimumWidth = 55;
            dgvDateReceived.Name = "dgvDateReceived";
            dgvDateReceived.ReadOnly = true;
            // 
            // dgvRepairStatus
            // 
            dgvRepairStatus.FillWeight = 85F;
            dgvRepairStatus.HeaderText = "Status";
            dgvRepairStatus.MinimumWidth = 55;
            dgvRepairStatus.Name = "dgvRepairStatus";
            dgvRepairStatus.ReadOnly = true;
            // 
            // RepairJobForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1034, 591);
            Controls.Add(pnlContent);
            Controls.Add(pnlRepairJobTitle);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(900, 560);
            Name = "RepairJobForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Repair Jobs | FixFlow";
            Load += RepairJobForm_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlRepairJobTitle.ResumeLayout(false);
            pnlRepairJobTitle.PerformLayout();
            pnlContent.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            tlpTwoCardsJobs.ResumeLayout(false);
            tlpTwoCardsJobs.PerformLayout();
            cardJobDetails.ResumeLayout(false);
            cardJobDetails.PerformLayout();
            tlpStackJobDetails.ResumeLayout(false);
            tlpStackJobDetails.PerformLayout();
            tlpFieldsJob.ResumeLayout(false);
            tlpFieldsJob.PerformLayout();
            tlpCellDeviceType.ResumeLayout(false);
            tlpCellDeviceType.PerformLayout();
            tlpCellDevice.ResumeLayout(false);
            tlpCellDevice.PerformLayout();
            tlpCellAssignedTechnician.ResumeLayout(false);
            tlpCellAssignedTechnician.PerformLayout();
            tlpCellDateReceived.ResumeLayout(false);
            tlpCellDateReceived.PerformLayout();
            tlpCellReportedProblem.ResumeLayout(false);
            tlpCellReportedProblem.PerformLayout();
            flpButtonsJob.ResumeLayout(false);
            flpButtonsJob.PerformLayout();
            cardDiagnosisStatus.ResumeLayout(false);
            cardDiagnosisStatus.PerformLayout();
            tlpStackDiagnosisStatus.ResumeLayout(false);
            tlpStackDiagnosisStatus.PerformLayout();
            tlpFieldsDetail.ResumeLayout(false);
            tlpFieldsDetail.PerformLayout();
            tlpCellRepairID.ResumeLayout(false);
            tlpCellRepairID.PerformLayout();
            tlpCellStatus.ResumeLayout(false);
            tlpCellStatus.PerformLayout();
            tlpStatusRow.ResumeLayout(false);
            tlpStatusRow.PerformLayout();
            tlpCellDiagnosis.ResumeLayout(false);
            tlpCellDiagnosis.PerformLayout();
            tlpCellRepairNotes.ResumeLayout(false);
            tlpCellRepairNotes.PerformLayout();
            flpButtonsDetail.ResumeLayout(false);
            flpButtonsDetail.PerformLayout();
            cardRepairJobs.ResumeLayout(false);
            cardRepairJobs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRepairJobs).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ToolTip toolTip1 = null!;
        private Panel pnlSidebar = null!;
        private Label lblFixFlow = null!;
        private Label lblSidebarSubtitle = null!;
        private Label lblSidebarMenu = null!;
        private Button btnDashboard = null!;
        private Button btnCustomers = null!;
        private Button btnDevices = null!;
        private Button btnRepairJobs = null!;
        private Button btnPayments = null!;
        private Button btnHistory = null!;
        private Button btnExit = null!;
        private Panel pnlRepairJobTitle = null!;
        private Label lblRepairJobTL = null!;
        private Label lblPageSubtitle = null!;
        private Panel pnlTitleLine = null!;
        private Panel pnlContent = null!;
        private TableLayoutPanel tlpRoot = null!;
        private TextBox txtRepairID = null!;
        private Label lblDevice = null!;
        private ComboBox cboDeviceType = null!;
        private Label lblRepairStatus = null!;
        private ComboBox cboDevice = null!;
        private Label lblAssignedTechnician = null!;
        private ComboBox cboAssignedTechnician = null!;
        private Label lblDateReceived = null!;
        private DateTimePicker dtpDateReceived = null!;
        private Label lblReportedProblem = null!;
        private TextBox txtReportedProblem = null!;
        private TableLayoutPanel tlpFieldsJob = null!;
        private TableLayoutPanel tlpCellDeviceType = null!;
        private Label lblHintDeviceType = null!;
        private TableLayoutPanel tlpCellDevice = null!;
        private TableLayoutPanel tlpCellAssignedTechnician = null!;
        private TableLayoutPanel tlpCellDateReceived = null!;
        private TableLayoutPanel tlpCellReportedProblem = null!;
        private Button btnCreate = null!;
        private Button btnUpdate = null!;
        private Button btnClear = null!;
        private FlowLayoutPanel flpButtonsJob = null!;
        private TableLayoutPanel tlpStackJobDetails = null!;
        private CardPanel cardJobDetails = null!;
        private Label lblJobDetailsTitle = null!;
        private Label lblJobDetailsSubtitle = null!;
        private ComboBox cboRepairStatus = null!;
        private Button btnUpdateStatus = null!;
        private TableLayoutPanel tlpStatusRow = null!;
        private Label lblRepairID = null!;
        private Label lblJobStatus = null!;
        private Label lblDiagnosis = null!;
        private TextBox txtDiagnosis = null!;
        private Label lblRepairNotes = null!;
        private TextBox txtRepairNotes = null!;
        private TableLayoutPanel tlpFieldsDetail = null!;
        private TableLayoutPanel tlpCellRepairID = null!;
        private Label lblHintRepairID = null!;
        private TableLayoutPanel tlpCellStatus = null!;
        private TableLayoutPanel tlpCellDiagnosis = null!;
        private TableLayoutPanel tlpCellRepairNotes = null!;
        private Button btnSaveDetails = null!;
        private FlowLayoutPanel flpButtonsDetail = null!;
        private TableLayoutPanel tlpStackDiagnosisStatus = null!;
        private CardPanel cardDiagnosisStatus = null!;
        private Label lblDiagnosisStatusTitle = null!;
        private Label lblDiagnosisStatusSubtitle = null!;
        private TableLayoutPanel tlpTwoCardsJobs = null!;
        private DataGridView dgvRepairJobs = null!;
        private DataGridViewTextBoxColumn dgvRepairJobID = null!;
        private DataGridViewTextBoxColumn dgvCustomer = null!;
        private DataGridViewTextBoxColumn dgvDevice = null!;
        private DataGridViewTextBoxColumn dgvAssignedTechnician = null!;
        private DataGridViewTextBoxColumn dgvDateReceived = null!;
        private DataGridViewTextBoxColumn dgvRepairStatus = null!;
        private CardPanel cardRepairJobs = null!;
        private Label lblRepairJobsTitle = null!;
        private Label lblRepairJobsSubtitle = null!;
    }
}
