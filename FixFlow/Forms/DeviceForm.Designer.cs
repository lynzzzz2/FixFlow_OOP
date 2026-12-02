using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class DeviceForm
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
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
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
            pnlDeviceTitle = new Panel();
            lblDeviceTL = new Label();
            lblPageSubtitle = new Label();
            pnlTitleLine = new Panel();
            pnlContent = new Panel();
            tlpRoot = new TableLayoutPanel();
            cardDeviceDetails = new CardPanel();
            lblDeviceDetailsTitle = new Label();
            lblDeviceDetailsSubtitle = new Label();
            tlpStackDeviceDetails = new TableLayoutPanel();
            tlpFieldsDevice = new TableLayoutPanel();
            tlpCellCustomer = new TableLayoutPanel();
            lblCustomer = new Label();
            cboCustomer = new ComboBox();
            lblHintCustomer = new Label();
            tlpCellDeviceType = new TableLayoutPanel();
            lblDeviceType = new Label();
            cboDeviceType = new ComboBox();
            lblHintDeviceType = new Label();
            tlpCellBrandModel = new TableLayoutPanel();
            lblBrandModel = new Label();
            txtBrandModel = new TextBox();
            tlpCellSerialNumber = new TableLayoutPanel();
            lblSerialNumber = new Label();
            txtSerialNumber = new TextBox();
            tlpCellCondition = new TableLayoutPanel();
            lblConditionHint = new Label();
            txtCondition = new TextBox();
            tlpCellDeviceID = new TableLayoutPanel();
            lblDeviceID = new Label();
            txtDeviceID = new TextBox();
            lblHintDeviceID = new Label();
            tlpCellDeviceSummary = new TableLayoutPanel();
            lblDeviceSummary = new Label();
            txtDeviceSummary = new TextBox();
            flpButtonsDevice = new FlowLayoutPanel();
            cardDeviceList = new CardPanel();
            lblDeviceListTitle = new Label();
            lblDeviceListSubtitle = new Label();
            tlpStackDeviceList = new TableLayoutPanel();
            tlpFieldsSearch = new TableLayoutPanel();
            tlpCellSearch = new TableLayoutPanel();
            lblSearch = new Label();
            tlpSearchRowDevice = new TableLayoutPanel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvDevices = new DataGridView();
            pnlSidebar.SuspendLayout();
            pnlDeviceTitle.SuspendLayout();
            pnlContent.SuspendLayout();
            tlpRoot.SuspendLayout();
            cardDeviceDetails.SuspendLayout();
            tlpStackDeviceDetails.SuspendLayout();
            tlpFieldsDevice.SuspendLayout();
            tlpCellCustomer.SuspendLayout();
            tlpCellDeviceType.SuspendLayout();
            tlpCellBrandModel.SuspendLayout();
            tlpCellSerialNumber.SuspendLayout();
            tlpCellCondition.SuspendLayout();
            tlpCellDeviceID.SuspendLayout();
            tlpCellDeviceSummary.SuspendLayout();
            flpButtonsDevice.SuspendLayout();
            cardDeviceList.SuspendLayout();
            tlpStackDeviceList.SuspendLayout();
            tlpFieldsSearch.SuspendLayout();
            tlpCellSearch.SuspendLayout();
            tlpSearchRowDevice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDevices).BeginInit();
            SuspendLayout();
            // 
            // toolTip1
            // 
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 400;
            toolTip1.ReshowDelay = 200;
            // 
            // btnAdd
            // 
            btnAdd.AutoSize = true;
            btnAdd.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            btnAdd.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 64, 175);
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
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
            btnAdd.Text = "Add";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnAdd, "Save the details above as a NEW device");
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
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
            toolTip1.SetToolTip(btnUpdate, "Save changes to the device selected in the table");
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.AutoSize = true;
            btnDelete.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDelete.BackColor = Color.White;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(254, 226, 226);
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.FromArgb(220, 38, 38);
            btnDelete.Location = new Point(222, 0);
            btnDelete.Margin = new Padding(0, 0, 10, 0);
            btnDelete.MinimumSize = new Size(100, 38);
            btnDelete.Name = "btnDelete";
            btnDelete.Padding = new Padding(12, 4, 12, 4);
            btnDelete.Size = new Size(100, 43);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnDelete, "Delete the device selected in the table");
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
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
            btnClear.Location = new Point(332, 0);
            btnClear.Margin = new Padding(0, 0, 10, 0);
            btnClear.MinimumSize = new Size(100, 38);
            btnClear.Name = "btnClear";
            btnClear.Padding = new Padding(12, 4, 12, 4);
            btnClear.Size = new Size(100, 43);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.TextImageRelation = TextImageRelation.ImageBeforeText;
            toolTip1.SetToolTip(btnClear, "Empty all the boxes to start over");
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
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
            btnDevices.BackColor = Color.FromArgb(37, 99, 235);
            btnDevices.Cursor = Cursors.Hand;
            btnDevices.FlatAppearance.BorderSize = 0;
            btnDevices.FlatAppearance.MouseDownBackColor = Color.FromArgb(37, 99, 235);
            btnDevices.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnDevices.FlatStyle = FlatStyle.Flat;
            btnDevices.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDevices.ForeColor = Color.White;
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
            // pnlDeviceTitle
            // 
            pnlDeviceTitle.BackColor = Color.White;
            pnlDeviceTitle.Controls.Add(lblDeviceTL);
            pnlDeviceTitle.Controls.Add(lblPageSubtitle);
            pnlDeviceTitle.Controls.Add(pnlTitleLine);
            pnlDeviceTitle.Dock = DockStyle.Top;
            pnlDeviceTitle.Location = new Point(236, 0);
            pnlDeviceTitle.Name = "pnlDeviceTitle";
            pnlDeviceTitle.Size = new Size(798, 84);
            pnlDeviceTitle.TabIndex = 1;
            pnlDeviceTitle.Paint += pnlDeviceTitle_Paint;
            // 
            // lblDeviceTL
            // 
            lblDeviceTL.AutoSize = true;
            lblDeviceTL.BackColor = Color.Transparent;
            lblDeviceTL.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeviceTL.ForeColor = Color.FromArgb(15, 23, 42);
            lblDeviceTL.Location = new Point(28, 12);
            lblDeviceTL.Name = "lblDeviceTL";
            lblDeviceTL.Size = new Size(301, 41);
            lblDeviceTL.TabIndex = 0;
            lblDeviceTL.Text = "Device Management";
            lblDeviceTL.Click += lblDeviceTL_Click;
            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.BackColor = Color.Transparent;
            lblPageSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPageSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblPageSubtitle.Location = new Point(30, 50);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(682, 23);
            lblPageSubtitle.TabIndex = 1;
            lblPageSubtitle.Text = "Register a customer's laptop or desktop. Add the customer first if they are not in the list.";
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
            tlpRoot.Controls.Add(cardDeviceDetails, 0, 0);
            tlpRoot.Controls.Add(cardDeviceList, 0, 1);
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
            // cardDeviceDetails
            // 
            cardDeviceDetails.AutoSize = true;
            cardDeviceDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardDeviceDetails.BackColor = Color.Transparent;
            cardDeviceDetails.ColumnCount = 1;
            cardDeviceDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardDeviceDetails.Controls.Add(lblDeviceDetailsTitle, 0, 0);
            cardDeviceDetails.Controls.Add(lblDeviceDetailsSubtitle, 0, 1);
            cardDeviceDetails.Controls.Add(tlpStackDeviceDetails, 0, 2);
            cardDeviceDetails.Dock = DockStyle.Fill;
            cardDeviceDetails.Location = new Point(24, 20);
            cardDeviceDetails.Margin = new Padding(0, 0, 0, 16);
            cardDeviceDetails.Name = "cardDeviceDetails";
            cardDeviceDetails.Padding = new Padding(20, 16, 20, 16);
            cardDeviceDetails.RowCount = 3;
            cardDeviceDetails.RowStyles.Add(new RowStyle());
            cardDeviceDetails.RowStyles.Add(new RowStyle());
            cardDeviceDetails.RowStyles.Add(new RowStyle());
            cardDeviceDetails.Size = new Size(729, 396);
            cardDeviceDetails.TabIndex = 0;
            // 
            // lblDeviceDetailsTitle
            // 
            lblDeviceDetailsTitle.Anchor = AnchorStyles.Left;
            lblDeviceDetailsTitle.AutoSize = true;
            lblDeviceDetailsTitle.BackColor = Color.Transparent;
            lblDeviceDetailsTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeviceDetailsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblDeviceDetailsTitle.Location = new Point(20, 16);
            lblDeviceDetailsTitle.Margin = new Padding(0, 0, 0, 2);
            lblDeviceDetailsTitle.Name = "lblDeviceDetailsTitle";
            lblDeviceDetailsTitle.Size = new Size(144, 30);
            lblDeviceDetailsTitle.TabIndex = 0;
            lblDeviceDetailsTitle.Text = "Device details";
            // 
            // lblDeviceDetailsSubtitle
            // 
            lblDeviceDetailsSubtitle.Anchor = AnchorStyles.Left;
            lblDeviceDetailsSubtitle.AutoSize = true;
            lblDeviceDetailsSubtitle.BackColor = Color.Transparent;
            lblDeviceDetailsSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeviceDetailsSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblDeviceDetailsSubtitle.Location = new Point(20, 48);
            lblDeviceDetailsSubtitle.Margin = new Padding(0, 0, 0, 14);
            lblDeviceDetailsSubtitle.Name = "lblDeviceDetailsSubtitle";
            lblDeviceDetailsSubtitle.Size = new Size(620, 21);
            lblDeviceDetailsSubtitle.TabIndex = 1;
            lblDeviceDetailsSubtitle.Text = "Choose the owner, then describe the device and press Add. Boxes marked * are required.";
            // 
            // tlpStackDeviceDetails
            // 
            tlpStackDeviceDetails.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpStackDeviceDetails.AutoSize = true;
            tlpStackDeviceDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpStackDeviceDetails.BackColor = Color.Transparent;
            tlpStackDeviceDetails.ColumnCount = 1;
            tlpStackDeviceDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStackDeviceDetails.Controls.Add(tlpFieldsDevice, 0, 0);
            tlpStackDeviceDetails.Controls.Add(flpButtonsDevice, 0, 1);
            tlpStackDeviceDetails.Location = new Point(20, 83);
            tlpStackDeviceDetails.Margin = new Padding(0);
            tlpStackDeviceDetails.Name = "tlpStackDeviceDetails";
            tlpStackDeviceDetails.RowCount = 2;
            tlpStackDeviceDetails.RowStyles.Add(new RowStyle());
            tlpStackDeviceDetails.RowStyles.Add(new RowStyle());
            tlpStackDeviceDetails.Size = new Size(689, 297);
            tlpStackDeviceDetails.TabIndex = 2;
            // 
            // tlpFieldsDevice
            // 
            tlpFieldsDevice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpFieldsDevice.AutoSize = true;
            tlpFieldsDevice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFieldsDevice.BackColor = Color.Transparent;
            tlpFieldsDevice.ColumnCount = 3;
            tlpFieldsDevice.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlpFieldsDevice.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlpFieldsDevice.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlpFieldsDevice.Controls.Add(tlpCellCustomer, 0, 0);
            tlpFieldsDevice.Controls.Add(tlpCellDeviceType, 1, 0);
            tlpFieldsDevice.Controls.Add(tlpCellBrandModel, 2, 0);
            tlpFieldsDevice.Controls.Add(tlpCellSerialNumber, 0, 1);
            tlpFieldsDevice.Controls.Add(tlpCellCondition, 1, 1);
            tlpFieldsDevice.Controls.Add(tlpCellDeviceID, 0, 2);
            tlpFieldsDevice.Controls.Add(tlpCellDeviceSummary, 1, 2);
            tlpFieldsDevice.Location = new Point(0, 0);
            tlpFieldsDevice.Margin = new Padding(0);
            tlpFieldsDevice.Name = "tlpFieldsDevice";
            tlpFieldsDevice.RowCount = 3;
            tlpFieldsDevice.RowStyles.Add(new RowStyle());
            tlpFieldsDevice.RowStyles.Add(new RowStyle());
            tlpFieldsDevice.RowStyles.Add(new RowStyle());
            tlpFieldsDevice.Size = new Size(689, 250);
            tlpFieldsDevice.TabIndex = 0;
            // 
            // tlpCellCustomer
            // 
            tlpCellCustomer.AutoSize = true;
            tlpCellCustomer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellCustomer.BackColor = Color.Transparent;
            tlpCellCustomer.ColumnCount = 1;
            tlpCellCustomer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellCustomer.Controls.Add(lblCustomer, 0, 0);
            tlpCellCustomer.Controls.Add(cboCustomer, 0, 1);
            tlpCellCustomer.Controls.Add(lblHintCustomer, 0, 2);
            tlpCellCustomer.Dock = DockStyle.Fill;
            tlpCellCustomer.Location = new Point(0, 0);
            tlpCellCustomer.Margin = new Padding(0, 0, 16, 12);
            tlpCellCustomer.Name = "tlpCellCustomer";
            tlpCellCustomer.RowCount = 3;
            tlpCellCustomer.RowStyles.Add(new RowStyle());
            tlpCellCustomer.RowStyles.Add(new RowStyle());
            tlpCellCustomer.RowStyles.Add(new RowStyle());
            tlpCellCustomer.Size = new Size(213, 79);
            tlpCellCustomer.TabIndex = 0;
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
            lblCustomer.Size = new Size(92, 21);
            lblCustomer.TabIndex = 0;
            lblCustomer.Text = "Customer *";
            lblCustomer.Click += lblCustomer_Click;
            // 
            // cboCustomer
            // 
            cboCustomer.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboCustomer.DropDownWidth = 380;
            cboCustomer.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboCustomer.FormattingEnabled = true;
            cboCustomer.Location = new Point(0, 25);
            cboCustomer.Margin = new Padding(0);
            cboCustomer.Name = "cboCustomer";
            cboCustomer.Size = new Size(213, 31);
            cboCustomer.TabIndex = 1;
            cboCustomer.SelectedIndexChanged += cboCustomer_SelectedIndexChanged;
            // 
            // lblHintCustomer
            // 
            lblHintCustomer.Anchor = AnchorStyles.Left;
            lblHintCustomer.AutoSize = true;
            lblHintCustomer.BackColor = Color.Transparent;
            lblHintCustomer.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHintCustomer.ForeColor = Color.FromArgb(100, 116, 139);
            lblHintCustomer.Location = new Point(0, 59);
            lblHintCustomer.Margin = new Padding(0, 3, 0, 0);
            lblHintCustomer.Name = "lblHintCustomer";
            lblHintCustomer.Size = new Size(159, 20);
            lblHintCustomer.TabIndex = 2;
            lblHintCustomer.Text = "Who owns this device?";
            // 
            // tlpCellDeviceType
            // 
            tlpCellDeviceType.AutoSize = true;
            tlpCellDeviceType.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellDeviceType.BackColor = Color.Transparent;
            tlpCellDeviceType.ColumnCount = 1;
            tlpCellDeviceType.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellDeviceType.Controls.Add(lblDeviceType, 0, 0);
            tlpCellDeviceType.Controls.Add(cboDeviceType, 0, 1);
            tlpCellDeviceType.Controls.Add(lblHintDeviceType, 0, 2);
            tlpCellDeviceType.Dock = DockStyle.Fill;
            tlpCellDeviceType.Location = new Point(229, 0);
            tlpCellDeviceType.Margin = new Padding(0, 0, 16, 12);
            tlpCellDeviceType.Name = "tlpCellDeviceType";
            tlpCellDeviceType.RowCount = 3;
            tlpCellDeviceType.RowStyles.Add(new RowStyle());
            tlpCellDeviceType.RowStyles.Add(new RowStyle());
            tlpCellDeviceType.RowStyles.Add(new RowStyle());
            tlpCellDeviceType.Size = new Size(213, 79);
            tlpCellDeviceType.TabIndex = 1;
            // 
            // lblDeviceType
            // 
            lblDeviceType.Anchor = AnchorStyles.Left;
            lblDeviceType.AutoSize = true;
            lblDeviceType.BackColor = Color.Transparent;
            lblDeviceType.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeviceType.ForeColor = Color.FromArgb(51, 65, 85);
            lblDeviceType.Location = new Point(0, 0);
            lblDeviceType.Margin = new Padding(0, 0, 0, 4);
            lblDeviceType.Name = "lblDeviceType";
            lblDeviceType.Size = new Size(109, 21);
            lblDeviceType.TabIndex = 0;
            lblDeviceType.Text = "Device Type *";
            lblDeviceType.Click += lblDeviceType_Click;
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
            cboDeviceType.Size = new Size(213, 31);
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
            lblHintDeviceType.Size = new Size(133, 20);
            lblHintDeviceType.TabIndex = 2;
            lblHintDeviceType.Text = "Laptop or Desktop";
            // 
            // tlpCellBrandModel
            // 
            tlpCellBrandModel.AutoSize = true;
            tlpCellBrandModel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellBrandModel.BackColor = Color.Transparent;
            tlpCellBrandModel.ColumnCount = 1;
            tlpCellBrandModel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellBrandModel.Controls.Add(lblBrandModel, 0, 0);
            tlpCellBrandModel.Controls.Add(txtBrandModel, 0, 1);
            tlpCellBrandModel.Dock = DockStyle.Fill;
            tlpCellBrandModel.Location = new Point(458, 0);
            tlpCellBrandModel.Margin = new Padding(0, 0, 16, 12);
            tlpCellBrandModel.Name = "tlpCellBrandModel";
            tlpCellBrandModel.RowCount = 2;
            tlpCellBrandModel.RowStyles.Add(new RowStyle());
            tlpCellBrandModel.RowStyles.Add(new RowStyle());
            tlpCellBrandModel.Size = new Size(215, 79);
            tlpCellBrandModel.TabIndex = 2;
            // 
            // lblBrandModel
            // 
            lblBrandModel.Anchor = AnchorStyles.Left;
            lblBrandModel.AutoSize = true;
            lblBrandModel.BackColor = Color.Transparent;
            lblBrandModel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBrandModel.ForeColor = Color.FromArgb(51, 65, 85);
            lblBrandModel.Location = new Point(0, 0);
            lblBrandModel.Margin = new Padding(0, 0, 0, 4);
            lblBrandModel.Name = "lblBrandModel";
            lblBrandModel.Size = new Size(127, 21);
            lblBrandModel.TabIndex = 0;
            lblBrandModel.Text = "Brand / Model *";
            lblBrandModel.Click += lblBrandModel_Click;
            // 
            // txtBrandModel
            // 
            txtBrandModel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtBrandModel.BackColor = Color.White;
            txtBrandModel.BorderStyle = BorderStyle.FixedSingle;
            txtBrandModel.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBrandModel.ForeColor = Color.FromArgb(15, 23, 42);
            txtBrandModel.Location = new Point(0, 36);
            txtBrandModel.Margin = new Padding(0);
            txtBrandModel.Name = "txtBrandModel";
            txtBrandModel.PlaceholderText = "e.g. Acer Aspire 5";
            txtBrandModel.Size = new Size(215, 31);
            txtBrandModel.TabIndex = 1;
            txtBrandModel.TextChanged += txtBrandModel_TextChanged;
            // 
            // tlpCellSerialNumber
            // 
            tlpCellSerialNumber.AutoSize = true;
            tlpCellSerialNumber.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellSerialNumber.BackColor = Color.Transparent;
            tlpCellSerialNumber.ColumnCount = 1;
            tlpCellSerialNumber.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellSerialNumber.Controls.Add(lblSerialNumber, 0, 0);
            tlpCellSerialNumber.Controls.Add(txtSerialNumber, 0, 1);
            tlpCellSerialNumber.Dock = DockStyle.Fill;
            tlpCellSerialNumber.Location = new Point(0, 91);
            tlpCellSerialNumber.Margin = new Padding(0, 0, 16, 12);
            tlpCellSerialNumber.Name = "tlpCellSerialNumber";
            tlpCellSerialNumber.RowCount = 2;
            tlpCellSerialNumber.RowStyles.Add(new RowStyle());
            tlpCellSerialNumber.RowStyles.Add(new RowStyle());
            tlpCellSerialNumber.Size = new Size(213, 56);
            tlpCellSerialNumber.TabIndex = 3;
            // 
            // lblSerialNumber
            // 
            lblSerialNumber.Anchor = AnchorStyles.Left;
            lblSerialNumber.AutoSize = true;
            lblSerialNumber.BackColor = Color.Transparent;
            lblSerialNumber.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSerialNumber.ForeColor = Color.FromArgb(51, 65, 85);
            lblSerialNumber.Location = new Point(0, 0);
            lblSerialNumber.Margin = new Padding(0, 0, 0, 4);
            lblSerialNumber.Name = "lblSerialNumber";
            lblSerialNumber.Size = new Size(114, 21);
            lblSerialNumber.TabIndex = 0;
            lblSerialNumber.Text = "Serial Number";
            // 
            // txtSerialNumber
            // 
            txtSerialNumber.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSerialNumber.BackColor = Color.White;
            txtSerialNumber.BorderStyle = BorderStyle.FixedSingle;
            txtSerialNumber.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSerialNumber.ForeColor = Color.FromArgb(15, 23, 42);
            txtSerialNumber.Location = new Point(0, 25);
            txtSerialNumber.Margin = new Padding(0);
            txtSerialNumber.Name = "txtSerialNumber";
            txtSerialNumber.PlaceholderText = "Optional";
            txtSerialNumber.Size = new Size(213, 31);
            txtSerialNumber.TabIndex = 1;
            // 
            // tlpCellCondition
            // 
            tlpCellCondition.AutoSize = true;
            tlpCellCondition.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellCondition.BackColor = Color.Transparent;
            tlpCellCondition.ColumnCount = 1;
            tlpFieldsDevice.SetColumnSpan(tlpCellCondition, 2);
            tlpCellCondition.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellCondition.Controls.Add(lblConditionHint, 0, 0);
            tlpCellCondition.Controls.Add(txtCondition, 0, 1);
            tlpCellCondition.Dock = DockStyle.Fill;
            tlpCellCondition.Location = new Point(229, 91);
            tlpCellCondition.Margin = new Padding(0, 0, 16, 12);
            tlpCellCondition.Name = "tlpCellCondition";
            tlpCellCondition.RowCount = 2;
            tlpCellCondition.RowStyles.Add(new RowStyle());
            tlpCellCondition.RowStyles.Add(new RowStyle());
            tlpCellCondition.Size = new Size(444, 56);
            tlpCellCondition.TabIndex = 4;
            // 
            // lblConditionHint
            // 
            lblConditionHint.Anchor = AnchorStyles.Left;
            lblConditionHint.AutoSize = true;
            lblConditionHint.BackColor = Color.Transparent;
            lblConditionHint.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblConditionHint.ForeColor = Color.FromArgb(51, 65, 85);
            lblConditionHint.Location = new Point(0, 0);
            lblConditionHint.Margin = new Padding(0, 0, 0, 4);
            lblConditionHint.Name = "lblConditionHint";
            lblConditionHint.Size = new Size(123, 21);
            lblConditionHint.TabIndex = 0;
            lblConditionHint.Text = "Condition Note";
            lblConditionHint.Click += lblConditionHint_Click;
            // 
            // txtCondition
            // 
            txtCondition.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCondition.BackColor = Color.White;
            txtCondition.BorderStyle = BorderStyle.FixedSingle;
            txtCondition.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCondition.ForeColor = Color.FromArgb(15, 23, 42);
            txtCondition.Location = new Point(0, 25);
            txtCondition.Margin = new Padding(0);
            txtCondition.Name = "txtCondition";
            txtCondition.PlaceholderText = "e.g. Slow charging, cracked screen  (optional)";
            txtCondition.Size = new Size(444, 31);
            txtCondition.TabIndex = 1;
            txtCondition.TextChanged += txtCondition_TextChanged;
            // 
            // tlpCellDeviceID
            // 
            tlpCellDeviceID.AutoSize = true;
            tlpCellDeviceID.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellDeviceID.BackColor = Color.Transparent;
            tlpCellDeviceID.ColumnCount = 1;
            tlpCellDeviceID.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellDeviceID.Controls.Add(lblDeviceID, 0, 0);
            tlpCellDeviceID.Controls.Add(txtDeviceID, 0, 1);
            tlpCellDeviceID.Controls.Add(lblHintDeviceID, 0, 2);
            tlpCellDeviceID.Dock = DockStyle.Fill;
            tlpCellDeviceID.Location = new Point(0, 159);
            tlpCellDeviceID.Margin = new Padding(0, 0, 16, 12);
            tlpCellDeviceID.Name = "tlpCellDeviceID";
            tlpCellDeviceID.RowCount = 3;
            tlpCellDeviceID.RowStyles.Add(new RowStyle());
            tlpCellDeviceID.RowStyles.Add(new RowStyle());
            tlpCellDeviceID.RowStyles.Add(new RowStyle());
            tlpCellDeviceID.Size = new Size(213, 79);
            tlpCellDeviceID.TabIndex = 5;
            // 
            // lblDeviceID
            // 
            lblDeviceID.Anchor = AnchorStyles.Left;
            lblDeviceID.AutoSize = true;
            lblDeviceID.BackColor = Color.Transparent;
            lblDeviceID.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeviceID.ForeColor = Color.FromArgb(51, 65, 85);
            lblDeviceID.Location = new Point(0, 0);
            lblDeviceID.Margin = new Padding(0, 0, 0, 4);
            lblDeviceID.Name = "lblDeviceID";
            lblDeviceID.Size = new Size(79, 21);
            lblDeviceID.TabIndex = 0;
            lblDeviceID.Text = "Device ID";
            lblDeviceID.Click += lblDeviceID_Click;
            // 
            // txtDeviceID
            // 
            txtDeviceID.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDeviceID.BackColor = Color.White;
            txtDeviceID.BorderStyle = BorderStyle.FixedSingle;
            txtDeviceID.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDeviceID.ForeColor = Color.FromArgb(15, 23, 42);
            txtDeviceID.Location = new Point(0, 25);
            txtDeviceID.Margin = new Padding(0);
            txtDeviceID.Name = "txtDeviceID";
            txtDeviceID.ReadOnly = true;
            txtDeviceID.Size = new Size(213, 31);
            txtDeviceID.TabIndex = 1;
            txtDeviceID.TabStop = false;
            txtDeviceID.TextChanged += txtDeviceID_TextChanged;
            // 
            // lblHintDeviceID
            // 
            lblHintDeviceID.Anchor = AnchorStyles.Left;
            lblHintDeviceID.AutoSize = true;
            lblHintDeviceID.BackColor = Color.Transparent;
            lblHintDeviceID.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHintDeviceID.ForeColor = Color.FromArgb(100, 116, 139);
            lblHintDeviceID.Location = new Point(0, 59);
            lblHintDeviceID.Margin = new Padding(0, 3, 0, 0);
            lblHintDeviceID.Name = "lblHintDeviceID";
            lblHintDeviceID.Size = new Size(158, 20);
            lblHintDeviceID.TabIndex = 2;
            lblHintDeviceID.Text = "Filled in automatically.";
            // 
            // tlpCellDeviceSummary
            // 
            tlpCellDeviceSummary.AutoSize = true;
            tlpCellDeviceSummary.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellDeviceSummary.BackColor = Color.Transparent;
            tlpCellDeviceSummary.ColumnCount = 1;
            tlpFieldsDevice.SetColumnSpan(tlpCellDeviceSummary, 2);
            tlpCellDeviceSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellDeviceSummary.Controls.Add(lblDeviceSummary, 0, 0);
            tlpCellDeviceSummary.Controls.Add(txtDeviceSummary, 0, 1);
            tlpCellDeviceSummary.Dock = DockStyle.Fill;
            tlpCellDeviceSummary.Location = new Point(229, 159);
            tlpCellDeviceSummary.Margin = new Padding(0, 0, 16, 12);
            tlpCellDeviceSummary.Name = "tlpCellDeviceSummary";
            tlpCellDeviceSummary.RowCount = 2;
            tlpCellDeviceSummary.RowStyles.Add(new RowStyle());
            tlpCellDeviceSummary.RowStyles.Add(new RowStyle());
            tlpCellDeviceSummary.Size = new Size(444, 79);
            tlpCellDeviceSummary.TabIndex = 6;
            // 
            // lblDeviceSummary
            // 
            lblDeviceSummary.Anchor = AnchorStyles.Left;
            lblDeviceSummary.AutoSize = true;
            lblDeviceSummary.BackColor = Color.Transparent;
            lblDeviceSummary.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeviceSummary.ForeColor = Color.FromArgb(51, 65, 85);
            lblDeviceSummary.Location = new Point(0, 0);
            lblDeviceSummary.Margin = new Padding(0, 0, 0, 4);
            lblDeviceSummary.Name = "lblDeviceSummary";
            lblDeviceSummary.Size = new Size(132, 21);
            lblDeviceSummary.TabIndex = 0;
            lblDeviceSummary.Text = "Device Summary";
            lblDeviceSummary.Click += lblDeviceSummary_Click;
            // 
            // txtDeviceSummary
            // 
            txtDeviceSummary.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDeviceSummary.BackColor = Color.White;
            txtDeviceSummary.BorderStyle = BorderStyle.FixedSingle;
            txtDeviceSummary.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDeviceSummary.ForeColor = Color.FromArgb(15, 23, 42);
            txtDeviceSummary.Location = new Point(0, 36);
            txtDeviceSummary.Margin = new Padding(0);
            txtDeviceSummary.Name = "txtDeviceSummary";
            txtDeviceSummary.ReadOnly = true;
            txtDeviceSummary.Size = new Size(444, 31);
            txtDeviceSummary.TabIndex = 1;
            txtDeviceSummary.TabStop = false;
            txtDeviceSummary.TextChanged += txtDeviceSummary_TextChanged;
            // 
            // flpButtonsDevice
            // 
            flpButtonsDevice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flpButtonsDevice.AutoSize = true;
            flpButtonsDevice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpButtonsDevice.BackColor = Color.Transparent;
            flpButtonsDevice.Controls.Add(btnAdd);
            flpButtonsDevice.Controls.Add(btnUpdate);
            flpButtonsDevice.Controls.Add(btnDelete);
            flpButtonsDevice.Controls.Add(btnClear);
            flpButtonsDevice.Location = new Point(0, 254);
            flpButtonsDevice.Margin = new Padding(0, 4, 0, 0);
            flpButtonsDevice.Name = "flpButtonsDevice";
            flpButtonsDevice.Size = new Size(689, 43);
            flpButtonsDevice.TabIndex = 1;
            // 
            // cardDeviceList
            // 
            cardDeviceList.BackColor = Color.Transparent;
            cardDeviceList.ColumnCount = 1;
            cardDeviceList.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardDeviceList.Controls.Add(lblDeviceListTitle, 0, 0);
            cardDeviceList.Controls.Add(lblDeviceListSubtitle, 0, 1);
            cardDeviceList.Controls.Add(tlpStackDeviceList, 0, 2);
            cardDeviceList.Dock = DockStyle.Fill;
            cardDeviceList.Location = new Point(24, 432);
            cardDeviceList.Margin = new Padding(0, 0, 0, 16);
            cardDeviceList.MinimumSize = new Size(0, 260);
            cardDeviceList.Name = "cardDeviceList";
            cardDeviceList.Padding = new Padding(20, 16, 20, 16);
            cardDeviceList.RowCount = 3;
            cardDeviceList.RowStyles.Add(new RowStyle());
            cardDeviceList.RowStyles.Add(new RowStyle());
            cardDeviceList.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardDeviceList.Size = new Size(729, 260);
            cardDeviceList.TabIndex = 1;
            // 
            // lblDeviceListTitle
            // 
            lblDeviceListTitle.Anchor = AnchorStyles.Left;
            lblDeviceListTitle.AutoSize = true;
            lblDeviceListTitle.BackColor = Color.Transparent;
            lblDeviceListTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeviceListTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblDeviceListTitle.Location = new Point(20, 16);
            lblDeviceListTitle.Margin = new Padding(0, 0, 0, 2);
            lblDeviceListTitle.Name = "lblDeviceListTitle";
            lblDeviceListTitle.Size = new Size(109, 30);
            lblDeviceListTitle.TabIndex = 0;
            lblDeviceListTitle.Text = "Device list";
            // 
            // lblDeviceListSubtitle
            // 
            lblDeviceListSubtitle.Anchor = AnchorStyles.Left;
            lblDeviceListSubtitle.AutoSize = true;
            lblDeviceListSubtitle.BackColor = Color.Transparent;
            lblDeviceListSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeviceListSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblDeviceListSubtitle.Location = new Point(20, 48);
            lblDeviceListSubtitle.Margin = new Padding(0, 0, 0, 14);
            lblDeviceListSubtitle.Name = "lblDeviceListSubtitle";
            lblDeviceListSubtitle.Size = new Size(367, 21);
            lblDeviceListSubtitle.TabIndex = 1;
            lblDeviceListSubtitle.Text = "Click a row to load that device into the boxes above.";
            // 
            // tlpStackDeviceList
            // 
            tlpStackDeviceList.BackColor = Color.Transparent;
            tlpStackDeviceList.ColumnCount = 1;
            tlpStackDeviceList.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStackDeviceList.Controls.Add(tlpFieldsSearch, 0, 0);
            tlpStackDeviceList.Controls.Add(dgvDevices, 0, 1);
            tlpStackDeviceList.Dock = DockStyle.Fill;
            tlpStackDeviceList.Location = new Point(20, 83);
            tlpStackDeviceList.Margin = new Padding(0);
            tlpStackDeviceList.Name = "tlpStackDeviceList";
            tlpStackDeviceList.RowCount = 2;
            tlpStackDeviceList.RowStyles.Add(new RowStyle());
            tlpStackDeviceList.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStackDeviceList.Size = new Size(689, 161);
            tlpStackDeviceList.TabIndex = 2;
            // 
            // tlpFieldsSearch
            // 
            tlpFieldsSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpFieldsSearch.AutoSize = true;
            tlpFieldsSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFieldsSearch.BackColor = Color.Transparent;
            tlpFieldsSearch.ColumnCount = 1;
            tlpFieldsSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFieldsSearch.Controls.Add(tlpCellSearch, 0, 0);
            tlpFieldsSearch.Location = new Point(0, 0);
            tlpFieldsSearch.Margin = new Padding(0);
            tlpFieldsSearch.Name = "tlpFieldsSearch";
            tlpFieldsSearch.RowCount = 1;
            tlpFieldsSearch.RowStyles.Add(new RowStyle());
            tlpFieldsSearch.Size = new Size(689, 80);
            tlpFieldsSearch.TabIndex = 0;
            // 
            // tlpCellSearch
            // 
            tlpCellSearch.AutoSize = true;
            tlpCellSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellSearch.BackColor = Color.Transparent;
            tlpCellSearch.ColumnCount = 1;
            tlpCellSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellSearch.Controls.Add(lblSearch, 0, 0);
            tlpCellSearch.Controls.Add(tlpSearchRowDevice, 0, 1);
            tlpCellSearch.Dock = DockStyle.Fill;
            tlpCellSearch.Location = new Point(0, 0);
            tlpCellSearch.Margin = new Padding(0, 0, 16, 12);
            tlpCellSearch.Name = "tlpCellSearch";
            tlpCellSearch.RowCount = 2;
            tlpCellSearch.RowStyles.Add(new RowStyle());
            tlpCellSearch.RowStyles.Add(new RowStyle());
            tlpCellSearch.Size = new Size(673, 68);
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
            // tlpSearchRowDevice
            // 
            tlpSearchRowDevice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpSearchRowDevice.AutoSize = true;
            tlpSearchRowDevice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpSearchRowDevice.BackColor = Color.Transparent;
            tlpSearchRowDevice.ColumnCount = 2;
            tlpSearchRowDevice.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSearchRowDevice.ColumnStyles.Add(new ColumnStyle());
            tlpSearchRowDevice.Controls.Add(txtSearch, 0, 0);
            tlpSearchRowDevice.Controls.Add(btnSearch, 1, 0);
            tlpSearchRowDevice.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tlpSearchRowDevice.Location = new Point(0, 25);
            tlpSearchRowDevice.Margin = new Padding(0);
            tlpSearchRowDevice.Name = "tlpSearchRowDevice";
            tlpSearchRowDevice.RowCount = 1;
            tlpSearchRowDevice.RowStyles.Add(new RowStyle());
            tlpSearchRowDevice.Size = new Size(673, 43);
            tlpSearchRowDevice.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.ForeColor = Color.FromArgb(15, 23, 42);
            txtSearch.Location = new Point(0, 6);
            txtSearch.Margin = new Padding(0, 0, 10, 0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Type a customer name or brand/model, then press Enter";
            txtSearch.Size = new Size(563, 31);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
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
            btnSearch.Location = new Point(573, 0);
            btnSearch.Margin = new Padding(0);
            btnSearch.MinimumSize = new Size(100, 38);
            btnSearch.Name = "btnSearch";
            btnSearch.Padding = new Padding(12, 4, 12, 4);
            btnSearch.Size = new Size(100, 43);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Search";
            btnSearch.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvDevices
            // 
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvDevices.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDevices.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dgvDevices.BackgroundColor = Color.White;
            dgvDevices.BorderStyle = BorderStyle.None;
            dgvDevices.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDevices.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.Padding = new Padding(8, 9, 8, 9);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvDevices.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDevices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.Padding = new Padding(8);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvDevices.DefaultCellStyle = dataGridViewCellStyle3;
            dgvDevices.Dock = DockStyle.Fill;
            dgvDevices.EnableHeadersVisualStyles = false;
            dgvDevices.GridColor = Color.FromArgb(226, 232, 240);
            dgvDevices.Location = new Point(0, 80);
            dgvDevices.Margin = new Padding(0);
            dgvDevices.MultiSelect = false;
            dgvDevices.Name = "dgvDevices";
            dgvDevices.ReadOnly = true;
            dgvDevices.RowHeadersVisible = false;
            dgvDevices.RowHeadersWidth = 51;
            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.Size = new Size(689, 81);
            dgvDevices.TabIndex = 1;
            dgvDevices.CellClick += dgvDevices_CellContentClick;
            // 
            // DeviceForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1034, 591);
            Controls.Add(pnlContent);
            Controls.Add(pnlDeviceTitle);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(900, 560);
            Name = "DeviceForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Device Management | FixFlow";
            Load += DeviceForm_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlDeviceTitle.ResumeLayout(false);
            pnlDeviceTitle.PerformLayout();
            pnlContent.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            cardDeviceDetails.ResumeLayout(false);
            cardDeviceDetails.PerformLayout();
            tlpStackDeviceDetails.ResumeLayout(false);
            tlpStackDeviceDetails.PerformLayout();
            tlpFieldsDevice.ResumeLayout(false);
            tlpFieldsDevice.PerformLayout();
            tlpCellCustomer.ResumeLayout(false);
            tlpCellCustomer.PerformLayout();
            tlpCellDeviceType.ResumeLayout(false);
            tlpCellDeviceType.PerformLayout();
            tlpCellBrandModel.ResumeLayout(false);
            tlpCellBrandModel.PerformLayout();
            tlpCellSerialNumber.ResumeLayout(false);
            tlpCellSerialNumber.PerformLayout();
            tlpCellCondition.ResumeLayout(false);
            tlpCellCondition.PerformLayout();
            tlpCellDeviceID.ResumeLayout(false);
            tlpCellDeviceID.PerformLayout();
            tlpCellDeviceSummary.ResumeLayout(false);
            tlpCellDeviceSummary.PerformLayout();
            flpButtonsDevice.ResumeLayout(false);
            flpButtonsDevice.PerformLayout();
            cardDeviceList.ResumeLayout(false);
            cardDeviceList.PerformLayout();
            tlpStackDeviceList.ResumeLayout(false);
            tlpStackDeviceList.PerformLayout();
            tlpFieldsSearch.ResumeLayout(false);
            tlpFieldsSearch.PerformLayout();
            tlpCellSearch.ResumeLayout(false);
            tlpCellSearch.PerformLayout();
            tlpSearchRowDevice.ResumeLayout(false);
            tlpSearchRowDevice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDevices).EndInit();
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
        private Panel pnlDeviceTitle = null!;
        private Label lblDeviceTL = null!;
        private Label lblPageSubtitle = null!;
        private Panel pnlTitleLine = null!;
        private Panel pnlContent = null!;
        private TableLayoutPanel tlpRoot = null!;
        private TextBox txtDeviceID = null!;
        private TextBox txtDeviceSummary = null!;
        private Label lblCustomer = null!;
        private ComboBox cboCustomer = null!;
        private Label lblDeviceType = null!;
        private ComboBox cboDeviceType = null!;
        private Label lblBrandModel = null!;
        private TextBox txtBrandModel = null!;
        private Label lblSerialNumber = null!;
        private TextBox txtSerialNumber = null!;
        private Label lblConditionHint = null!;
        private TextBox txtCondition = null!;
        private Label lblDeviceID = null!;
        private Label lblDeviceSummary = null!;
        private TableLayoutPanel tlpFieldsDevice = null!;
        private TableLayoutPanel tlpCellCustomer = null!;
        private Label lblHintCustomer = null!;
        private TableLayoutPanel tlpCellDeviceType = null!;
        private Label lblHintDeviceType = null!;
        private TableLayoutPanel tlpCellBrandModel = null!;
        private TableLayoutPanel tlpCellSerialNumber = null!;
        private TableLayoutPanel tlpCellCondition = null!;
        private TableLayoutPanel tlpCellDeviceID = null!;
        private Label lblHintDeviceID = null!;
        private TableLayoutPanel tlpCellDeviceSummary = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private FlowLayoutPanel flpButtonsDevice = null!;
        private TableLayoutPanel tlpStackDeviceDetails = null!;
        private CardPanel cardDeviceDetails = null!;
        private Label lblDeviceDetailsTitle = null!;
        private Label lblDeviceDetailsSubtitle = null!;
        private TextBox txtSearch = null!;
        private Button btnSearch = null!;
        private TableLayoutPanel tlpSearchRowDevice = null!;
        private Label lblSearch = null!;
        private TableLayoutPanel tlpFieldsSearch = null!;
        private TableLayoutPanel tlpCellSearch = null!;
        private DataGridView dgvDevices = null!;
        private DataGridViewTextBoxColumn dgvID = null!;
        private DataGridViewTextBoxColumn dgvCustomer = null!;
        private DataGridViewTextBoxColumn dgvType = null!;
        private DataGridViewTextBoxColumn dgvBrandModel = null!;
        private DataGridViewTextBoxColumn dgvSerial = null!;
        private DataGridViewTextBoxColumn dgvCondition = null!;
        private TableLayoutPanel tlpStackDeviceList = null!;
        private CardPanel cardDeviceList = null!;
        private Label lblDeviceListTitle = null!;
        private Label lblDeviceListSubtitle = null!;
    }
}
