
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FixFlow
{
    public partial class CustomerForm : Form
    {
        private readonly CustomerRepository _repository = new();

        public CustomerForm()
        {
            InitializeComponent();
            ResponsiveLayout.ApplyShell(this, pnlSidebar, pnlCustomerTitle, btnExit,
                btnDashboard, btnCustomers, btnDevices, btnRepairJobs, btnPayments, btnHistory);
            ResponsiveLayout.StretchWidth(pnlCustomerInfo, txtSearch);
            ResponsiveLayout.PinRight(btnSearch, btnClear);
            ResponsiveLayout.FillGrid(dgvCustomers);

            ActionButtonIcons.Apply(btnSearch, ButtonIconType.Search);
            ActionButtonIcons.Apply(btnAdd, ButtonIconType.Add);
            ActionButtonIcons.Apply(btnUpdate, ButtonIconType.Update);
            ActionButtonIcons.Apply(btnDelete, ButtonIconType.Delete);
            ActionButtonIcons.Apply(btnClear, ButtonIconType.Clear);

            SidebarAnimator.Attach(
                btnDashboard, btnCustomers, btnDevices,
                btnRepairJobs, btnPayments, btnHistory, btnExit);

            Load += CustomerForm_Load;
        }

        private void CustomerForm_Load(object? sender, EventArgs e)
        {
            txtCustomerID.ReadOnly = true;
            LoadCustomers();
            ClearFields();
        }

        private void LoadCustomers()
        {
            try
            {
                dgvCustomers.Rows.Clear();

                foreach (Customer c in _repository.GetAll())
                {
                    dgvCustomers.Rows.Add(
                        c.CustomerID,
                        c.FullName,
                        c.Phone,
                        c.Email,
                        c.Address);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load customers:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private Customer GetCustomerFromFields()
        {
            string name = txtFullname.Text.Trim();
            string phone = txtPhoneNo.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Please enter the customer's full name.");

            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Please enter a phone number.");

            if (!string.IsNullOrWhiteSpace(email) &&
                !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Please enter a valid email address.");

            return new Customer(
                name,
                phone,
                string.IsNullOrWhiteSpace(email) ? null : email,
                string.IsNullOrWhiteSpace(address) ? null : address);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Customer customer = GetCustomerFromFields();

                int id = _repository.Add(customer);

                MessageBox.Show(
                    $"Customer successfully added!\nCustomer ID: {id}",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Add Customer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtCustomerID.Text, out int id))
                    throw new ArgumentException("Please select a customer first.");

                Customer customer = GetCustomerFromFields();
                customer.CustomerID = id;

                _repository.Update(customer);

                MessageBox.Show("Customer information updated successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Unable to Update Customer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtCustomerID.Text, out int id))
                    throw new ArgumentException("Please select a customer first.");

                DialogResult answer = MessageBox.Show(
                    "Are you sure you want to delete this customer?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (answer != DialogResult.Yes)
                    return;

                _repository.Delete(id);

                MessageBox.Show("Customer deleted successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Unable to Delete Customer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                dgvCustomers.Rows.Clear();

                foreach (Customer c in _repository.Search(txtSearch.Text))
                {
                    dgvCustomers.Rows.Add(
                        c.CustomerID,
                        c.FullName,
                        c.Phone,
                        c.Email,
                        c.Address);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Search Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadCustomers();
        }

        private void ClearFields()
        {
            txtCustomerID.Clear();
            txtFullname.Clear();
            txtPhoneNo.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtSearch.Clear();

            dgvCustomers.ClearSelection();
            txtFullname.Focus();
        }

        private void dgvCustomers_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

            txtCustomerID.Text = row.Cells["dgvCustomerID"].Value?.ToString() ?? "";
            txtFullname.Text = row.Cells["dgvFullName"].Value?.ToString() ?? "";
            txtPhoneNo.Text = row.Cells["dgvPhoneNumber"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["dgvEmail"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["dgvAddress"].Value?.ToString() ?? "";
        }

        private void NavigateTo(Form form)
        {
            form.FormClosed += (_, _) => Show();
            form.Show();
            Hide();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
            => NavigateTo(new DashboardForm());

        private void btnCustomers_Click(object sender, EventArgs e)
            => LoadCustomers();

        private void btnDevices_Click(object sender, EventArgs e)
            => NavigateTo(new DeviceForm());

        private void btnRepairJobs_Click(object sender, EventArgs e)
            => NavigateTo(new RepairJobForm());

        private void btnPayments_Click(object sender, EventArgs e)
            => NavigateTo(new PaymentForm());

        private void btnHistory_Click(object sender, EventArgs e)
            => NavigateTo(new RepairHistoryForm());

        private void btnExit_Click(object sender, EventArgs e)
            => Application.Exit();

        // Designer-only events
        private void pnlSidebar_Paint(object sender, PaintEventArgs e) { }
        private void pnlCustomerInfo_Paint(object sender, PaintEventArgs e) { }
        private void pnlCustomerTitle_Paint(object sender, PaintEventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void lblTitle_Click_1(object sender, EventArgs e) { }
        private void lblCustomerTL_Click(object sender, EventArgs e) { }
        private void lblDetails_Click(object sender, EventArgs e) { }
        private void lblCustomerID_Click(object sender, EventArgs e) { }
        private void lblFullname_Click(object sender, EventArgs e) { }
        private void lblPhone_Click(object sender, EventArgs e) { }
        private void lblEmail_Click(object sender, EventArgs e) { }
        private void lblAddress_Click(object sender, EventArgs e) { }
        private void lblSearch_Click(object sender, EventArgs e) { }
        private void lblSearchHint_Click(object sender, EventArgs e) { }
        private void txtCustomerID_TextChanged(object sender, EventArgs e) { }
        private void txtFullname_TextChanged(object sender, EventArgs e) { }
        private void txtPhoneNo_TextChanged(object sender, EventArgs e) { }
        private void txtEmail_TextChanged(object sender, EventArgs e) { }
        private void txtAddress_TextChanged(object sender, EventArgs e) { }
        private void txtSearch_TextChanged(object sender, EventArgs e) { }
    }
}
