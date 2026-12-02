using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class CustomerForm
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
            lblCustomerTL = new Label();
            lblPageSubtitle = new Label();
            pnlTitleLine = new Panel();
            pnlContent = new Panel();
            tlpRoot = new TableLayoutPanel();
            cardCustomerDetails = new CardPanel();
            lblCustomerDetailsTitle = new Label();
            lblCustomerDetailsSubtitle = new Label();
            tlpStackCustomerDetails = new TableLayoutPanel();
            tlpFieldsCustomer = new TableLayoutPanel();
            tlpCellFullname = new TableLayoutPanel();
            lblFullname = new Label();
            txtFullname = new TextBox();
            tlpCellPhoneNo = new TableLayoutPanel();
            lblPhone = new Label();
            txtPhoneNo = new TextBox();
            tlpCellEmail = new TableLayoutPanel();
            lblEmail = new Label();
            txtEmail = new TextBox();
            tlpCellAddress = new TableLayoutPanel();
            lblAddress = new Label();
            txtAddress = new TextBox();
            tlpCellCustomerID = new TableLayoutPanel();
            lblCustomerID = new Label();
            txtCustomerID = new TextBox();
            lblHintCustomerID = new Label();
            flpButtonsCustomer = new FlowLayoutPanel();
            cardCustomerList = new CardPanel();
            lblCustomerListTitle = new Label();
            lblCustomerListSubtitle = new Label();
            tlpStackCustomerList = new TableLayoutPanel();
            tlpFieldsSearch = new TableLayoutPanel();
            tlpCellSearch = new TableLayoutPanel();
            lblSearch = new Label();
            tlpSearchRowCustomer = new TableLayoutPanel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvCustomers = new DataGridView();
            dgvCustomerID = new DataGridViewTextBoxColumn();
            dgvFullName = new DataGridViewTextBoxColumn();
            dgvPhoneNumber = new DataGridViewTextBoxColumn();
            dgvEmail = new DataGridViewTextBoxColumn();
            dgvAddress = new DataGridViewTextBoxColumn();
            pnlSidebar.SuspendLayout();
            pnlCustomerTitle.SuspendLayout();
            pnlContent.SuspendLayout();
            tlpRoot.SuspendLayout();
            cardCustomerDetails.SuspendLayout();
            tlpStackCustomerDetails.SuspendLayout();
            tlpFieldsCustomer.SuspendLayout();
            tlpCellFullname.SuspendLayout();
            tlpCellPhoneNo.SuspendLayout();
            tlpCellEmail.SuspendLayout();
            tlpCellAddress.SuspendLayout();
            tlpCellCustomerID.SuspendLayout();
            flpButtonsCustomer.SuspendLayout();
            cardCustomerList.SuspendLayout();
            tlpStackCustomerList.SuspendLayout();
            tlpFieldsSearch.SuspendLayout();
            tlpCellSearch.SuspendLayout();
            tlpSearchRowCustomer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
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
            toolTip1.SetToolTip(btnAdd, "Save the details above as a NEW customer");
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
            toolTip1.SetToolTip(btnUpdate, "Save changes to the customer selected in the table");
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
            toolTip1.SetToolTip(btnDelete, "Delete the customer selected in the table");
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
            lblTitle.Click += lblTitle_Click_1;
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
            btnCustomers.BackColor = Color.FromArgb(37, 99, 235);
            btnCustomers.Cursor = Cursors.Hand;
            btnCustomers.FlatAppearance.BorderSize = 0;
            btnCustomers.FlatAppearance.MouseDownBackColor = Color.FromArgb(37, 99, 235);
            btnCustomers.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCustomers.ForeColor = Color.White;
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
            pnlCustomerTitle.Controls.Add(lblCustomerTL);
            pnlCustomerTitle.Controls.Add(lblPageSubtitle);
            pnlCustomerTitle.Controls.Add(pnlTitleLine);
            pnlCustomerTitle.Dock = DockStyle.Top;
            pnlCustomerTitle.Location = new Point(236, 0);
            pnlCustomerTitle.Name = "pnlCustomerTitle";
            pnlCustomerTitle.Size = new Size(798, 84);
            pnlCustomerTitle.TabIndex = 1;
            pnlCustomerTitle.Paint += pnlCustomerTitle_Paint;
            // 
            // lblCustomerTL
            // 
            lblCustomerTL.AutoSize = true;
            lblCustomerTL.BackColor = Color.Transparent;
            lblCustomerTL.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCustomerTL.ForeColor = Color.FromArgb(15, 23, 42);
            lblCustomerTL.Location = new Point(28, 12);
            lblCustomerTL.Name = "lblCustomerTL";
            lblCustomerTL.Size = new Size(356, 41);
            lblCustomerTL.TabIndex = 0;
            lblCustomerTL.Text = "Customers Management";
            lblCustomerTL.Click += lblCustomerTL_Click;
            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.BackColor = Color.Transparent;
            lblPageSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPageSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblPageSubtitle.Location = new Point(30, 50);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(604, 23);
            lblPageSubtitle.TabIndex = 1;
            lblPageSubtitle.Text = "Add new customers here. Click a row in the table to edit or delete a customer.";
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
            tlpRoot.Controls.Add(cardCustomerDetails, 0, 0);
            tlpRoot.Controls.Add(cardCustomerList, 0, 1);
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
            // cardCustomerDetails
            // 
            cardCustomerDetails.AutoSize = true;
            cardCustomerDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardCustomerDetails.BackColor = Color.Transparent;
            cardCustomerDetails.ColumnCount = 1;
            cardCustomerDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardCustomerDetails.Controls.Add(lblCustomerDetailsTitle, 0, 0);
            cardCustomerDetails.Controls.Add(lblCustomerDetailsSubtitle, 0, 1);
            cardCustomerDetails.Controls.Add(tlpStackCustomerDetails, 0, 2);
            cardCustomerDetails.Dock = DockStyle.Fill;
            cardCustomerDetails.Location = new Point(24, 20);
            cardCustomerDetails.Margin = new Padding(0, 0, 0, 16);
            cardCustomerDetails.Name = "cardCustomerDetails";
            cardCustomerDetails.Padding = new Padding(20, 16, 20, 16);
            cardCustomerDetails.RowCount = 3;
            cardCustomerDetails.RowStyles.Add(new RowStyle());
            cardCustomerDetails.RowStyles.Add(new RowStyle());
            cardCustomerDetails.RowStyles.Add(new RowStyle());
            cardCustomerDetails.Size = new Size(729, 373);
            cardCustomerDetails.TabIndex = 0;
            // 
            // lblCustomerDetailsTitle
            // 
            lblCustomerDetailsTitle.Anchor = AnchorStyles.Left;
            lblCustomerDetailsTitle.AutoSize = true;
            lblCustomerDetailsTitle.BackColor = Color.Transparent;
            lblCustomerDetailsTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCustomerDetailsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblCustomerDetailsTitle.Location = new Point(20, 16);
            lblCustomerDetailsTitle.Margin = new Padding(0, 0, 0, 2);
            lblCustomerDetailsTitle.Name = "lblCustomerDetailsTitle";
            lblCustomerDetailsTitle.Size = new Size(174, 30);
            lblCustomerDetailsTitle.TabIndex = 0;
            lblCustomerDetailsTitle.Text = "Customer details";
            // 
            // lblCustomerDetailsSubtitle
            // 
            lblCustomerDetailsSubtitle.Anchor = AnchorStyles.Left;
            lblCustomerDetailsSubtitle.AutoSize = true;
            lblCustomerDetailsSubtitle.BackColor = Color.Transparent;
            lblCustomerDetailsSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCustomerDetailsSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCustomerDetailsSubtitle.Location = new Point(20, 48);
            lblCustomerDetailsSubtitle.Margin = new Padding(0, 0, 0, 14);
            lblCustomerDetailsSubtitle.Name = "lblCustomerDetailsSubtitle";
            lblCustomerDetailsSubtitle.Size = new Size(515, 21);
            lblCustomerDetailsSubtitle.TabIndex = 1;
            lblCustomerDetailsSubtitle.Text = "Type the customer's details, then press Add. Boxes marked * are required.";
            // 
            // tlpStackCustomerDetails
            // 
            tlpStackCustomerDetails.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpStackCustomerDetails.AutoSize = true;
            tlpStackCustomerDetails.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpStackCustomerDetails.BackColor = Color.Transparent;
            tlpStackCustomerDetails.ColumnCount = 1;
            tlpStackCustomerDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStackCustomerDetails.Controls.Add(tlpFieldsCustomer, 0, 0);
            tlpStackCustomerDetails.Controls.Add(flpButtonsCustomer, 0, 1);
            tlpStackCustomerDetails.Location = new Point(20, 83);
            tlpStackCustomerDetails.Margin = new Padding(0);
            tlpStackCustomerDetails.Name = "tlpStackCustomerDetails";
            tlpStackCustomerDetails.RowCount = 2;
            tlpStackCustomerDetails.RowStyles.Add(new RowStyle());
            tlpStackCustomerDetails.RowStyles.Add(new RowStyle());
            tlpStackCustomerDetails.Size = new Size(689, 274);
            tlpStackCustomerDetails.TabIndex = 2;
            // 
            // tlpFieldsCustomer
            // 
            tlpFieldsCustomer.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpFieldsCustomer.AutoSize = true;
            tlpFieldsCustomer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFieldsCustomer.BackColor = Color.Transparent;
            tlpFieldsCustomer.ColumnCount = 2;
            tlpFieldsCustomer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFieldsCustomer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFieldsCustomer.Controls.Add(tlpCellFullname, 0, 0);
            tlpFieldsCustomer.Controls.Add(tlpCellPhoneNo, 1, 0);
            tlpFieldsCustomer.Controls.Add(tlpCellEmail, 0, 1);
            tlpFieldsCustomer.Controls.Add(tlpCellAddress, 1, 1);
            tlpFieldsCustomer.Controls.Add(tlpCellCustomerID, 0, 2);
            tlpFieldsCustomer.Location = new Point(0, 0);
            tlpFieldsCustomer.Margin = new Padding(0);
            tlpFieldsCustomer.Name = "tlpFieldsCustomer";
            tlpFieldsCustomer.RowCount = 3;
            tlpFieldsCustomer.RowStyles.Add(new RowStyle());
            tlpFieldsCustomer.RowStyles.Add(new RowStyle());
            tlpFieldsCustomer.RowStyles.Add(new RowStyle());
            tlpFieldsCustomer.Size = new Size(689, 227);
            tlpFieldsCustomer.TabIndex = 0;
            // 
            // tlpCellFullname
            // 
            tlpCellFullname.AutoSize = true;
            tlpCellFullname.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellFullname.BackColor = Color.Transparent;
            tlpCellFullname.ColumnCount = 1;
            tlpCellFullname.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellFullname.Controls.Add(lblFullname, 0, 0);
            tlpCellFullname.Controls.Add(txtFullname, 0, 1);
            tlpCellFullname.Dock = DockStyle.Fill;
            tlpCellFullname.Location = new Point(0, 0);
            tlpCellFullname.Margin = new Padding(0, 0, 16, 12);
            tlpCellFullname.Name = "tlpCellFullname";
            tlpCellFullname.RowCount = 2;
            tlpCellFullname.RowStyles.Add(new RowStyle());
            tlpCellFullname.RowStyles.Add(new RowStyle());
            tlpCellFullname.Size = new Size(328, 56);
            tlpCellFullname.TabIndex = 0;
            // 
            // lblFullname
            // 
            lblFullname.Anchor = AnchorStyles.Left;
            lblFullname.AutoSize = true;
            lblFullname.BackColor = Color.Transparent;
            lblFullname.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFullname.ForeColor = Color.FromArgb(51, 65, 85);
            lblFullname.Location = new Point(0, 0);
            lblFullname.Margin = new Padding(0, 0, 0, 4);
            lblFullname.Name = "lblFullname";
            lblFullname.Size = new Size(93, 21);
            lblFullname.TabIndex = 0;
            lblFullname.Text = "Full Name *";
            lblFullname.Click += lblFullname_Click;
            // 
            // txtFullname
            // 
            txtFullname.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtFullname.BackColor = Color.White;
            txtFullname.BorderStyle = BorderStyle.FixedSingle;
            txtFullname.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullname.ForeColor = Color.FromArgb(15, 23, 42);
            txtFullname.Location = new Point(0, 25);
            txtFullname.Margin = new Padding(0);
            txtFullname.Name = "txtFullname";
            txtFullname.PlaceholderText = "e.g. Juan Dela Cruz";
            txtFullname.Size = new Size(328, 31);
            txtFullname.TabIndex = 1;
            txtFullname.TextChanged += txtFullname_TextChanged;
            // 
            // tlpCellPhoneNo
            // 
            tlpCellPhoneNo.AutoSize = true;
            tlpCellPhoneNo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellPhoneNo.BackColor = Color.Transparent;
            tlpCellPhoneNo.ColumnCount = 1;
            tlpCellPhoneNo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellPhoneNo.Controls.Add(lblPhone, 0, 0);
            tlpCellPhoneNo.Controls.Add(txtPhoneNo, 0, 1);
            tlpCellPhoneNo.Dock = DockStyle.Fill;
            tlpCellPhoneNo.Location = new Point(344, 0);
            tlpCellPhoneNo.Margin = new Padding(0, 0, 16, 12);
            tlpCellPhoneNo.Name = "tlpCellPhoneNo";
            tlpCellPhoneNo.RowCount = 2;
            tlpCellPhoneNo.RowStyles.Add(new RowStyle());
            tlpCellPhoneNo.RowStyles.Add(new RowStyle());
            tlpCellPhoneNo.Size = new Size(329, 56);
            tlpCellPhoneNo.TabIndex = 1;
            // 
            // lblPhone
            // 
            lblPhone.Anchor = AnchorStyles.Left;
            lblPhone.AutoSize = true;
            lblPhone.BackColor = Color.Transparent;
            lblPhone.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPhone.ForeColor = Color.FromArgb(51, 65, 85);
            lblPhone.Location = new Point(0, 0);
            lblPhone.Margin = new Padding(0, 0, 0, 4);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(97, 21);
            lblPhone.TabIndex = 0;
            lblPhone.Text = "Phone No. *";
            lblPhone.Click += lblPhone_Click;
            // 
            // txtPhoneNo
            // 
            txtPhoneNo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPhoneNo.BackColor = Color.White;
            txtPhoneNo.BorderStyle = BorderStyle.FixedSingle;
            txtPhoneNo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhoneNo.ForeColor = Color.FromArgb(15, 23, 42);
            txtPhoneNo.Location = new Point(0, 25);
            txtPhoneNo.Margin = new Padding(0);
            txtPhoneNo.Name = "txtPhoneNo";
            txtPhoneNo.PlaceholderText = "e.g. 0917 123 4567";
            txtPhoneNo.Size = new Size(329, 31);
            txtPhoneNo.TabIndex = 1;
            txtPhoneNo.TextChanged += txtPhoneNo_TextChanged;
            // 
            // tlpCellEmail
            // 
            tlpCellEmail.AutoSize = true;
            tlpCellEmail.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellEmail.BackColor = Color.Transparent;
            tlpCellEmail.ColumnCount = 1;
            tlpCellEmail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellEmail.Controls.Add(lblEmail, 0, 0);
            tlpCellEmail.Controls.Add(txtEmail, 0, 1);
            tlpCellEmail.Dock = DockStyle.Fill;
            tlpCellEmail.Location = new Point(0, 68);
            tlpCellEmail.Margin = new Padding(0, 0, 16, 12);
            tlpCellEmail.Name = "tlpCellEmail";
            tlpCellEmail.RowCount = 2;
            tlpCellEmail.RowStyles.Add(new RowStyle());
            tlpCellEmail.RowStyles.Add(new RowStyle());
            tlpCellEmail.Size = new Size(328, 56);
            tlpCellEmail.TabIndex = 2;
            // 
            // lblEmail
            // 
            lblEmail.Anchor = AnchorStyles.Left;
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.ForeColor = Color.FromArgb(51, 65, 85);
            lblEmail.Location = new Point(0, 0);
            lblEmail.Margin = new Padding(0, 0, 0, 4);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(48, 21);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email";
            lblEmail.Click += lblEmail_Click;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.FromArgb(15, 23, 42);
            txtEmail.Location = new Point(0, 25);
            txtEmail.Margin = new Padding(0);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "name@example.com  (optional)";
            txtEmail.Size = new Size(328, 31);
            txtEmail.TabIndex = 1;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // tlpCellAddress
            // 
            tlpCellAddress.AutoSize = true;
            tlpCellAddress.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellAddress.BackColor = Color.Transparent;
            tlpCellAddress.ColumnCount = 1;
            tlpCellAddress.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellAddress.Controls.Add(lblAddress, 0, 0);
            tlpCellAddress.Controls.Add(txtAddress, 0, 1);
            tlpCellAddress.Dock = DockStyle.Fill;
            tlpCellAddress.Location = new Point(344, 68);
            tlpCellAddress.Margin = new Padding(0, 0, 16, 12);
            tlpCellAddress.Name = "tlpCellAddress";
            tlpCellAddress.RowCount = 2;
            tlpCellAddress.RowStyles.Add(new RowStyle());
            tlpCellAddress.RowStyles.Add(new RowStyle());
            tlpCellAddress.Size = new Size(329, 56);
            tlpCellAddress.TabIndex = 3;
            // 
            // lblAddress
            // 
            lblAddress.Anchor = AnchorStyles.Left;
            lblAddress.AutoSize = true;
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddress.ForeColor = Color.FromArgb(51, 65, 85);
            lblAddress.Location = new Point(0, 0);
            lblAddress.Margin = new Padding(0, 0, 0, 4);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(70, 21);
            lblAddress.TabIndex = 0;
            lblAddress.Text = "Address";
            lblAddress.Click += lblAddress_Click;
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.BackColor = Color.White;
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddress.ForeColor = Color.FromArgb(15, 23, 42);
            txtAddress.Location = new Point(0, 25);
            txtAddress.Margin = new Padding(0);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "Street, city  (optional)";
            txtAddress.Size = new Size(329, 31);
            txtAddress.TabIndex = 1;
            txtAddress.TextChanged += txtAddress_TextChanged;
            // 
            // tlpCellCustomerID
            // 
            tlpCellCustomerID.AutoSize = true;
            tlpCellCustomerID.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCellCustomerID.BackColor = Color.Transparent;
            tlpCellCustomerID.ColumnCount = 1;
            tlpCellCustomerID.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCellCustomerID.Controls.Add(lblCustomerID, 0, 0);
            tlpCellCustomerID.Controls.Add(txtCustomerID, 0, 1);
            tlpCellCustomerID.Controls.Add(lblHintCustomerID, 0, 2);
            tlpCellCustomerID.Dock = DockStyle.Fill;
            tlpCellCustomerID.Location = new Point(0, 136);
            tlpCellCustomerID.Margin = new Padding(0, 0, 16, 12);
            tlpCellCustomerID.Name = "tlpCellCustomerID";
            tlpCellCustomerID.RowCount = 3;
            tlpCellCustomerID.RowStyles.Add(new RowStyle());
            tlpCellCustomerID.RowStyles.Add(new RowStyle());
            tlpCellCustomerID.RowStyles.Add(new RowStyle());
            tlpCellCustomerID.Size = new Size(328, 79);
            tlpCellCustomerID.TabIndex = 4;
            // 
            // lblCustomerID
            // 
            lblCustomerID.Anchor = AnchorStyles.Left;
            lblCustomerID.AutoSize = true;
            lblCustomerID.BackColor = Color.Transparent;
            lblCustomerID.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCustomerID.ForeColor = Color.FromArgb(51, 65, 85);
            lblCustomerID.Location = new Point(0, 0);
            lblCustomerID.Margin = new Padding(0, 0, 0, 4);
            lblCustomerID.Name = "lblCustomerID";
            lblCustomerID.Size = new Size(101, 21);
            lblCustomerID.TabIndex = 0;
            lblCustomerID.Text = "Customer ID";
            lblCustomerID.Click += lblCustomerID_Click;
            // 
            // txtCustomerID
            // 
            txtCustomerID.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCustomerID.BackColor = Color.White;
            txtCustomerID.BorderStyle = BorderStyle.FixedSingle;
            txtCustomerID.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCustomerID.ForeColor = Color.FromArgb(15, 23, 42);
            txtCustomerID.Location = new Point(0, 25);
            txtCustomerID.Margin = new Padding(0);
            txtCustomerID.Name = "txtCustomerID";
            txtCustomerID.ReadOnly = true;
            txtCustomerID.Size = new Size(328, 31);
            txtCustomerID.TabIndex = 1;
            txtCustomerID.TabStop = false;
            txtCustomerID.TextChanged += txtCustomerID_TextChanged;
            // 
            // lblHintCustomerID
            // 
            lblHintCustomerID.Anchor = AnchorStyles.Left;
            lblHintCustomerID.AutoSize = true;
            lblHintCustomerID.BackColor = Color.Transparent;
            lblHintCustomerID.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHintCustomerID.ForeColor = Color.FromArgb(100, 116, 139);
            lblHintCustomerID.Location = new Point(0, 59);
            lblHintCustomerID.Margin = new Padding(0, 3, 0, 0);
            lblHintCustomerID.Name = "lblHintCustomerID";
            lblHintCustomerID.Size = new Size(295, 20);
            lblHintCustomerID.TabIndex = 2;
            lblHintCustomerID.Text = "Filled in automatically when you press Add.";
            // 
            // flpButtonsCustomer
            // 
            flpButtonsCustomer.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flpButtonsCustomer.AutoSize = true;
            flpButtonsCustomer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpButtonsCustomer.BackColor = Color.Transparent;
            flpButtonsCustomer.Controls.Add(btnAdd);
            flpButtonsCustomer.Controls.Add(btnUpdate);
            flpButtonsCustomer.Controls.Add(btnDelete);
            flpButtonsCustomer.Controls.Add(btnClear);
            flpButtonsCustomer.Location = new Point(0, 231);
            flpButtonsCustomer.Margin = new Padding(0, 4, 0, 0);
            flpButtonsCustomer.Name = "flpButtonsCustomer";
            flpButtonsCustomer.Size = new Size(689, 43);
            flpButtonsCustomer.TabIndex = 1;
            // 
            // cardCustomerList
            // 
            cardCustomerList.BackColor = Color.Transparent;
            cardCustomerList.ColumnCount = 1;
            cardCustomerList.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardCustomerList.Controls.Add(lblCustomerListTitle, 0, 0);
            cardCustomerList.Controls.Add(lblCustomerListSubtitle, 0, 1);
            cardCustomerList.Controls.Add(tlpStackCustomerList, 0, 2);
            cardCustomerList.Dock = DockStyle.Fill;
            cardCustomerList.Location = new Point(24, 409);
            cardCustomerList.Margin = new Padding(0, 0, 0, 16);
            cardCustomerList.MinimumSize = new Size(0, 260);
            cardCustomerList.Name = "cardCustomerList";
            cardCustomerList.Padding = new Padding(20, 16, 20, 16);
            cardCustomerList.RowCount = 3;
            cardCustomerList.RowStyles.Add(new RowStyle());
            cardCustomerList.RowStyles.Add(new RowStyle());
            cardCustomerList.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardCustomerList.Size = new Size(729, 260);
            cardCustomerList.TabIndex = 1;
            // 
            // lblCustomerListTitle
            // 
            lblCustomerListTitle.Anchor = AnchorStyles.Left;
            lblCustomerListTitle.AutoSize = true;
            lblCustomerListTitle.BackColor = Color.Transparent;
            lblCustomerListTitle.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCustomerListTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblCustomerListTitle.Location = new Point(20, 16);
            lblCustomerListTitle.Margin = new Padding(0, 0, 0, 2);
            lblCustomerListTitle.Name = "lblCustomerListTitle";
            lblCustomerListTitle.Size = new Size(139, 30);
            lblCustomerListTitle.TabIndex = 0;
            lblCustomerListTitle.Text = "Customer list";
            // 
            // lblCustomerListSubtitle
            // 
            lblCustomerListSubtitle.Anchor = AnchorStyles.Left;
            lblCustomerListSubtitle.AutoSize = true;
            lblCustomerListSubtitle.BackColor = Color.Transparent;
            lblCustomerListSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCustomerListSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCustomerListSubtitle.Location = new Point(20, 48);
            lblCustomerListSubtitle.Margin = new Padding(0, 0, 0, 14);
            lblCustomerListSubtitle.Name = "lblCustomerListSubtitle";
            lblCustomerListSubtitle.Size = new Size(388, 21);
            lblCustomerListSubtitle.TabIndex = 1;
            lblCustomerListSubtitle.Text = "Click a row to load that customer into the boxes above.";
            // 
            // tlpStackCustomerList
            // 
            tlpStackCustomerList.BackColor = Color.Transparent;
            tlpStackCustomerList.ColumnCount = 1;
            tlpStackCustomerList.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStackCustomerList.Controls.Add(tlpFieldsSearch, 0, 0);
            tlpStackCustomerList.Controls.Add(dgvCustomers, 0, 1);
            tlpStackCustomerList.Dock = DockStyle.Fill;
            tlpStackCustomerList.Location = new Point(20, 83);
            tlpStackCustomerList.Margin = new Padding(0);
            tlpStackCustomerList.Name = "tlpStackCustomerList";
            tlpStackCustomerList.RowCount = 2;
            tlpStackCustomerList.RowStyles.Add(new RowStyle());
            tlpStackCustomerList.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStackCustomerList.Size = new Size(689, 161);
            tlpStackCustomerList.TabIndex = 2;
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
            tlpCellSearch.Controls.Add(tlpSearchRowCustomer, 0, 1);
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
            // tlpSearchRowCustomer
            // 
            tlpSearchRowCustomer.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlpSearchRowCustomer.AutoSize = true;
            tlpSearchRowCustomer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpSearchRowCustomer.BackColor = Color.Transparent;
            tlpSearchRowCustomer.ColumnCount = 2;
            tlpSearchRowCustomer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSearchRowCustomer.ColumnStyles.Add(new ColumnStyle());
            tlpSearchRowCustomer.Controls.Add(txtSearch, 0, 0);
            tlpSearchRowCustomer.Controls.Add(btnSearch, 1, 0);
            tlpSearchRowCustomer.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tlpSearchRowCustomer.Location = new Point(0, 25);
            tlpSearchRowCustomer.Margin = new Padding(0);
            tlpSearchRowCustomer.Name = "tlpSearchRowCustomer";
            tlpSearchRowCustomer.RowCount = 1;
            tlpSearchRowCustomer.RowStyles.Add(new RowStyle());
            tlpSearchRowCustomer.Size = new Size(673, 43);
            tlpSearchRowCustomer.TabIndex = 1;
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
            txtSearch.PlaceholderText = "Type a name or phone number, then press Enter";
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
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvCustomers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.None;
            dgvCustomers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCustomers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.Padding = new Padding(8, 9, 8, 9);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCustomers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Columns.AddRange(new DataGridViewColumn[] { dgvCustomerID, dgvFullName, dgvPhoneNumber, dgvEmail, dgvAddress });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.Padding = new Padding(8);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvCustomers.DefaultCellStyle = dataGridViewCellStyle3;
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.GridColor = Color.FromArgb(226, 232, 240);
            dgvCustomers.Location = new Point(0, 80);
            dgvCustomers.Margin = new Padding(0);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(689, 81);
            dgvCustomers.TabIndex = 1;
            dgvCustomers.CellClick += dgvCustomers_CellContentClick;
            dgvCustomers.CellContentClick += dgvCustomers_CellContentClick;
            // 
            // dgvCustomerID
            // 
            dgvCustomerID.FillWeight = 45F;
            dgvCustomerID.HeaderText = "Customer ID";
            dgvCustomerID.MinimumWidth = 55;
            dgvCustomerID.Name = "dgvCustomerID";
            dgvCustomerID.ReadOnly = true;
            // 
            // dgvFullName
            // 
            dgvFullName.FillWeight = 110F;
            dgvFullName.HeaderText = "Full Name";
            dgvFullName.MinimumWidth = 55;
            dgvFullName.Name = "dgvFullName";
            dgvFullName.ReadOnly = true;
            // 
            // dgvPhoneNumber
            // 
            dgvPhoneNumber.FillWeight = 110F;
            dgvPhoneNumber.HeaderText = "Phone";
            dgvPhoneNumber.MinimumWidth = 55;
            dgvPhoneNumber.Name = "dgvPhoneNumber";
            dgvPhoneNumber.ReadOnly = true;
            // 
            // dgvEmail
            // 
            dgvEmail.FillWeight = 150F;
            dgvEmail.HeaderText = "Email";
            dgvEmail.MinimumWidth = 55;
            dgvEmail.Name = "dgvEmail";
            dgvEmail.ReadOnly = true;
            // 
            // dgvAddress
            // 
            dgvAddress.FillWeight = 150F;
            dgvAddress.HeaderText = "Address";
            dgvAddress.MinimumWidth = 55;
            dgvAddress.Name = "dgvAddress";
            dgvAddress.ReadOnly = true;
            // 
            // CustomerForm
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
            Name = "CustomerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer Management | FixFlow";
            Load += CustomerForm_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlCustomerTitle.ResumeLayout(false);
            pnlCustomerTitle.PerformLayout();
            pnlContent.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            cardCustomerDetails.ResumeLayout(false);
            cardCustomerDetails.PerformLayout();
            tlpStackCustomerDetails.ResumeLayout(false);
            tlpStackCustomerDetails.PerformLayout();
            tlpFieldsCustomer.ResumeLayout(false);
            tlpFieldsCustomer.PerformLayout();
            tlpCellFullname.ResumeLayout(false);
            tlpCellFullname.PerformLayout();
            tlpCellPhoneNo.ResumeLayout(false);
            tlpCellPhoneNo.PerformLayout();
            tlpCellEmail.ResumeLayout(false);
            tlpCellEmail.PerformLayout();
            tlpCellAddress.ResumeLayout(false);
            tlpCellAddress.PerformLayout();
            tlpCellCustomerID.ResumeLayout(false);
            tlpCellCustomerID.PerformLayout();
            flpButtonsCustomer.ResumeLayout(false);
            flpButtonsCustomer.PerformLayout();
            cardCustomerList.ResumeLayout(false);
            cardCustomerList.PerformLayout();
            tlpStackCustomerList.ResumeLayout(false);
            tlpStackCustomerList.PerformLayout();
            tlpFieldsSearch.ResumeLayout(false);
            tlpFieldsSearch.PerformLayout();
            tlpCellSearch.ResumeLayout(false);
            tlpCellSearch.PerformLayout();
            tlpSearchRowCustomer.ResumeLayout(false);
            tlpSearchRowCustomer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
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
        private Label lblCustomerTL = null!;
        private Label lblPageSubtitle = null!;
        private Panel pnlTitleLine = null!;
        private Panel pnlContent = null!;
        private TableLayoutPanel tlpRoot = null!;
        private TextBox txtCustomerID = null!;
        private Label lblFullname = null!;
        private TextBox txtFullname = null!;
        private Label lblPhone = null!;
        private TextBox txtPhoneNo = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblAddress = null!;
        private TextBox txtAddress = null!;
        private Label lblCustomerID = null!;
        private TableLayoutPanel tlpFieldsCustomer = null!;
        private TableLayoutPanel tlpCellFullname = null!;
        private TableLayoutPanel tlpCellPhoneNo = null!;
        private TableLayoutPanel tlpCellEmail = null!;
        private TableLayoutPanel tlpCellAddress = null!;
        private TableLayoutPanel tlpCellCustomerID = null!;
        private Label lblHintCustomerID = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private FlowLayoutPanel flpButtonsCustomer = null!;
        private TableLayoutPanel tlpStackCustomerDetails = null!;
        private CardPanel cardCustomerDetails = null!;
        private Label lblCustomerDetailsTitle = null!;
        private Label lblCustomerDetailsSubtitle = null!;
        private TextBox txtSearch = null!;
        private Button btnSearch = null!;
        private TableLayoutPanel tlpSearchRowCustomer = null!;
        private Label lblSearch = null!;
        private TableLayoutPanel tlpFieldsSearch = null!;
        private TableLayoutPanel tlpCellSearch = null!;
        private DataGridView dgvCustomers = null!;
        private DataGridViewTextBoxColumn dgvCustomerID = null!;
        private DataGridViewTextBoxColumn dgvFullName = null!;
        private DataGridViewTextBoxColumn dgvPhoneNumber = null!;
        private DataGridViewTextBoxColumn dgvEmail = null!;
        private DataGridViewTextBoxColumn dgvAddress = null!;
        private TableLayoutPanel tlpStackCustomerList = null!;
        private CardPanel cardCustomerList = null!;
        private Label lblCustomerListTitle = null!;
        private Label lblCustomerListSubtitle = null!;
    }
}
