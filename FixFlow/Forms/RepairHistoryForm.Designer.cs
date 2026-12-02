using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class RepairHistoryForm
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
            btnClear = new Button();
            btnReset = new Button();
            btnViewReceipt = new Button();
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
            pnlHistoryTitle = new Panel();
            lblHistoryTL = new Label();
            lblPageSubtitle = new Label();
            pnlTitleLine = new Panel();
            pnlContent = new Panel();
            tlpRoot = new TableLayoutPanel();
            cardFindRepair = new CardPanel();
            lblFindRepairTitle = new Label();
            lblFindRepairSubtitle = new Label();
            tlpStackFindRepair = new TableLayoutPanel();
            tlpFieldsFind = new TableLayoutPanel();
            tlpCellSearch = new TableLayoutPanel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblHintSearch = new Label();
            tlpCellStatusFilter = new TableLayoutPanel();
            lblFilterStatus = new Label();
            cboStatusFilter = new ComboBox();
            lblHintStatusFilter = new Label();
            flpButtonsFind = new FlowLayoutPanel();
            btnSearch = new Button();
            cardRepairHistory = new CardPanel();
            lblRepairHistoryTitle = new Label();
            lblRepairHistorySubtitle = new Label();
            tlpStackRepairHistory = new TableLayoutPanel();
            flpButtonsReceipt = new FlowLayoutPanel();
            dgvRepairHistory = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            pnlSidebar.SuspendLayout();
            pnlHistoryTitle.SuspendLayout();
            pnlContent.SuspendLayout();
            tlpRoot.SuspendLayout();
            cardFindRepair.SuspendLayout();
            tlpStackFindRepair.SuspendLayout();
            tlpFieldsFind.SuspendLayout();
            tlpCellSearch.SuspendLayout();
            tlpCellStatusFilter.SuspendLayout();
            flpButtonsFind.SuspendLayout();
            cardRepairHistory.SuspendLayout();
            tlpStackRepairHistory.SuspendLayout();
            flpButtonsReceipt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRepairHistory).BeginInit();
            SuspendLayout();
            // 
            // toolTip1
            // 
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 400;
            toolTip1.ReshowDelay = 200;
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
            btnClear.Location = new Point(110, 0);
            btnClear.Margin = new Padding(0, 0, 10, 0);
            btnClear.MinimumSize = new Size(100, 38);
            btnClear.Name = "btnClear";
            btnClear.Padding = new Padding(12, 4, 12, 4);
            btnClear.Size = new Size(100, 43);
            btnClear.TabIndex = 1;
            btnClear.Text = "Clear";
            btnClear.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnClear, "Empty the search box");
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnReset
            // 
            btnReset.AutoSize = true;
            btnReset.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnReset.BackColor = Color.White;
            btnReset.Cursor = Cursors.Hand;
            btnReset.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnReset.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnReset.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReset.ForeColor = Color.FromArgb(51, 65, 85);
            btnReset.Location = new Point(220, 0);
            btnReset.Margin = new Padding(0, 0, 10, 0);
            btnReset.MinimumSize = new Size(100, 38);
            btnReset.Name = "btnReset";
            btnReset.Padding = new Padding(12, 4, 12, 4);
            btnReset.Size = new Size(100, 43);
            btnReset.TabIndex = 2;
            btnReset.Text = "Reset";
            btnReset.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnReset, "Clear the search AND show all statuses again");
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnViewReceipt
            // 
            btnViewReceipt.AutoSize = true;
            btnViewReceipt.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnViewReceipt.BackColor = Color.FromArgb(37, 99, 235);
            btnViewReceipt.Cursor = Cursors.Hand;
            btnViewReceipt.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            btnViewReceipt.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnViewReceipt.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnViewReceipt.FlatStyle = FlatStyle.Flat;
            btnViewReceipt.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnViewReceipt.ForeColor = Color.White;
            btnViewReceipt.Location = new Point(0, 0);
            btnViewReceipt.Margin = new Padding(0, 0, 10, 0);
            btnViewReceipt.MinimumSize = new Size(100, 38);
            btnViewReceipt.Name = "btnViewReceipt";
            btnViewReceipt.Padding = new Padding(12, 4, 12, 4);
            btnViewReceipt.Size = new Size(145, 43);
            btnViewReceipt.TabIndex = 0;
            btnViewReceipt.Text = "View Receipt";
            btnViewReceipt.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnViewReceipt, "Show the receipt for the row selected in the table");
            btnViewReceipt.UseVisualStyleBackColor = false;
            btnViewReceipt.Click += btnViewReceipt_Click;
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
            btnHistory.BackColor = Color.FromArgb(37, 99, 235);
            btnHistory.Cursor = Cursors.Hand;
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatAppearance.MouseDownBackColor = Color.FromArgb(37, 99, 235);
            btnHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHistory.ForeColor = Color.White;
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
            // pnlHistoryTitle
            // 
            pnlHistoryTitle.BackColor = Color.White;
            pnlHistoryTitle.Controls.Add(lblHistoryTL);
            pnlHistoryTitle.Controls.Add(lblPageSubtitle);
            pnlHistoryTitle.Controls.Add(pnlTitleLine);
            pnlHistoryTitle.Dock = DockStyle.Top;
            pnlHistoryTitle.Location = new Point(236, 0);
            pnlHistoryTitle.Name = "pnlHistoryTitle";
            pnlHistoryTitle.Size = new Size(798, 84);
            pnlHistoryTitle.TabIndex = 1;
            pnlHistoryTitle.Paint += pnlHistoryTitle_Paint;
            // 
            // lblHistoryTL
            // 
            lblHistoryTL.AutoSize = true;
            lblHistoryTL.BackColor = Color.Transparent;
            lblHistoryTL.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHistoryTL.ForeColor = Color.FromArgb(15, 23, 42);
            lblHistoryTL.Location = new Point(28, 12);
            lblHistoryTL.Name = "lblHistoryTL";
            lblHistoryTL.Size = new Size(117, 41);
            lblHistoryTL.TabIndex = 0;
            lblHistoryTL.Text = "History";
            lblHistoryTL.Click += lblHistoryTL_Click;
            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.BackColor = Color.Transparent;
            lblPageSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPageSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblPageSubtitle.Location = new Point(30, 50);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(339, 23);
            lblPageSubtitle.TabIndex = 1;
            lblPageSubtitle.Text = "Search every repair job and view its receipt.";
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
            tlpRoot.Controls.Add(cardFindRepair, 0, 0);
            tlpRoot.Controls.Add(cardRepairHistory, 0, 1);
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
            // cardFindRepair
            // 
            cardFindRepair.AutoSize = true;
            cardFindRepair.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardFindRepair.BackColor = Color.Transparent;
            cardFindRepair.ColumnCount = 1;
            cardFindRepair.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardFindRepair.Controls.Add(lblFindRepairTitle, 0, 0);
            cardFindRepair.Controls.Add(lblFindRepairSubtitle, 0, 1);
            cardFindRepair.Controls.Add(tlpStackFindRepair, 0, 2);
            cardFindRepair.Dock = DockStyle.Fill;
            cardFindRepair.Location = new Point(24, 20);
            cardFindRepair.Margin = new Padding(0, 0, 0, 16);
            cardFindRepair.Name = "cardFindRepair";
            cardFindRepair.Padding = new Padding(20, 16, 20, 16);
            cardFindRepair.RowCount = 3;
            cardFindRepair.RowStyles.Add(new RowStyle());
            cardFindRepair.RowStyles.Add(new RowStyle());
            cardFindRepair.RowStyles.Add(new RowStyle());
            cardFindRepair.Size = new Size(729, 239);
            cardFindRepair.TabIndex = 0;
            // 
            // lblFindRepairTitle
            // 
            lblFindRepairTitle.Anchor = AnchorStyles.Left;
            lblFindRepairTitle.AutoSize = true;
            lblFindRepairTitle.BackColor = Color.Transparent;
            lblFindRepairTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFindRepairTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblFindRepairTitle.Location = new Point(20, 16);
            lblFindRepairTitle.Margin = new Padding(0, 0, 0, 2);
            lblFindRepairTitle.Name = "lblFindRepairTitle";
            lblFindRepairTitle.Size = new Size(133, 30);
            lblFindRepairTitle.TabIndex = 0;
            lblFindRepairTitle.Text = "Find a repair";
            // 
            // lblFindRepairSubtitle
            // 
            lblFindRepairSubtitle.Anchor = AnchorStyles.Left;
            lblFindRepairSubtitle.AutoSize = true;
            lblFindRepairSubtitle.BackColor = Color.Transparent;
            lblFindRepairSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFindRepairSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblFindRepairSubtitle.Location = new Point(20, 48);
            lblFindRepairSubtitle.Margin = new Padding(0, 0, 0, 14);
            lblFindRepairSubtitle.Name = "lblFindRepairSubtitle";
            lblFindRepairSubtitle.Size = new Size(314, 21);
            lblFindRepairSubtitle.TabIndex = 1;
            lblFindRepairSubtitle.Text = "Type something and press Search (or Enter).";
            // 
            // tlpStackFindRepair
            // 
            tlpStackFindRepair.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpStackFindRepair.AutoSize = true;
            tlpStackFindRepair.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpStackFindRepair.BackColor = Color.Transparent;
            tlpStackFindRepair.ColumnCount = 1;
            tlpStackFindRepair.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStackFindRepair.Controls.Add(tlpFieldsFind, 0, 0);
            tlpStackFindRepair.Controls.Add(flpButtonsFind, 0, 1);
            tlpStackFindRepair.Location = new Point(20, 83);
            tlpStackFindRepair.Margin = new Padding(0);
            tlpStackFindRepair.Name = "tlpStackFindRepair";
            tlpStackFindRepair.RowCount = 2;
            tlpStackFindRepair.RowStyles.Add(new RowStyle());
            tlpStackFindRepair.RowStyles.Add(new RowStyle());
            tlpStackFindRepair.Size = new Size(689, 140);
            tlpStackFindRepair.TabIndex = 2;
            // 
            // tlpFieldsFind
            // 
            tlpFieldsFind.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpFieldsFind.AutoSize = true;
            tlpFieldsFind.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFieldsFind.BackColor = Color.Transparent;
            tlpFieldsFind.ColumnCount = 2;
            tlpFieldsFind.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFieldsFind.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFieldsFind.Controls.Add(tlpCellSearch, 0, 0);
            tlpFieldsFind.Controls.Add(tlpCellStatusFilter, 1, 0);
            tlpFieldsFind.Location = new Point(0, 0);
            tlpFieldsFind.Margin = new Padding(0);
            tlpFieldsFind.Name = "tlpFieldsFind";
            tlpFieldsFind.RowCount = 1;
            tlpFieldsFind.RowStyles.Add(new RowStyle());
            tlpFieldsFind.Size = new Size(689, 93);
            tlpFieldsFind.TabIndex = 0;
            // 
            // tlpCellSearch
            // 
            tlpCellSearch.AutoSize = true;
            tlpCellSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellSearch.BackColor = Color.Transparent;
            tlpCellSearch.ColumnCount = 1;
            tlpCellSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellSearch.Controls.Add(lblSearch, 0, 0);
            tlpCellSearch.Controls.Add(txtSearch, 0, 1);
            tlpCellSearch.Controls.Add(lblHintSearch, 0, 2);
            tlpCellSearch.Dock = DockStyle.Fill;
            tlpCellSearch.Location = new Point(0, 0);
            tlpCellSearch.Margin = new Padding(0, 0, 16, 12);
            tlpCellSearch.Name = "tlpCellSearch";
            tlpCellSearch.RowCount = 3;
            tlpCellSearch.RowStyles.Add(new RowStyle());
            tlpCellSearch.RowStyles.Add(new RowStyle());
            tlpCellSearch.RowStyles.Add(new RowStyle());
            tlpCellSearch.Size = new Size(328, 81);
            tlpCellSearch.TabIndex = 0;
            // 
            // lblSearch
            // 
            lblSearch.Anchor = AnchorStyles.Left;
            lblSearch.AutoSize = true;
            lblSearch.BackColor = Color.Transparent;
            lblSearch.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.FromArgb(51, 65, 85);
            lblSearch.Location = new Point(0, 0);
            lblSearch.Margin = new Padding(0, 0, 0, 4);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(59, 21);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search";
            lblSearch.Click += lblSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.ForeColor = Color.FromArgb(15, 23, 42);
            txtSearch.Location = new Point(0, 25);
            txtSearch.Margin = new Padding(0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Customer name, device or repair ID";
            txtSearch.Size = new Size(328, 31);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblHintSearch
            // 
            lblHintSearch.Anchor = AnchorStyles.Left;
            lblHintSearch.AutoSize = true;
            lblHintSearch.BackColor = Color.Transparent;
            lblHintSearch.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHintSearch.ForeColor = Color.FromArgb(100, 116, 139);
            lblHintSearch.Location = new Point(0, 60);
            lblHintSearch.Margin = new Padding(0, 3, 0, 0);
            lblHintSearch.Name = "lblHintSearch";
            lblHintSearch.Size = new Size(279, 20);
            lblHintSearch.TabIndex = 2;
            lblHintSearch.Text = "Search by Customer, Device, or Repair ID";
            // 
            // tlpCellStatusFilter
            // 
            tlpCellStatusFilter.AutoSize = true;
            tlpCellStatusFilter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellStatusFilter.BackColor = Color.Transparent;
            tlpCellStatusFilter.ColumnCount = 1;
            tlpCellStatusFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellStatusFilter.Controls.Add(lblFilterStatus, 0, 0);
            tlpCellStatusFilter.Controls.Add(cboStatusFilter, 0, 1);
            tlpCellStatusFilter.Controls.Add(lblHintStatusFilter, 0, 2);
            tlpCellStatusFilter.Dock = DockStyle.Fill;
            tlpCellStatusFilter.Location = new Point(344, 0);
            tlpCellStatusFilter.Margin = new Padding(0, 0, 16, 12);
            tlpCellStatusFilter.Name = "tlpCellStatusFilter";
            tlpCellStatusFilter.RowCount = 3;
            tlpCellStatusFilter.RowStyles.Add(new RowStyle());
            tlpCellStatusFilter.RowStyles.Add(new RowStyle());
            tlpCellStatusFilter.RowStyles.Add(new RowStyle());
            tlpCellStatusFilter.Size = new Size(329, 81);
            tlpCellStatusFilter.TabIndex = 1;
            // 
            // lblFilterStatus
            // 
            lblFilterStatus.Anchor = AnchorStyles.Left;
            lblFilterStatus.AutoSize = true;
            lblFilterStatus.BackColor = Color.Transparent;
            lblFilterStatus.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFilterStatus.ForeColor = Color.FromArgb(51, 65, 85);
            lblFilterStatus.Location = new Point(0, 0);
            lblFilterStatus.Margin = new Padding(0, 0, 0, 4);
            lblFilterStatus.Name = "lblFilterStatus";
            lblFilterStatus.Size = new Size(163, 21);
            lblFilterStatus.TabIndex = 0;
            lblFilterStatus.Text = "Filter by Status Items";
            lblFilterStatus.Click += lblFilterStatus_Click;
            // 
            // cboStatusFilter
            // 
            cboStatusFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboStatusFilter.DropDownWidth = 380;
            cboStatusFilter.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboStatusFilter.FormattingEnabled = true;
            cboStatusFilter.Location = new Point(0, 25);
            cboStatusFilter.Margin = new Padding(0);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.Size = new Size(329, 31);
            cboStatusFilter.TabIndex = 1;
            cboStatusFilter.SelectedIndexChanged += cboStatusFilter_SelectedIndexChanged;
            // 
            // lblHintStatusFilter
            // 
            lblHintStatusFilter.Anchor = AnchorStyles.Left;
            lblHintStatusFilter.AutoSize = true;
            lblHintStatusFilter.BackColor = Color.Transparent;
            lblHintStatusFilter.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHintStatusFilter.ForeColor = Color.FromArgb(100, 116, 139);
            lblHintStatusFilter.Location = new Point(0, 61);
            lblHintStatusFilter.Margin = new Padding(0, 3, 0, 0);
            lblHintStatusFilter.Name = "lblHintStatusFilter";
            lblHintStatusFilter.Size = new Size(252, 20);
            lblHintStatusFilter.TabIndex = 2;
            lblHintStatusFilter.Text = "Pick a status to show only those jobs.";
            // 
            // flpButtonsFind
            // 
            flpButtonsFind.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flpButtonsFind.AutoSize = true;
            flpButtonsFind.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpButtonsFind.BackColor = Color.Transparent;
            flpButtonsFind.Controls.Add(btnSearch);
            flpButtonsFind.Controls.Add(btnClear);
            flpButtonsFind.Controls.Add(btnReset);
            flpButtonsFind.Location = new Point(0, 97);
            flpButtonsFind.Margin = new Padding(0, 4, 0, 0);
            flpButtonsFind.Name = "flpButtonsFind";
            flpButtonsFind.Size = new Size(689, 43);
            flpButtonsFind.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.AutoSize = true;
            btnSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSearch.BackColor = Color.FromArgb(37, 99, 235);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            btnSearch.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(0, 0);
            btnSearch.Margin = new Padding(0, 0, 10, 0);
            btnSearch.MinimumSize = new Size(100, 38);
            btnSearch.Name = "btnSearch";
            btnSearch.Padding = new Padding(12, 4, 12, 4);
            btnSearch.Size = new Size(100, 43);
            btnSearch.TabIndex = 0;
            btnSearch.Text = "Search";
            btnSearch.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // cardRepairHistory
            // 
            cardRepairHistory.BackColor = Color.Transparent;
            cardRepairHistory.ColumnCount = 1;
            cardRepairHistory.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardRepairHistory.Controls.Add(lblRepairHistoryTitle, 0, 0);
            cardRepairHistory.Controls.Add(lblRepairHistorySubtitle, 0, 1);
            cardRepairHistory.Controls.Add(tlpStackRepairHistory, 0, 2);
            cardRepairHistory.Dock = DockStyle.Fill;
            cardRepairHistory.Location = new Point(24, 275);
            cardRepairHistory.Margin = new Padding(0, 0, 0, 16);
            cardRepairHistory.MinimumSize = new Size(0, 260);
            cardRepairHistory.Name = "cardRepairHistory";
            cardRepairHistory.Padding = new Padding(20, 16, 20, 16);
            cardRepairHistory.RowCount = 3;
            cardRepairHistory.RowStyles.Add(new RowStyle());
            cardRepairHistory.RowStyles.Add(new RowStyle());
            cardRepairHistory.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardRepairHistory.Size = new Size(729, 301);
            cardRepairHistory.TabIndex = 1;
            // 
            // lblRepairHistoryTitle
            // 
            lblRepairHistoryTitle.Anchor = AnchorStyles.Left;
            lblRepairHistoryTitle.AutoSize = true;
            lblRepairHistoryTitle.BackColor = Color.Transparent;
            lblRepairHistoryTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepairHistoryTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRepairHistoryTitle.Location = new Point(20, 16);
            lblRepairHistoryTitle.Margin = new Padding(0, 0, 0, 2);
            lblRepairHistoryTitle.Name = "lblRepairHistoryTitle";
            lblRepairHistoryTitle.Size = new Size(146, 30);
            lblRepairHistoryTitle.TabIndex = 0;
            lblRepairHistoryTitle.Text = "Repair history";
            // 
            // lblRepairHistorySubtitle
            // 
            lblRepairHistorySubtitle.Anchor = AnchorStyles.Left;
            lblRepairHistorySubtitle.AutoSize = true;
            lblRepairHistorySubtitle.BackColor = Color.Transparent;
            lblRepairHistorySubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepairHistorySubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblRepairHistorySubtitle.Location = new Point(20, 48);
            lblRepairHistorySubtitle.Margin = new Padding(0, 0, 0, 14);
            lblRepairHistorySubtitle.Name = "lblRepairHistorySubtitle";
            lblRepairHistorySubtitle.Size = new Size(359, 21);
            lblRepairHistorySubtitle.TabIndex = 1;
            lblRepairHistorySubtitle.Text = "Select a row, then press View Receipt to see its bill.";
            // 
            // tlpStackRepairHistory
            // 
            tlpStackRepairHistory.BackColor = Color.Transparent;
            tlpStackRepairHistory.ColumnCount = 1;
            tlpStackRepairHistory.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStackRepairHistory.Controls.Add(flpButtonsReceipt, 0, 0);
            tlpStackRepairHistory.Controls.Add(dgvRepairHistory, 0, 1);
            tlpStackRepairHistory.Dock = DockStyle.Fill;
            tlpStackRepairHistory.Location = new Point(20, 83);
            tlpStackRepairHistory.Margin = new Padding(0);
            tlpStackRepairHistory.Name = "tlpStackRepairHistory";
            tlpStackRepairHistory.RowCount = 2;
            tlpStackRepairHistory.RowStyles.Add(new RowStyle());
            tlpStackRepairHistory.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStackRepairHistory.Size = new Size(689, 202);
            tlpStackRepairHistory.TabIndex = 2;
            // 
            // flpButtonsReceipt
            // 
            flpButtonsReceipt.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flpButtonsReceipt.AutoSize = true;
            flpButtonsReceipt.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpButtonsReceipt.BackColor = Color.Transparent;
            flpButtonsReceipt.Controls.Add(btnViewReceipt);
            flpButtonsReceipt.Location = new Point(0, 4);
            flpButtonsReceipt.Margin = new Padding(0, 4, 0, 0);
            flpButtonsReceipt.Name = "flpButtonsReceipt";
            flpButtonsReceipt.Size = new Size(689, 43);
            flpButtonsReceipt.TabIndex = 0;
            // 
            // dgvRepairHistory
            // 
            dgvRepairHistory.AllowUserToAddRows = false;
            dgvRepairHistory.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvRepairHistory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRepairHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRepairHistory.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dgvRepairHistory.BackgroundColor = Color.White;
            dgvRepairHistory.BorderStyle = BorderStyle.None;
            dgvRepairHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRepairHistory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.Padding = new Padding(8, 9, 8, 9);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRepairHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRepairHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRepairHistory.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.Padding = new Padding(8);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvRepairHistory.DefaultCellStyle = dataGridViewCellStyle3;
            dgvRepairHistory.Dock = DockStyle.Fill;
            dgvRepairHistory.EnableHeadersVisualStyles = false;
            dgvRepairHistory.GridColor = Color.FromArgb(226, 232, 240);
            dgvRepairHistory.Location = new Point(0, 47);
            dgvRepairHistory.Margin = new Padding(0);
            dgvRepairHistory.MultiSelect = false;
            dgvRepairHistory.Name = "dgvRepairHistory";
            dgvRepairHistory.ReadOnly = true;
            dgvRepairHistory.RowHeadersVisible = false;
            dgvRepairHistory.RowHeadersWidth = 51;
            dgvRepairHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRepairHistory.Size = new Size(689, 155);
            dgvRepairHistory.TabIndex = 1;
            dgvRepairHistory.CellContentClick += dgvRepairHistory_CellContentClick;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.FillWeight = 45F;
            dataGridViewTextBoxColumn1.HeaderText = "ID";
            dataGridViewTextBoxColumn1.MinimumWidth = 55;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.FillWeight = 110F;
            dataGridViewTextBoxColumn2.HeaderText = "Name";
            dataGridViewTextBoxColumn2.MinimumWidth = 55;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.FillWeight = 110F;
            dataGridViewTextBoxColumn3.HeaderText = "Details";
            dataGridViewTextBoxColumn3.MinimumWidth = 55;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.FillWeight = 85F;
            dataGridViewTextBoxColumn4.HeaderText = "Status";
            dataGridViewTextBoxColumn4.MinimumWidth = 55;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // RepairHistoryForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1034, 591);
            Controls.Add(pnlContent);
            Controls.Add(pnlHistoryTitle);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(900, 560);
            Name = "RepairHistoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Repair History | FixFlow";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlHistoryTitle.ResumeLayout(false);
            pnlHistoryTitle.PerformLayout();
            pnlContent.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            cardFindRepair.ResumeLayout(false);
            cardFindRepair.PerformLayout();
            tlpStackFindRepair.ResumeLayout(false);
            tlpStackFindRepair.PerformLayout();
            tlpFieldsFind.ResumeLayout(false);
            tlpFieldsFind.PerformLayout();
            tlpCellSearch.ResumeLayout(false);
            tlpCellSearch.PerformLayout();
            tlpCellStatusFilter.ResumeLayout(false);
            tlpCellStatusFilter.PerformLayout();
            flpButtonsFind.ResumeLayout(false);
            flpButtonsFind.PerformLayout();
            cardRepairHistory.ResumeLayout(false);
            cardRepairHistory.PerformLayout();
            tlpStackRepairHistory.ResumeLayout(false);
            tlpStackRepairHistory.PerformLayout();
            flpButtonsReceipt.ResumeLayout(false);
            flpButtonsReceipt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRepairHistory).EndInit();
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
        private Panel pnlHistoryTitle = null!;
        private Label lblHistoryTL = null!;
        private Label lblPageSubtitle = null!;
        private Panel pnlTitleLine = null!;
        private Panel pnlContent = null!;
        private TableLayoutPanel tlpRoot = null!;
        private TextBox txtSearch = null!;
        private Label lblSearch = null!;
        private Label lblFilterStatus = null!;
        private ComboBox cboStatusFilter = null!;
        private TableLayoutPanel tlpFieldsFind = null!;
        private TableLayoutPanel tlpCellSearch = null!;
        private Label lblHintSearch = null!;
        private TableLayoutPanel tlpCellStatusFilter = null!;
        private Label lblHintStatusFilter = null!;
        private Button btnSearch = null!;
        private Button btnClear = null!;
        private Button btnReset = null!;
        private FlowLayoutPanel flpButtonsFind = null!;
        private TableLayoutPanel tlpStackFindRepair = null!;
        private CardPanel cardFindRepair = null!;
        private Label lblFindRepairTitle = null!;
        private Label lblFindRepairSubtitle = null!;
        private Button btnViewReceipt = null!;
        private DataGridView dgvRepairHistory = null!;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1 = null!;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2 = null!;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3 = null!;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4 = null!;
        private FlowLayoutPanel flpButtonsReceipt = null!;
        private TableLayoutPanel tlpStackRepairHistory = null!;
        private CardPanel cardRepairHistory = null!;
        private Label lblRepairHistoryTitle = null!;
        private Label lblRepairHistorySubtitle = null!;
    }
}
