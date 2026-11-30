using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace FixFlow
{
    public partial class PaymentForm : Form
    {
        private readonly RepairRepository _repairs = new();
        private readonly PaymentRepository _payments = new();
        private bool _loading;

        public PaymentForm()
        {
            InitializeComponent();
            ResponsiveLayout.ApplyShell(this, pnlSidebar, pnlPaymentTitle, btnExit,
                btnDashboard, btnCustomers, btnDevices, btnRepairJobs, btnPayments, btnHistory);
            ResponsiveLayout.PinRight(pnlPaymentEntry, btnAdd, btnClear, btnSaveCost, btnRelease);
            ResponsiveLayout.FillGrid(dgvPayments);
            ActionButtonIcons.Apply(btnAdd, ButtonIconType.RecordPayment);
            ActionButtonIcons.Apply(btnClear, ButtonIconType.Clear);
            ActionButtonIcons.Apply(btnSaveCost, ButtonIconType.SaveCost);
            ActionButtonIcons.Apply(btnRelease, ButtonIconType.Release);
            SidebarAnimator.Attach(btnDashboard, btnCustomers, btnDevices,
                btnRepairJobs, btnPayments, btnHistory, btnExit);
            Load += PaymentForm_Load;
        }

        private void PaymentForm_Load(object? sender, EventArgs e)
        {
            try
            {
                cboPaymentMethod.Items.Clear();
                cboPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Bank Transfer", "Card" });
                if (cboPaymentMethod.Items.Count > 0) cboPaymentMethod.SelectedIndex = 0;

                var history = _repairs.SearchHistory();
                var jobs = history.AsEnumerable().Select(row => new RepairChoice(
                    row.Field<int>("RepairID"),
                    $"#{row.Field<int>("RepairID")} - {row.Field<string>("Customer")} / {row.Field<string>("Device")} ({row.Field<string>("Status")})"))
                    .ToList();
                cboRepairJob.DataSource = jobs;
                cboRepairJob.DisplayMember = nameof(RepairChoice.Display);
                cboRepairJob.ValueMember = nameof(RepairChoice.Id);
                LoadPaymentsTable();
                if (cboRepairJob.Items.Count > 0) cboRepairJob.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load payment information.\n\n" + ex.Message,
                    "Payments", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int SelectedRepairId => cboRepairJob.SelectedItem is RepairChoice choice ? choice.Id : 0;

        private void cboRepairJob_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_loading || SelectedRepairId <= 0) return;
            try
            {
                _loading = true;
                DataRow? row = _repairs.SearchHistory().AsEnumerable()
                    .FirstOrDefault(r => r.Field<int>("RepairID") == SelectedRepairId);
                if (row == null) return;

                txtCustomer.Text = row.Field<string>("Customer") ?? "";
                txtDevice.Text = row.Field<string>("Device") ?? "";
                txtCurrentStatus.Text = row.Field<string>("Status") ?? "";

                var details = _repairs.GetDetails(SelectedRepairId);
                txtLaborCost.Text = (details?.LaborCost ?? 0m).ToString("0.00");
                txtPartsCost.Text = (details?.PartsCost ?? 0m).ToString("0.00");
                UpdateBillSummary();
                LoadPaymentsTable();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Payment Details"); }
            finally { _loading = false; }
        }

        private void UpdateBillSummary()
        {
            if (SelectedRepairId <= 0) return;
            var summary = _payments.GetBillSummary(SelectedRepairId);
            txtTotalCost.Text = summary.Total.ToString("C2");
            txtTotalPaidSoFar.Text = summary.Paid.ToString("C2");
            txtRemainingBalance.Text = summary.Balance.ToString("C2");
            txtPaymentStatus.Text = BillingService.GetPaymentStatus(summary.Total, summary.Paid);
        }

        private void LoadPaymentsTable()
        {
            dgvPayments.Rows.Clear();
            if (SelectedRepairId <= 0) return;
            foreach (Payment payment in _payments.GetByRepair(SelectedRepairId))
                dgvPayments.Rows.Add(payment.PaymentID, payment.PaymentDate.ToString("yyyy-MM-dd"),
                    payment.AmountPaid.ToString("C2"), payment.PaymentMethod);
        }

        private void btnSaveCost_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedRepairId <= 0) throw new InvalidOperationException("Please select a repair job first.");
                if (!decimal.TryParse(txtLaborCost.Text, out decimal labor) ||
                    !decimal.TryParse(txtPartsCost.Text, out decimal parts))
                    throw new InvalidOperationException("Enter valid labor and parts costs.");

                var details = _repairs.GetDetails(SelectedRepairId)
                    ?? throw new InvalidOperationException("Repair details could not be found.");
                details.LaborCost = labor;
                details.PartsCost = parts;
                _repairs.UpdateDetails(details);
                UpdateBillSummary();
                MessageBox.Show("Repair costs saved successfully.", "Success");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to Save Costs"); }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedRepairId <= 0) throw new InvalidOperationException("Please select a repair job first.");
                if (!decimal.TryParse(txtAmountPaid.Text, out decimal amount))
                    throw new InvalidOperationException("Enter a valid payment amount.");
                string method = cboPaymentMethod.SelectedItem?.ToString() ?? "";
                var payment = new Payment(SelectedRepairId, amount, dtpPaymentDate.Value, method);
                _payments.Add(payment);
                txtAmountPaid.Clear();
                UpdateBillSummary();
                LoadPaymentsTable();
                MessageBox.Show("Payment recorded successfully.", "Success");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to Record Payment"); }
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedRepairId <= 0) throw new InvalidOperationException("Please select a repair job first.");
                var summary = _payments.GetBillSummary(SelectedRepairId);
                RepairStatusService.EnsureCanRelease(txtCurrentStatus.Text, summary.Balance);
                _repairs.UpdateStatus(SelectedRepairId, "Released");
                txtCurrentStatus.Text = "Released";
                RefreshJobChoices(SelectedRepairId);
                MessageBox.Show("Device released successfully.", "Success");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to Release Device"); }
        }

        private void RefreshJobChoices(int keepId)
        {
            var history = _repairs.SearchHistory();
            var jobs = history.AsEnumerable().Select(row => new RepairChoice(
                row.Field<int>("RepairID"),
                $"#{row.Field<int>("RepairID")} - {row.Field<string>("Customer")} / {row.Field<string>("Device")} ({row.Field<string>("Status")})"))
                .ToList();
            cboRepairJob.DataSource = null;
            cboRepairJob.DataSource = jobs;
            cboRepairJob.DisplayMember = nameof(RepairChoice.Display);
            cboRepairJob.ValueMember = nameof(RepairChoice.Id);
            cboRepairJob.SelectedValue = keepId;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAmountPaid.Clear();
            dtpPaymentDate.Value = DateTime.Today;
            if (cboPaymentMethod.Items.Count > 0) cboPaymentMethod.SelectedIndex = 0;
        }

        private void btnDashboard_Click(object sender, EventArgs e) => NavigateTo(new DashboardForm());
        private void btnCustomers_Click(object sender, EventArgs e) => NavigateTo(new CustomerForm());
        private void btnDevices_Click(object sender, EventArgs e) => NavigateTo(new DeviceForm());
        private void btnRepairJobs_Click(object sender, EventArgs e) => NavigateTo(new RepairJobForm());
        private void btnPayments_Click(object sender, EventArgs e) => PaymentForm_Load(this, EventArgs.Empty);
        private void btnHistory_Click(object sender, EventArgs e) => NavigateTo(new RepairHistoryForm());
        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();

        private void NavigateTo(Form form)
        {
            form.FormClosed += (_, _) => { Show(); PaymentForm_Load(this, EventArgs.Empty); };
            form.Show();
            Hide();
        }

        private sealed class RepairChoice
        {
            public int Id { get; }
            public string Display { get; }
            public RepairChoice(int id, string display) { Id = id; Display = display; }
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e) { }
        private void btnUpdate_Click(object sender, EventArgs e) { }
        private void btnDelete_Click(object sender, EventArgs e) { }
        private void pnlPaymentSelection_Paint(object sender, PaintEventArgs e) { }
        private void pnlPaymentEntry_Paint(object sender, PaintEventArgs e) { }
        private void lblRepairJob_Click(object sender, EventArgs e) { }
        private void lblCustomer_Click(object sender, EventArgs e) { }
        private void txtCustomer_TextChanged(object sender, EventArgs e) { }
        private void lblDevice_Click(object sender, EventArgs e) { }
        private void txtDevice_TextChanged(object sender, EventArgs e) { }
        private void lblCurrentStatus_Click(object sender, EventArgs e) { }
        private void txtCurrentStatus_TextChanged(object sender, EventArgs e) { }
        private void dgvPayments_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblPartsCost_Click(object sender, EventArgs e) { }
        private void txtPartsCost_TextChanged(object sender, EventArgs e) { }
        private void cboPaymentMethod_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtAmountPaid_TextChanged(object sender, EventArgs e) { }
        private void lblAmountPaid_Click(object sender, EventArgs e) { }
        private void lblPaymentMethod_Click(object sender, EventArgs e) { }
        private void lblLaborCost_Click(object sender, EventArgs e) { }
        private void txtLaborCost_TextChanged(object sender, EventArgs e) { }
        private void dtpPaymentDate_ValueChanged(object sender, EventArgs e) { }
        private void lblPaymentDate_Click(object sender, EventArgs e) { }
        private void txtRemainingBalance_TextChanged(object sender, EventArgs e) { }
        private void lblTotalPaidSoFar_Click(object sender, EventArgs e) { }
        private void txtTotalCost_TextChanged(object sender, EventArgs e) { }
        private void lblTotalCost_Click(object sender, EventArgs e) { }
        private void txtTotalPaidSoFar_TextChanged(object sender, EventArgs e) { }
        private void lblRemainingBalance_Click(object sender, EventArgs e) { }
        private void txtPaymentStatus_TextChanged(object sender, EventArgs e) { }
        private void lblPaymentStatus_Click(object sender, EventArgs e) { }
        private void lblPartsCost0_Click(object sender, EventArgs e) { }
        private void pnlPaymentTitle_Paint(object sender, PaintEventArgs e) { }
        private void lblPaymentTL_Click(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
    }
}
