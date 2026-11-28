using System.Windows.Forms;

namespace FixFlow
{
    public partial class DeviceForm : Form
    {
        public DeviceForm()
        {
            InitializeComponent();

            ActionButtonIcons.Apply(btnAdd, ButtonIconType.Add);
            ActionButtonIcons.Apply(btnUpdate, ButtonIconType.Update);
            ActionButtonIcons.Apply(btnDelete, ButtonIconType.Delete);
            ActionButtonIcons.Apply(btnClear, ButtonIconType.Clear);
            ActionButtonIcons.Apply(btnSearch, ButtonIconType.Search);

            SidebarAnimator.Attach(
                btnDashboard,
                btnCustomers,
                btnDevices,
                btnRepairJobs,
                btnPayments,
                btnHistory,
                btnExit);
        }

        #region Form and Panel Events

        private void DeviceForm_Load(object sender, EventArgs e)
        {

        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlDeviceDetails_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlDeviceTitle_Paint(object sender, PaintEventArgs e)
        {

        }

        #endregion

        #region Label Events

        private void lblFixFlow_Click(object sender, EventArgs e)
        {

        }

        private void lblDeviceID_Click(object sender, EventArgs e)
        {

        }

        private void lblCustomer_Click(object sender, EventArgs e)
        {

        }

        private void lblDeviceSummary_Click(object sender, EventArgs e)
        {

        }

        private void lblDeviceType_Click(object sender, EventArgs e)
        {

        }

        private void lblBrandModel_Click(object sender, EventArgs e)
        {

        }

        private void lblDeviceTL_Click(object sender, EventArgs e)
        {

        }

        private void lblConditionHint_Click(object sender, EventArgs e)
        {

        }

        private void lblSearchHint_Click(object sender, EventArgs e)
        {

        }

        private void lblSearch_Click(object sender, EventArgs e)
        {

        }

        private void lblDeviceDetails_Click(object sender, EventArgs e)
        {

        }

        #endregion

        #region TextBox Events

        private void txtDeviceID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBrandModel_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDeviceSummary_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCondition_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        #endregion

        #region ComboBox Events

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboDeviceType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        #endregion

        #region DataGridView Events

        private void dgvDevices_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
        }

        private void btnRepairJobs_Click(object sender, EventArgs e)
        {
            NavigateTo(new RepairJobForm());
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            NavigateTo(new PaymentForm());
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            NavigateTo(new RepairHistoryForm());
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            CloseAllForms();
        }

        private static void CloseAllForms()
        {
            foreach (Form form in Application.OpenForms.Cast<Form>().ToList())
            {
                form.Close();
            }

            Application.Exit();
        }

        private void btnAdd_Click(object sender, EventArgs e) { }
        private void btnUpdate_Click(object sender, EventArgs e) { }
        private void btnDelete_Click(object sender, EventArgs e) { }
        private void btnClear_Click(object sender, EventArgs e) { }
        private void btnSearch_Click(object sender, EventArgs e) { }


        private void NavigateTo(Form form)
        {
            form.FormClosed += (_, _) => Show();
            form.Show();
            Hide();
        }

        #endregion
    }
}
