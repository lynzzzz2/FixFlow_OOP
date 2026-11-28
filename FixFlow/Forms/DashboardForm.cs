using System.Windows.Forms;

namespace FixFlow
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();

            SidebarAnimator.Attach(
                btnDashboard,
                btnCustomers,
                btnDevices,
                btnRepairJobs,
                btnPayments,
                btnHistory,
                btnExit);
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblDashboardTL_Click_1(object sender, EventArgs e)
        {

        }

        private void lblTCustomers_Click(object sender, EventArgs e)
        {

        }

        private void lblRepairs_Click(object sender, EventArgs e)
        {

        }

        private void lblRelease_Click(object sender, EventArgs e)
        {

        }

        private void lblBalance_Click(object sender, EventArgs e)
        {

        }

        private void lblRecentJobs_Click(object sender, EventArgs e)
        {

        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlCustomerTitle_Paint(object sender, PaintEventArgs e)
        {

        }
        private void pnlTDashboard_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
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
            NavigateTo(new PaymentForm());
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

        private void NavigateTo(Form form)
        {
            form.FormClosed += (_, _) => Show();
            form.Show();
            Hide();
        }

        private void txtTCustomers_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTDevices_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtRepairs_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtRelease_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBalance_TextChanged(object sender, EventArgs e)
        {

        }

    }
}
