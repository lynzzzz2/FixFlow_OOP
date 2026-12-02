using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class PaymentForm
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
            btnSaveCost = new Button();
            btnAdd = new Button();
            btnClear = new Button();
            btnRelease = new Button();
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
            pnlPaymentTitle = new Panel();
            lblPaymentTL = new Label();
            lblPageSubtitle = new Label();
            pnlTitleLine = new Panel();
            pnlContent = new Panel();
            tlpRoot = new TableLayoutPanel();
            cardChooseJob = new CardPanel();
            lblChooseJobTitle = new Label();
            tlpFieldsJob = new TableLayoutPanel();
            tlpCellRepairJob = new TableLayoutPanel();
            lblRepairJob = new Label();
            cboRepairJob = new ComboBox();
            lblHintRepairJob = new Label();
            tlpCellCustomer = new TableLayoutPanel();
            lblCustomer = new Label();
            txtCustomer = new TextBox();
            tlpCellDevice = new TableLayoutPanel();
            lblDevice = new Label();
            txtDevice = new TextBox();
            tlpCellCurrentStatus = new TableLayoutPanel();
            lblCurrentStatus = new Label();
            txtCurrentStatus = new TextBox();
            tlpTwoCardsMoney = new TableLayoutPanel();
            cardCosts = new CardPanel();
            lblCostsTitle = new Label();
            lblCostsSubtitle = new Label();
            tlpStackCosts = new TableLayoutPanel();
            tlpFieldsCost = new TableLayoutPanel();
            tlpCellLaborCost = new TableLayoutPanel();
            lblLaborCost = new Label();
            txtLaborCost = new TextBox();
            lblHintLaborCost = new Label();
            tlpCellPartsCost = new TableLayoutPanel();
            lblPartsCost = new Label();
            txtPartsCost = new TextBox();
            lblHintPartsCost = new Label();
            flpButtonsCost = new FlowLayoutPanel();
            cardRecordPayment = new CardPanel();
            lblRecordPaymentTitle = new Label();
            lblRecordPaymentSubtitle = new Label();
            tlpStackRecordPayment = new TableLayoutPanel();
            tlpFieldsPay = new TableLayoutPanel();
            tlpCellAmountPaid = new TableLayoutPanel();
            lblAmountPaid = new Label();
            txtAmountPaid = new TextBox();
            tlpCellPaymentMethod = new TableLayoutPanel();
            lblPaymentMethod = new Label();
            cboPaymentMethod = new ComboBox();
            tlpCellPaymentDate = new TableLayoutPanel();
            lblPaymentDate = new Label();
            dtpPaymentDate = new DateTimePicker();
            flpButtonsPay = new FlowLayoutPanel();
            cardSummary = new CardPanel();
            lblSummaryTitle = new Label();
            lblSummarySubtitle = new Label();
            tlpStackSummary = new TableLayoutPanel();
            tlpTiles = new TableLayoutPanel();
            cardTileTotalCost = new CardPanel();
            lblTotalCost = new Label();
            txtTotalCost = new TextBox();
            cardTilePaid = new CardPanel();
            lblTotalPaidSoFar = new Label();
            txtTotalPaidSoFar = new TextBox();
            cardTileBalance = new CardPanel();
            lblRemainingBalance = new Label();
            txtRemainingBalance = new TextBox();
            cardTileStatus = new CardPanel();
            lblPaymentStatus = new Label();
            txtPaymentStatus = new TextBox();
            flpRelease = new FlowLayoutPanel();
            lblReleaseHint = new Label();
            cardPaymentList = new CardPanel();
            lblPaymentListTitle = new Label();
            lblPaymentListSubtitle = new Label();
            dgvPayments = new DataGridView();
            dgvPaymentID = new DataGridViewTextBoxColumn();
            dgvPaymentDate = new DataGridViewTextBoxColumn();
            dgvAmount = new DataGridViewTextBoxColumn();
            dgvPaymentMethod = new DataGridViewTextBoxColumn();
            pnlSidebar.SuspendLayout();
            pnlPaymentTitle.SuspendLayout();
            pnlContent.SuspendLayout();
            tlpRoot.SuspendLayout();
            cardChooseJob.SuspendLayout();
            tlpFieldsJob.SuspendLayout();
            tlpCellRepairJob.SuspendLayout();
            tlpCellCustomer.SuspendLayout();
            tlpCellDevice.SuspendLayout();
            tlpCellCurrentStatus.SuspendLayout();
            tlpTwoCardsMoney.SuspendLayout();
            cardCosts.SuspendLayout();
            tlpStackCosts.SuspendLayout();
            tlpFieldsCost.SuspendLayout();
            tlpCellLaborCost.SuspendLayout();
            tlpCellPartsCost.SuspendLayout();
            flpButtonsCost.SuspendLayout();
            cardRecordPayment.SuspendLayout();
            tlpStackRecordPayment.SuspendLayout();
            tlpFieldsPay.SuspendLayout();
            tlpCellAmountPaid.SuspendLayout();
            tlpCellPaymentMethod.SuspendLayout();
            tlpCellPaymentDate.SuspendLayout();
            flpButtonsPay.SuspendLayout();
            cardSummary.SuspendLayout();
            tlpStackSummary.SuspendLayout();
            tlpTiles.SuspendLayout();
            cardTileTotalCost.SuspendLayout();
            cardTilePaid.SuspendLayout();
            cardTileBalance.SuspendLayout();
            cardTileStatus.SuspendLayout();
            flpRelease.SuspendLayout();
            cardPaymentList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            SuspendLayout();
            // 
            // toolTip1
            // 
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 400;
            toolTip1.ReshowDelay = 200;
            // 
            // btnSaveCost
            // 
            btnSaveCost.AutoSize = true;
            btnSaveCost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSaveCost.BackColor = Color.FromArgb(37, 99, 235);
            btnSaveCost.Cursor = Cursors.Hand;
            btnSaveCost.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            btnSaveCost.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnSaveCost.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnSaveCost.FlatStyle = FlatStyle.Flat;
            btnSaveCost.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveCost.ForeColor = Color.White;
            btnSaveCost.Location = new Point(0, 0);
            btnSaveCost.Margin = new Padding(0, 0, 10, 0);
            btnSaveCost.MinimumSize = new Size(100, 38);
            btnSaveCost.Name = "btnSaveCost";
            btnSaveCost.Padding = new Padding(12, 4, 12, 4);
            btnSaveCost.Size = new Size(121, 43);
            btnSaveCost.TabIndex = 0;
            btnSaveCost.Text = "Save Cost";
            btnSaveCost.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnSaveCost, "Save the labor and parts costs for this job");
            btnSaveCost.UseVisualStyleBackColor = false;
            btnSaveCost.Click += btnSaveCost_Click;
            // 
            // btnAdd
            // 
            btnAdd.AutoSize = true;
            btnAdd.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdd.BackColor = Color.FromArgb(22, 163, 74);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(22, 163, 74);
            btnAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 83, 45);
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(0, 0);
            btnAdd.Margin = new Padding(0, 0, 10, 0);
            btnAdd.MinimumSize = new Size(100, 38);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(12, 4, 12, 4);
            btnAdd.Size = new Size(100, 43);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Record";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnAdd, "Record the payment entered on this card");
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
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
            toolTip1.SetToolTip(btnClear, "Empty the payment boxes");
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnRelease
            // 
            btnRelease.AutoSize = true;
            btnRelease.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRelease.BackColor = Color.FromArgb(22, 163, 74);
            btnRelease.Cursor = Cursors.Hand;
            btnRelease.FlatAppearance.BorderColor = Color.FromArgb(22, 163, 74);
            btnRelease.FlatAppearance.MouseDownBackColor = Color.FromArgb(20, 83, 45);
            btnRelease.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnRelease.FlatStyle = FlatStyle.Flat;
            btnRelease.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRelease.ForeColor = Color.White;
            btnRelease.Location = new Point(0, 0);
            btnRelease.Margin = new Padding(0);
            btnRelease.MinimumSize = new Size(100, 38);
            btnRelease.Name = "btnRelease";
            btnRelease.Padding = new Padding(12, 4, 12, 4);
            btnRelease.Size = new Size(104, 43);
            btnRelease.TabIndex = 0;
            btnRelease.Text = "Release";
            btnRelease.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnRelease, "Hand the device back to the customer (needs status Completed and a zero balance)");
            btnRelease.UseVisualStyleBackColor = false;
            btnRelease.Click += btnRelease_Click;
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
            pnlSidebar.Size = new Size(236, 1055);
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
            btnPayments.BackColor = Color.FromArgb(37, 99, 235);
            btnPayments.Cursor = Cursors.Hand;
            btnPayments.FlatAppearance.BorderSize = 0;
            btnPayments.FlatAppearance.MouseDownBackColor = Color.FromArgb(37, 99, 235);
            btnPayments.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnPayments.FlatStyle = FlatStyle.Flat;
            btnPayments.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPayments.ForeColor = Color.White;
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
            btnExit.Location = new Point(12, 991);
            btnExit.Name = "btnExit";
            btnExit.Padding = new Padding(14, 0, 0, 0);
            btnExit.Size = new Size(212, 44);
            btnExit.TabIndex = 9;
            btnExit.Text = "Exit";
            btnExit.TextAlign = ContentAlignment.MiddleLeft;
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // pnlPaymentTitle
            // 
            pnlPaymentTitle.BackColor = Color.White;
            pnlPaymentTitle.Controls.Add(lblPaymentTL);
            pnlPaymentTitle.Controls.Add(lblPageSubtitle);
            pnlPaymentTitle.Controls.Add(pnlTitleLine);
            pnlPaymentTitle.Dock = DockStyle.Top;
            pnlPaymentTitle.Location = new Point(236, 0);
            pnlPaymentTitle.Name = "pnlPaymentTitle";
            pnlPaymentTitle.Size = new Size(798, 84);
            pnlPaymentTitle.TabIndex = 1;
            pnlPaymentTitle.Paint += pnlPaymentTitle_Paint;
            // 
            // lblPaymentTL
            // 
            lblPaymentTL.AutoSize = true;
            lblPaymentTL.BackColor = Color.Transparent;
            lblPaymentTL.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPaymentTL.ForeColor = Color.FromArgb(15, 23, 42);
            lblPaymentTL.Location = new Point(28, 12);
            lblPaymentTL.Name = "lblPaymentTL";
            lblPaymentTL.Size = new Size(330, 41);
            lblPaymentTL.TabIndex = 0;
            lblPaymentTL.Text = "Payment Management";
            lblPaymentTL.Click += lblPaymentTL_Click;
            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.BackColor = Color.Transparent;
            lblPageSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPageSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblPageSubtitle.Location = new Point(30, 50);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(554, 23);
            lblPageSubtitle.TabIndex = 1;
            lblPageSubtitle.Text = "Pick a repair job, set its costs, record payments, then release the device.";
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
            pnlContent.Size = new Size(798, 971);
            pnlContent.TabIndex = 0;
            // 
            // tlpRoot
            // 
            tlpRoot.BackColor = Color.FromArgb(241, 245, 249);
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(cardChooseJob, 0, 0);
            tlpRoot.Controls.Add(tlpTwoCardsMoney, 0, 1);
            tlpRoot.Controls.Add(cardSummary, 0, 2);
            tlpRoot.Controls.Add(cardPaymentList, 0, 3);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.Padding = new Padding(24, 20, 24, 8);
            tlpRoot.RowCount = 4;
            tlpRoot.RowStyles.Add(new RowStyle());
            tlpRoot.RowStyles.Add(new RowStyle());
            tlpRoot.RowStyles.Add(new RowStyle());
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(798, 971);
            tlpRoot.TabIndex = 0;
            // 
            // cardChooseJob
            // 
            cardChooseJob.AutoSize = true;
            cardChooseJob.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardChooseJob.BackColor = Color.Transparent;
            cardChooseJob.ColumnCount = 1;
            cardChooseJob.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardChooseJob.Controls.Add(lblChooseJobTitle, 0, 0);
            cardChooseJob.Controls.Add(tlpFieldsJob, 0, 1);
            cardChooseJob.Dock = DockStyle.Fill;
            cardChooseJob.Location = new Point(24, 20);
            cardChooseJob.Margin = new Padding(0, 0, 0, 16);
            cardChooseJob.Name = "cardChooseJob";
            cardChooseJob.Padding = new Padding(20, 16, 20, 16);
            cardChooseJob.RowCount = 2;
            cardChooseJob.RowStyles.Add(new RowStyle());
            cardChooseJob.RowStyles.Add(new RowStyle());
            cardChooseJob.Size = new Size(750, 235);
            cardChooseJob.TabIndex = 0;
            // 
            // lblChooseJobTitle
            // 
            lblChooseJobTitle.Anchor = AnchorStyles.Left;
            lblChooseJobTitle.AutoSize = true;
            lblChooseJobTitle.BackColor = Color.Transparent;
            lblChooseJobTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblChooseJobTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblChooseJobTitle.Location = new Point(20, 16);
            lblChooseJobTitle.Margin = new Padding(0, 0, 0, 2);
            lblChooseJobTitle.Name = "lblChooseJobTitle";
            lblChooseJobTitle.Size = new Size(219, 30);
            lblChooseJobTitle.TabIndex = 0;
            lblChooseJobTitle.Text = "1. Choose a repair job";
            // 
            // tlpFieldsJob
            // 
            tlpFieldsJob.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpFieldsJob.AutoSize = true;
            tlpFieldsJob.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFieldsJob.BackColor = Color.Transparent;
            tlpFieldsJob.ColumnCount = 3;
            tlpFieldsJob.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlpFieldsJob.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlpFieldsJob.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlpFieldsJob.Controls.Add(tlpCellRepairJob, 0, 0);
            tlpFieldsJob.Controls.Add(tlpCellCustomer, 0, 1);
            tlpFieldsJob.Controls.Add(tlpCellDevice, 1, 1);
            tlpFieldsJob.Controls.Add(tlpCellCurrentStatus, 2, 1);
            tlpFieldsJob.Location = new Point(20, 60);
            tlpFieldsJob.Margin = new Padding(0, 12, 0, 0);
            tlpFieldsJob.Name = "tlpFieldsJob";
            tlpFieldsJob.RowCount = 2;
            tlpFieldsJob.RowStyles.Add(new RowStyle());
            tlpFieldsJob.RowStyles.Add(new RowStyle());
            tlpFieldsJob.Size = new Size(710, 159);
            tlpFieldsJob.TabIndex = 1;
            // 
            // tlpCellRepairJob
            // 
            tlpCellRepairJob.AutoSize = true;
            tlpCellRepairJob.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellRepairJob.BackColor = Color.Transparent;
            tlpCellRepairJob.ColumnCount = 1;
            tlpFieldsJob.SetColumnSpan(tlpCellRepairJob, 3);
            tlpCellRepairJob.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellRepairJob.Controls.Add(lblRepairJob, 0, 0);
            tlpCellRepairJob.Controls.Add(cboRepairJob, 0, 1);
            tlpCellRepairJob.Controls.Add(lblHintRepairJob, 0, 2);
            tlpCellRepairJob.Dock = DockStyle.Fill;
            tlpCellRepairJob.Location = new Point(0, 0);
            tlpCellRepairJob.Margin = new Padding(0, 0, 16, 12);
            tlpCellRepairJob.Name = "tlpCellRepairJob";
            tlpCellRepairJob.RowCount = 3;
            tlpCellRepairJob.RowStyles.Add(new RowStyle());
            tlpCellRepairJob.RowStyles.Add(new RowStyle());
            tlpCellRepairJob.RowStyles.Add(new RowStyle());
            tlpCellRepairJob.Size = new Size(694, 79);
            tlpCellRepairJob.TabIndex = 0;
            // 
            // lblRepairJob
            // 
            lblRepairJob.Anchor = AnchorStyles.Left;
            lblRepairJob.AutoSize = true;
            lblRepairJob.BackColor = Color.Transparent;
            lblRepairJob.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRepairJob.ForeColor = Color.FromArgb(51, 65, 85);
            lblRepairJob.Location = new Point(0, 0);
            lblRepairJob.Margin = new Padding(0, 0, 0, 4);
            lblRepairJob.Name = "lblRepairJob";
            lblRepairJob.Size = new Size(87, 21);
            lblRepairJob.TabIndex = 0;
            lblRepairJob.Text = "Repair Job";
            lblRepairJob.Click += lblRepairJob_Click;
            // 
            // cboRepairJob
            // 
            cboRepairJob.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboRepairJob.DropDownWidth = 380;
            cboRepairJob.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRepairJob.FormattingEnabled = true;
            cboRepairJob.Location = new Point(0, 25);
            cboRepairJob.Margin = new Padding(0);
            cboRepairJob.Name = "cboRepairJob";
            cboRepairJob.Size = new Size(694, 31);
            cboRepairJob.TabIndex = 1;
            cboRepairJob.SelectedIndexChanged += cboRepairJob_SelectedIndexChanged;
            // 
            // lblHintRepairJob
            // 
            lblHintRepairJob.Anchor = AnchorStyles.Left;
            lblHintRepairJob.AutoSize = true;
            lblHintRepairJob.BackColor = Color.Transparent;
            lblHintRepairJob.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHintRepairJob.ForeColor = Color.FromArgb(100, 116, 139);
            lblHintRepairJob.Location = new Point(0, 59);
            lblHintRepairJob.Margin = new Padding(0, 3, 0, 0);
            lblHintRepairJob.Name = "lblHintRepairJob";
            lblHintRepairJob.Size = new Size(378, 20);
            lblHintRepairJob.TabIndex = 2;
            lblHintRepairJob.Text = "Choose the job you want to charge or take payment for.";
            // 
            // tlpCellCustomer
            // 
            tlpCellCustomer.AutoSize = true;
            tlpCellCustomer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellCustomer.BackColor = Color.Transparent;
            tlpCellCustomer.ColumnCount = 1;
            tlpCellCustomer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellCustomer.Controls.Add(lblCustomer, 0, 0);
            tlpCellCustomer.Controls.Add(txtCustomer, 0, 1);
            tlpCellCustomer.Dock = DockStyle.Fill;
            tlpCellCustomer.Location = new Point(0, 91);
            tlpCellCustomer.Margin = new Padding(0, 0, 16, 12);
            tlpCellCustomer.Name = "tlpCellCustomer";
            tlpCellCustomer.RowCount = 2;
            tlpCellCustomer.RowStyles.Add(new RowStyle());
            tlpCellCustomer.RowStyles.Add(new RowStyle());
            tlpCellCustomer.Size = new Size(220, 56);
            tlpCellCustomer.TabIndex = 1;
            // 
            // lblCustomer
            // 
            lblCustomer.Anchor = AnchorStyles.Left;
            lblCustomer.AutoSize = true;
            lblCustomer.BackColor = Color.Transparent;
            lblCustomer.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCustomer.ForeColor = Color.FromArgb(51, 65, 85);
            lblCustomer.Location = new Point(0, 0);
            lblCustomer.Margin = new Padding(0, 0, 0, 4);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(81, 21);
            lblCustomer.TabIndex = 0;
            lblCustomer.Text = "Customer";
            lblCustomer.Click += lblCustomer_Click;
            // 
            // txtCustomer
            // 
            txtCustomer.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCustomer.BackColor = Color.White;
            txtCustomer.BorderStyle = BorderStyle.FixedSingle;
            txtCustomer.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCustomer.ForeColor = Color.FromArgb(15, 23, 42);
            txtCustomer.Location = new Point(0, 25);
            txtCustomer.Margin = new Padding(0);
            txtCustomer.Name = "txtCustomer";
            txtCustomer.ReadOnly = true;
            txtCustomer.Size = new Size(220, 31);
            txtCustomer.TabIndex = 1;
            txtCustomer.TabStop = false;
            txtCustomer.TextChanged += txtCustomer_TextChanged;
            // 
            // tlpCellDevice
            // 
            tlpCellDevice.AutoSize = true;
            tlpCellDevice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellDevice.BackColor = Color.Transparent;
            tlpCellDevice.ColumnCount = 1;
            tlpCellDevice.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellDevice.Controls.Add(lblDevice, 0, 0);
            tlpCellDevice.Controls.Add(txtDevice, 0, 1);
            tlpCellDevice.Dock = DockStyle.Fill;
            tlpCellDevice.Location = new Point(236, 91);
            tlpCellDevice.Margin = new Padding(0, 0, 16, 12);
            tlpCellDevice.Name = "tlpCellDevice";
            tlpCellDevice.RowCount = 2;
            tlpCellDevice.RowStyles.Add(new RowStyle());
            tlpCellDevice.RowStyles.Add(new RowStyle());
            tlpCellDevice.Size = new Size(220, 56);
            tlpCellDevice.TabIndex = 2;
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
            lblDevice.Size = new Size(59, 21);
            lblDevice.TabIndex = 0;
            lblDevice.Text = "Device";
            lblDevice.Click += lblDevice_Click;
            // 
            // txtDevice
            // 
            txtDevice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDevice.BackColor = Color.White;
            txtDevice.BorderStyle = BorderStyle.FixedSingle;
            txtDevice.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDevice.ForeColor = Color.FromArgb(15, 23, 42);
            txtDevice.Location = new Point(0, 25);
            txtDevice.Margin = new Padding(0);
            txtDevice.Name = "txtDevice";
            txtDevice.ReadOnly = true;
            txtDevice.Size = new Size(220, 31);
            txtDevice.TabIndex = 1;
            txtDevice.TabStop = false;
            txtDevice.TextChanged += txtDevice_TextChanged;
            // 
            // tlpCellCurrentStatus
            // 
            tlpCellCurrentStatus.AutoSize = true;
            tlpCellCurrentStatus.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellCurrentStatus.BackColor = Color.Transparent;
            tlpCellCurrentStatus.ColumnCount = 1;
            tlpCellCurrentStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellCurrentStatus.Controls.Add(lblCurrentStatus, 0, 0);
            tlpCellCurrentStatus.Controls.Add(txtCurrentStatus, 0, 1);
            tlpCellCurrentStatus.Dock = DockStyle.Fill;
            tlpCellCurrentStatus.Location = new Point(472, 91);
            tlpCellCurrentStatus.Margin = new Padding(0, 0, 16, 12);
            tlpCellCurrentStatus.Name = "tlpCellCurrentStatus";
            tlpCellCurrentStatus.RowCount = 2;
            tlpCellCurrentStatus.RowStyles.Add(new RowStyle());
            tlpCellCurrentStatus.RowStyles.Add(new RowStyle());
            tlpCellCurrentStatus.Size = new Size(222, 56);
            tlpCellCurrentStatus.TabIndex = 3;
            // 
            // lblCurrentStatus
            // 
            lblCurrentStatus.Anchor = AnchorStyles.Left;
            lblCurrentStatus.AutoSize = true;
            lblCurrentStatus.BackColor = Color.Transparent;
            lblCurrentStatus.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCurrentStatus.ForeColor = Color.FromArgb(51, 65, 85);
            lblCurrentStatus.Location = new Point(0, 0);
            lblCurrentStatus.Margin = new Padding(0, 0, 0, 4);
            lblCurrentStatus.Name = "lblCurrentStatus";
            lblCurrentStatus.Size = new Size(114, 21);
            lblCurrentStatus.TabIndex = 0;
            lblCurrentStatus.Text = "Current Status";
            lblCurrentStatus.Click += lblCurrentStatus_Click;
            // 
            // txtCurrentStatus
            // 
            txtCurrentStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCurrentStatus.BackColor = Color.White;
            txtCurrentStatus.BorderStyle = BorderStyle.FixedSingle;
            txtCurrentStatus.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCurrentStatus.ForeColor = Color.FromArgb(15, 23, 42);
            txtCurrentStatus.Location = new Point(0, 25);
            txtCurrentStatus.Margin = new Padding(0);
            txtCurrentStatus.Name = "txtCurrentStatus";
            txtCurrentStatus.ReadOnly = true;
            txtCurrentStatus.Size = new Size(222, 31);
            txtCurrentStatus.TabIndex = 1;
            txtCurrentStatus.TabStop = false;
            txtCurrentStatus.TextChanged += txtCurrentStatus_TextChanged;
            // 
            // tlpTwoCardsMoney
            // 
            tlpTwoCardsMoney.AutoSize = true;
            tlpTwoCardsMoney.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpTwoCardsMoney.BackColor = Color.Transparent;
            tlpTwoCardsMoney.ColumnCount = 2;
            tlpTwoCardsMoney.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTwoCardsMoney.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTwoCardsMoney.Controls.Add(cardCosts, 0, 0);
            tlpTwoCardsMoney.Controls.Add(cardRecordPayment, 1, 0);
            tlpTwoCardsMoney.Dock = DockStyle.Fill;
            tlpTwoCardsMoney.Location = new Point(24, 271);
            tlpTwoCardsMoney.Margin = new Padding(0);
            tlpTwoCardsMoney.Name = "tlpTwoCardsMoney";
            tlpTwoCardsMoney.RowCount = 1;
            tlpTwoCardsMoney.RowStyles.Add(new RowStyle());
            tlpTwoCardsMoney.Size = new Size(750, 298);
            tlpTwoCardsMoney.TabIndex = 1;
            // 
            // cardCosts
            // 
            cardCosts.AutoSize = true;
            cardCosts.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardCosts.BackColor = Color.Transparent;
            cardCosts.ColumnCount = 1;
            cardCosts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardCosts.Controls.Add(lblCostsTitle, 0, 0);
            cardCosts.Controls.Add(lblCostsSubtitle, 0, 1);
            cardCosts.Controls.Add(tlpStackCosts, 0, 2);
            cardCosts.Dock = DockStyle.Fill;
            cardCosts.Location = new Point(0, 0);
            cardCosts.Margin = new Padding(0, 0, 8, 16);
            cardCosts.Name = "cardCosts";
            cardCosts.Padding = new Padding(20, 16, 20, 16);
            cardCosts.RowCount = 3;
            cardCosts.RowStyles.Add(new RowStyle());
            cardCosts.RowStyles.Add(new RowStyle());
            cardCosts.RowStyles.Add(new RowStyle());
            cardCosts.Size = new Size(367, 282);
            cardCosts.TabIndex = 0;
            // 
            // lblCostsTitle
            // 
            lblCostsTitle.Anchor = AnchorStyles.Left;
            lblCostsTitle.AutoSize = true;
            lblCostsTitle.BackColor = Color.Transparent;
            lblCostsTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCostsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblCostsTitle.Location = new Point(20, 16);
            lblCostsTitle.Margin = new Padding(0, 0, 0, 2);
            lblCostsTitle.Name = "lblCostsTitle";
            lblCostsTitle.Size = new Size(151, 30);
            lblCostsTitle.TabIndex = 0;
            lblCostsTitle.Text = "2. Repair costs";
            // 
            // lblCostsSubtitle
            // 
            lblCostsSubtitle.Anchor = AnchorStyles.Left;
            lblCostsSubtitle.AutoSize = true;
            lblCostsSubtitle.BackColor = Color.Transparent;
            lblCostsSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCostsSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCostsSubtitle.Location = new Point(20, 48);
            lblCostsSubtitle.Margin = new Padding(0, 0, 0, 14);
            lblCostsSubtitle.Name = "lblCostsSubtitle";
            lblCostsSubtitle.Size = new Size(314, 21);
            lblCostsSubtitle.TabIndex = 1;
            lblCostsSubtitle.Text = "Enter what the customer should be charged.";
            // 
            // tlpStackCosts
            // 
            tlpStackCosts.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpStackCosts.AutoSize = true;
            tlpStackCosts.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpStackCosts.BackColor = Color.Transparent;
            tlpStackCosts.ColumnCount = 1;
            tlpStackCosts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStackCosts.Controls.Add(tlpFieldsCost, 0, 0);
            tlpStackCosts.Controls.Add(flpButtonsCost, 0, 1);
            tlpStackCosts.Location = new Point(20, 105);
            tlpStackCosts.Margin = new Padding(0);
            tlpStackCosts.Name = "tlpStackCosts";
            tlpStackCosts.RowCount = 2;
            tlpStackCosts.RowStyles.Add(new RowStyle());
            tlpStackCosts.RowStyles.Add(new RowStyle());
            tlpStackCosts.Size = new Size(327, 138);
            tlpStackCosts.TabIndex = 2;
            // 
            // tlpFieldsCost
            // 
            tlpFieldsCost.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpFieldsCost.AutoSize = true;
            tlpFieldsCost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFieldsCost.BackColor = Color.Transparent;
            tlpFieldsCost.ColumnCount = 2;
            tlpFieldsCost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFieldsCost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFieldsCost.Controls.Add(tlpCellLaborCost, 0, 0);
            tlpFieldsCost.Controls.Add(tlpCellPartsCost, 1, 0);
            tlpFieldsCost.Location = new Point(0, 0);
            tlpFieldsCost.Margin = new Padding(0);
            tlpFieldsCost.Name = "tlpFieldsCost";
            tlpFieldsCost.RowCount = 1;
            tlpFieldsCost.RowStyles.Add(new RowStyle());
            tlpFieldsCost.Size = new Size(327, 91);
            tlpFieldsCost.TabIndex = 0;
            // 
            // tlpCellLaborCost
            // 
            tlpCellLaborCost.AutoSize = true;
            tlpCellLaborCost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellLaborCost.BackColor = Color.Transparent;
            tlpCellLaborCost.ColumnCount = 1;
            tlpCellLaborCost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellLaborCost.Controls.Add(lblLaborCost, 0, 0);
            tlpCellLaborCost.Controls.Add(txtLaborCost, 0, 1);
            tlpCellLaborCost.Controls.Add(lblHintLaborCost, 0, 2);
            tlpCellLaborCost.Dock = DockStyle.Fill;
            tlpCellLaborCost.Location = new Point(0, 0);
            tlpCellLaborCost.Margin = new Padding(0, 0, 16, 12);
            tlpCellLaborCost.Name = "tlpCellLaborCost";
            tlpCellLaborCost.RowCount = 3;
            tlpCellLaborCost.RowStyles.Add(new RowStyle());
            tlpCellLaborCost.RowStyles.Add(new RowStyle());
            tlpCellLaborCost.RowStyles.Add(new RowStyle());
            tlpCellLaborCost.Size = new Size(147, 79);
            tlpCellLaborCost.TabIndex = 0;
            // 
            // lblLaborCost
            // 
            lblLaborCost.Anchor = AnchorStyles.Left;
            lblLaborCost.AutoSize = true;
            lblLaborCost.BackColor = Color.Transparent;
            lblLaborCost.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLaborCost.ForeColor = Color.FromArgb(51, 65, 85);
            lblLaborCost.Location = new Point(0, 0);
            lblLaborCost.Margin = new Padding(0, 0, 0, 4);
            lblLaborCost.Name = "lblLaborCost";
            lblLaborCost.Size = new Size(89, 21);
            lblLaborCost.TabIndex = 0;
            lblLaborCost.Text = "Labor Cost";
            lblLaborCost.Click += lblLaborCost_Click;
            // 
            // txtLaborCost
            // 
            txtLaborCost.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtLaborCost.BackColor = Color.White;
            txtLaborCost.BorderStyle = BorderStyle.FixedSingle;
            txtLaborCost.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLaborCost.ForeColor = Color.FromArgb(15, 23, 42);
            txtLaborCost.Location = new Point(0, 25);
            txtLaborCost.Margin = new Padding(0);
            txtLaborCost.Name = "txtLaborCost";
            txtLaborCost.PlaceholderText = "0.00";
            txtLaborCost.Size = new Size(147, 31);
            txtLaborCost.TabIndex = 1;
            txtLaborCost.TextChanged += txtLaborCost_TextChanged;
            // 
            // lblHintLaborCost
            // 
            lblHintLaborCost.Anchor = AnchorStyles.Left;
            lblHintLaborCost.AutoSize = true;
            lblHintLaborCost.BackColor = Color.Transparent;
            lblHintLaborCost.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHintLaborCost.ForeColor = Color.FromArgb(100, 116, 139);
            lblHintLaborCost.Location = new Point(0, 59);
            lblHintLaborCost.Margin = new Padding(0, 3, 0, 0);
            lblHintLaborCost.Name = "lblHintLaborCost";
            lblHintLaborCost.Size = new Size(81, 20);
            lblHintLaborCost.TabIndex = 2;
            lblHintLaborCost.Text = "Service fee";
            // 
            // tlpCellPartsCost
            // 
            tlpCellPartsCost.AutoSize = true;
            tlpCellPartsCost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellPartsCost.BackColor = Color.Transparent;
            tlpCellPartsCost.ColumnCount = 1;
            tlpCellPartsCost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellPartsCost.Controls.Add(lblPartsCost, 0, 0);
            tlpCellPartsCost.Controls.Add(txtPartsCost, 0, 1);
            tlpCellPartsCost.Controls.Add(lblHintPartsCost, 0, 2);
            tlpCellPartsCost.Dock = DockStyle.Fill;
            tlpCellPartsCost.Location = new Point(163, 0);
            tlpCellPartsCost.Margin = new Padding(0, 0, 16, 12);
            tlpCellPartsCost.Name = "tlpCellPartsCost";
            tlpCellPartsCost.RowCount = 3;
            tlpCellPartsCost.RowStyles.Add(new RowStyle());
            tlpCellPartsCost.RowStyles.Add(new RowStyle());
            tlpCellPartsCost.RowStyles.Add(new RowStyle());
            tlpCellPartsCost.Size = new Size(148, 79);
            tlpCellPartsCost.TabIndex = 1;
            // 
            // lblPartsCost
            // 
            lblPartsCost.Anchor = AnchorStyles.Left;
            lblPartsCost.AutoSize = true;
            lblPartsCost.BackColor = Color.Transparent;
            lblPartsCost.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPartsCost.ForeColor = Color.FromArgb(51, 65, 85);
            lblPartsCost.Location = new Point(0, 0);
            lblPartsCost.Margin = new Padding(0, 0, 0, 4);
            lblPartsCost.Name = "lblPartsCost";
            lblPartsCost.Size = new Size(83, 21);
            lblPartsCost.TabIndex = 0;
            lblPartsCost.Text = "Parts Cost";
            lblPartsCost.Click += lblPartsCost_Click;
            // 
            // txtPartsCost
            // 
            txtPartsCost.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPartsCost.BackColor = Color.White;
            txtPartsCost.BorderStyle = BorderStyle.FixedSingle;
            txtPartsCost.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPartsCost.ForeColor = Color.FromArgb(15, 23, 42);
            txtPartsCost.Location = new Point(0, 25);
            txtPartsCost.Margin = new Padding(0);
            txtPartsCost.Name = "txtPartsCost";
            txtPartsCost.PlaceholderText = "0.00";
            txtPartsCost.Size = new Size(148, 31);
            txtPartsCost.TabIndex = 1;
            txtPartsCost.TextChanged += txtPartsCost_TextChanged;
            // 
            // lblHintPartsCost
            // 
            lblHintPartsCost.Anchor = AnchorStyles.Left;
            lblHintPartsCost.AutoSize = true;
            lblHintPartsCost.BackColor = Color.Transparent;
            lblHintPartsCost.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHintPartsCost.ForeColor = Color.FromArgb(100, 116, 139);
            lblHintPartsCost.Location = new Point(0, 59);
            lblHintPartsCost.Margin = new Padding(0, 3, 0, 0);
            lblHintPartsCost.Name = "lblHintPartsCost";
            lblHintPartsCost.Size = new Size(133, 20);
            lblHintPartsCost.TabIndex = 2;
            lblHintPartsCost.Text = "Replacement parts";
            // 
            // flpButtonsCost
            // 
            flpButtonsCost.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flpButtonsCost.AutoSize = true;
            flpButtonsCost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpButtonsCost.BackColor = Color.Transparent;
            flpButtonsCost.Controls.Add(btnSaveCost);
            flpButtonsCost.Location = new Point(0, 95);
            flpButtonsCost.Margin = new Padding(0, 4, 0, 0);
            flpButtonsCost.Name = "flpButtonsCost";
            flpButtonsCost.Size = new Size(327, 43);
            flpButtonsCost.TabIndex = 1;
            // 
            // cardRecordPayment
            // 
            cardRecordPayment.AutoSize = true;
            cardRecordPayment.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardRecordPayment.BackColor = Color.Transparent;
            cardRecordPayment.ColumnCount = 1;
            cardRecordPayment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardRecordPayment.Controls.Add(lblRecordPaymentTitle, 0, 0);
            cardRecordPayment.Controls.Add(lblRecordPaymentSubtitle, 0, 1);
            cardRecordPayment.Controls.Add(tlpStackRecordPayment, 0, 2);
            cardRecordPayment.Dock = DockStyle.Fill;
            cardRecordPayment.Location = new Point(383, 0);
            cardRecordPayment.Margin = new Padding(8, 0, 0, 16);
            cardRecordPayment.Name = "cardRecordPayment";
            cardRecordPayment.Padding = new Padding(20, 16, 20, 16);
            cardRecordPayment.RowCount = 3;
            cardRecordPayment.RowStyles.Add(new RowStyle());
            cardRecordPayment.RowStyles.Add(new RowStyle());
            cardRecordPayment.RowStyles.Add(new RowStyle());
            cardRecordPayment.Size = new Size(367, 282);
            cardRecordPayment.TabIndex = 1;
            // 
            // lblRecordPaymentTitle
            // 
            lblRecordPaymentTitle.Anchor = AnchorStyles.Left;
            lblRecordPaymentTitle.AutoSize = true;
            lblRecordPaymentTitle.BackColor = Color.Transparent;
            lblRecordPaymentTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRecordPaymentTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRecordPaymentTitle.Location = new Point(20, 16);
            lblRecordPaymentTitle.Margin = new Padding(0, 0, 0, 2);
            lblRecordPaymentTitle.Name = "lblRecordPaymentTitle";
            lblRecordPaymentTitle.Size = new Size(211, 30);
            lblRecordPaymentTitle.TabIndex = 0;
            lblRecordPaymentTitle.Text = "3. Record a payment";
            // 
            // lblRecordPaymentSubtitle
            // 
            lblRecordPaymentSubtitle.Anchor = AnchorStyles.Left;
            lblRecordPaymentSubtitle.AutoSize = true;
            lblRecordPaymentSubtitle.BackColor = Color.Transparent;
            lblRecordPaymentSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRecordPaymentSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblRecordPaymentSubtitle.Location = new Point(20, 48);
            lblRecordPaymentSubtitle.Margin = new Padding(0, 0, 0, 14);
            lblRecordPaymentSubtitle.Name = "lblRecordPaymentSubtitle";
            lblRecordPaymentSubtitle.Size = new Size(323, 21);
            lblRecordPaymentSubtitle.TabIndex = 1;
            lblRecordPaymentSubtitle.Text = "Type the amount received, then press Record.";
            // 
            // tlpStackRecordPayment
            // 
            tlpStackRecordPayment.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpStackRecordPayment.AutoSize = true;
            tlpStackRecordPayment.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpStackRecordPayment.BackColor = Color.Transparent;
            tlpStackRecordPayment.ColumnCount = 1;
            tlpStackRecordPayment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStackRecordPayment.Controls.Add(tlpFieldsPay, 0, 0);
            tlpStackRecordPayment.Controls.Add(flpButtonsPay, 0, 1);
            tlpStackRecordPayment.Location = new Point(20, 83);
            tlpStackRecordPayment.Margin = new Padding(0);
            tlpStackRecordPayment.Name = "tlpStackRecordPayment";
            tlpStackRecordPayment.RowCount = 2;
            tlpStackRecordPayment.RowStyles.Add(new RowStyle());
            tlpStackRecordPayment.RowStyles.Add(new RowStyle());
            tlpStackRecordPayment.Size = new Size(327, 183);
            tlpStackRecordPayment.TabIndex = 2;
            // 
            // tlpFieldsPay
            // 
            tlpFieldsPay.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpFieldsPay.AutoSize = true;
            tlpFieldsPay.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFieldsPay.BackColor = Color.Transparent;
            tlpFieldsPay.ColumnCount = 2;
            tlpFieldsPay.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFieldsPay.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFieldsPay.Controls.Add(tlpCellAmountPaid, 0, 0);
            tlpFieldsPay.Controls.Add(tlpCellPaymentMethod, 1, 0);
            tlpFieldsPay.Controls.Add(tlpCellPaymentDate, 0, 1);
            tlpFieldsPay.Location = new Point(0, 0);
            tlpFieldsPay.Margin = new Padding(0);
            tlpFieldsPay.Name = "tlpFieldsPay";
            tlpFieldsPay.RowCount = 2;
            tlpFieldsPay.RowStyles.Add(new RowStyle());
            tlpFieldsPay.RowStyles.Add(new RowStyle());
            tlpFieldsPay.Size = new Size(327, 136);
            tlpFieldsPay.TabIndex = 0;
            // 
            // tlpCellAmountPaid
            // 
            tlpCellAmountPaid.AutoSize = true;
            tlpCellAmountPaid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellAmountPaid.BackColor = Color.Transparent;
            tlpCellAmountPaid.ColumnCount = 1;
            tlpCellAmountPaid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellAmountPaid.Controls.Add(lblAmountPaid, 0, 0);
            tlpCellAmountPaid.Controls.Add(txtAmountPaid, 0, 1);
            tlpCellAmountPaid.Dock = DockStyle.Fill;
            tlpCellAmountPaid.Location = new Point(0, 0);
            tlpCellAmountPaid.Margin = new Padding(0, 0, 16, 12);
            tlpCellAmountPaid.Name = "tlpCellAmountPaid";
            tlpCellAmountPaid.RowCount = 2;
            tlpCellAmountPaid.RowStyles.Add(new RowStyle());
            tlpCellAmountPaid.RowStyles.Add(new RowStyle());
            tlpCellAmountPaid.Size = new Size(147, 56);
            tlpCellAmountPaid.TabIndex = 0;
            // 
            // lblAmountPaid
            // 
            lblAmountPaid.Anchor = AnchorStyles.Left;
            lblAmountPaid.AutoSize = true;
            lblAmountPaid.BackColor = Color.Transparent;
            lblAmountPaid.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAmountPaid.ForeColor = Color.FromArgb(51, 65, 85);
            lblAmountPaid.Location = new Point(0, 0);
            lblAmountPaid.Margin = new Padding(0, 0, 0, 4);
            lblAmountPaid.Name = "lblAmountPaid";
            lblAmountPaid.Size = new Size(115, 21);
            lblAmountPaid.TabIndex = 0;
            lblAmountPaid.Text = "Amount Paid *";
            lblAmountPaid.Click += lblAmountPaid_Click;
            // 
            // txtAmountPaid
            // 
            txtAmountPaid.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtAmountPaid.BackColor = Color.White;
            txtAmountPaid.BorderStyle = BorderStyle.FixedSingle;
            txtAmountPaid.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAmountPaid.ForeColor = Color.FromArgb(15, 23, 42);
            txtAmountPaid.Location = new Point(0, 25);
            txtAmountPaid.Margin = new Padding(0);
            txtAmountPaid.Name = "txtAmountPaid";
            txtAmountPaid.PlaceholderText = "0.00";
            txtAmountPaid.Size = new Size(147, 31);
            txtAmountPaid.TabIndex = 1;
            txtAmountPaid.TextChanged += txtAmountPaid_TextChanged;
            // 
            // tlpCellPaymentMethod
            // 
            tlpCellPaymentMethod.AutoSize = true;
            tlpCellPaymentMethod.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellPaymentMethod.BackColor = Color.Transparent;
            tlpCellPaymentMethod.ColumnCount = 1;
            tlpCellPaymentMethod.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellPaymentMethod.Controls.Add(lblPaymentMethod, 0, 0);
            tlpCellPaymentMethod.Controls.Add(cboPaymentMethod, 0, 1);
            tlpCellPaymentMethod.Dock = DockStyle.Fill;
            tlpCellPaymentMethod.Location = new Point(163, 0);
            tlpCellPaymentMethod.Margin = new Padding(0, 0, 16, 12);
            tlpCellPaymentMethod.Name = "tlpCellPaymentMethod";
            tlpCellPaymentMethod.RowCount = 2;
            tlpCellPaymentMethod.RowStyles.Add(new RowStyle());
            tlpCellPaymentMethod.RowStyles.Add(new RowStyle());
            tlpCellPaymentMethod.Size = new Size(148, 56);
            tlpCellPaymentMethod.TabIndex = 1;
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.Anchor = AnchorStyles.Left;
            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.BackColor = Color.Transparent;
            lblPaymentMethod.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPaymentMethod.ForeColor = Color.FromArgb(51, 65, 85);
            lblPaymentMethod.Location = new Point(0, 0);
            lblPaymentMethod.Margin = new Padding(0, 0, 0, 4);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(136, 21);
            lblPaymentMethod.TabIndex = 0;
            lblPaymentMethod.Text = "Payment Method";
            lblPaymentMethod.Click += lblPaymentMethod_Click;
            // 
            // cboPaymentMethod
            // 
            cboPaymentMethod.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboPaymentMethod.DropDownWidth = 380;
            cboPaymentMethod.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboPaymentMethod.FormattingEnabled = true;
            cboPaymentMethod.Location = new Point(0, 25);
            cboPaymentMethod.Margin = new Padding(0);
            cboPaymentMethod.Name = "cboPaymentMethod";
            cboPaymentMethod.Size = new Size(148, 31);
            cboPaymentMethod.TabIndex = 1;
            cboPaymentMethod.SelectedIndexChanged += cboPaymentMethod_SelectedIndexChanged;
            // 
            // tlpCellPaymentDate
            // 
            tlpCellPaymentDate.AutoSize = true;
            tlpCellPaymentDate.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellPaymentDate.BackColor = Color.Transparent;
            tlpCellPaymentDate.ColumnCount = 1;
            tlpFieldsPay.SetColumnSpan(tlpCellPaymentDate, 2);
            tlpCellPaymentDate.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellPaymentDate.Controls.Add(lblPaymentDate, 0, 0);
            tlpCellPaymentDate.Controls.Add(dtpPaymentDate, 0, 1);
            tlpCellPaymentDate.Dock = DockStyle.Fill;
            tlpCellPaymentDate.Location = new Point(0, 68);
            tlpCellPaymentDate.Margin = new Padding(0, 0, 16, 12);
            tlpCellPaymentDate.Name = "tlpCellPaymentDate";
            tlpCellPaymentDate.RowCount = 2;
            tlpCellPaymentDate.RowStyles.Add(new RowStyle());
            tlpCellPaymentDate.RowStyles.Add(new RowStyle());
            tlpCellPaymentDate.Size = new Size(311, 56);
            tlpCellPaymentDate.TabIndex = 2;
            // 
            // lblPaymentDate
            // 
            lblPaymentDate.Anchor = AnchorStyles.Left;
            lblPaymentDate.AutoSize = true;
            lblPaymentDate.BackColor = Color.Transparent;
            lblPaymentDate.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPaymentDate.ForeColor = Color.FromArgb(51, 65, 85);
            lblPaymentDate.Location = new Point(0, 0);
            lblPaymentDate.Margin = new Padding(0, 0, 0, 4);
            lblPaymentDate.Name = "lblPaymentDate";
            lblPaymentDate.Size = new Size(111, 21);
            lblPaymentDate.TabIndex = 0;
            lblPaymentDate.Text = "Payment Date";
            lblPaymentDate.Click += lblPaymentDate_Click;
            // 
            // dtpPaymentDate
            // 
            dtpPaymentDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpPaymentDate.CustomFormat = "MMMM d, yyyy";
            dtpPaymentDate.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpPaymentDate.Format = DateTimePickerFormat.Custom;
            dtpPaymentDate.Location = new Point(0, 25);
            dtpPaymentDate.Margin = new Padding(0);
            dtpPaymentDate.Name = "dtpPaymentDate";
            dtpPaymentDate.Size = new Size(311, 31);
            dtpPaymentDate.TabIndex = 1;
            dtpPaymentDate.ValueChanged += dtpPaymentDate_ValueChanged;
            // 
            // flpButtonsPay
            // 
            flpButtonsPay.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flpButtonsPay.AutoSize = true;
            flpButtonsPay.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpButtonsPay.BackColor = Color.Transparent;
            flpButtonsPay.Controls.Add(btnAdd);
            flpButtonsPay.Controls.Add(btnClear);
            flpButtonsPay.Location = new Point(0, 140);
            flpButtonsPay.Margin = new Padding(0, 4, 0, 0);
            flpButtonsPay.Name = "flpButtonsPay";
            flpButtonsPay.Size = new Size(327, 43);
            flpButtonsPay.TabIndex = 1;
            // 
            // cardSummary
            // 
            cardSummary.AutoSize = true;
            cardSummary.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardSummary.BackColor = Color.Transparent;
            cardSummary.ColumnCount = 1;
            cardSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardSummary.Controls.Add(lblSummaryTitle, 0, 0);
            cardSummary.Controls.Add(lblSummarySubtitle, 0, 1);
            cardSummary.Controls.Add(tlpStackSummary, 0, 2);
            cardSummary.Dock = DockStyle.Fill;
            cardSummary.Location = new Point(24, 569);
            cardSummary.Margin = new Padding(0, 0, 0, 16);
            cardSummary.Name = "cardSummary";
            cardSummary.Padding = new Padding(20, 16, 20, 16);
            cardSummary.RowCount = 3;
            cardSummary.RowStyles.Add(new RowStyle());
            cardSummary.RowStyles.Add(new RowStyle());
            cardSummary.RowStyles.Add(new RowStyle());
            cardSummary.Size = new Size(750, 252);
            cardSummary.TabIndex = 2;
            // 
            // lblSummaryTitle
            // 
            lblSummaryTitle.Anchor = AnchorStyles.Left;
            lblSummaryTitle.AutoSize = true;
            lblSummaryTitle.BackColor = Color.Transparent;
            lblSummaryTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSummaryTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblSummaryTitle.Location = new Point(20, 16);
            lblSummaryTitle.Margin = new Padding(0, 0, 0, 2);
            lblSummaryTitle.Name = "lblSummaryTitle";
            lblSummaryTitle.Size = new Size(274, 30);
            lblSummaryTitle.TabIndex = 0;
            lblSummaryTitle.Text = "4. Bill summary and release";
            // 
            // lblSummarySubtitle
            // 
            lblSummarySubtitle.Anchor = AnchorStyles.Left;
            lblSummarySubtitle.AutoSize = true;
            lblSummarySubtitle.BackColor = Color.Transparent;
            lblSummarySubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSummarySubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSummarySubtitle.Location = new Point(20, 48);
            lblSummarySubtitle.Margin = new Padding(0, 0, 0, 14);
            lblSummarySubtitle.Name = "lblSummarySubtitle";
            lblSummarySubtitle.Size = new Size(458, 21);
            lblSummarySubtitle.TabIndex = 1;
            lblSummarySubtitle.Text = "Updates automatically when you save costs or record a payment.";
            // 
            // tlpStackSummary
            // 
            tlpStackSummary.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpStackSummary.AutoSize = true;
            tlpStackSummary.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpStackSummary.BackColor = Color.Transparent;
            tlpStackSummary.ColumnCount = 1;
            tlpStackSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStackSummary.Controls.Add(tlpTiles, 0, 0);
            tlpStackSummary.Controls.Add(flpRelease, 0, 1);
            tlpStackSummary.Location = new Point(20, 83);
            tlpStackSummary.Margin = new Padding(0);
            tlpStackSummary.Name = "tlpStackSummary";
            tlpStackSummary.RowCount = 2;
            tlpStackSummary.RowStyles.Add(new RowStyle());
            tlpStackSummary.RowStyles.Add(new RowStyle());
            tlpStackSummary.Size = new Size(710, 153);
            tlpStackSummary.TabIndex = 2;
            // 
            // tlpTiles
            // 
            tlpTiles.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpTiles.AutoSize = true;
            tlpTiles.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpTiles.BackColor = Color.Transparent;
            tlpTiles.ColumnCount = 4;
            tlpTiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpTiles.Controls.Add(cardTileTotalCost, 0, 0);
            tlpTiles.Controls.Add(cardTilePaid, 1, 0);
            tlpTiles.Controls.Add(cardTileBalance, 2, 0);
            tlpTiles.Controls.Add(cardTileStatus, 3, 0);
            tlpTiles.Location = new Point(0, 0);
            tlpTiles.Margin = new Padding(0);
            tlpTiles.Name = "tlpTiles";
            tlpTiles.RowCount = 1;
            tlpTiles.RowStyles.Add(new RowStyle());
            tlpTiles.Size = new Size(710, 98);
            tlpTiles.TabIndex = 0;
            // 
            // cardTileTotalCost
            // 
            cardTileTotalCost.AutoSize = true;
            cardTileTotalCost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardTileTotalCost.BackColor = Color.Transparent;
            cardTileTotalCost.ColumnCount = 1;
            cardTileTotalCost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardTileTotalCost.Controls.Add(lblTotalCost, 0, 0);
            cardTileTotalCost.Controls.Add(txtTotalCost, 0, 1);
            cardTileTotalCost.Dock = DockStyle.Fill;
            cardTileTotalCost.FillColor = Color.FromArgb(248, 250, 252);
            cardTileTotalCost.Location = new Point(0, 0);
            cardTileTotalCost.Margin = new Padding(0, 0, 12, 0);
            cardTileTotalCost.Name = "cardTileTotalCost";
            cardTileTotalCost.Padding = new Padding(14, 10, 14, 10);
            cardTileTotalCost.RowCount = 2;
            cardTileTotalCost.RowStyles.Add(new RowStyle());
            cardTileTotalCost.RowStyles.Add(new RowStyle());
            cardTileTotalCost.Size = new Size(165, 98);
            cardTileTotalCost.TabIndex = 0;
            // 
            // lblTotalCost
            // 
            lblTotalCost.Anchor = AnchorStyles.Left;
            lblTotalCost.AutoSize = true;
            lblTotalCost.BackColor = Color.Transparent;
            lblTotalCost.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalCost.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalCost.Location = new Point(14, 10);
            lblTotalCost.Margin = new Padding(0, 0, 0, 2);
            lblTotalCost.Name = "lblTotalCost";
            lblTotalCost.Size = new Size(75, 20);
            lblTotalCost.TabIndex = 0;
            lblTotalCost.Text = "Total Cost";
            lblTotalCost.Click += lblTotalCost_Click;
            // 
            // txtTotalCost
            // 
            txtTotalCost.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTotalCost.BackColor = Color.FromArgb(248, 250, 252);
            txtTotalCost.BorderStyle = BorderStyle.None;
            txtTotalCost.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTotalCost.ForeColor = Color.FromArgb(15, 23, 42);
            txtTotalCost.Location = new Point(14, 42);
            txtTotalCost.Margin = new Padding(0);
            txtTotalCost.Name = "txtTotalCost";
            txtTotalCost.ReadOnly = true;
            txtTotalCost.Size = new Size(137, 36);
            txtTotalCost.TabIndex = 1;
            txtTotalCost.TabStop = false;
            txtTotalCost.TextChanged += txtTotalCost_TextChanged;
            // 
            // cardTilePaid
            // 
            cardTilePaid.AutoSize = true;
            cardTilePaid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardTilePaid.BackColor = Color.Transparent;
            cardTilePaid.ColumnCount = 1;
            cardTilePaid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardTilePaid.Controls.Add(lblTotalPaidSoFar, 0, 0);
            cardTilePaid.Controls.Add(txtTotalPaidSoFar, 0, 1);
            cardTilePaid.Dock = DockStyle.Fill;
            cardTilePaid.FillColor = Color.FromArgb(248, 250, 252);
            cardTilePaid.Location = new Point(177, 0);
            cardTilePaid.Margin = new Padding(0, 0, 12, 0);
            cardTilePaid.Name = "cardTilePaid";
            cardTilePaid.Padding = new Padding(14, 10, 14, 10);
            cardTilePaid.RowCount = 2;
            cardTilePaid.RowStyles.Add(new RowStyle());
            cardTilePaid.RowStyles.Add(new RowStyle());
            cardTilePaid.Size = new Size(165, 98);
            cardTilePaid.TabIndex = 1;
            // 
            // lblTotalPaidSoFar
            // 
            lblTotalPaidSoFar.Anchor = AnchorStyles.Left;
            lblTotalPaidSoFar.AutoSize = true;
            lblTotalPaidSoFar.BackColor = Color.Transparent;
            lblTotalPaidSoFar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalPaidSoFar.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalPaidSoFar.Location = new Point(14, 10);
            lblTotalPaidSoFar.Margin = new Padding(0, 0, 0, 2);
            lblTotalPaidSoFar.Name = "lblTotalPaidSoFar";
            lblTotalPaidSoFar.Size = new Size(122, 20);
            lblTotalPaidSoFar.TabIndex = 0;
            lblTotalPaidSoFar.Text = "Total Paid So Far";
            lblTotalPaidSoFar.Click += lblTotalPaidSoFar_Click;
            // 
            // txtTotalPaidSoFar
            // 
            txtTotalPaidSoFar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTotalPaidSoFar.BackColor = Color.FromArgb(248, 250, 252);
            txtTotalPaidSoFar.BorderStyle = BorderStyle.None;
            txtTotalPaidSoFar.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTotalPaidSoFar.ForeColor = Color.FromArgb(15, 23, 42);
            txtTotalPaidSoFar.Location = new Point(14, 42);
            txtTotalPaidSoFar.Margin = new Padding(0);
            txtTotalPaidSoFar.Name = "txtTotalPaidSoFar";
            txtTotalPaidSoFar.ReadOnly = true;
            txtTotalPaidSoFar.Size = new Size(137, 36);
            txtTotalPaidSoFar.TabIndex = 1;
            txtTotalPaidSoFar.TabStop = false;
            txtTotalPaidSoFar.TextChanged += txtTotalPaidSoFar_TextChanged;
            // 
            // cardTileBalance
            // 
            cardTileBalance.AutoSize = true;
            cardTileBalance.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardTileBalance.BackColor = Color.Transparent;
            cardTileBalance.ColumnCount = 1;
            cardTileBalance.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardTileBalance.Controls.Add(lblRemainingBalance, 0, 0);
            cardTileBalance.Controls.Add(txtRemainingBalance, 0, 1);
            cardTileBalance.Dock = DockStyle.Fill;
            cardTileBalance.FillColor = Color.FromArgb(248, 250, 252);
            cardTileBalance.Location = new Point(354, 0);
            cardTileBalance.Margin = new Padding(0, 0, 12, 0);
            cardTileBalance.Name = "cardTileBalance";
            cardTileBalance.Padding = new Padding(14, 10, 14, 10);
            cardTileBalance.RowCount = 2;
            cardTileBalance.RowStyles.Add(new RowStyle());
            cardTileBalance.RowStyles.Add(new RowStyle());
            cardTileBalance.Size = new Size(165, 98);
            cardTileBalance.TabIndex = 2;
            // 
            // lblRemainingBalance
            // 
            lblRemainingBalance.Anchor = AnchorStyles.Left;
            lblRemainingBalance.AutoSize = true;
            lblRemainingBalance.BackColor = Color.Transparent;
            lblRemainingBalance.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRemainingBalance.ForeColor = Color.FromArgb(100, 116, 139);
            lblRemainingBalance.Location = new Point(14, 10);
            lblRemainingBalance.Margin = new Padding(0, 0, 0, 2);
            lblRemainingBalance.Name = "lblRemainingBalance";
            lblRemainingBalance.Size = new Size(86, 40);
            lblRemainingBalance.TabIndex = 0;
            lblRemainingBalance.Text = "Remaining Balance";
            lblRemainingBalance.Click += lblRemainingBalance_Click;
            // 
            // txtRemainingBalance
            // 
            txtRemainingBalance.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtRemainingBalance.BackColor = Color.FromArgb(248, 250, 252);
            txtRemainingBalance.BorderStyle = BorderStyle.None;
            txtRemainingBalance.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRemainingBalance.ForeColor = Color.FromArgb(15, 23, 42);
            txtRemainingBalance.Location = new Point(14, 52);
            txtRemainingBalance.Margin = new Padding(0);
            txtRemainingBalance.Name = "txtRemainingBalance";
            txtRemainingBalance.ReadOnly = true;
            txtRemainingBalance.Size = new Size(137, 36);
            txtRemainingBalance.TabIndex = 1;
            txtRemainingBalance.TabStop = false;
            txtRemainingBalance.TextChanged += txtRemainingBalance_TextChanged;
            // 
            // cardTileStatus
            // 
            cardTileStatus.AutoSize = true;
            cardTileStatus.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardTileStatus.BackColor = Color.Transparent;
            cardTileStatus.ColumnCount = 1;
            cardTileStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardTileStatus.Controls.Add(lblPaymentStatus, 0, 0);
            cardTileStatus.Controls.Add(txtPaymentStatus, 0, 1);
            cardTileStatus.Dock = DockStyle.Fill;
            cardTileStatus.FillColor = Color.FromArgb(248, 250, 252);
            cardTileStatus.Location = new Point(531, 0);
            cardTileStatus.Margin = new Padding(0, 0, 12, 0);
            cardTileStatus.Name = "cardTileStatus";
            cardTileStatus.Padding = new Padding(14, 10, 14, 10);
            cardTileStatus.RowCount = 2;
            cardTileStatus.RowStyles.Add(new RowStyle());
            cardTileStatus.RowStyles.Add(new RowStyle());
            cardTileStatus.Size = new Size(167, 98);
            cardTileStatus.TabIndex = 3;
            // 
            // lblPaymentStatus
            // 
            lblPaymentStatus.Anchor = AnchorStyles.Left;
            lblPaymentStatus.AutoSize = true;
            lblPaymentStatus.BackColor = Color.Transparent;
            lblPaymentStatus.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPaymentStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblPaymentStatus.Location = new Point(14, 10);
            lblPaymentStatus.Margin = new Padding(0, 0, 0, 2);
            lblPaymentStatus.Name = "lblPaymentStatus";
            lblPaymentStatus.Size = new Size(114, 20);
            lblPaymentStatus.TabIndex = 0;
            lblPaymentStatus.Text = "Payment Status";
            lblPaymentStatus.Click += lblPaymentStatus_Click;
            // 
            // txtPaymentStatus
            // 
            txtPaymentStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPaymentStatus.BackColor = Color.FromArgb(248, 250, 252);
            txtPaymentStatus.BorderStyle = BorderStyle.None;
            txtPaymentStatus.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPaymentStatus.ForeColor = Color.FromArgb(15, 23, 42);
            txtPaymentStatus.Location = new Point(14, 42);
            txtPaymentStatus.Margin = new Padding(0);
            txtPaymentStatus.Name = "txtPaymentStatus";
            txtPaymentStatus.ReadOnly = true;
            txtPaymentStatus.Size = new Size(139, 36);
            txtPaymentStatus.TabIndex = 1;
            txtPaymentStatus.TabStop = false;
            txtPaymentStatus.TextChanged += txtPaymentStatus_TextChanged;
            // 
            // flpRelease
            // 
            flpRelease.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flpRelease.AutoSize = true;
            flpRelease.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpRelease.BackColor = Color.Transparent;
            flpRelease.Controls.Add(btnRelease);
            flpRelease.Controls.Add(lblReleaseHint);
            flpRelease.Location = new Point(0, 110);
            flpRelease.Margin = new Padding(0, 12, 0, 0);
            flpRelease.Name = "flpRelease";
            flpRelease.Size = new Size(710, 43);
            flpRelease.TabIndex = 1;
            flpRelease.WrapContents = false;
            // 
            // lblReleaseHint
            // 
            lblReleaseHint.Anchor = AnchorStyles.Left;
            lblReleaseHint.AutoSize = true;
            lblReleaseHint.BackColor = Color.Transparent;
            lblReleaseHint.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReleaseHint.ForeColor = Color.FromArgb(100, 116, 139);
            lblReleaseHint.Location = new Point(116, 16);
            lblReleaseHint.Margin = new Padding(12, 10, 0, 0);
            lblReleaseHint.Name = "lblReleaseHint";
            lblReleaseHint.Size = new Size(415, 20);
            lblReleaseHint.TabIndex = 1;
            lblReleaseHint.Text = "Release is available once the job is Completed and fully paid.";
            // 
            // cardPaymentList
            // 
            cardPaymentList.BackColor = Color.Transparent;
            cardPaymentList.ColumnCount = 1;
            cardPaymentList.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardPaymentList.Controls.Add(lblPaymentListTitle, 0, 0);
            cardPaymentList.Controls.Add(lblPaymentListSubtitle, 0, 1);
            cardPaymentList.Controls.Add(dgvPayments, 0, 2);
            cardPaymentList.Dock = DockStyle.Fill;
            cardPaymentList.Location = new Point(24, 837);
            cardPaymentList.Margin = new Padding(0, 0, 0, 16);
            cardPaymentList.MinimumSize = new Size(0, 260);
            cardPaymentList.Name = "cardPaymentList";
            cardPaymentList.Padding = new Padding(20, 16, 20, 16);
            cardPaymentList.RowCount = 3;
            cardPaymentList.RowStyles.Add(new RowStyle());
            cardPaymentList.RowStyles.Add(new RowStyle());
            cardPaymentList.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardPaymentList.Size = new Size(750, 260);
            cardPaymentList.TabIndex = 3;
            // 
            // lblPaymentListTitle
            // 
            lblPaymentListTitle.Anchor = AnchorStyles.Left;
            lblPaymentListTitle.AutoSize = true;
            lblPaymentListTitle.BackColor = Color.Transparent;
            lblPaymentListTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPaymentListTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPaymentListTitle.Location = new Point(20, 16);
            lblPaymentListTitle.Margin = new Padding(0, 0, 0, 2);
            lblPaymentListTitle.Name = "lblPaymentListTitle";
            lblPaymentListTitle.Size = new Size(216, 30);
            lblPaymentListTitle.TabIndex = 0;
            lblPaymentListTitle.Text = "Payments for this job";
            // 
            // lblPaymentListSubtitle
            // 
            lblPaymentListSubtitle.Anchor = AnchorStyles.Left;
            lblPaymentListSubtitle.AutoSize = true;
            lblPaymentListSubtitle.BackColor = Color.Transparent;
            lblPaymentListSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPaymentListSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblPaymentListSubtitle.Location = new Point(20, 48);
            lblPaymentListSubtitle.Margin = new Padding(0, 0, 0, 14);
            lblPaymentListSubtitle.Name = "lblPaymentListSubtitle";
            lblPaymentListSubtitle.Size = new Size(225, 21);
            lblPaymentListSubtitle.TabIndex = 1;
            lblPaymentListSubtitle.Text = "Every payment recorded so far.";
            // 
            // dgvPayments
            // 
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvPayments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dgvPayments.BackgroundColor = Color.White;
            dgvPayments.BorderStyle = BorderStyle.None;
            dgvPayments.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPayments.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.Padding = new Padding(8, 9, 8, 9);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvPayments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPayments.Columns.AddRange(new DataGridViewColumn[] { dgvPaymentID, dgvPaymentDate, dgvAmount, dgvPaymentMethod });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.Padding = new Padding(8);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvPayments.DefaultCellStyle = dataGridViewCellStyle3;
            dgvPayments.Dock = DockStyle.Fill;
            dgvPayments.EnableHeadersVisualStyles = false;
            dgvPayments.GridColor = Color.FromArgb(226, 232, 240);
            dgvPayments.Location = new Point(20, 83);
            dgvPayments.Margin = new Padding(0);
            dgvPayments.MultiSelect = false;
            dgvPayments.Name = "dgvPayments";
            dgvPayments.ReadOnly = true;
            dgvPayments.RowHeadersVisible = false;
            dgvPayments.RowHeadersWidth = 51;
            dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.Size = new Size(710, 161);
            dgvPayments.TabIndex = 2;
            dgvPayments.CellContentClick += dgvPayments_CellContentClick;
            // 
            // dgvPaymentID
            // 
            dgvPaymentID.FillWeight = 45F;
            dgvPaymentID.HeaderText = "Payment ID";
            dgvPaymentID.MinimumWidth = 55;
            dgvPaymentID.Name = "dgvPaymentID";
            dgvPaymentID.ReadOnly = true;
            // 
            // dgvPaymentDate
            // 
            dgvPaymentDate.FillWeight = 85F;
            dgvPaymentDate.HeaderText = "Date";
            dgvPaymentDate.MinimumWidth = 55;
            dgvPaymentDate.Name = "dgvPaymentDate";
            dgvPaymentDate.ReadOnly = true;
            // 
            // dgvAmount
            // 
            dgvAmount.FillWeight = 75F;
            dgvAmount.HeaderText = "Amount";
            dgvAmount.MinimumWidth = 55;
            dgvAmount.Name = "dgvAmount";
            dgvAmount.ReadOnly = true;
            // 
            // dgvPaymentMethod
            // 
            dgvPaymentMethod.FillWeight = 85F;
            dgvPaymentMethod.HeaderText = "Method";
            dgvPaymentMethod.MinimumWidth = 55;
            dgvPaymentMethod.Name = "dgvPaymentMethod";
            dgvPaymentMethod.ReadOnly = true;
            // 
            // PaymentForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1034, 1055);
            Controls.Add(pnlContent);
            Controls.Add(pnlPaymentTitle);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(900, 560);
            Name = "PaymentForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            Load += PaymentForm_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlPaymentTitle.ResumeLayout(false);
            pnlPaymentTitle.PerformLayout();
            pnlContent.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            cardChooseJob.ResumeLayout(false);
            cardChooseJob.PerformLayout();
            tlpFieldsJob.ResumeLayout(false);
            tlpFieldsJob.PerformLayout();
            tlpCellRepairJob.ResumeLayout(false);
            tlpCellRepairJob.PerformLayout();
            tlpCellCustomer.ResumeLayout(false);
            tlpCellCustomer.PerformLayout();
            tlpCellDevice.ResumeLayout(false);
            tlpCellDevice.PerformLayout();
            tlpCellCurrentStatus.ResumeLayout(false);
            tlpCellCurrentStatus.PerformLayout();
            tlpTwoCardsMoney.ResumeLayout(false);
            tlpTwoCardsMoney.PerformLayout();
            cardCosts.ResumeLayout(false);
            cardCosts.PerformLayout();
            tlpStackCosts.ResumeLayout(false);
            tlpStackCosts.PerformLayout();
            tlpFieldsCost.ResumeLayout(false);
            tlpFieldsCost.PerformLayout();
            tlpCellLaborCost.ResumeLayout(false);
            tlpCellLaborCost.PerformLayout();
            tlpCellPartsCost.ResumeLayout(false);
            tlpCellPartsCost.PerformLayout();
            flpButtonsCost.ResumeLayout(false);
            flpButtonsCost.PerformLayout();
            cardRecordPayment.ResumeLayout(false);
            cardRecordPayment.PerformLayout();
            tlpStackRecordPayment.ResumeLayout(false);
            tlpStackRecordPayment.PerformLayout();
            tlpFieldsPay.ResumeLayout(false);
            tlpFieldsPay.PerformLayout();
            tlpCellAmountPaid.ResumeLayout(false);
            tlpCellAmountPaid.PerformLayout();
            tlpCellPaymentMethod.ResumeLayout(false);
            tlpCellPaymentMethod.PerformLayout();
            tlpCellPaymentDate.ResumeLayout(false);
            tlpCellPaymentDate.PerformLayout();
            flpButtonsPay.ResumeLayout(false);
            flpButtonsPay.PerformLayout();
            cardSummary.ResumeLayout(false);
            cardSummary.PerformLayout();
            tlpStackSummary.ResumeLayout(false);
            tlpStackSummary.PerformLayout();
            tlpTiles.ResumeLayout(false);
            tlpTiles.PerformLayout();
            cardTileTotalCost.ResumeLayout(false);
            cardTileTotalCost.PerformLayout();
            cardTilePaid.ResumeLayout(false);
            cardTilePaid.PerformLayout();
            cardTileBalance.ResumeLayout(false);
            cardTileBalance.PerformLayout();
            cardTileStatus.ResumeLayout(false);
            cardTileStatus.PerformLayout();
            flpRelease.ResumeLayout(false);
            flpRelease.PerformLayout();
            cardPaymentList.ResumeLayout(false);
            cardPaymentList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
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
        private Panel pnlPaymentTitle = null!;
        private Label lblPaymentTL = null!;
        private Label lblPageSubtitle = null!;
        private Panel pnlTitleLine = null!;
        private Panel pnlContent = null!;
        private TableLayoutPanel tlpRoot = null!;
        private TextBox txtCustomer = null!;
        private TextBox txtDevice = null!;
        private TextBox txtCurrentStatus = null!;
        private Label lblRepairJob = null!;
        private ComboBox cboRepairJob = null!;
        private Label lblCustomer = null!;
        private Label lblDevice = null!;
        private Label lblCurrentStatus = null!;
        private TableLayoutPanel tlpFieldsJob = null!;
        private TableLayoutPanel tlpCellRepairJob = null!;
        private Label lblHintRepairJob = null!;
        private TableLayoutPanel tlpCellCustomer = null!;
        private TableLayoutPanel tlpCellDevice = null!;
        private TableLayoutPanel tlpCellCurrentStatus = null!;
        private CardPanel cardChooseJob = null!;
        private Label lblChooseJobTitle = null!;
        private Button btnSaveCost = null!;
        private Label lblLaborCost = null!;
        private TextBox txtLaborCost = null!;
        private Label lblPartsCost = null!;
        private TextBox txtPartsCost = null!;
        private TableLayoutPanel tlpFieldsCost = null!;
        private TableLayoutPanel tlpCellLaborCost = null!;
        private Label lblHintLaborCost = null!;
        private TableLayoutPanel tlpCellPartsCost = null!;
        private Label lblHintPartsCost = null!;
        private FlowLayoutPanel flpButtonsCost = null!;
        private TableLayoutPanel tlpStackCosts = null!;
        private CardPanel cardCosts = null!;
        private Label lblCostsTitle = null!;
        private Label lblCostsSubtitle = null!;
        private Button btnAdd = null!;
        private Button btnClear = null!;
        private Label lblAmountPaid = null!;
        private TextBox txtAmountPaid = null!;
        private Label lblPaymentMethod = null!;
        private ComboBox cboPaymentMethod = null!;
        private Label lblPaymentDate = null!;
        private DateTimePicker dtpPaymentDate = null!;
        private TableLayoutPanel tlpFieldsPay = null!;
        private TableLayoutPanel tlpCellAmountPaid = null!;
        private TableLayoutPanel tlpCellPaymentMethod = null!;
        private TableLayoutPanel tlpCellPaymentDate = null!;
        private FlowLayoutPanel flpButtonsPay = null!;
        private TableLayoutPanel tlpStackRecordPayment = null!;
        private CardPanel cardRecordPayment = null!;
        private Label lblRecordPaymentTitle = null!;
        private Label lblRecordPaymentSubtitle = null!;
        private TableLayoutPanel tlpTwoCardsMoney = null!;
        private TableLayoutPanel tlpTiles = null!;
        private Label lblTotalCost = null!;
        private TextBox txtTotalCost = null!;
        private CardPanel cardTileTotalCost = null!;
        private Label lblTotalPaidSoFar = null!;
        private TextBox txtTotalPaidSoFar = null!;
        private CardPanel cardTilePaid = null!;
        private Label lblRemainingBalance = null!;
        private TextBox txtRemainingBalance = null!;
        private CardPanel cardTileBalance = null!;
        private Label lblPaymentStatus = null!;
        private TextBox txtPaymentStatus = null!;
        private CardPanel cardTileStatus = null!;
        private Button btnRelease = null!;
        private Label lblReleaseHint = null!;
        private FlowLayoutPanel flpRelease = null!;
        private TableLayoutPanel tlpStackSummary = null!;
        private CardPanel cardSummary = null!;
        private Label lblSummaryTitle = null!;
        private Label lblSummarySubtitle = null!;
        private DataGridView dgvPayments = null!;
        private DataGridViewTextBoxColumn dgvPaymentID = null!;
        private DataGridViewTextBoxColumn dgvPaymentDate = null!;
        private DataGridViewTextBoxColumn dgvAmount = null!;
        private DataGridViewTextBoxColumn dgvPaymentMethod = null!;
        private CardPanel cardPaymentList = null!;
        private Label lblPaymentListTitle = null!;
        private Label lblPaymentListSubtitle = null!;
    }
}
