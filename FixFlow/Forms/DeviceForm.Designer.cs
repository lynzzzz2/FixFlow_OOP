using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class DeviceForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Label lblTitle = null!;
        private Label lblCustomer;
        private Label lblDeviceID = null!;
        private TextBox txtDeviceID = null!;
        private Label lblDeviceType = null!;
        private Label lblBrandModel = null!;
        private TextBox txtBrandModel = null!;
        private DataGridView dgvDevices = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeviceForm));
            lblDeviceID = new Label();
            txtDeviceID = new TextBox();
            lblDeviceType = new Label();
            lblBrandModel = new Label();
            txtBrandModel = new TextBox();
            dgvDevices = new DataGridView();
            dgvID = new DataGridViewTextBoxColumn();
            dgvCustomer = new DataGridViewTextBoxColumn();
            dgvType = new DataGridViewTextBoxColumn();
            dgvBrandModel = new DataGridViewTextBoxColumn();
            dgvCondition = new DataGridViewTextBoxColumn();
            pnlSidebar = new Panel();
            lblFixFlow = new Label();
            btnDashboard = new Button();
            btnCustomers = new Button();
            btnDevices = new Button();
            btnRepairJobs = new Button();
            btnPayments = new Button();
            btnHistory = new Button();
            btnExit = new Button();
            pnlDeviceTitle = new Panel();
            lblDeviceTL = new Label();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnSearch = new Button();
            lblConditionHint = new Label();
            txtCondition = new TextBox();
            lblSearchHint = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            pnlDeviceDetails = new Panel();
            cboDeviceType = new ComboBox();
            cboCustomer = new ComboBox();
            lblCustomer = new Label();
            lblDeviceSummary = new Label();
            txtDeviceSummary = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvDevices).BeginInit();
            pnlSidebar.SuspendLayout();
            pnlDeviceTitle.SuspendLayout();
            pnlDeviceDetails.SuspendLayout();
            SuspendLayout();
            // 
            // lblDeviceID
            // 
            lblDeviceID.AutoSize = true;
            lblDeviceID.BackColor = Color.Transparent;
            lblDeviceID.Font = new Font("Copperplate Gothic Bold", 12F);
            lblDeviceID.ForeColor = Color.DarkBlue;
            lblDeviceID.Location = new Point(38, 21);
            lblDeviceID.Name = "lblDeviceID";
            lblDeviceID.Size = new Size(89, 18);
            lblDeviceID.TabIndex = 1;
            lblDeviceID.Text = "Device ID";
            lblDeviceID.Click += lblDeviceID_Click;
            // 
            // txtDeviceID
            // 
            txtDeviceID.Location = new Point(162, 18);
            txtDeviceID.Name = "txtDeviceID";
            txtDeviceID.Size = new Size(200, 25);
            txtDeviceID.TabIndex = 2;
            txtDeviceID.TextChanged += txtDeviceID_TextChanged;
            // 
            // lblDeviceType
            // 
            lblDeviceType.AutoSize = true;
            lblDeviceType.BackColor = Color.Transparent;
            lblDeviceType.Font = new Font("Copperplate Gothic Bold", 12F);
            lblDeviceType.ForeColor = Color.DarkBlue;
            lblDeviceType.Location = new Point(35, 83);
            lblDeviceType.Name = "lblDeviceType";
            lblDeviceType.Size = new Size(112, 18);
            lblDeviceType.TabIndex = 5;
            lblDeviceType.Text = "Device Type";
            lblDeviceType.Click += lblDeviceType_Click;
            // 
            // lblBrandModel
            // 
            lblBrandModel.AutoSize = true;
            lblBrandModel.BackColor = Color.Transparent;
            lblBrandModel.Font = new Font("Copperplate Gothic Bold", 12F);
            lblBrandModel.ForeColor = Color.DarkBlue;
            lblBrandModel.Location = new Point(382, 24);
            lblBrandModel.Name = "lblBrandModel";
            lblBrandModel.Size = new Size(142, 18);
            lblBrandModel.TabIndex = 7;
            lblBrandModel.Text = "Brand / Model";
            lblBrandModel.Click += lblBrandModel_Click;
            // 
            // txtBrandModel
            // 
            txtBrandModel.Location = new Point(542, 21);
            txtBrandModel.Name = "txtBrandModel";
            txtBrandModel.Size = new Size(200, 25);
            txtBrandModel.TabIndex = 8;
            txtBrandModel.TextChanged += txtBrandModel_TextChanged;
            // 
            // dgvDevices
            // 
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDevices.Columns.AddRange(new DataGridViewColumn[] { dgvID, dgvCustomer, dgvType, dgvBrandModel, dgvCondition });
            dgvDevices.Location = new Point(280, 394);
            dgvDevices.Name = "dgvDevices";
            dgvDevices.ReadOnly = true;
            dgvDevices.RowHeadersVisible = false;
            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.Size = new Size(722, 170);
            dgvDevices.TabIndex = 9;
            dgvDevices.CellContentClick += dgvDevices_CellContentClick;
            // 
            // dgvID
            // 
            dgvID.HeaderText = "Device ID";
            dgvID.Name = "dgvID";
            dgvID.ReadOnly = true;
            // 
            // dgvCustomer
            // 
            dgvCustomer.HeaderText = "Customer";
            dgvCustomer.Name = "dgvCustomer";
            dgvCustomer.ReadOnly = true;
            // 
            // dgvType
            // 
            dgvType.HeaderText = "Type";
            dgvType.Name = "dgvType";
            dgvType.ReadOnly = true;
            // 
            // dgvBrandModel
            // 
            dgvBrandModel.HeaderText = "Brand/Model";
            dgvBrandModel.Name = "dgvBrandModel";
            dgvBrandModel.ReadOnly = true;
            // 
            // dgvCondition
            // 
            dgvCondition.HeaderText = "Condition";
            dgvCondition.Name = "dgvCondition";
            dgvCondition.ReadOnly = true;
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
            lblFixFlow.Font = new Font("Copperplate Gothic Bold", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFixFlow.ForeColor = Color.White;
            lblFixFlow.Location = new Point(31, 24);
            lblFixFlow.Name = "lblFixFlow";
            lblFixFlow.Size = new Size(149, 33);
            lblFixFlow.TabIndex = 17;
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
            btnDashboard.Size = new Size(245, 34);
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
            btnCustomers.Size = new Size(245, 34);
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
            btnDevices.Size = new Size(245, 34);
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
            btnRepairJobs.Size = new Size(245, 34);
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
            btnPayments.Size = new Size(245, 34);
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
            btnHistory.Size = new Size(245, 34);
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
            btnExit.Size = new Size(219, 34);
            btnExit.TabIndex = 14;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // pnlDeviceTitle
            // 
            pnlDeviceTitle.BackColor = Color.FromArgb(0, 0, 64);
            pnlDeviceTitle.Controls.Add(lblDeviceTL);
            pnlDeviceTitle.Location = new Point(238, 12);
            pnlDeviceTitle.Name = "pnlDeviceTitle";
            pnlDeviceTitle.Size = new Size(807, 59);
            pnlDeviceTitle.TabIndex = 19;
            pnlDeviceTitle.Paint += pnlDeviceTitle_Paint;
            // 
            // lblDeviceTL
            // 
            lblDeviceTL.AutoSize = true;
            lblDeviceTL.BackColor = Color.FromArgb(0, 0, 64);
            lblDeviceTL.Font = new Font("Copperplate Gothic Bold", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeviceTL.ForeColor = Color.White;
            lblDeviceTL.Location = new Point(42, 12);
            lblDeviceTL.Name = "lblDeviceTL";
            lblDeviceTL.Size = new Size(342, 33);
            lblDeviceTL.TabIndex = 16;
            lblDeviceTL.Text = "Device Management";
            lblDeviceTL.Click += lblDeviceTL_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.WhiteSmoke;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Copperplate Gothic Bold", 12F);
            btnAdd.ForeColor = Color.DarkBlue;
            btnAdd.Location = new Point(280, 345);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 35);
            btnAdd.TabIndex = 20;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.WhiteSmoke;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Copperplate Gothic Bold", 12F);
            btnUpdate.ForeColor = Color.DarkBlue;
            btnUpdate.Location = new Point(396, 345);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 35);
            btnUpdate.TabIndex = 21;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.WhiteSmoke;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Copperplate Gothic Bold", 12F);
            btnDelete.ForeColor = Color.DarkBlue;
            btnDelete.Location = new Point(542, 345);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 35);
            btnDelete.TabIndex = 22;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.WhiteSmoke;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Copperplate Gothic Bold", 12F);
            btnClear.ForeColor = Color.DarkBlue;
            btnClear.Location = new Point(874, 344);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(128, 35);
            btnClear.TabIndex = 23;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.WhiteSmoke;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Copperplate Gothic Bold", 12F);
            btnSearch.ForeColor = Color.DarkBlue;
            btnSearch.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearch.Location = new Point(862, 277);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(140, 35);
            btnSearch.TabIndex = 24;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblConditionHint
            // 
            lblConditionHint.AutoSize = true;
            lblConditionHint.BackColor = Color.Transparent;
            lblConditionHint.Font = new Font("Copperplate Gothic Bold", 12F);
            lblConditionHint.ForeColor = Color.DarkBlue;
            lblConditionHint.Location = new Point(414, 81);
            lblConditionHint.Name = "lblConditionHint";
            lblConditionHint.Size = new Size(312, 36);
            lblConditionHint.TabIndex = 25;
            lblConditionHint.Text = "Power Supply Condition - Desktop\r\nBattery Condition - Laptop, ";
            lblConditionHint.TextAlign = ContentAlignment.TopCenter;
            lblConditionHint.Click += lblConditionHint_Click;
            // 
            // txtCondition
            // 
            txtCondition.Location = new Point(382, 49);
            txtCondition.Name = "txtCondition";
            txtCondition.Size = new Size(360, 25);
            txtCondition.TabIndex = 26;
            txtCondition.TextChanged += txtCondition_TextChanged;
            // 
            // lblSearchHint
            // 
            lblSearchHint.AutoSize = true;
            lblSearchHint.BackColor = Color.Transparent;
            lblSearchHint.Font = new Font("Copperplate Gothic Bold", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSearchHint.ForeColor = Color.FromArgb(0, 19, 151);
            lblSearchHint.Location = new Point(489, 310);
            lblSearchHint.Name = "lblSearchHint";
            lblSearchHint.Size = new Size(264, 14);
            lblSearchHint.TabIndex = 29;
            lblSearchHint.Text = "Search by Customer or Brand/Model";
            lblSearchHint.Click += lblSearchHint_Click;
            // 
            // txtSearch
            // 
            txtSearch.ForeColor = SystemColors.WindowFrame;
            txtSearch.Location = new Point(410, 282);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(430, 25);
            txtSearch.TabIndex = 27;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.BackColor = Color.Transparent;
            lblSearch.Font = new Font("Copperplate Gothic Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.DarkBlue;
            lblSearch.Location = new Point(298, 286);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(94, 21);
            lblSearch.TabIndex = 28;
            lblSearch.Text = "Search ";
            lblSearch.Click += lblSearch_Click;
            // 
            // pnlDeviceDetails
            // 
            pnlDeviceDetails.BackColor = Color.Transparent;
            pnlDeviceDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlDeviceDetails.Controls.Add(cboDeviceType);
            pnlDeviceDetails.Controls.Add(cboCustomer);
            pnlDeviceDetails.Controls.Add(lblCustomer);
            pnlDeviceDetails.Controls.Add(txtCondition);
            pnlDeviceDetails.Controls.Add(lblConditionHint);
            pnlDeviceDetails.Controls.Add(txtBrandModel);
            pnlDeviceDetails.Controls.Add(lblBrandModel);
            pnlDeviceDetails.Controls.Add(lblDeviceType);
            pnlDeviceDetails.Controls.Add(txtDeviceID);
            pnlDeviceDetails.Controls.Add(lblDeviceID);
            pnlDeviceDetails.Location = new Point(265, 83);
            pnlDeviceDetails.Name = "pnlDeviceDetails";
            pnlDeviceDetails.Size = new Size(757, 130);
            pnlDeviceDetails.TabIndex = 30;
            pnlDeviceDetails.Paint += pnlDeviceDetails_Paint;
            // 
            // cboDeviceType
            // 
            cboDeviceType.FormattingEnabled = true;
            cboDeviceType.Location = new Point(162, 80);
            cboDeviceType.Name = "cboDeviceType";
            cboDeviceType.Size = new Size(200, 25);
            cboDeviceType.TabIndex = 34;
            cboDeviceType.SelectedIndexChanged += cboDeviceType_SelectedIndexChanged;
            // 
            // cboCustomer
            // 
            cboCustomer.FormattingEnabled = true;
            cboCustomer.Location = new Point(162, 49);
            cboCustomer.Name = "cboCustomer";
            cboCustomer.Size = new Size(200, 25);
            cboCustomer.TabIndex = 33;
            cboCustomer.SelectedIndexChanged += cboCustomer_SelectedIndexChanged;
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.BackColor = Color.Transparent;
            lblCustomer.Font = new Font("Copperplate Gothic Bold", 12F);
            lblCustomer.ForeColor = Color.DarkBlue;
            lblCustomer.Location = new Point(38, 52);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(96, 18);
            lblCustomer.TabIndex = 28;
            lblCustomer.Text = "Customer";
            lblCustomer.Click += lblCustomer_Click;
            // 
            // lblDeviceSummary
            // 
            lblDeviceSummary.AutoSize = true;
            lblDeviceSummary.BackColor = Color.Transparent;
            lblDeviceSummary.Font = new Font("Copperplate Gothic Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeviceSummary.ForeColor = Color.DarkBlue;
            lblDeviceSummary.Location = new Point(280, 235);
            lblDeviceSummary.Name = "lblDeviceSummary";
            lblDeviceSummary.Size = new Size(182, 21);
            lblDeviceSummary.TabIndex = 31;
            lblDeviceSummary.Text = "Device Summary";
            lblDeviceSummary.Click += lblDeviceSummary_Click;
            // 
            // txtDeviceSummary
            // 
            txtDeviceSummary.ForeColor = SystemColors.WindowFrame;
            txtDeviceSummary.Location = new Point(480, 231);
            txtDeviceSummary.Name = "txtDeviceSummary";
            txtDeviceSummary.ReadOnly = true;
            txtDeviceSummary.Size = new Size(511, 25);
            txtDeviceSummary.TabIndex = 32;
            txtDeviceSummary.TextChanged += txtDeviceSummary_TextChanged;
            // 
            // DeviceForm
            // 
            BackColor = Color.FromArgb(245, 247, 250);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1034, 591);
            Controls.Add(txtDeviceSummary);
            Controls.Add(lblDeviceSummary);
            Controls.Add(lblSearchHint);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnSearch);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(pnlSidebar);
            Controls.Add(dgvDevices);
            Controls.Add(pnlDeviceTitle);
            Controls.Add(pnlDeviceDetails);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(800, 500);
            Name = "DeviceForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Device Management | FixFlow";
            Load += DeviceForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDevices).EndInit();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlDeviceTitle.ResumeLayout(false);
            pnlDeviceTitle.PerformLayout();
            pnlDeviceDetails.ResumeLayout(false);
            pnlDeviceDetails.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private Panel pnlSidebar;
        private Button btnDashboard;
        private Button btnCustomers;
        private Button btnDevices;
        private Button btnRepairJobs;
        private Button btnPayments;
        private Button btnHistory;
        private Button btnExit;
        private Panel pnlDeviceTitle;
        private Label lblDeviceTL;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSearch;
        private Label lblConditionHint;
        private TextBox txtCondition;
        private Label lblSearchHint;
        private TextBox txtSearch;
        private Label lblSearch;
        private Panel pnlDeviceDetails;
        private Label lblFixFlow;
        private Label lblDeviceSummary;
        private TextBox txtDeviceSummary;
        private DataGridViewTextBoxColumn dgvID;
        private DataGridViewTextBoxColumn dgvCustomer;
        private DataGridViewTextBoxColumn dgvType;
        private DataGridViewTextBoxColumn dgvBrandModel;
        private DataGridViewTextBoxColumn dgvCondition;
        private ComboBox cboDeviceType;
        private ComboBox cboCustomer;
    }
}
