using System.Windows.Forms;

namespace FixFlow
{
    public partial class RepairHistoryForm : Form
    {
        public RepairHistoryForm()
        {
            InitializeComponent();

          
            ActionButtonIcons.Apply(btnClear, ButtonIconType.Clear);
            ActionButtonIcons.Apply(btnReset, ButtonIconType.Reset);
            ActionButtonIcons.Apply(btnViewReceipt, ButtonIconType.ViewReceipt);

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

        private void btnDashboard_Click(object sender, EventArgs e) => NavigateTo(new DashboardForm());
        private void btnCustomers_Click(object sender, EventArgs e) => NavigateTo(new CustomerForm());
        private void btnDevices_Click(object sender, EventArgs e) => NavigateTo(new DeviceForm());
        private void btnRepairJobs_Click(object sender, EventArgs e) => NavigateTo(new RepairJobForm());
        private void btnPayments_Click(object sender, EventArgs e) => NavigateTo(new PaymentForm());
        private void btnHistory_Click(object sender, EventArgs e) { }

        private void btnExit_Click(object sender, EventArgs e)
        {
            foreach (Form form in Application.OpenForms.Cast<Form>().ToList())
            {
                form.Close();
            }

            Application.Exit();
        }

        private void NavigateTo(Form form)
        {
            form.FormClosed += (_, _) => Show();
            form.Show();
            Hide();
        }

        #endregion
        #region Designer Control Events

        private void dgvRepairHistory_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblFixFlow_Click(object sender, EventArgs e) { }
        private void pnlHistoryTitle_Paint(object sender, PaintEventArgs e) { }
        private void lblHistoryTL_Click(object sender, EventArgs e) { }
        private void btnClear_Click(object sender, EventArgs e) { }
        private void btnReset_Click(object sender, EventArgs e) { }
        private void btnViewReceipt_Click(object sender, EventArgs e) { }
        private void lblFilterStatus_Click(object sender, EventArgs e) { }
        private void lblSearchHint_Click(object sender, EventArgs e) { }
        private void txtSearch_TextChanged(object sender, EventArgs e) { }
        private void lblSearch_Click(object sender, EventArgs e) { }
        private void btnSearch_Click(object sender, EventArgs e) { }
        private void cboStatusFilter_SelectedIndexChanged(object sender, EventArgs e) { }

        #endregion

    }
}
