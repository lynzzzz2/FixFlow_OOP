using System.Windows.Forms;

namespace FixFlow
{
    public partial class PaymentForm : Form
    {
        public PaymentForm()
        {
            InitializeComponent();

            ActionButtonIcons.Apply(btnAdd, ButtonIconType.RecordPayment);
            ActionButtonIcons.Apply(btnClear, ButtonIconType.Clear);
            ActionButtonIcons.Apply(btnSaveCost, ButtonIconType.SaveCost);
            ActionButtonIcons.Apply(btnRelease, ButtonIconType.Release);

            SidebarAnimator.Attach(
                btnDashboard,
                btnCustomers,
                btnDevices,
                btnRepairJobs,
                btnPayments,
                btnHistory,
                btnExit);
        }

        #region Panel Events

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {
        }

        #endregion

        #region Button Events

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            NavigateTo(new DashboardForm());
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            NavigateTo(new CustomerForm());
        }

        private void btnDevices_Click(object sender, EventArgs e)
        {
            NavigateTo(new DeviceForm());
        }

        private void btnRepairJobs_Click(object sender, EventArgs e)
        {
            NavigateTo(new RepairJobForm());
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            NavigateTo(new RepairHistoryForm());
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            foreach (Form form in Application.OpenForms.Cast<Form>().ToList())
            {
                form.Close();
            }

            Application.Exit();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
        }

        private void NavigateTo(Form form)
        {
            form.FormClosed += (_, _) => Show();
            form.Show();
            Hide();
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {

        }

        private void pnlPaymentSelection_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlPaymentEntry_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {

        }

        #endregion

        private void lblRepairJob_Click(object sender, EventArgs e)
        {

        }
        #region Designer Control Events

        private void lblCustomer_Click(object sender, EventArgs e) { }
        private void txtCustomer_TextChanged(object sender, EventArgs e) { }
        private void lblDevice_Click(object sender, EventArgs e) { }
        private void txtDevice_TextChanged(object sender, EventArgs e) { }
        private void lblCurrentStatus_Click(object sender, EventArgs e) { }
        private void txtCurrentStatus_TextChanged(object sender, EventArgs e) { }
        private void dgvPayments_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void btnSaveCost_Click(object sender, EventArgs e) { }
        private void pnlPaymentTitle_Paint(object sender, PaintEventArgs e) { }
        private void lblPaymentTL_Click(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void cboRepairJob_SelectedIndexChanged(object sender, EventArgs e) { }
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

        #endregion

    }
}
