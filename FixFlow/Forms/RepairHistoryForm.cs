using System;
using System.Windows.Forms;

namespace FixFlow
{
    public partial class RepairHistoryForm : Form
    {
        private readonly RepairRepository _repairs = new();

        public RepairHistoryForm()
        {
            InitializeComponent();
            ResponsiveLayout.ApplyShell(this, pnlSidebar, pnlHistoryTitle, btnExit,
                btnDashboard, btnCustomers, btnDevices, btnRepairJobs, btnPayments, btnHistory);
            ResponsiveLayout.StretchWidth(txtSearch, cboStatusFilter);
            ResponsiveLayout.PinRight(btnSearch, btnClear);
            ResponsiveLayout.FillGrid(dgvRepairHistory);
            ActionButtonIcons.Apply(btnClear, ButtonIconType.Clear);
            ActionButtonIcons.Apply(btnReset, ButtonIconType.Reset);
            ActionButtonIcons.Apply(btnViewReceipt, ButtonIconType.ViewReceipt);
            SidebarAnimator.Attach(btnDashboard, btnCustomers, btnDevices,
                btnRepairJobs, btnPayments, btnHistory, btnExit);
            Load += RepairHistoryForm_Load;
        }

        private void RepairHistoryForm_Load(object? sender, EventArgs e)
        {
            cboStatusFilter.Items.Clear();
            cboStatusFilter.Items.Add("All");
            cboStatusFilter.Items.AddRange(RepairStatusService.AllStatuses);
            cboStatusFilter.SelectedIndex = 0;
            LoadHistory();
        }

        private void LoadHistory()
        {
            try
            {
                string status = cboStatusFilter.SelectedItem?.ToString() ?? "All";
                dgvRepairHistory.DataSource = null;
                dgvRepairHistory.Columns.Clear();
                dgvRepairHistory.AutoGenerateColumns = true;
                dgvRepairHistory.DataSource = _repairs.SearchHistory(txtSearch.Text.Trim(), status);
                if (dgvRepairHistory.Columns.Contains("Problem"))
                    dgvRepairHistory.Columns["Problem"].HeaderText = "Reported Problem";
                if (dgvRepairHistory.Columns.Contains("TotalCost"))
                    dgvRepairHistory.Columns["TotalCost"].DefaultCellStyle.Format = "C2";
                if (dgvRepairHistory.Columns.Contains("Paid"))
                    dgvRepairHistory.Columns["Paid"].DefaultCellStyle.Format = "C2";
                if (dgvRepairHistory.Columns.Contains("Balance"))
                    dgvRepairHistory.Columns["Balance"].DefaultCellStyle.Format = "C2";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load repair history.\n\n" + ex.Message,
                    "Repair History", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadHistory();
        private void cboStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated && cboStatusFilter.SelectedIndex >= 0) LoadHistory();
        }
        private void btnClear_Click(object sender, EventArgs e) => txtSearch.Clear();
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            if (cboStatusFilter.Items.Count > 0) cboStatusFilter.SelectedIndex = 0;
            LoadHistory();
        }

        private void btnViewReceipt_Click(object sender, EventArgs e)
        {
            if (dgvRepairHistory.CurrentRow == null)
            {
                MessageBox.Show("Please select a repair record first.");
                return;
            }

            var row = dgvRepairHistory.CurrentRow;
            string value(string column) => row.Cells[column].Value?.ToString() ?? "";
            string receipt =
                $"REPAIR RECORD / RECEIPT\n\n" +
                $"Repair ID: {value("RepairID")}\n" +
                $"Customer: {value("Customer")}\n" +
                $"Device: {value("Device")}\n" +
                $"Technician: {value("Technician")}\n" +
                $"Date Received: {value("DateReceived")}\n" +
                $"Status: {value("Status")}\n" +
                $"Problem: {value("Problem")}\n\n" +
                $"Total Cost: {Convert.ToDecimal(row.Cells["TotalCost"].Value):C2}\n" +
                $"Paid: {Convert.ToDecimal(row.Cells["Paid"].Value):C2}\n" +
                $"Balance: {Convert.ToDecimal(row.Cells["Balance"].Value):C2}\n" +
                $"Payment Status: {value("PaymentStatus")}";
            MessageBox.Show(receipt, "Repair Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDashboard_Click(object sender, EventArgs e) => NavigateTo(new DashboardForm());
        private void btnCustomers_Click(object sender, EventArgs e) => NavigateTo(new CustomerForm());
        private void btnDevices_Click(object sender, EventArgs e) => NavigateTo(new DeviceForm());
        private void btnRepairJobs_Click(object sender, EventArgs e) => NavigateTo(new RepairJobForm());
        private void btnPayments_Click(object sender, EventArgs e) => NavigateTo(new PaymentForm());
        private void btnHistory_Click(object sender, EventArgs e) => LoadHistory();
        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();

        private void NavigateTo(Form form)
        {
            form.FormClosed += (_, _) => { Show(); LoadHistory(); };
            form.Show();
            Hide();
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e) { }
        private void dgvRepairHistory_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblFixFlow_Click(object sender, EventArgs e) { }
        private void pnlHistoryTitle_Paint(object sender, PaintEventArgs e) { }
        private void lblHistoryTL_Click(object sender, EventArgs e) { }
        private void lblFilterStatus_Click(object sender, EventArgs e) { }
        private void lblSearchHint_Click(object sender, EventArgs e) { }
        private void txtSearch_TextChanged(object sender, EventArgs e) { }
        private void lblSearch_Click(object sender, EventArgs e) { }
    }
}
