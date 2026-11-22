using System;
using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    public class DashboardForm : Form
    {
        public Panel pnlSidebar;
        public Panel pnlContent;
        public Label lblAppTitle;
        public Button btnDashboard, btnCustomers, btnDevices, btnRepairJobs;
        public Button btnPayments, btnHistory, btnExit;
        public Label lblTotalCustomers, lblTotalDevices, lblActiveRepairs;
        public Label lblReadyForRelease, lblUnpaidBalance, lblRecentJobs;
        public TextBox txtTotalCustomers, txtTotalDevices, txtActiveRepairs;
        public TextBox txtReadyForRelease, txtUnpaidBalance;
        public DataGridView dgvRecentJobs;

        public DashboardForm()
        {
            Text = "FixFlow - Computer Repair Management";
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1200, 720);
            BackColor = Color.FromArgb(243, 245, 247);
            Font = new Font("Segoe UI", 10F);

            pnlSidebar = new Panel { Name = "pnlSidebar", Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(55, 71, 79) };
            pnlContent = new Panel { Name = "pnlContent", Dock = DockStyle.Fill, BackColor = Color.FromArgb(243, 245, 247), Padding = new Padding(24) };
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);

            lblAppTitle = new Label { Name = "lblAppTitle", Text = "FixFlow", ForeColor = Color.White, Font = new Font("Segoe UI", 18F, FontStyle.Bold), AutoSize = true, Location = new Point(24, 24) };
            pnlSidebar.Controls.Add(lblAppTitle);

            btnDashboard = MakeNavButton("btnDashboard", "Dashboard", 95);
            btnCustomers = MakeNavButton("btnCustomers", "Customers", 145);
            btnDevices = MakeNavButton("btnDevices", "Devices", 195);
            btnRepairJobs = MakeNavButton("btnRepairJobs", "Repair Jobs", 245);
            btnPayments = MakeNavButton("btnPayments", "Billing / Payments", 295);
            btnHistory = MakeNavButton("btnHistory", "Repair History", 345);
            btnExit = MakeNavButton("btnExit", "Exit", 415);
            btnExit.Click += (s, e) => Close();

            Label welcome = new Label { Text = "Welcome to FixFlow", AutoSize = true, Font = new Font("Segoe UI", 22F, FontStyle.Bold), Location = new Point(28, 28) };
            Label note = new Label { Text = "Your computer repair and service management workspace.", AutoSize = true, ForeColor = Color.DimGray, Location = new Point(30, 78) };
            pnlContent.Controls.Add(welcome);
            pnlContent.Controls.Add(note);

            lblTotalCustomers = AddSummaryLabel("lblTotalCustomers", "Total Customers", 30, 140);
            txtTotalCustomers = AddReadOnlyBox("txtTotalCustomers", 30, 170);
            lblTotalDevices = AddSummaryLabel("lblTotalDevices", "Total Devices", 250, 140);
            txtTotalDevices = AddReadOnlyBox("txtTotalDevices", 250, 170);
            lblActiveRepairs = AddSummaryLabel("lblActiveRepairs", "Active Repairs", 470, 140);
            txtActiveRepairs = AddReadOnlyBox("txtActiveRepairs", 470, 170);
            lblReadyForRelease = AddSummaryLabel("lblReadyForRelease", "Ready for Release", 30, 230);
            txtReadyForRelease = AddReadOnlyBox("txtReadyForRelease", 30, 260);
            lblUnpaidBalance = AddSummaryLabel("lblUnpaidBalance", "Total Unpaid Balance", 250, 230);
            txtUnpaidBalance = AddReadOnlyBox("txtUnpaidBalance", 250, 260);
            lblRecentJobs = AddSummaryLabel("lblRecentJobs", "Recent Repair Jobs (latest 5)", 30, 330);
            dgvRecentJobs = new DataGridView { Name = "dgvRecentJobs", Location = new Point(30, 360), Size = new Size(850, 240), ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            pnlContent.Controls.Add(dgvRecentJobs);
        }

        private Button MakeNavButton(string name, string text, int top)
        {
            var button = new Button { Name = name, Text = text, Location = new Point(12, top), Size = new Size(196, 40), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(55, 71, 79), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleLeft };
            button.FlatAppearance.BorderSize = 0;
            pnlSidebar.Controls.Add(button);
            return button;
        }

        private Label AddSummaryLabel(string name, string text, int x, int y)
        {
            var label = new Label { Name = name, Text = text, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            pnlContent.Controls.Add(label);
            return label;
        }

        private TextBox AddReadOnlyBox(string name, int x, int y)
        {
            var box = new TextBox { Name = name, Location = new Point(x, y), Size = new Size(180, 28), ReadOnly = true };
            pnlContent.Controls.Add(box);
            return box;
        }
    }
}
