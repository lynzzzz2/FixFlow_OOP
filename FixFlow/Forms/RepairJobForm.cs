using System.Windows.Forms;

namespace FixFlow
{
    public partial class RepairJobForm : Form
    {
        public RepairJobForm()
        {
            InitializeComponent();

            ActionButtonIcons.Apply(btnUpdate, ButtonIconType.Update);
            ActionButtonIcons.Apply(btnClear, ButtonIconType.Clear);
            ActionButtonIcons.Apply(btnSaveDetails, ButtonIconType.SaveDetails);
            ActionButtonIcons.Apply(btnCreate, ButtonIconType.Create);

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

        private void RepairJobForm_Load(object sender, EventArgs e)
        {

        }

        #endregion

        #region Label Events

        private void lblReportedProblem_Click(object sender, EventArgs e)
        {

        }

        #endregion

        #region Panel Events

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {
        }

        #endregion

        #region Button Events

        private void btnDashboard_Click(object sender, EventArgs e) => NavigateTo(new DashboardForm());
        private void btnCustomers_Click(object sender, EventArgs e) => NavigateTo(new CustomerForm());
        private void btnDevices_Click(object sender, EventArgs e) => NavigateTo(new DeviceForm());
        private void btnRepairJobs_Click(object sender, EventArgs e) { }
        private void btnPayments_Click(object sender, EventArgs e) => NavigateTo(new PaymentForm());
        private void btnHistory_Click(object sender, EventArgs e) => NavigateTo(new RepairHistoryForm());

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

        private void lblRepairID_Click(object sender, EventArgs e) { }
        private void txtRepairID_TextChanged(object sender, EventArgs e) { }
        private void lblDevice_Click(object sender, EventArgs e) { }
        private void txtReportedProblem_TextChanged(object sender, EventArgs e) { }
        private void lblRepairStatus_Click(object sender, EventArgs e) { }
        private void dgvRepairJobs_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblFixFlow_Click(object sender, EventArgs e) { }
        private void pnlRepairJobTitle_Paint(object sender, PaintEventArgs e) { }
        private void lblRepairJobTL_Click(object sender, EventArgs e) { }
        private void btnUpdate_Click(object sender, EventArgs e) { }
        private void btnClear_Click(object sender, EventArgs e) { }
        private void btnSaveDetails_Click(object sender, EventArgs e) { }
        private void btnCreate_Click(object sender, EventArgs e) { }
        private void lblAssignedTechnician_Click(object sender, EventArgs e) { }
        private void lblDateReceived_Click(object sender, EventArgs e) { }
        private void lblRepairNotes_Click(object sender, EventArgs e) { }
        private void txtRepairNotes_TextChanged(object sender, EventArgs e) { }
        private void lblDiagnosis_Click(object sender, EventArgs e) { }
        private void txtDiagnosis_TextChanged(object sender, EventArgs e) { }
        private void cboDeviceType_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cboAssignedTechnician_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cboDevice_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dtpDateReceived_ValueChanged(object sender, EventArgs e) { }
        private void pnlRepairJobDetails_Paint(object sender, PaintEventArgs e) { }

        #endregion

    }
}
