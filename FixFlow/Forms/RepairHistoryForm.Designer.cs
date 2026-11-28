using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class RepairHistoryForm
    {
        private System.ComponentModel.IContainer components = null!;
        private DataGridView dgvRepairHistory = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RepairHistoryForm));
            dgvRepairHistory = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            pnlSidebar = new Panel();
            btnDashboard = new Button();
            lblFixFlow = new Label();
            btnCustomers = new Button();
            btnDevices = new Button();
            btnRepairJobs = new Button();
            btnPayments = new Button();
            btnHistory = new Button();
            btnExit = new Button();
            pnlHistoryTitle = new Panel();
            lblHistoryTL = new Label();
            btnClear = new Button();
            btnReset = new Button();
            btnViewReceipt = new Button();
            lblFilterStatus = new Label();
            lblSearchHint = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            btnSearch = new Button();
            cboStatusFilter = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvRepairHistory).BeginInit();
            pnlSidebar.SuspendLayout();
            pnlHistoryTitle.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRepairHistory
            // 
            dgvRepairHistory.AllowUserToAddRows = false;
            dgvRepairHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRepairHistory.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dgvRepairHistory.Location = new Point(283, 262);
            dgvRepairHistory.Name = "dgvRepairHistory";
            dgvRepairHistory.CellContentClick += dgvRepairHistory_CellContentClick;
            dgvRepairHistory.ReadOnly = true;
            dgvRepairHistory.RowHeadersVisible = false;
            dgvRepairHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRepairHistory.Size = new Size(718, 313);
            dgvRepairHistory.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "ID";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Name";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Details";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Status";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(0, 0, 64);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(lblFixFlow);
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
            pnlSidebar.TabIndex = 16;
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
            // lblFixFlow
            // 
            lblFixFlow.AutoSize = true;
            lblFixFlow.BackColor = Color.FromArgb(0, 0, 64);
            lblFixFlow.Font = new Font("Copperplate Gothic Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFixFlow.ForeColor = Color.White;
            lblFixFlow.Location = new Point(26, 26);
            lblFixFlow.Name = "lblFixFlow";
            lblFixFlow.Click += lblFixFlow_Click;
            lblFixFlow.Size = new Size(139, 30);
            lblFixFlow.TabIndex = 0;
            lblFixFlow.Text = "FixFlow";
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
            // pnlHistoryTitle
            // 
            pnlHistoryTitle.BackColor = Color.FromArgb(0, 0, 64);
            pnlHistoryTitle.Controls.Add(lblHistoryTL);
            pnlHistoryTitle.Location = new Point(245, 12);
            pnlHistoryTitle.Name = "pnlHistoryTitle";
            pnlHistoryTitle.Paint += pnlHistoryTitle_Paint;
            pnlHistoryTitle.Size = new Size(794, 59);
            pnlHistoryTitle.TabIndex = 19;
            // 
            // lblHistoryTL
            // 
            lblHistoryTL.AutoSize = true;
            lblHistoryTL.BackColor = Color.FromArgb(0, 0, 64);
            lblHistoryTL.Font = new Font("Copperplate Gothic Bold", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHistoryTL.ForeColor = Color.White;
            lblHistoryTL.Location = new Point(38, 11);
            lblHistoryTL.Name = "lblHistoryTL";
            lblHistoryTL.Click += lblHistoryTL_Click;
            lblHistoryTL.Size = new Size(140, 33);
            lblHistoryTL.TabIndex = 16;
            lblHistoryTL.Text = "History";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.WhiteSmoke;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Copperplate Gothic Bold", 12F);
            btnClear.ForeColor = Color.DarkBlue;
            btnClear.Location = new Point(874, 209);
            btnClear.Name = "btnClear";
            btnClear.Click += btnClear_Click;
            btnClear.Size = new Size(128, 35);
            btnClear.TabIndex = 21;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.WhiteSmoke;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Copperplate Gothic Bold", 12F);
            btnReset.ForeColor = Color.DarkBlue;
            btnReset.Location = new Point(485, 209);
            btnReset.Name = "btnReset";
            btnReset.Click += btnReset_Click;
            btnReset.Size = new Size(130, 35);
            btnReset.TabIndex = 22;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            // 
            // btnViewReceipt
            // 
            btnViewReceipt.BackColor = Color.WhiteSmoke;
            btnViewReceipt.FlatStyle = FlatStyle.Flat;
            btnViewReceipt.Font = new Font("Copperplate Gothic Bold", 12F);
            btnViewReceipt.ForeColor = Color.DarkBlue;
            btnViewReceipt.Location = new Point(283, 209);
            btnViewReceipt.Name = "btnViewReceipt";
            btnViewReceipt.Click += btnViewReceipt_Click;
            btnViewReceipt.Size = new Size(196, 35);
            btnViewReceipt.TabIndex = 23;
            btnViewReceipt.Text = "View Receipt";
            btnViewReceipt.UseVisualStyleBackColor = false;
            // 
            // lblFilterStatus
            // 
            lblFilterStatus.AutoSize = true;
            lblFilterStatus.BackColor = Color.Transparent;
            lblFilterStatus.Font = new Font("Copperplate Gothic Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFilterStatus.ForeColor = Color.DarkBlue;
            lblFilterStatus.Location = new Point(281, 165);
            lblFilterStatus.Name = "lblFilterStatus";
            lblFilterStatus.Click += lblFilterStatus_Click;
            lblFilterStatus.Size = new Size(206, 18);
            lblFilterStatus.TabIndex = 24;
            lblFilterStatus.Text = "Filter by Status Items";
            // 
            // lblSearchHint
            // 
            lblSearchHint.AutoSize = true;
            lblSearchHint.BackColor = Color.Transparent;
            lblSearchHint.Font = new Font("Copperplate Gothic Bold", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSearchHint.ForeColor = Color.FromArgb(0, 19, 151);
            lblSearchHint.Location = new Point(484, 117);
            lblSearchHint.Name = "lblSearchHint";
            lblSearchHint.Click += lblSearchHint_Click;
            lblSearchHint.Size = new Size(286, 14);
            lblSearchHint.TabIndex = 33;
            lblSearchHint.Text = "Search by Customer, Device, or Repair ID\r\n";
            // 
            // txtSearch
            // 
            txtSearch.ForeColor = SystemColors.WindowFrame;
            txtSearch.Location = new Point(383, 89);
            txtSearch.Name = "txtSearch";
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.Size = new Size(457, 25);
            txtSearch.TabIndex = 31;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.BackColor = Color.Transparent;
            lblSearch.Font = new Font("Copperplate Gothic Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.DarkBlue;
            lblSearch.Location = new Point(283, 93);
            lblSearch.Name = "lblSearch";
            lblSearch.Click += lblSearch_Click;
            lblSearch.Size = new Size(94, 21);
            lblSearch.TabIndex = 32;
            lblSearch.Text = "Search ";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.WhiteSmoke;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Copperplate Gothic Bold", 12F);
            btnSearch.ForeColor = Color.DarkBlue;
            btnSearch.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearch.Location = new Point(862, 84);
            btnSearch.Name = "btnSearch";
            btnSearch.Click += btnSearch_Click;
            btnSearch.Size = new Size(140, 35);
            btnSearch.TabIndex = 30;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // cboStatusFilter
            // 
            cboStatusFilter.FormattingEnabled = true;
            cboStatusFilter.Location = new Point(502, 162);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.SelectedIndexChanged += cboStatusFilter_SelectedIndexChanged;
            cboStatusFilter.Size = new Size(372, 25);
            cboStatusFilter.TabIndex = 34;
            // 
            // RepairHistoryForm
            // 
            BackColor = Color.FromArgb(245, 247, 250);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1034, 591);
            Controls.Add(cboStatusFilter);
            Controls.Add(lblSearchHint);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnSearch);
            Controls.Add(lblFilterStatus);
            Controls.Add(btnClear);
            Controls.Add(btnReset);
            Controls.Add(btnViewReceipt);
            Controls.Add(pnlSidebar);
            Controls.Add(dgvRepairHistory);
            Controls.Add(pnlHistoryTitle);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(800, 500);
            Name = "RepairHistoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Repair History | FixFlow";
            ((System.ComponentModel.ISupportInitialize)dgvRepairHistory).EndInit();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlHistoryTitle.ResumeLayout(false);
            pnlHistoryTitle.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private Panel pnlSidebar;
        private Button btnDashboard;
        private Label lblFixFlow;
        private Button btnCustomers;
        private Button btnDevices;
        private Button btnRepairJobs;
        private Button btnPayments;
        private Button btnHistory;
        private Button btnExit;
        private Panel pnlHistoryTitle;
        private Label lblHistoryTL;
        private Button btnClear;
        private Button btnReset;
        private Button btnViewReceipt;
        private Label lblFilterStatus;
        private Label lblSearchHint;
        private TextBox txtSearch;
        private Label lblSearch;
        private Button btnSearch;
        private ComboBox cboStatusFilter;
    }
}
