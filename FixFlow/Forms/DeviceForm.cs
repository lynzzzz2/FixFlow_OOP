
using System;
using System.Linq;
using System.Windows.Forms;

namespace FixFlow
{
    public partial class DeviceForm : Form
    {
        private readonly DeviceRepository _devices = new();
        private readonly CustomerRepository _customers = new();

        public DeviceForm()
        {
            InitializeComponent();
            ResponsiveLayout.ApplyShell(this, pnlSidebar, pnlDeviceTitle, btnExit,
                btnDashboard, btnCustomers, btnDevices, btnRepairJobs, btnPayments, btnHistory);
            ResponsiveLayout.StretchWidth(pnlDeviceDetails, txtSearch, txtDeviceSummary);
            ResponsiveLayout.PinRight(btnSearch, btnClear);
            ResponsiveLayout.FillGrid(dgvDevices);

            ActionButtonIcons.Apply(btnAdd, ButtonIconType.Add);
            ActionButtonIcons.Apply(btnUpdate, ButtonIconType.Update);
            ActionButtonIcons.Apply(btnDelete, ButtonIconType.Delete);
            ActionButtonIcons.Apply(btnClear, ButtonIconType.Clear);
            ActionButtonIcons.Apply(btnSearch, ButtonIconType.Search);

            SidebarAnimator.Attach(
                btnDashboard, btnCustomers, btnDevices,
                btnRepairJobs, btnPayments, btnHistory, btnExit);

            Load += DeviceForm_Load;
        }

        private void DeviceForm_Load(object? sender, EventArgs e)
        {
            txtDeviceID.ReadOnly = true;

            cboDeviceType.Items.Clear();
            cboDeviceType.Items.AddRange(new object[] { "Laptop", "Desktop" });

            LoadCustomers();
            LoadDevices();
            ClearFields();
        }

        private void LoadCustomers()
        {
            try
            {
                cboCustomer.DataSource = null;
                cboCustomer.DisplayMember = "FullName";
                cboCustomer.ValueMember = "CustomerID";
                cboCustomer.DataSource = _customers.GetAll();

                if (cboCustomer.Items.Count == 0)
                    MessageBox.Show("Register a customer before adding a device.",
                        "No Customers", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load customers:\n" + ex.Message);
            }
        }

        private void LoadDevices(string? keyword = null)
        {
            try
            {
                dgvDevices.DataSource = _devices.GetTable(keyword);

                if (dgvDevices.Columns.Contains("DeviceID"))
                    dgvDevices.Columns["DeviceID"].HeaderText = "Device ID";

                if (dgvDevices.Columns.Contains("Owner"))
                    dgvDevices.Columns["Owner"].HeaderText = "Customer";

                if (dgvDevices.Columns.Contains("Type"))
                    dgvDevices.Columns["Type"].HeaderText = "Device Type";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load devices:\n" + ex.Message);
            }
        }

        private Device GetDeviceFromFields()
        {
            if (cboCustomer.SelectedValue == null ||
                !int.TryParse(cboCustomer.SelectedValue.ToString(), out int customerId))
                throw new ArgumentException("Please select a customer.");

            if (cboDeviceType.SelectedItem == null)
                throw new ArgumentException("Please select a device type.");

            string type = cboDeviceType.SelectedItem.ToString()!;
            string[] parts = txtBrandModel.Text.Split(
                new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2)
                throw new ArgumentException(
                    "Enter the brand and model separated by a space.\nExample: Dell Inspiron 15");

            return DeviceRepository.CreateDevice(
                type,
                customerId,
                parts[0],
                parts[1],
                null,
                txtCondition.Text.Trim());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Device device = GetDeviceFromFields();
                int id = _devices.Add(device);

                MessageBox.Show(
                    $"Device added successfully!\nDevice ID: {id}",
                    "Success", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadDevices();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unable to Add Device",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtDeviceID.Text, out int id))
                    throw new ArgumentException("Select a device first.");

                Device device = GetDeviceFromFields();
                device.DeviceID = id;

                _devices.Update(device);

                MessageBox.Show("Device updated successfully.",
                    "Success", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadDevices();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unable to Update Device",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtDeviceID.Text, out int id))
                    throw new ArgumentException("Select a device first.");

                if (MessageBox.Show(
                    "Are you sure you want to delete this device?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                _devices.Delete(id);

                MessageBox.Show("Device deleted successfully.",
                    "Success", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadDevices();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unable to Delete Device",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadDevices(txtSearch.Text);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadDevices();
        }

        private void ClearFields()
        {
            txtDeviceID.Clear();
            txtBrandModel.Clear();
            txtDeviceSummary.Clear();
            txtCondition.Clear();
            txtSearch.Clear();

            if (cboCustomer.Items.Count > 0)
                cboCustomer.SelectedIndex = 0;

            cboDeviceType.SelectedIndex = -1;
            dgvDevices.ClearSelection();
        }

        private void dgvDevices_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvDevices.Rows[e.RowIndex];

            if (!int.TryParse(row.Cells["DeviceID"].Value?.ToString(),
                out int id))
                return;

            Device? device = _devices.GetById(id);

            if (device == null)
                return;

            txtDeviceID.Text = device.DeviceID.ToString();
            txtBrandModel.Text = device.Brand + " " + device.Model;
            txtCondition.Text = device.ConditionNote ?? "";
            txtDeviceSummary.Text = device.GetDeviceSummary();

            cboCustomer.SelectedValue = device.CustomerID;
            cboDeviceType.SelectedItem = device.GetDeviceType();
        }

        private void cboDeviceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDeviceType.SelectedItem != null)
            {
                string type = cboDeviceType.SelectedItem.ToString()!;
                lblDeviceSummary.Text = type + " Information";
            }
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
            => NavigateTo(new CustomerForm());

        private void btnDevices_Click(object sender, EventArgs e)
            => LoadDevices();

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
        private void pnlDeviceDetails_Paint(object sender, PaintEventArgs e) { }
        private void pnlDeviceTitle_Paint(object sender, PaintEventArgs e) { }
        private void lblFixFlow_Click(object sender, EventArgs e) { }
        private void lblDeviceID_Click(object sender, EventArgs e) { }
        private void lblCustomer_Click(object sender, EventArgs e) { }
        private void lblDeviceSummary_Click(object sender, EventArgs e) { }
        private void lblDeviceType_Click(object sender, EventArgs e) { }
        private void lblBrandModel_Click(object sender, EventArgs e) { }
        private void lblDeviceTL_Click(object sender, EventArgs e) { }
        private void lblConditionHint_Click(object sender, EventArgs e) { }
        private void lblSearchHint_Click(object sender, EventArgs e) { }
        private void lblSearch_Click(object sender, EventArgs e) { }
        private void lblDeviceDetails_Click(object sender, EventArgs e) { }
        private void txtDeviceID_TextChanged(object sender, EventArgs e) { }
        private void txtBrandModel_TextChanged(object sender, EventArgs e) { }
        private void txtDeviceSummary_TextChanged(object sender, EventArgs e) { }
        private void txtCondition_TextChanged(object sender, EventArgs e) { }
        private void txtSearch_TextChanged(object sender, EventArgs e) { }
        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}
