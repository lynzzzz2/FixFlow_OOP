using System;
using System.Linq;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    public partial class DashboardForm : Form
    {
        private readonly CustomerRepository _customers = new();
        private readonly DeviceRepository _devices = new();
        private readonly RepairRepository _repairs = new();

        public DashboardForm()
        {
            InitializeComponent();
            ApplyResponsiveLayout();
            SidebarAnimator.Attach(btnDashboard, btnCustomers, btnDevices,
                btnRepairJobs, btnPayments, btnHistory, btnExit);
            Load += DashboardForm_Load;
        }

        private void ApplyResponsiveLayout()
        {
            SuspendLayout();

            // DPI scaling
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;

            // Sidebar: stays on the left, full height
            pnlSidebar.Dock = DockStyle.Left;
            foreach (var b in new[] { btnDashboard, btnCustomers, btnDevices,
                                      btnRepairJobs, btnPayments, btnHistory })
                b.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSidebar.Padding = new Padding(14, 0, 20, 24);
            btnExit.Dock = DockStyle.Bottom;

            // Title bar: stretches across the top
            pnlCustomerTitle.Dock = DockStyle.Top;

            // Stat box: 2-column table so labels and boxes never overlap
            pnlTDashboard.Controls.Clear();
            pnlTDashboard.AutoSize = true;
            pnlTDashboard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlTDashboard.Anchor = AnchorStyles.Left;
            pnlTDashboard.Padding = new Padding(10);

            var stats = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                RowCount = 5,
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill
            };

            var rows = new (Label lbl, TextBox txt)[]
            {
                (lblTCustomers, txtTCustomers),
                (lblTDevices,   txtTDevices),
                (lblRepairs,    txtRepairs),
                (lblRelease,    txtRelease),
                (lblBalance,    txtBalance),
            };

            for (int i = 0; i < rows.Length; i++)
            {
                var (lbl, txt) = rows[i];
                lbl.AutoSize = true;
                lbl.Anchor = AnchorStyles.Left;
                lbl.Margin = new Padding(3, 6, 15, 6);
                txt.Anchor = AnchorStyles.Left;
                txt.Width = 220;
                stats.Controls.Add(lbl, 0, i);
                stats.Controls.Add(txt, 1, i);
            }
            pnlTDashboard.Controls.Add(stats);

            // Recent Repair Jobs label + grid
            lblRecentJobs.Anchor = AnchorStyles.Left;
            lblRecentJobs.Margin = new Padding(3, 15, 3, 5);

            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Content area fills everything right of the sidebar and below the title
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Padding = new Padding(20)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            root.Controls.Add(pnlTDashboard, 0, 0);
            root.Controls.Add(lblRecentJobs, 0, 1);
            root.Controls.Add(dataGridView1, 0, 2);

            Controls.Add(root);

            // Docking order: sidebar first, then title, then the fill area last
            root.BringToFront();
            pnlCustomerTitle.SendToBack();
            pnlSidebar.SendToBack();

            ResumeLayout(true);
        }

        private void DashboardForm_Load(object? sender, EventArgs e) => LoadDashboard();

        private void LoadDashboard()
        {
            try
            {
                var customers = _customers.GetAll();
                var devices = _devices.GetAll();
                var history = _repairs.SearchHistory();
                var counts = _repairs.GetStatusCounts();

                txtTCustomers.Text = customers.Count.ToString();
                txtTDevices.Text = devices.Count.ToString();
                txtRepairs.Text = counts.Values.Sum().ToString();
                // "Ready for Release" = jobs that are Completed and waiting to be released
                txtRelease.Text = counts.TryGetValue("Completed", out int ready) ? ready.ToString() : "0";
                decimal outstanding = history.AsEnumerable()
                    .Sum(row => row.Field<decimal>("Balance"));
                txtBalance.Text = outstanding.ToString("C2");

                dataGridView1.DataSource = history;
                if (dataGridView1.Columns.Contains("Problem"))
                    dataGridView1.Columns["Problem"].HeaderText = "Reported Problem";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load dashboard data.\n\n" + ex.Message,
                    "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e) => LoadDashboard();
        private void btnCustomers_Click(object sender, EventArgs e) => NavigateTo(new CustomerForm());
        private void btnDevices_Click(object sender, EventArgs e) => NavigateTo(new DeviceForm());
        private void btnRepairJobs_Click(object sender, EventArgs e) => NavigateTo(new RepairJobForm());
        private void btnPayments_Click(object sender, EventArgs e) => NavigateTo(new PaymentForm());
        private void btnHistory_Click(object sender, EventArgs e) => NavigateTo(new RepairHistoryForm());

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void NavigateTo(Form form)
        {
            form.FormClosed += (_, _) => { Show(); LoadDashboard(); };
            form.Show();
            Hide();
        }

        private void lblTitle_Click(object sender, EventArgs e) { }
        private void lblDashboardTL_Click_1(object sender, EventArgs e) { }
        private void lblTCustomers_Click(object sender, EventArgs e) { }
        private void lblRepairs_Click(object sender, EventArgs e) { }
        private void lblRelease_Click(object sender, EventArgs e) { }
        private void lblBalance_Click(object sender, EventArgs e) { }
        private void lblRecentJobs_Click(object sender, EventArgs e) { }
        private void pnlSidebar_Paint(object sender, PaintEventArgs e) { }
        private void pnlCustomerTitle_Paint(object sender, PaintEventArgs e) { }
        private void pnlTDashboard_Paint(object sender, PaintEventArgs e) { }
        private void txtTCustomers_TextChanged(object sender, EventArgs e) { }
        private void txtTDevices_TextChanged(object sender, EventArgs e) { }
        private void txtRepairs_TextChanged(object sender, EventArgs e) { }
        private void txtRelease_TextChanged(object sender, EventArgs e) { }
        private void txtBalance_TextChanged(object sender, EventArgs e) { }
    }
}
