using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();

            ActionButtonIcons.Apply(btnSearch, ButtonIconType.Search);
            ActionButtonIcons.Apply(btnAdd, ButtonIconType.Add);
            ActionButtonIcons.Apply(btnUpdate, ButtonIconType.Update);
            ActionButtonIcons.Apply(btnDelete, ButtonIconType.Delete);
            ActionButtonIcons.Apply(btnClear, ButtonIconType.Clear);

            SidebarAnimator.Attach(
                btnDashboard,
                btnCustomers,
                btnDevices,
                btnRepairJobs,
                btnPayments,
                btnHistory,
                btnExit);
        }

        #region Button Icons

        private static Bitmap CreateDeleteIcon()
        {
            var icon = new Bitmap(20, 20);

            using (var graphics = Graphics.FromImage(icon))
            {
                graphics.Clear(Color.Transparent);
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.DarkBlue, 1.8f);
                graphics.DrawLine(pen, 3, 5, 17, 5);
                graphics.DrawLine(pen, 7, 3, 13, 3);
                graphics.DrawLine(pen, 5, 6, 6, 17);
                graphics.DrawLine(pen, 15, 6, 14, 17);
                graphics.DrawLine(pen, 6, 17, 14, 17);
                graphics.DrawLine(pen, 8, 8, 8, 14);
                graphics.DrawLine(pen, 12, 8, 12, 14);
            }

            return icon;
        }

        private static Bitmap CreateClearIcon()
        {
            var icon = new Bitmap(20, 20);

            using (var graphics = Graphics.FromImage(icon))
            {
                graphics.Clear(Color.Transparent);
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.DarkBlue, 2.5f);
                graphics.DrawLine(pen, 4, 4, 16, 16);
                graphics.DrawLine(pen, 16, 4, 4, 16);
            }

            return icon;
        }

        private static Bitmap CreateSaveIcon()
        {
            var icon = new Bitmap(20, 20);

            using (var graphics = Graphics.FromImage(icon))
            {
                graphics.Clear(Color.Transparent);
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.DarkBlue, 1.8f);
                graphics.DrawRectangle(pen, 2, 2, 15, 16);
                graphics.DrawRectangle(pen, 6, 2, 7, 5);
                graphics.DrawRectangle(pen, 5, 11, 9, 6);
                graphics.DrawLine(pen, 8, 3, 8, 5);
            }

            return icon;
        }

        private static Bitmap CreateAddIcon()
        {
            var icon = new Bitmap(20, 20);

            using (var graphics = Graphics.FromImage(icon))
            {
                graphics.Clear(Color.Transparent);
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.DarkBlue, 2.5f);
                graphics.DrawLine(pen, 10, 3, 10, 17);
                graphics.DrawLine(pen, 3, 10, 17, 10);
            }

            return icon;
        }

        private static Bitmap CreateSearchIcon()
        {
            var icon = new Bitmap(20, 20);

            using (var graphics = Graphics.FromImage(icon))
            {
                graphics.Clear(Color.Transparent);
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var pen = new Pen(Color.DarkBlue, 2.5f);
                graphics.DrawEllipse(pen, 2, 2, 11, 11);
                graphics.DrawLine(pen, 11, 11, 18, 18);
            }

            return icon;
        }

        #endregion

        #region Panel Events

        private void CustomerForm_Load(object sender, EventArgs e)
        {

        }
        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlCustomerInfo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlCustomerTitle_Paint(object sender, PaintEventArgs e)
        {

        }

        #endregion

        #region Label Events

        private void lblTitle_Click_1(object sender, EventArgs e)
        {

        }

        private void lblCustomerTL_Click(object sender, EventArgs e)
        {

        }

        private void lblDetails_Click(object sender, EventArgs e)
        {

        }

        private void lblCustomerID_Click(object sender, EventArgs e)
        {

        }

        private void lblFullname_Click(object sender, EventArgs e)
        {

        }

        private void lblPhone_Click(object sender, EventArgs e)
        {

        }

        private void lblEmail_Click(object sender, EventArgs e)
        {

        }

        private void lblAddress_Click(object sender, EventArgs e)
        {

        }

        private void lblSearch_Click(object sender, EventArgs e)
        {

        }

        #endregion

        #region TextBox Events

        private void txtCustomerID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFullname_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPhoneNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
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

        private void NavigateTo(Form form)
        {
            form.FormClosed += (_, _) => Show();
            form.Show();
            Hide();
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

        private void btnSearch_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        #endregion

        #region DataGridView Events

        private void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

            txtCustomerID.Text = row.Cells["dgvCustomerID"].Value?.ToString() ?? string.Empty;
            txtFullname.Text = row.Cells["dgvFullName"].Value?.ToString() ?? string.Empty;
            txtPhoneNo.Text = row.Cells["dgvPhoneNumber"].Value?.ToString() ?? string.Empty;
            txtEmail.Text = row.Cells["dgvEmail"].Value?.ToString() ?? string.Empty;
            txtAddress.Text = row.Cells["dgvAddress"].Value?.ToString() ?? string.Empty;
        }

        #endregion
        #region Designer Control Events

        private void lblTitle_Click(object sender, EventArgs e) { }
        private void lblSearchHint_Click(object sender, EventArgs e) { }

        #endregion


    }
}
