using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Label lblTitle = null!;
        private Label lblCustomers = null!;
        private TextBox txtCustomers = null!;
        private Label lblDevices = null!;
        private TextBox txtDevices = null!;
        private Label lblRepairs = null!;
        private TextBox txtRepairs = null!;
        private Label lblRecent = null!;
        private DataGridView dgvRecords = null!;
        private Button btnCustomers = null!;
        private Button btnDevices = null!;
        private Button btnRepairJobs = null!;
        private Button btnPayments = null!;
        private Button btnHistory = null!;
        private Button btnExit = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "FixFlow Dashboard";
            lblTitle.Location = new Point(28, 24);
            lblTitle.AutoSize = true;
            lblCustomers = new Label();
            lblCustomers.Name = "lblCustomers";
            lblCustomers.Text = "Total Customers";
            lblCustomers.Location = new Point(30, 105);
            lblCustomers.AutoSize = true;
            txtCustomers = new TextBox();
            txtCustomers.Name = "txtCustomers";
            txtCustomers.Location = new Point(30, 132);
            txtCustomers.Size = new Size(180, 28);
            lblDevices = new Label();
            lblDevices.Name = "lblDevices";
            lblDevices.Text = "Total Devices";
            lblDevices.Location = new Point(240, 105);
            lblDevices.AutoSize = true;
            txtDevices = new TextBox();
            txtDevices.Name = "txtDevices";
            txtDevices.Location = new Point(240, 132);
            txtDevices.Size = new Size(180, 28);
            lblRepairs = new Label();
            lblRepairs.Name = "lblRepairs";
            lblRepairs.Text = "Active Repairs";
            lblRepairs.Location = new Point(450, 105);
            lblRepairs.AutoSize = true;
            txtRepairs = new TextBox();
            txtRepairs.Name = "txtRepairs";
            txtRepairs.Location = new Point(450, 132);
            txtRepairs.Size = new Size(180, 28);
            lblRecent = new Label();
            lblRecent.Name = "lblRecent";
            lblRecent.Text = "Recent Repair Jobs";
            lblRecent.Location = new Point(30, 205);
            lblRecent.AutoSize = true;
            dgvRecords = new DataGridView();
            dgvRecords.Name = "dgvRecords";
            dgvRecords.Location = new Point(30, 235);
            dgvRecords.Size = new Size(1120, 390);
            dgvRecords.ReadOnly = true;
            dgvRecords.AllowUserToAddRows = false;
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.RowHeadersVisible = false;
            btnCustomers = new Button();
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Text = "Customers";
            btnCustomers.Location = new Point(30, 165);
            btnCustomers.Size = new Size(100, 34);
            btnDevices = new Button();
            btnDevices.Name = "btnDevices";
            btnDevices.Text = "Devices";
            btnDevices.Location = new Point(160, 165);
            btnDevices.Size = new Size(100, 34);
            btnRepairJobs = new Button();
            btnRepairJobs.Name = "btnRepairJobs";
            btnRepairJobs.Text = "Repair Jobs";
            btnRepairJobs.Location = new Point(290, 165);
            btnRepairJobs.Size = new Size(100, 34);
            btnPayments = new Button();
            btnPayments.Name = "btnPayments";
            btnPayments.Text = "Payments";
            btnPayments.Location = new Point(440, 165);
            btnPayments.Size = new Size(100, 34);
            btnHistory = new Button();
            btnHistory.Name = "btnHistory";
            btnHistory.Text = "History";
            btnHistory.Location = new Point(570, 165);
            btnHistory.Size = new Size(100, 34);
            btnExit = new Button();
            btnExit.Name = "btnExit";
            btnExit.Text = "Exit";
            btnExit.Location = new Point(700, 165);
            btnExit.Size = new Size(100, 34);

            SuspendLayout();

            Text = "FixFlow Dashboard";
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1200, 720);
            MinimumSize = new Size(800, 500);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 247, 250);

            Controls.Add(lblTitle);
            Controls.Add(lblCustomers);
            Controls.Add(txtCustomers);
            Controls.Add(lblDevices);
            Controls.Add(txtDevices);
            Controls.Add(lblRepairs);
            Controls.Add(txtRepairs);
            Controls.Add(lblRecent);
            Controls.Add(dgvRecords);
            Controls.Add(btnCustomers);
            Controls.Add(btnDevices);
            Controls.Add(btnRepairJobs);
            Controls.Add(btnPayments);
            Controls.Add(btnHistory);
            Controls.Add(btnExit);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
