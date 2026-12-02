using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class DashboardForm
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
            pnlSidebar = new Panel();
            lblTitle = new Label();
            lblSidebarSubtitle = new Label();
            lblSidebarMenu = new Label();
            btnDashboard = new Button();
            btnCustomers = new Button();
            btnDevices = new Button();
            btnRepairJobs = new Button();
            btnPayments = new Button();
            btnHistory = new Button();
            btnExit = new Button();
            pnlCustomerTitle = new Panel();
            lblDashboardTL = new Label();
            lblPageSubtitle = new Label();
            pnlTitleLine = new Panel();
            pnlContent = new Panel();
            tlpRoot = new TableLayoutPanel();
            tlpStats = new TableLayoutPanel();
            cardStatCustomers = new CardPanel();
            lblTCustomers = new Label();
            txtTCustomers = new TextBox();
            cardStatDevices = new CardPanel();
            lblTDevices = new Label();
            txtTDevices = new TextBox();
            cardStatRepairs = new CardPanel();
            lblRepairs = new Label();
            txtRepairs = new TextBox();
            cardStatRelease = new CardPanel();
            lblRelease = new Label();
            txtRelease = new TextBox();
            cardStatBalance = new CardPanel();
            lblBalance = new Label();
            txtBalance = new TextBox();
            cardHowTo = new CardPanel();
            lblHowToTitle = new Label();
            lblHowToSubtitle = new Label();
            tlpSteps = new TableLayoutPanel();
            cardStep1 = new CardPanel();
            lblStep1Number = new Label();
            lblStep1Title = new Label();
            lblStep1Caption = new Label();
            cardStep2 = new CardPanel();
            lblStep2Number = new Label();
            lblStep2Title = new Label();
            lblStep2Caption = new Label();
            cardStep3 = new CardPanel();
            lblStep3Number = new Label();
            lblStep3Title = new Label();
            lblStep3Caption = new Label();
            cardStep4 = new CardPanel();
            lblStep4Number = new Label();
            lblStep4Title = new Label();
            lblStep4Caption = new Label();
            cardRecentJobs = new CardPanel();
            lblRecentJobsTitle = new Label();
            dataGridView1 = new DataGridView();
            pnlSidebar.SuspendLayout();
            pnlCustomerTitle.SuspendLayout();
            pnlContent.SuspendLayout();
            tlpRoot.SuspendLayout();
            tlpStats.SuspendLayout();
            cardStatCustomers.SuspendLayout();
            cardStatDevices.SuspendLayout();
            cardStatRepairs.SuspendLayout();
            cardStatRelease.SuspendLayout();
            cardStatBalance.SuspendLayout();
            cardHowTo.SuspendLayout();
            tlpSteps.SuspendLayout();
            cardStep1.SuspendLayout();
            cardStep2.SuspendLayout();
            cardStep3.SuspendLayout();
            cardStep4.SuspendLayout();
            cardRecentJobs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // toolTip1
            // 
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 400;
            toolTip1.ReshowDelay = 200;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebar.Controls.Add(lblTitle);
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
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(22, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(139, 47);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "FixFlow";
            lblTitle.Click += lblTitle_Click;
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
            btnDashboard.BackColor = Color.FromArgb(37, 99, 235);
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(37, 99, 235);
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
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
            btnRepairJobs.BackColor = Color.FromArgb(15, 23, 42);
            btnRepairJobs.Cursor = Cursors.Hand;
            btnRepairJobs.FlatAppearance.BorderSize = 0;
            btnRepairJobs.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 41, 59);
            btnRepairJobs.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 41, 59);
            btnRepairJobs.FlatStyle = FlatStyle.Flat;
            btnRepairJobs.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRepairJobs.ForeColor = Color.FromArgb(203, 213, 225);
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
            // pnlCustomerTitle
            // 
            pnlCustomerTitle.BackColor = Color.White;
            pnlCustomerTitle.Controls.Add(lblDashboardTL);
            pnlCustomerTitle.Controls.Add(lblPageSubtitle);
            pnlCustomerTitle.Controls.Add(pnlTitleLine);
            pnlCustomerTitle.Dock = DockStyle.Top;
            pnlCustomerTitle.Location = new Point(236, 0);
            pnlCustomerTitle.Name = "pnlCustomerTitle";
            pnlCustomerTitle.Size = new Size(798, 84);
            pnlCustomerTitle.TabIndex = 1;
            pnlCustomerTitle.Paint += pnlCustomerTitle_Paint;
            // 
            // lblDashboardTL
            // 
            lblDashboardTL.AutoSize = true;
            lblDashboardTL.BackColor = Color.Transparent;
            lblDashboardTL.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDashboardTL.ForeColor = Color.FromArgb(15, 23, 42);
            lblDashboardTL.Location = new Point(28, 12);
            lblDashboardTL.Name = "lblDashboardTL";
            lblDashboardTL.Size = new Size(167, 41);
            lblDashboardTL.TabIndex = 0;
            lblDashboardTL.Text = "Dashboard";
            lblDashboardTL.Click += lblDashboardTL_Click_1;
            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.BackColor = Color.Transparent;
            lblPageSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPageSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblPageSubtitle.Location = new Point(30, 50);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(545, 23);
            lblPageSubtitle.TabIndex = 1;
            lblPageSubtitle.Text = "A quick overview of your repair shop. Click a step below to get started.";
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
            tlpRoot.Controls.Add(tlpStats, 0, 0);
            tlpRoot.Controls.Add(cardHowTo, 0, 1);
            tlpRoot.Controls.Add(cardRecentJobs, 0, 2);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.Padding = new Padding(24, 20, 24, 8);
            tlpRoot.RowCount = 3;
            tlpRoot.RowStyles.Add(new RowStyle());
            tlpRoot.RowStyles.Add(new RowStyle());
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(777, 600);
            tlpRoot.TabIndex = 0;
            // 
            // tlpStats
            // 
            tlpStats.AutoSize = true;
            tlpStats.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpStats.BackColor = Color.Transparent;
            tlpStats.ColumnCount = 5;
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpStats.Controls.Add(cardStatCustomers, 0, 0);
            tlpStats.Controls.Add(cardStatDevices, 1, 0);
            tlpStats.Controls.Add(cardStatRepairs, 2, 0);
            tlpStats.Controls.Add(cardStatRelease, 3, 0);
            tlpStats.Controls.Add(cardStatBalance, 4, 0);
            tlpStats.Dock = DockStyle.Fill;
            tlpStats.Location = new Point(24, 20);
            tlpStats.Margin = new Padding(0, 0, 0, 4);
            tlpStats.Name = "tlpStats";
            tlpStats.RowCount = 1;
            tlpStats.RowStyles.Add(new RowStyle());
            tlpStats.Size = new Size(729, 177);
            tlpStats.TabIndex = 0;
            // 
            // cardStatCustomers
            // 
            cardStatCustomers.AccentBar = Color.FromArgb(37, 99, 235);
            cardStatCustomers.AutoSize = true;
            cardStatCustomers.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardStatCustomers.BackColor = Color.Transparent;
            cardStatCustomers.ColumnCount = 1;
            cardStatCustomers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardStatCustomers.Controls.Add(lblTCustomers, 0, 0);
            cardStatCustomers.Controls.Add(txtTCustomers, 0, 1);
            cardStatCustomers.Dock = DockStyle.Fill;
            cardStatCustomers.Location = new Point(0, 0);
            cardStatCustomers.Margin = new Padding(0, 0, 12, 12);
            cardStatCustomers.MinimumSize = new Size(0, 92);
            cardStatCustomers.Name = "cardStatCustomers";
            cardStatCustomers.Padding = new Padding(22, 14, 14, 14);
            cardStatCustomers.RowCount = 2;
            cardStatCustomers.RowStyles.Add(new RowStyle());
            cardStatCustomers.RowStyles.Add(new RowStyle());
            cardStatCustomers.Size = new Size(133, 165);
            cardStatCustomers.TabIndex = 0;
            // 
            // lblTCustomers
            // 
            lblTCustomers.Anchor = AnchorStyles.Left;
            lblTCustomers.AutoSize = true;
            lblTCustomers.BackColor = Color.Transparent;
            lblTCustomers.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTCustomers.ForeColor = Color.FromArgb(100, 116, 139);
            lblTCustomers.Location = new Point(22, 14);
            lblTCustomers.Margin = new Padding(0, 0, 0, 4);
            lblTCustomers.Name = "lblTCustomers";
            lblTCustomers.Size = new Size(88, 42);
            lblTCustomers.TabIndex = 0;
            lblTCustomers.Text = "Total Customers";
            lblTCustomers.Click += lblTCustomers_Click;
            // 
            // txtTCustomers
            // 
            txtTCustomers.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTCustomers.BackColor = Color.White;
            txtTCustomers.BorderStyle = BorderStyle.None;
            txtTCustomers.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTCustomers.ForeColor = Color.FromArgb(15, 23, 42);
            txtTCustomers.Location = new Point(22, 81);
            txtTCustomers.Margin = new Padding(0);
            txtTCustomers.Name = "txtTCustomers";
            txtTCustomers.ReadOnly = true;
            txtTCustomers.Size = new Size(97, 49);
            txtTCustomers.TabIndex = 1;
            txtTCustomers.TabStop = false;
            txtTCustomers.Text = "-";
            txtTCustomers.TextChanged += txtTCustomers_TextChanged;
            // 
            // cardStatDevices
            // 
            cardStatDevices.AccentBar = Color.FromArgb(99, 102, 241);
            cardStatDevices.AutoSize = true;
            cardStatDevices.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardStatDevices.BackColor = Color.Transparent;
            cardStatDevices.ColumnCount = 1;
            cardStatDevices.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardStatDevices.Controls.Add(lblTDevices, 0, 0);
            cardStatDevices.Controls.Add(txtTDevices, 0, 1);
            cardStatDevices.Dock = DockStyle.Fill;
            cardStatDevices.Location = new Point(145, 0);
            cardStatDevices.Margin = new Padding(0, 0, 12, 12);
            cardStatDevices.MinimumSize = new Size(0, 92);
            cardStatDevices.Name = "cardStatDevices";
            cardStatDevices.Padding = new Padding(22, 14, 14, 14);
            cardStatDevices.RowCount = 2;
            cardStatDevices.RowStyles.Add(new RowStyle());
            cardStatDevices.RowStyles.Add(new RowStyle());
            cardStatDevices.Size = new Size(133, 165);
            cardStatDevices.TabIndex = 1;
            // 
            // lblTDevices
            // 
            lblTDevices.Anchor = AnchorStyles.Left;
            lblTDevices.AutoSize = true;
            lblTDevices.BackColor = Color.Transparent;
            lblTDevices.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTDevices.ForeColor = Color.FromArgb(100, 116, 139);
            lblTDevices.Location = new Point(22, 14);
            lblTDevices.Margin = new Padding(0, 0, 0, 4);
            lblTDevices.Name = "lblTDevices";
            lblTDevices.Size = new Size(66, 42);
            lblTDevices.TabIndex = 0;
            lblTDevices.Text = "Total Devices";
            // 
            // txtTDevices
            // 
            txtTDevices.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTDevices.BackColor = Color.White;
            txtTDevices.BorderStyle = BorderStyle.None;
            txtTDevices.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTDevices.ForeColor = Color.FromArgb(15, 23, 42);
            txtTDevices.Location = new Point(22, 81);
            txtTDevices.Margin = new Padding(0);
            txtTDevices.Name = "txtTDevices";
            txtTDevices.ReadOnly = true;
            txtTDevices.Size = new Size(97, 49);
            txtTDevices.TabIndex = 1;
            txtTDevices.TabStop = false;
            txtTDevices.Text = "-";
            txtTDevices.TextChanged += txtTDevices_TextChanged;
            // 
            // cardStatRepairs
            // 
            cardStatRepairs.AccentBar = Color.FromArgb(217, 119, 6);
            cardStatRepairs.AutoSize = true;
            cardStatRepairs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardStatRepairs.BackColor = Color.Transparent;
            cardStatRepairs.ColumnCount = 1;
            cardStatRepairs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardStatRepairs.Controls.Add(lblRepairs, 0, 0);
            cardStatRepairs.Controls.Add(txtRepairs, 0, 1);
            cardStatRepairs.Dock = DockStyle.Fill;
            cardStatRepairs.Location = new Point(290, 0);
            cardStatRepairs.Margin = new Padding(0, 0, 12, 12);
            cardStatRepairs.MinimumSize = new Size(0, 92);
            cardStatRepairs.Name = "cardStatRepairs";
            cardStatRepairs.Padding = new Padding(22, 14, 14, 14);
            cardStatRepairs.RowCount = 2;
            cardStatRepairs.RowStyles.Add(new RowStyle());
            cardStatRepairs.RowStyles.Add(new RowStyle());
            cardStatRepairs.Size = new Size(133, 165);
            cardStatRepairs.TabIndex = 2;
            // 
            // lblRepairs
            // 
            lblRepairs.Anchor = AnchorStyles.Left;
            lblRepairs.AutoSize = true;
            lblRepairs.BackColor = Color.Transparent;
            lblRepairs.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepairs.ForeColor = Color.FromArgb(100, 116, 139);
            lblRepairs.Location = new Point(22, 14);
            lblRepairs.Margin = new Padding(0, 0, 0, 4);
            lblRepairs.Name = "lblRepairs";
            lblRepairs.Size = new Size(64, 42);
            lblRepairs.TabIndex = 0;
            lblRepairs.Text = "Active Repairs";
            lblRepairs.Click += lblRepairs_Click;
            // 
            // txtRepairs
            // 
            txtRepairs.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtRepairs.BackColor = Color.White;
            txtRepairs.BorderStyle = BorderStyle.None;
            txtRepairs.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRepairs.ForeColor = Color.FromArgb(15, 23, 42);
            txtRepairs.Location = new Point(22, 81);
            txtRepairs.Margin = new Padding(0);
            txtRepairs.Name = "txtRepairs";
            txtRepairs.ReadOnly = true;
            txtRepairs.Size = new Size(97, 49);
            txtRepairs.TabIndex = 1;
            txtRepairs.TabStop = false;
            txtRepairs.Text = "-";
            txtRepairs.TextChanged += txtRepairs_TextChanged;
            // 
            // cardStatRelease
            // 
            cardStatRelease.AccentBar = Color.FromArgb(22, 163, 74);
            cardStatRelease.AutoSize = true;
            cardStatRelease.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardStatRelease.BackColor = Color.Transparent;
            cardStatRelease.ColumnCount = 1;
            cardStatRelease.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardStatRelease.Controls.Add(lblRelease, 0, 0);
            cardStatRelease.Controls.Add(txtRelease, 0, 1);
            cardStatRelease.Dock = DockStyle.Fill;
            cardStatRelease.Location = new Point(435, 0);
            cardStatRelease.Margin = new Padding(0, 0, 12, 12);
            cardStatRelease.MinimumSize = new Size(0, 92);
            cardStatRelease.Name = "cardStatRelease";
            cardStatRelease.Padding = new Padding(22, 14, 14, 14);
            cardStatRelease.RowCount = 2;
            cardStatRelease.RowStyles.Add(new RowStyle());
            cardStatRelease.RowStyles.Add(new RowStyle());
            cardStatRelease.Size = new Size(133, 165);
            cardStatRelease.TabIndex = 3;
            // 
            // lblRelease
            // 
            lblRelease.Anchor = AnchorStyles.Left;
            lblRelease.AutoSize = true;
            lblRelease.BackColor = Color.Transparent;
            lblRelease.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRelease.ForeColor = Color.FromArgb(100, 116, 139);
            lblRelease.Location = new Point(22, 14);
            lblRelease.Margin = new Padding(0, 0, 0, 4);
            lblRelease.Name = "lblRelease";
            lblRelease.Size = new Size(85, 42);
            lblRelease.TabIndex = 0;
            lblRelease.Text = "Ready for Release";
            lblRelease.Click += lblRelease_Click;
            // 
            // txtRelease
            // 
            txtRelease.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtRelease.BackColor = Color.White;
            txtRelease.BorderStyle = BorderStyle.None;
            txtRelease.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRelease.ForeColor = Color.FromArgb(15, 23, 42);
            txtRelease.Location = new Point(22, 81);
            txtRelease.Margin = new Padding(0);
            txtRelease.Name = "txtRelease";
            txtRelease.ReadOnly = true;
            txtRelease.Size = new Size(97, 49);
            txtRelease.TabIndex = 1;
            txtRelease.TabStop = false;
            txtRelease.Text = "-";
            txtRelease.TextChanged += txtRelease_TextChanged;
            // 
            // cardStatBalance
            // 
            cardStatBalance.AccentBar = Color.FromArgb(220, 38, 38);
            cardStatBalance.AutoSize = true;
            cardStatBalance.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardStatBalance.BackColor = Color.Transparent;
            cardStatBalance.ColumnCount = 1;
            cardStatBalance.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardStatBalance.Controls.Add(lblBalance, 0, 0);
            cardStatBalance.Controls.Add(txtBalance, 0, 1);
            cardStatBalance.Dock = DockStyle.Fill;
            cardStatBalance.Location = new Point(580, 0);
            cardStatBalance.Margin = new Padding(0, 0, 12, 12);
            cardStatBalance.MinimumSize = new Size(0, 92);
            cardStatBalance.Name = "cardStatBalance";
            cardStatBalance.Padding = new Padding(22, 14, 14, 14);
            cardStatBalance.RowCount = 2;
            cardStatBalance.RowStyles.Add(new RowStyle());
            cardStatBalance.RowStyles.Add(new RowStyle());
            cardStatBalance.Size = new Size(137, 165);
            cardStatBalance.TabIndex = 4;
            // 
            // lblBalance
            // 
            lblBalance.Anchor = AnchorStyles.Left;
            lblBalance.AutoSize = true;
            lblBalance.BackColor = Color.Transparent;
            lblBalance.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBalance.ForeColor = Color.FromArgb(100, 116, 139);
            lblBalance.Location = new Point(22, 14);
            lblBalance.Margin = new Padding(0, 0, 0, 4);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(101, 42);
            lblBalance.TabIndex = 0;
            lblBalance.Text = "Total Unpaid Balance";
            lblBalance.Click += lblBalance_Click;
            // 
            // txtBalance
            // 
            txtBalance.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtBalance.BackColor = Color.White;
            txtBalance.BorderStyle = BorderStyle.None;
            txtBalance.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBalance.ForeColor = Color.FromArgb(220, 38, 38);
            txtBalance.Location = new Point(22, 81);
            txtBalance.Margin = new Padding(0);
            txtBalance.Name = "txtBalance";
            txtBalance.ReadOnly = true;
            txtBalance.Size = new Size(101, 49);
            txtBalance.TabIndex = 1;
            txtBalance.TabStop = false;
            txtBalance.Text = "-";
            txtBalance.TextChanged += txtBalance_TextChanged;
            // 
            // cardHowTo
            // 
            cardHowTo.AutoSize = true;
            cardHowTo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardHowTo.BackColor = Color.Transparent;
            cardHowTo.ColumnCount = 1;
            cardHowTo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardHowTo.Controls.Add(lblHowToTitle, 0, 0);
            cardHowTo.Controls.Add(lblHowToSubtitle, 0, 1);
            cardHowTo.Controls.Add(tlpSteps, 0, 2);
            cardHowTo.Dock = DockStyle.Fill;
            cardHowTo.Location = new Point(24, 201);
            cardHowTo.Margin = new Padding(0, 0, 0, 16);
            cardHowTo.Name = "cardHowTo";
            cardHowTo.Padding = new Padding(20, 16, 20, 16);
            cardHowTo.RowCount = 3;
            cardHowTo.RowStyles.Add(new RowStyle());
            cardHowTo.RowStyles.Add(new RowStyle());
            cardHowTo.RowStyles.Add(new RowStyle());
            cardHowTo.Size = new Size(729, 400);
            cardHowTo.TabIndex = 1;
            // 
            // lblHowToTitle
            // 
            lblHowToTitle.Anchor = AnchorStyles.Left;
            lblHowToTitle.AutoSize = true;
            lblHowToTitle.BackColor = Color.Transparent;
            lblHowToTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHowToTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblHowToTitle.Location = new Point(20, 16);
            lblHowToTitle.Margin = new Padding(0, 0, 0, 2);
            lblHowToTitle.Name = "lblHowToTitle";
            lblHowToTitle.Size = new Size(200, 30);
            lblHowToTitle.TabIndex = 0;
            lblHowToTitle.Text = "How to use FixFlow";
            // 
            // lblHowToSubtitle
            // 
            lblHowToSubtitle.Anchor = AnchorStyles.Left;
            lblHowToSubtitle.AutoSize = true;
            lblHowToSubtitle.BackColor = Color.Transparent;
            lblHowToSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHowToSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblHowToSubtitle.Location = new Point(20, 48);
            lblHowToSubtitle.Margin = new Padding(0, 0, 0, 14);
            lblHowToSubtitle.Name = "lblHowToSubtitle";
            lblHowToSubtitle.Size = new Size(495, 21);
            lblHowToSubtitle.TabIndex = 1;
            lblHowToSubtitle.Text = "Follow these steps for every new repair. Click a step to open that page.";
            // 
            // tlpSteps
            // 
            tlpSteps.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpSteps.AutoSize = true;
            tlpSteps.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpSteps.BackColor = Color.Transparent;
            tlpSteps.ColumnCount = 4;
            tlpSteps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpSteps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpSteps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpSteps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpSteps.Controls.Add(cardStep1, 0, 0);
            tlpSteps.Controls.Add(cardStep2, 1, 0);
            tlpSteps.Controls.Add(cardStep3, 2, 0);
            tlpSteps.Controls.Add(cardStep4, 3, 0);
            tlpSteps.Location = new Point(20, 83);
            tlpSteps.Margin = new Padding(0);
            tlpSteps.Name = "tlpSteps";
            tlpSteps.RowCount = 1;
            tlpSteps.RowStyles.Add(new RowStyle());
            tlpSteps.Size = new Size(689, 301);
            tlpSteps.TabIndex = 2;
            // 
            // cardStep1
            // 
            cardStep1.AutoSize = true;
            cardStep1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardStep1.BackColor = Color.Transparent;
            cardStep1.ColumnCount = 2;
            cardStep1.ColumnStyles.Add(new ColumnStyle());
            cardStep1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardStep1.Controls.Add(lblStep1Number, 0, 0);
            cardStep1.Controls.Add(lblStep1Title, 1, 0);
            cardStep1.Controls.Add(lblStep1Caption, 1, 1);
            cardStep1.Cursor = Cursors.Hand;
            cardStep1.Dock = DockStyle.Fill;
            cardStep1.FillColor = Color.FromArgb(248, 250, 252);
            cardStep1.Location = new Point(0, 0);
            cardStep1.Margin = new Padding(0, 0, 12, 0);
            cardStep1.Name = "cardStep1";
            cardStep1.Padding = new Padding(14, 12, 14, 12);
            cardStep1.RowCount = 2;
            cardStep1.RowStyles.Add(new RowStyle());
            cardStep1.RowStyles.Add(new RowStyle());
            cardStep1.Size = new Size(160, 301);
            cardStep1.TabIndex = 0;
            cardStep1.Click += step1_Click;
            // 
            // lblStep1Number
            // 
            lblStep1Number.Anchor = AnchorStyles.Left;
            lblStep1Number.BackColor = Color.FromArgb(37, 99, 235);
            lblStep1Number.Cursor = Cursors.Hand;
            lblStep1Number.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStep1Number.ForeColor = Color.White;
            lblStep1Number.Location = new Point(14, 135);
            lblStep1Number.Margin = new Padding(0, 0, 12, 0);
            lblStep1Number.Name = "lblStep1Number";
            cardStep1.SetRowSpan(lblStep1Number, 2);
            lblStep1Number.Size = new Size(30, 30);
            lblStep1Number.TabIndex = 0;
            lblStep1Number.Text = "1";
            lblStep1Number.TextAlign = ContentAlignment.MiddleCenter;
            lblStep1Number.Click += step1_Click;
            // 
            // lblStep1Title
            // 
            lblStep1Title.Anchor = AnchorStyles.Left;
            lblStep1Title.AutoSize = true;
            lblStep1Title.BackColor = Color.Transparent;
            lblStep1Title.Cursor = Cursors.Hand;
            lblStep1Title.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStep1Title.ForeColor = Color.FromArgb(15, 23, 42);
            lblStep1Title.Location = new Point(56, 12);
            lblStep1Title.Margin = new Padding(0);
            lblStep1Title.Name = "lblStep1Title";
            lblStep1Title.Size = new Size(90, 50);
            lblStep1Title.TabIndex = 1;
            lblStep1Title.Text = "Add a customer";
            lblStep1Title.Click += step1_Click;
            // 
            // lblStep1Caption
            // 
            lblStep1Caption.Anchor = AnchorStyles.Left;
            lblStep1Caption.AutoSize = true;
            lblStep1Caption.BackColor = Color.Transparent;
            lblStep1Caption.Cursor = Cursors.Hand;
            lblStep1Caption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStep1Caption.ForeColor = Color.FromArgb(100, 116, 139);
            lblStep1Caption.Location = new Point(56, 146);
            lblStep1Caption.Margin = new Padding(0, 2, 0, 0);
            lblStep1Caption.Name = "lblStep1Caption";
            lblStep1Caption.Size = new Size(82, 60);
            lblStep1Caption.TabIndex = 2;
            lblStep1Caption.Text = "Open the Customers page";
            lblStep1Caption.Click += step1_Click;
            // 
            // cardStep2
            // 
            cardStep2.AutoSize = true;
            cardStep2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardStep2.BackColor = Color.Transparent;
            cardStep2.ColumnCount = 2;
            cardStep2.ColumnStyles.Add(new ColumnStyle());
            cardStep2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardStep2.Controls.Add(lblStep2Number, 0, 0);
            cardStep2.Controls.Add(lblStep2Title, 1, 0);
            cardStep2.Controls.Add(lblStep2Caption, 1, 1);
            cardStep2.Cursor = Cursors.Hand;
            cardStep2.Dock = DockStyle.Fill;
            cardStep2.FillColor = Color.FromArgb(248, 250, 252);
            cardStep2.Location = new Point(172, 0);
            cardStep2.Margin = new Padding(0, 0, 12, 0);
            cardStep2.Name = "cardStep2";
            cardStep2.Padding = new Padding(14, 12, 14, 12);
            cardStep2.RowCount = 2;
            cardStep2.RowStyles.Add(new RowStyle());
            cardStep2.RowStyles.Add(new RowStyle());
            cardStep2.Size = new Size(160, 301);
            cardStep2.TabIndex = 1;
            cardStep2.Click += step2_Click;
            // 
            // lblStep2Number
            // 
            lblStep2Number.Anchor = AnchorStyles.Left;
            lblStep2Number.BackColor = Color.FromArgb(37, 99, 235);
            lblStep2Number.Cursor = Cursors.Hand;
            lblStep2Number.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStep2Number.ForeColor = Color.White;
            lblStep2Number.Location = new Point(14, 135);
            lblStep2Number.Margin = new Padding(0, 0, 12, 0);
            lblStep2Number.Name = "lblStep2Number";
            cardStep2.SetRowSpan(lblStep2Number, 2);
            lblStep2Number.Size = new Size(30, 30);
            lblStep2Number.TabIndex = 0;
            lblStep2Number.Text = "2";
            lblStep2Number.TextAlign = ContentAlignment.MiddleCenter;
            lblStep2Number.Click += step2_Click;
            // 
            // lblStep2Title
            // 
            lblStep2Title.Anchor = AnchorStyles.Left;
            lblStep2Title.AutoSize = true;
            lblStep2Title.BackColor = Color.Transparent;
            lblStep2Title.Cursor = Cursors.Hand;
            lblStep2Title.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStep2Title.ForeColor = Color.FromArgb(15, 23, 42);
            lblStep2Title.Location = new Point(56, 12);
            lblStep2Title.Margin = new Padding(0);
            lblStep2Title.Name = "lblStep2Title";
            lblStep2Title.Size = new Size(86, 75);
            lblStep2Title.TabIndex = 1;
            lblStep2Title.Text = "Register their device";
            lblStep2Title.Click += step2_Click;
            // 
            // lblStep2Caption
            // 
            lblStep2Caption.Anchor = AnchorStyles.Left;
            lblStep2Caption.AutoSize = true;
            lblStep2Caption.BackColor = Color.Transparent;
            lblStep2Caption.Cursor = Cursors.Hand;
            lblStep2Caption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStep2Caption.ForeColor = Color.FromArgb(100, 116, 139);
            lblStep2Caption.Location = new Point(56, 159);
            lblStep2Caption.Margin = new Padding(0, 2, 0, 0);
            lblStep2Caption.Name = "lblStep2Caption";
            lblStep2Caption.Size = new Size(74, 60);
            lblStep2Caption.TabIndex = 2;
            lblStep2Caption.Text = "Open the Devices page";
            lblStep2Caption.Click += step2_Click;
            // 
            // cardStep3
            // 
            cardStep3.AutoSize = true;
            cardStep3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardStep3.BackColor = Color.Transparent;
            cardStep3.ColumnCount = 2;
            cardStep3.ColumnStyles.Add(new ColumnStyle());
            cardStep3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardStep3.Controls.Add(lblStep3Number, 0, 0);
            cardStep3.Controls.Add(lblStep3Title, 1, 0);
            cardStep3.Controls.Add(lblStep3Caption, 1, 1);
            cardStep3.Cursor = Cursors.Hand;
            cardStep3.Dock = DockStyle.Fill;
            cardStep3.FillColor = Color.FromArgb(248, 250, 252);
            cardStep3.Location = new Point(344, 0);
            cardStep3.Margin = new Padding(0, 0, 12, 0);
            cardStep3.Name = "cardStep3";
            cardStep3.Padding = new Padding(14, 12, 14, 12);
            cardStep3.RowCount = 2;
            cardStep3.RowStyles.Add(new RowStyle());
            cardStep3.RowStyles.Add(new RowStyle());
            cardStep3.Size = new Size(160, 301);
            cardStep3.TabIndex = 2;
            cardStep3.Click += step3_Click;
            // 
            // lblStep3Number
            // 
            lblStep3Number.Anchor = AnchorStyles.Left;
            lblStep3Number.BackColor = Color.FromArgb(37, 99, 235);
            lblStep3Number.Cursor = Cursors.Hand;
            lblStep3Number.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStep3Number.ForeColor = Color.White;
            lblStep3Number.Location = new Point(14, 135);
            lblStep3Number.Margin = new Padding(0, 0, 12, 0);
            lblStep3Number.Name = "lblStep3Number";
            cardStep3.SetRowSpan(lblStep3Number, 2);
            lblStep3Number.Size = new Size(30, 30);
            lblStep3Number.TabIndex = 0;
            lblStep3Number.Text = "3";
            lblStep3Number.TextAlign = ContentAlignment.MiddleCenter;
            lblStep3Number.Click += step3_Click;
            // 
            // lblStep3Title
            // 
            lblStep3Title.Anchor = AnchorStyles.Left;
            lblStep3Title.AutoSize = true;
            lblStep3Title.BackColor = Color.Transparent;
            lblStep3Title.Cursor = Cursors.Hand;
            lblStep3Title.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStep3Title.ForeColor = Color.FromArgb(15, 23, 42);
            lblStep3Title.Location = new Point(56, 12);
            lblStep3Title.Margin = new Padding(0);
            lblStep3Title.Name = "lblStep3Title";
            lblStep3Title.Size = new Size(85, 75);
            lblStep3Title.TabIndex = 1;
            lblStep3Title.Text = "Create a repair job";
            lblStep3Title.Click += step3_Click;
            // 
            // lblStep3Caption
            // 
            lblStep3Caption.Anchor = AnchorStyles.Left;
            lblStep3Caption.AutoSize = true;
            lblStep3Caption.BackColor = Color.Transparent;
            lblStep3Caption.Cursor = Cursors.Hand;
            lblStep3Caption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStep3Caption.ForeColor = Color.FromArgb(100, 116, 139);
            lblStep3Caption.Location = new Point(56, 159);
            lblStep3Caption.Margin = new Padding(0, 2, 0, 0);
            lblStep3Caption.Name = "lblStep3Caption";
            lblStep3Caption.Size = new Size(89, 60);
            lblStep3Caption.TabIndex = 2;
            lblStep3Caption.Text = "Open the Repair Jobs page";
            lblStep3Caption.Click += step3_Click;
            // 
            // cardStep4
            // 
            cardStep4.AutoSize = true;
            cardStep4.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardStep4.BackColor = Color.Transparent;
            cardStep4.ColumnCount = 2;
            cardStep4.ColumnStyles.Add(new ColumnStyle());
            cardStep4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardStep4.Controls.Add(lblStep4Number, 0, 0);
            cardStep4.Controls.Add(lblStep4Title, 1, 0);
            cardStep4.Controls.Add(lblStep4Caption, 1, 1);
            cardStep4.Cursor = Cursors.Hand;
            cardStep4.Dock = DockStyle.Fill;
            cardStep4.FillColor = Color.FromArgb(248, 250, 252);
            cardStep4.Location = new Point(516, 0);
            cardStep4.Margin = new Padding(0, 0, 12, 0);
            cardStep4.Name = "cardStep4";
            cardStep4.Padding = new Padding(14, 12, 14, 12);
            cardStep4.RowCount = 2;
            cardStep4.RowStyles.Add(new RowStyle());
            cardStep4.RowStyles.Add(new RowStyle());
            cardStep4.Size = new Size(161, 301);
            cardStep4.TabIndex = 3;
            cardStep4.Click += step4_Click;
            // 
            // lblStep4Number
            // 
            lblStep4Number.Anchor = AnchorStyles.Left;
            lblStep4Number.BackColor = Color.FromArgb(37, 99, 235);
            lblStep4Number.Cursor = Cursors.Hand;
            lblStep4Number.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStep4Number.ForeColor = Color.White;
            lblStep4Number.Location = new Point(14, 135);
            lblStep4Number.Margin = new Padding(0, 0, 12, 0);
            lblStep4Number.Name = "lblStep4Number";
            cardStep4.SetRowSpan(lblStep4Number, 2);
            lblStep4Number.Size = new Size(30, 30);
            lblStep4Number.TabIndex = 0;
            lblStep4Number.Text = "4";
            lblStep4Number.TextAlign = ContentAlignment.MiddleCenter;
            lblStep4Number.Click += step4_Click;
            // 
            // lblStep4Title
            // 
            lblStep4Title.Anchor = AnchorStyles.Left;
            lblStep4Title.AutoSize = true;
            lblStep4Title.BackColor = Color.Transparent;
            lblStep4Title.Cursor = Cursors.Hand;
            lblStep4Title.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStep4Title.ForeColor = Color.FromArgb(15, 23, 42);
            lblStep4Title.Location = new Point(56, 12);
            lblStep4Title.Margin = new Padding(0);
            lblStep4Title.Name = "lblStep4Title";
            lblStep4Title.Size = new Size(90, 100);
            lblStep4Title.TabIndex = 1;
            lblStep4Title.Text = "Take payment and release";
            lblStep4Title.Click += step4_Click;
            // 
            // lblStep4Caption
            // 
            lblStep4Caption.Anchor = AnchorStyles.Left;
            lblStep4Caption.AutoSize = true;
            lblStep4Caption.BackColor = Color.Transparent;
            lblStep4Caption.Cursor = Cursors.Hand;
            lblStep4Caption.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStep4Caption.ForeColor = Color.FromArgb(100, 116, 139);
            lblStep4Caption.Location = new Point(56, 171);
            lblStep4Caption.Margin = new Padding(0, 2, 0, 0);
            lblStep4Caption.Name = "lblStep4Caption";
            lblStep4Caption.Size = new Size(75, 60);
            lblStep4Caption.TabIndex = 2;
            lblStep4Caption.Text = "Open the Payments page";
            lblStep4Caption.Click += step4_Click;
            // 
            // cardRecentJobs
            // 
            cardRecentJobs.BackColor = Color.Transparent;
            cardRecentJobs.ColumnCount = 1;
            cardRecentJobs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardRecentJobs.Controls.Add(lblRecentJobsTitle, 0, 0);
            cardRecentJobs.Controls.Add(dataGridView1, 0, 1);
            cardRecentJobs.Dock = DockStyle.Fill;
            cardRecentJobs.Location = new Point(24, 617);
            cardRecentJobs.Margin = new Padding(0, 0, 0, 16);
            cardRecentJobs.MinimumSize = new Size(0, 260);
            cardRecentJobs.Name = "cardRecentJobs";
            cardRecentJobs.Padding = new Padding(20, 16, 20, 16);
            cardRecentJobs.RowCount = 2;
            cardRecentJobs.RowStyles.Add(new RowStyle());
            cardRecentJobs.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardRecentJobs.Size = new Size(729, 260);
            cardRecentJobs.TabIndex = 2;
            // 
            // lblRecentJobsTitle
            // 
            lblRecentJobsTitle.Anchor = AnchorStyles.Left;
            lblRecentJobsTitle.AutoSize = true;
            lblRecentJobsTitle.BackColor = Color.Transparent;
            lblRecentJobsTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRecentJobsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRecentJobsTitle.Location = new Point(20, 16);
            lblRecentJobsTitle.Margin = new Padding(0, 0, 0, 2);
            lblRecentJobsTitle.Name = "lblRecentJobsTitle";
            lblRecentJobsTitle.Size = new Size(185, 30);
            lblRecentJobsTitle.TabIndex = 0;
            lblRecentJobsTitle.Text = "Recent repair jobs";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.Padding = new Padding(8, 9, 8, 9);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.Padding = new Padding(8);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(226, 232, 240);
            dataGridView1.Location = new Point(20, 60);
            dataGridView1.Margin = new Padding(0, 12, 0, 0);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(689, 184);
            dataGridView1.TabIndex = 1;
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1034, 591);
            Controls.Add(pnlContent);
            Controls.Add(pnlCustomerTitle);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(900, 560);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FixFlow Dashboard";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlCustomerTitle.ResumeLayout(false);
            pnlCustomerTitle.PerformLayout();
            pnlContent.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            tlpStats.ResumeLayout(false);
            tlpStats.PerformLayout();
            cardStatCustomers.ResumeLayout(false);
            cardStatCustomers.PerformLayout();
            cardStatDevices.ResumeLayout(false);
            cardStatDevices.PerformLayout();
            cardStatRepairs.ResumeLayout(false);
            cardStatRepairs.PerformLayout();
            cardStatRelease.ResumeLayout(false);
            cardStatRelease.PerformLayout();
            cardStatBalance.ResumeLayout(false);
            cardStatBalance.PerformLayout();
            cardHowTo.ResumeLayout(false);
            cardHowTo.PerformLayout();
            tlpSteps.ResumeLayout(false);
            tlpSteps.PerformLayout();
            cardStep1.ResumeLayout(false);
            cardStep1.PerformLayout();
            cardStep2.ResumeLayout(false);
            cardStep2.PerformLayout();
            cardStep3.ResumeLayout(false);
            cardStep3.PerformLayout();
            cardStep4.ResumeLayout(false);
            cardStep4.PerformLayout();
            cardRecentJobs.ResumeLayout(false);
            cardRecentJobs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ToolTip toolTip1 = null!;
        private Panel pnlSidebar = null!;
        private Label lblTitle = null!;
        private Label lblSidebarSubtitle = null!;
        private Label lblSidebarMenu = null!;
        private Button btnDashboard = null!;
        private Button btnCustomers = null!;
        private Button btnDevices = null!;
        private Button btnRepairJobs = null!;
        private Button btnPayments = null!;
        private Button btnHistory = null!;
        private Button btnExit = null!;
        private Panel pnlCustomerTitle = null!;
        private Label lblDashboardTL = null!;
        private Label lblPageSubtitle = null!;
        private Panel pnlTitleLine = null!;
        private Panel pnlContent = null!;
        private TableLayoutPanel tlpRoot = null!;
        private TableLayoutPanel tlpStats = null!;
        private Label lblTCustomers = null!;
        private TextBox txtTCustomers = null!;
        private CardPanel cardStatCustomers = null!;
        private Label lblTDevices = null!;
        private TextBox txtTDevices = null!;
        private CardPanel cardStatDevices = null!;
        private Label lblRepairs = null!;
        private TextBox txtRepairs = null!;
        private CardPanel cardStatRepairs = null!;
        private Label lblRelease = null!;
        private TextBox txtRelease = null!;
        private CardPanel cardStatRelease = null!;
        private Label lblBalance = null!;
        private TextBox txtBalance = null!;
        private CardPanel cardStatBalance = null!;
        private TableLayoutPanel tlpSteps = null!;
        private CardPanel cardStep1 = null!;
        private Label lblStep1Number = null!;
        private Label lblStep1Title = null!;
        private Label lblStep1Caption = null!;
        private CardPanel cardStep2 = null!;
        private Label lblStep2Number = null!;
        private Label lblStep2Title = null!;
        private Label lblStep2Caption = null!;
        private CardPanel cardStep3 = null!;
        private Label lblStep3Number = null!;
        private Label lblStep3Title = null!;
        private Label lblStep3Caption = null!;
        private CardPanel cardStep4 = null!;
        private Label lblStep4Number = null!;
        private Label lblStep4Title = null!;
        private Label lblStep4Caption = null!;
        private CardPanel cardHowTo = null!;
        private Label lblHowToTitle = null!;
        private Label lblHowToSubtitle = null!;
        private DataGridView dataGridView1 = null!;
        private CardPanel cardRecentJobs = null!;
        private Label lblRecentJobsTitle = null!;
    }
}
