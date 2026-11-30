using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null!;
        private DataGridView dgvRecords = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashboardForm));
            pnlSidebar = new Panel();
            lblTitle = new Label();
            btnDashboard = new Button();
            btnCustomers = new Button();
            btnDevices = new Button();
            btnRepairJobs = new Button();
            btnPayments = new Button();
            btnHistory = new Button();
            btnExit = new Button();
            lblTotalDevices = new Label();
            lblRecentJobs = new Label();
            lblDashboardTL = new Label();
            pnlCustomerTitle = new Panel();
            txtTCustomers = new TextBox();
            txtBalance = new TextBox();
            lblTDevices = new Label();
            txtTDevices = new TextBox();
            txtRepairs = new TextBox();
            txtRelease = new TextBox();
            lblBalance = new Label();
            lblTCustomers = new Label();
            lblRelease = new Label();
            lblRepairs = new Label();
            pnlTDashboard = new Panel();
            dataGridView1 = new DataGridView();
            pnlSidebar.SuspendLayout();
            pnlCustomerTitle.SuspendLayout();
            pnlTDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(0, 0, 64);
            pnlSidebar.Controls.Add(lblTitle);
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
            pnlSidebar.TabIndex = 21;
            pnlSidebar.Paint += pnlSidebar_Paint;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.FromArgb(0, 0, 64);
            lblTitle.Font = new Font("Copperplate Gothic Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(26, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(176, 38);
            lblTitle.TabIndex = 21;
            lblTitle.Text = "FixFlow";
            lblTitle.Click += lblTitle_Click;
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
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(0, 0, 64);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Copperplate Gothic Bold", 12F);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(14, 530);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(216, 34);
            btnExit.TabIndex = 14;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblTotalDevices
            // 
            lblTotalDevices.Location = new Point(0, 0);
            lblTotalDevices.Name = "lblTotalDevices";
            lblTotalDevices.Size = new Size(100, 23);
            lblTotalDevices.TabIndex = 0;
            // 
            // lblRecentJobs
            // 
            lblRecentJobs.AutoSize = true;
            lblRecentJobs.BackColor = Color.Transparent;
            lblRecentJobs.Font = new Font("Copperplate Gothic Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRecentJobs.ForeColor = Color.DarkBlue;
            lblRecentJobs.Location = new Point(280, 284);
            lblRecentJobs.Name = "lblRecentJobs";
            lblRecentJobs.Size = new Size(275, 26);
            lblRecentJobs.TabIndex = 16;
            lblRecentJobs.Text = "Recent Repair Jobs";
            lblRecentJobs.Click += lblRecentJobs_Click;
            // 
            // lblDashboardTL
            // 
            lblDashboardTL.AutoSize = true;
            lblDashboardTL.BackColor = Color.FromArgb(0, 0, 64);
            lblDashboardTL.Font = new Font("Copperplate Gothic Bold", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDashboardTL.ForeColor = Color.White;
            lblDashboardTL.Location = new Point(56, 11);
            lblDashboardTL.Name = "lblDashboardTL";
            lblDashboardTL.Size = new Size(253, 41);
            lblDashboardTL.TabIndex = 17;
            lblDashboardTL.Text = "Dashboard";
            lblDashboardTL.Click += lblDashboardTL_Click_1;
            // 
            // pnlCustomerTitle
            // 
            pnlCustomerTitle.BackColor = Color.FromArgb(0, 0, 64);
            pnlCustomerTitle.Controls.Add(lblDashboardTL);
            pnlCustomerTitle.Dock = DockStyle.Top;
            pnlCustomerTitle.Location = new Point(250, 0);
            pnlCustomerTitle.Name = "pnlCustomerTitle";
            pnlCustomerTitle.Size = new Size(784, 59);
            pnlCustomerTitle.TabIndex = 22;
            pnlCustomerTitle.Paint += pnlCustomerTitle_Paint;
            // 
            // txtTCustomers
            // 
            txtTCustomers.Location = new Point(240, 12);
            txtTCustomers.Name = "txtTCustomers";
            txtTCustomers.Size = new Size(200, 30);
            txtTCustomers.TabIndex = 2;
            txtTCustomers.TextChanged += txtTCustomers_TextChanged;
            // 
            // txtBalance
            // 
            txtBalance.Location = new Point(240, 137);
            txtBalance.Name = "txtBalance";
            txtBalance.Size = new Size(200, 30);
            txtBalance.TabIndex = 11;
            txtBalance.TextChanged += txtBalance_TextChanged;
            // 
            // lblTDevices
            // 
            lblTDevices.AutoSize = true;
            lblTDevices.BackColor = Color.Transparent;
            lblTDevices.Font = new Font("Copperplate Gothic Bold", 12F);
            lblTDevices.ForeColor = Color.DarkBlue;
            lblTDevices.Location = new Point(23, 46);
            lblTDevices.Name = "lblTDevices";
            lblTDevices.Size = new Size(166, 23);
            lblTDevices.TabIndex = 3;
            lblTDevices.Text = "Total Devices";
            // 
            // txtTDevices
            // 
            txtTDevices.Location = new Point(240, 43);
            txtTDevices.Name = "txtTDevices";
            txtTDevices.Size = new Size(200, 30);
            txtTDevices.TabIndex = 12;
            txtTDevices.TextChanged += txtTDevices_TextChanged;
            // 
            // txtRepairs
            // 
            txtRepairs.Location = new Point(240, 74);
            txtRepairs.Name = "txtRepairs";
            txtRepairs.Size = new Size(200, 30);
            txtRepairs.TabIndex = 13;
            txtRepairs.TextChanged += txtRepairs_TextChanged;
            // 
            // txtRelease
            // 
            txtRelease.Location = new Point(240, 105);
            txtRelease.Name = "txtRelease";
            txtRelease.Size = new Size(200, 30);
            txtRelease.TabIndex = 14;
            txtRelease.TextChanged += txtRelease_TextChanged;
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.BackColor = Color.Transparent;
            lblBalance.Font = new Font("Copperplate Gothic Bold", 12F);
            lblBalance.ForeColor = Color.DarkBlue;
            lblBalance.Location = new Point(23, 140);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(258, 23);
            lblBalance.TabIndex = 15;
            lblBalance.Text = "Total Unpaid Balance";
            lblBalance.Click += lblBalance_Click;
            // 
            // lblTCustomers
            // 
            lblTCustomers.AutoSize = true;
            lblTCustomers.BackColor = Color.Transparent;
            lblTCustomers.Font = new Font("Copperplate Gothic Bold", 12F);
            lblTCustomers.ForeColor = Color.DarkBlue;
            lblTCustomers.Location = new Point(23, 15);
            lblTCustomers.Name = "lblTCustomers";
            lblTCustomers.Size = new Size(201, 23);
            lblTCustomers.TabIndex = 16;
            lblTCustomers.Text = "Total Customers";
            lblTCustomers.Click += lblTCustomers_Click;
            // 
            // lblRelease
            // 
            lblRelease.AutoSize = true;
            lblRelease.BackColor = Color.Transparent;
            lblRelease.Font = new Font("Copperplate Gothic Bold", 12F);
            lblRelease.ForeColor = Color.DarkBlue;
            lblRelease.Location = new Point(23, 108);
            lblRelease.Name = "lblRelease";
            lblRelease.Size = new Size(221, 23);
            lblRelease.TabIndex = 17;
            lblRelease.Text = "Ready for Release";
            lblRelease.Click += lblRelease_Click;
            // 
            // lblRepairs
            // 
            lblRepairs.AutoSize = true;
            lblRepairs.BackColor = Color.Transparent;
            lblRepairs.Font = new Font("Copperplate Gothic Bold", 12F);
            lblRepairs.ForeColor = Color.DarkBlue;
            lblRepairs.Location = new Point(23, 77);
            lblRepairs.Name = "lblRepairs";
            lblRepairs.Size = new Size(176, 23);
            lblRepairs.TabIndex = 18;
            lblRepairs.Text = "Active Repairs";
            lblRepairs.Click += lblRepairs_Click;
            // 
            // pnlTDashboard
            // 
            pnlTDashboard.BackColor = Color.Transparent;
            pnlTDashboard.BackgroundImageLayout = ImageLayout.Stretch;
            pnlTDashboard.BorderStyle = BorderStyle.FixedSingle;
            pnlTDashboard.Controls.Add(lblRepairs);
            pnlTDashboard.Controls.Add(lblRelease);
            pnlTDashboard.Controls.Add(lblTCustomers);
            pnlTDashboard.Controls.Add(lblBalance);
            pnlTDashboard.Controls.Add(txtRelease);
            pnlTDashboard.Controls.Add(txtRepairs);
            pnlTDashboard.Controls.Add(txtTDevices);
            pnlTDashboard.Controls.Add(lblTDevices);
            pnlTDashboard.Controls.Add(txtBalance);
            pnlTDashboard.Controls.Add(txtTCustomers);
            pnlTDashboard.Location = new Point(280, 89);
            pnlTDashboard.Name = "pnlTDashboard";
            pnlTDashboard.Size = new Size(468, 174);
            pnlTDashboard.TabIndex = 23;
            pnlTDashboard.Paint += pnlTDashboard_Paint;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(280, 308);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(721, 245);
            dataGridView1.TabIndex = 24;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 247, 250);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1034, 591);
            Controls.Add(dataGridView1);
            Controls.Add(pnlTDashboard);
            Controls.Add(lblRecentJobs);
            Controls.Add(pnlCustomerTitle);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(800, 500);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FixFlow Dashboard";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlCustomerTitle.ResumeLayout(false);
            pnlCustomerTitle.PerformLayout();
            pnlTDashboard.ResumeLayout(false);
            pnlTDashboard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel pnlSidebar;
        private Label lblTitle;
        private Button btnDashboard;
        private Button btnCustomers;
        private Button btnDevices;
        private Button btnRepairJobs;
        private Button btnPayments;
        private Button btnHistory;
        private Button btnExit;
        private Label lblCustomerTL;
        private Label lblTotalDevices;
        private Label lblRecentJobs;
        private Label lblDashboardTL;
        private Panel pnlCustomerTitle;
        private TextBox txtTCustomers;
        private TextBox txtBalance;
        private Label lblTDevices;
        private TextBox txtTDevices;
        private TextBox txtRepairs;
        private TextBox txtRelease;
        private Label lblBalance;
        private Label lblTCustomers;
        private Label lblRelease;
        private Label lblRepairs;
        private Panel pnlTDashboard;
        private DataGridView dataGridView1;
    }
}
