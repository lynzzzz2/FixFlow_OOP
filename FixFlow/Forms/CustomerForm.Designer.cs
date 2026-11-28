using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class CustomerForm
    {
        private System.ComponentModel.IContainer components = null!;
        private Label lblCustomerID = null!;
        private TextBox txtCustomerID = null!;
        private Label lblFullname = null!;
        private Label lblEmail = null!;
        private DataGridView dgvCustomers = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerForm));
            lblCustomerID = new Label();
            txtCustomerID = new TextBox();
            lblFullname = new Label();
            lblEmail = new Label();
            dgvCustomers = new DataGridView();
            dgvCustomerID = new DataGridViewTextBoxColumn();
            dgvFullName = new DataGridViewTextBoxColumn();
            dgvPhoneNumber = new DataGridViewTextBoxColumn();
            dgvEmail = new DataGridViewTextBoxColumn();
            dgvAddress = new DataGridViewTextBoxColumn();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            pnlSidebar = new Panel();
            lblTitle = new Label();
            btnDashboard = new Button();
            btnCustomers = new Button();
            btnDevices = new Button();
            btnRepairJobs = new Button();
            btnPayments = new Button();
            btnHistory = new Button();
            btnExit = new Button();
            pnlCustomerTitle = new Panel();
            lblCustomerTL = new Label();
            btnSearch = new Button();
            pnlCustomerInfo = new Panel();
            lblAddress = new Label();
            txtEmail = new TextBox();
            txtPhoneNo = new TextBox();
            txtFullname = new TextBox();
            txtAddress = new TextBox();
            lblPhone = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblSearchHint = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            pnlSidebar.SuspendLayout();
            pnlCustomerTitle.SuspendLayout();
            pnlCustomerInfo.SuspendLayout();
            SuspendLayout();
            // 
            // lblCustomerID
            // 
            lblCustomerID.AutoSize = true;
            lblCustomerID.BackColor = Color.Transparent;
            lblCustomerID.Font = new Font("Copperplate Gothic Bold", 12F);
            lblCustomerID.ForeColor = Color.DarkBlue;
            lblCustomerID.Location = new Point(23, 15);
            lblCustomerID.Name = "lblCustomerID";
            lblCustomerID.Size = new Size(118, 18);
            lblCustomerID.TabIndex = 1;
            lblCustomerID.Text = "Customer ID";
            lblCustomerID.Click += lblCustomerID_Click;
            // 
            // txtCustomerID
            // 
            txtCustomerID.Location = new Point(145, 12);
            txtCustomerID.Name = "txtCustomerID";
            txtCustomerID.Size = new Size(200, 25);
            txtCustomerID.TabIndex = 2;
            txtCustomerID.TextChanged += txtCustomerID_TextChanged;
            // 
            // lblFullname
            // 
            lblFullname.AutoSize = true;
            lblFullname.BackColor = Color.Transparent;
            lblFullname.Font = new Font("Copperplate Gothic Bold", 12F);
            lblFullname.ForeColor = Color.DarkBlue;
            lblFullname.Location = new Point(23, 46);
            lblFullname.Name = "lblFullname";
            lblFullname.Size = new Size(101, 18);
            lblFullname.TabIndex = 3;
            lblFullname.Text = "Full Name";
            lblFullname.Click += lblFullname_Click;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Copperplate Gothic Bold", 12F);
            lblEmail.ForeColor = Color.DarkBlue;
            lblEmail.Location = new Point(393, 19);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(58, 18);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Email";
            lblEmail.Click += lblEmail_Click;
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.Columns.AddRange(new DataGridViewColumn[] { dgvCustomerID, dgvFullName, dgvPhoneNumber, dgvEmail, dgvAddress });
            dgvCustomers.Location = new Point(277, 343);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.CellContentClick += dgvCustomers_CellContentClick;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(725, 221);
            dgvCustomers.TabIndex = 9;
            dgvCustomers.CellClick += dgvCustomers_CellContentClick;
            // 
            // dgvCustomerID
            // 
            dgvCustomerID.HeaderText = "Customer ID";
            dgvCustomerID.Name = "dgvCustomerID";
            dgvCustomerID.ReadOnly = true;
            // 
            // dgvFullName
            // 
            dgvFullName.HeaderText = "Full Name";
            dgvFullName.Name = "dgvFullName";
            dgvFullName.ReadOnly = true;
            // 
            // dgvPhoneNumber
            // 
            dgvPhoneNumber.HeaderText = "Phone";
            dgvPhoneNumber.Name = "dgvPhoneNumber";
            dgvPhoneNumber.ReadOnly = true;
            // 
            // dgvEmail
            // 
            dgvEmail.HeaderText = "Email";
            dgvEmail.Name = "dgvEmail";
            dgvEmail.ReadOnly = true;
            // 
            // dgvAddress
            // 
            dgvAddress.HeaderText = "Address";
            dgvAddress.Name = "dgvAddress";
            dgvAddress.ReadOnly = true;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.WhiteSmoke;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Copperplate Gothic Bold", 12F);
            btnAdd.ForeColor = Color.DarkBlue;
            btnAdd.Location = new Point(277, 288);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 35);
            btnAdd.TabIndex = 10;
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
            btnUpdate.Location = new Point(392, 288);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 35);
            btnUpdate.TabIndex = 11;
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
            btnDelete.Location = new Point(539, 288);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 35);
            btnDelete.TabIndex = 12;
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
            btnClear.Location = new Point(874, 287);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(128, 35);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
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
            pnlSidebar.TabIndex = 16;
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
            lblTitle.Click += lblTitle_Click;
            lblTitle.Size = new Size(139, 30);
            lblTitle.TabIndex = 21;
            lblTitle.Text = "FixFlow";
            lblTitle.Click += lblTitle_Click_1;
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
            // pnlCustomerTitle
            // 
            pnlCustomerTitle.BackColor = Color.FromArgb(0, 0, 64);
            pnlCustomerTitle.Controls.Add(lblCustomerTL);
            pnlCustomerTitle.Location = new Point(237, 12);
            pnlCustomerTitle.Name = "pnlCustomerTitle";
            pnlCustomerTitle.Size = new Size(824, 59);
            pnlCustomerTitle.TabIndex = 18;
            pnlCustomerTitle.Paint += pnlCustomerTitle_Paint;
            // 
            // lblCustomerTL
            // 
            lblCustomerTL.AutoSize = true;
            lblCustomerTL.BackColor = Color.FromArgb(0, 0, 64);
            lblCustomerTL.Font = new Font("Copperplate Gothic Bold", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCustomerTL.ForeColor = Color.White;
            lblCustomerTL.Location = new Point(41, 12);
            lblCustomerTL.Name = "lblCustomerTL";
            lblCustomerTL.Size = new Size(413, 33);
            lblCustomerTL.TabIndex = 16;
            lblCustomerTL.Text = "Customers Management";
            lblCustomerTL.Click += lblCustomerTL_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.WhiteSmoke;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Copperplate Gothic Bold", 12F);
            btnSearch.ForeColor = Color.DarkBlue;
            btnSearch.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearch.Location = new Point(862, 221);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(140, 35);
            btnSearch.TabIndex = 19;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // pnlCustomerInfo
            // 
            pnlCustomerInfo.BackColor = Color.Transparent;
            pnlCustomerInfo.BackgroundImageLayout = ImageLayout.Stretch;
            pnlCustomerInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlCustomerInfo.Controls.Add(lblAddress);
            pnlCustomerInfo.Controls.Add(txtEmail);
            pnlCustomerInfo.Controls.Add(txtPhoneNo);
            pnlCustomerInfo.Controls.Add(txtFullname);
            pnlCustomerInfo.Controls.Add(txtAddress);
            pnlCustomerInfo.Controls.Add(lblPhone);
            pnlCustomerInfo.Controls.Add(lblCustomerID);
            pnlCustomerInfo.Controls.Add(lblEmail);
            pnlCustomerInfo.Controls.Add(txtCustomerID);
            pnlCustomerInfo.Controls.Add(lblFullname);
            pnlCustomerInfo.Location = new Point(272, 89);
            pnlCustomerInfo.Name = "pnlCustomerInfo";
            pnlCustomerInfo.Size = new Size(740, 114);
            pnlCustomerInfo.TabIndex = 20;
            pnlCustomerInfo.Paint += pnlCustomerInfo_Paint;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Font = new Font("Copperplate Gothic Bold", 12F);
            lblAddress.ForeColor = Color.DarkBlue;
            lblAddress.Location = new Point(393, 50);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(84, 18);
            lblAddress.TabIndex = 15;
            lblAddress.Text = "Address";
            lblAddress.Click += lblAddress_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(515, 16);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 25);
            txtEmail.TabIndex = 14;
            txtEmail.TextChanged += txtEmail_TextChanged;
            // 
            // txtPhoneNo
            // 
            txtPhoneNo.Location = new Point(145, 74);
            txtPhoneNo.Name = "txtPhoneNo";
            txtPhoneNo.Size = new Size(200, 25);
            txtPhoneNo.TabIndex = 13;
            txtPhoneNo.TextChanged += txtPhoneNo_TextChanged;
            // 
            // txtFullname
            // 
            txtFullname.Location = new Point(145, 43);
            txtFullname.Name = "txtFullname";
            txtFullname.Size = new Size(200, 25);
            txtFullname.TabIndex = 12;
            txtFullname.TextChanged += txtFullname_TextChanged;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(515, 47);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(200, 25);
            txtAddress.TabIndex = 11;
            txtAddress.TextChanged += txtAddress_TextChanged;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.BackColor = Color.Transparent;
            lblPhone.Font = new Font("Copperplate Gothic Bold", 12F);
            lblPhone.ForeColor = Color.DarkBlue;
            lblPhone.Location = new Point(23, 77);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(99, 18);
            lblPhone.TabIndex = 9;
            lblPhone.Text = "Phone No.";
            lblPhone.Click += lblPhone_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.BackColor = Color.Transparent;
            lblSearch.Font = new Font("Copperplate Gothic Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearch.ForeColor = Color.DarkBlue;
            lblSearch.Location = new Point(293, 230);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(94, 21);
            lblSearch.TabIndex = 16;
            lblSearch.Text = "Search ";
            lblSearch.Click += lblSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.ForeColor = SystemColors.WindowFrame;
            txtSearch.Location = new Point(405, 226);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(430, 25);
            txtSearch.TabIndex = 15;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearchHint
            // 
            lblSearchHint.AutoSize = true;
            lblSearchHint.BackColor = Color.Transparent;
            lblSearchHint.Font = new Font("Copperplate Gothic Bold", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSearchHint.ForeColor = Color.FromArgb(0, 19, 151);
            lblSearchHint.Location = new Point(523, 254);
            lblSearchHint.Name = "lblSearchHint";
            lblSearchHint.Click += lblSearchHint_Click;
            lblSearchHint.Size = new Size(181, 14);
            lblSearchHint.TabIndex = 22;
            lblSearchHint.Text = "Search by Name or Phone";
            // 
            // CustomerForm
            // 
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1034, 591);
            Controls.Add(lblSearchHint);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnSearch);
            Controls.Add(pnlSidebar);
            Controls.Add(dgvCustomers);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(pnlCustomerTitle);
            Controls.Add(pnlCustomerInfo);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(800, 500);
            Name = "CustomerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer Management | FixFlow";
            Load += CustomerForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlCustomerTitle.ResumeLayout(false);
            pnlCustomerTitle.PerformLayout();
            pnlCustomerInfo.ResumeLayout(false);
            pnlCustomerInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        private Panel pnlSidebar;
        private Button btnDashboard;
        private Label lblSearchHint;
        private Button btnCustomers;
        private Button btnDevices;
        private Button btnRepairJobs;
        private Button btnPayments;
        private Button btnHistory;
        private Button btnExit;
        private Panel pnlCustomerTitle;
        private Label lblCustomerTL;
        private Button btnSearch;
        private Panel pnlCustomerInfo;
        private Label lblTitle;
        private Label lblPhone;
        private TextBox txtAddress;
        private TextBox txtFullname;
        private TextBox txtPhoneNo;
        private TextBox txtEmail;
        private Label lblCustomerHint;
        private Label lblSearch;
        private Label lblAddress;
        private TextBox txtSearch;
        private DataGridViewTextBoxColumn dgvCustomerID;
        private DataGridViewTextBoxColumn dgvFullName;
        private DataGridViewTextBoxColumn dgvPhoneNumber;
        private DataGridViewTextBoxColumn dgvEmail;
        private DataGridViewTextBoxColumn dgvAddress;
    }
}
