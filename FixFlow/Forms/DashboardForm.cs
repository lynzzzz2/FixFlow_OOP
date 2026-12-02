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
            SidebarAnimator.Attach(btnDashboard, btnCustomers, btnDevices,
                btnRepairJobs, btnPayments, btnHistory, btnExit);
            // UI-only restyle (colours, layout, fonts). No logic is changed.
            ModernTheme.Finish(this);

            Load += DashboardForm_Load;
        }

        // "How to use FixFlow" tiles: clicking one opens that page (same as the sidebar button).
        private void step1_Click(object? sender, EventArgs e) => btnCustomers.PerformClick();
        private void step2_Click(object? sender, EventArgs e) => btnDevices.PerformClick();
        private void step3_Click(object? sender, EventArgs e) => btnRepairJobs.PerformClick();
        private void step4_Click(object? sender, EventArgs e) => btnPayments.PerformClick();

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
            AppNavigator.Exit();
        }

        private void NavigateTo(Form form)
        {
            // Single-active-module navigation: the next module replaces this one,
            // and this one is closed and disposed (never hidden).
            AppNavigator.NavigateTo(this, form);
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
