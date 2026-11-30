using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace FixFlow
{
    public partial class RepairJobForm : Form
    {
        private readonly RepairRepository _repairs = new();
        private readonly DeviceRepository _devices = new();
        private List<Device> _allDevices = new();
        private bool _loading;

        public RepairJobForm()
        {
            InitializeComponent();
            ResponsiveLayout.ApplyShell(this, pnlSidebar, pnlRepairJobTitle, btnExit,
                btnDashboard, btnCustomers, btnDevices, btnRepairJobs, btnPayments, btnHistory);
            ResponsiveLayout.StretchWidth(pnlRepairJobDetails, txtDiagnosis, txtRepairNotes);
            ResponsiveLayout.PinRight(btnClear);
            ResponsiveLayout.FillGrid(dgvRepairJobs);
            ActionButtonIcons.Apply(btnUpdate, ButtonIconType.Update);
            ActionButtonIcons.Apply(btnClear, ButtonIconType.Clear);
            ActionButtonIcons.Apply(btnSaveDetails, ButtonIconType.SaveDetails);
            ActionButtonIcons.Apply(btnCreate, ButtonIconType.Create);
            ActionButtonIcons.Apply(btnUpdateStatus, ButtonIconType.Update);
            SidebarAnimator.Attach(btnDashboard, btnCustomers, btnDevices,
                btnRepairJobs, btnPayments, btnHistory, btnExit);
            Load += RepairJobForm_Load;
            dgvRepairJobs.SelectionChanged += dgvRepairJobs_SelectionChanged;
        }

        private void RepairJobForm_Load(object? sender, EventArgs e)
        {
            try
            {
                _loading = true;
                cboDeviceType.Items.Clear();
                cboDeviceType.Items.AddRange(new object[] { "All", "Laptop", "Desktop" });
                cboDeviceType.SelectedIndex = 0;
                cboAssignedTechnician.DataSource = _repairs.GetTechnicians();
                cboAssignedTechnician.DisplayMember = "FullName";
                cboAssignedTechnician.ValueMember = "TechnicianID";
                _allDevices = _devices.GetAll();
                FillDeviceChoices();
                dtpDateReceived.MaxDate = DateTime.Today;
                dtpDateReceived.Value = DateTime.Today;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load repair job form.\n\n" + ex.Message);
            }
            finally { _loading = false; }
            LoadJobs();
        }

        private void FillDeviceChoices()
        {
            string type = cboDeviceType.SelectedItem?.ToString() ?? "All";
            var list = _allDevices.Where(d => type == "All" || d.GetDeviceType() == type)
                .Select(d => new DeviceChoice(d.DeviceID,
                    $"{d.GetDeviceType()} - {d.Brand} {d.Model} (Customer #{d.CustomerID})"))
                .ToList();
            cboDevice.DataSource = null;
            cboDevice.DataSource = list;
            cboDevice.DisplayMember = nameof(DeviceChoice.Display);
            cboDevice.ValueMember = nameof(DeviceChoice.Id);
        }

        private void LoadJobs()
        {
            try
            {
                dgvRepairJobs.DataSource = null;
                dgvRepairJobs.Columns.Clear();
                dgvRepairJobs.AutoGenerateColumns = true;
                dgvRepairJobs.DataSource = _repairs.SearchHistory();
                string[] visible = { "RepairID", "Customer", "Device", "Technician", "DateReceived", "Status" };
                foreach (DataGridViewColumn column in dgvRepairJobs.Columns)
                    column.Visible = visible.Contains(column.Name);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load repair jobs.\n\n" + ex.Message);
            }
        }

        private int SelectedRepairId => int.TryParse(txtRepairID.Text, out int id) ? id : 0;

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboDevice.SelectedItem is not DeviceChoice device)
                    throw new InvalidOperationException("Please select a device.");
                if (cboAssignedTechnician.SelectedItem is not Technician technician)
                    throw new InvalidOperationException("Please select a technician.");

                var job = new RepairJob(device.Id, technician.TechnicianID,
                    dtpDateReceived.Value, txtReportedProblem.Text);
                int id = _repairs.CreateJob(job);
                MessageBox.Show($"Repair job #{id} created successfully.", "Success");
                ClearFields();
                LoadJobs();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to Create Job"); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedRepairId <= 0) throw new InvalidOperationException("Select a repair job first.");
                if (cboDevice.SelectedItem is not DeviceChoice device ||
                    cboAssignedTechnician.SelectedItem is not Technician technician)
                    throw new InvalidOperationException("Select a device and technician.");

                var job = new RepairJob(device.Id, technician.TechnicianID,
                    dtpDateReceived.Value, txtReportedProblem.Text) { RepairID = SelectedRepairId };
                _repairs.UpdateJob(job);
                MessageBox.Show("Repair job updated successfully.", "Success");
                LoadJobs();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to Update Job"); }
        }

        private void btnSaveDetails_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedRepairId <= 0) throw new InvalidOperationException("Select a repair job first.");
                var details = _repairs.GetDetails(SelectedRepairId)
                    ?? throw new InvalidOperationException("Repair details could not be found.");
                details.Diagnosis = txtDiagnosis.Text.Trim();
                details.RepairNotes = txtRepairNotes.Text.Trim();
                _repairs.UpdateDetails(details);
                MessageBox.Show("Diagnosis and repair notes saved successfully.", "Success");
                LoadJobs();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to Save Details"); }
        }

        private void dgvRepairJobs_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading || dgvRepairJobs.CurrentRow == null) return;
            try
            {
                int id = Convert.ToInt32(dgvRepairJobs.CurrentRow.Cells["RepairID"].Value);
                var job = _repairs.GetById(id);
                if (job == null) return;
                _loading = true;
                txtRepairID.Text = job.RepairID.ToString();
                txtReportedProblem.Text = job.ProblemDescription;
                dtpDateReceived.Value = job.DateReceived < dtpDateReceived.MinDate
                    ? dtpDateReceived.MinDate : job.DateReceived;
                cboAssignedTechnician.SelectedValue = job.TechnicianID;
                var device = _allDevices.FirstOrDefault(d => d.DeviceID == job.DeviceID);
                if (device != null)
                {
                    cboDeviceType.SelectedItem = device.GetDeviceType();
                    FillDeviceChoices();
                    cboDevice.SelectedValue = device.DeviceID;
                }
                var details = _repairs.GetDetails(id);
                txtDiagnosis.Text = details?.Diagnosis ?? "";
                txtRepairNotes.Text = details?.RepairNotes ?? "";
                LoadStatusChoices(job.Status);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { _loading = false; }
        }

        private void ClearFields()
        {
            _loading = true;
            txtRepairID.Clear();
            txtReportedProblem.Clear();
            txtDiagnosis.Clear();
            txtRepairNotes.Clear();
            cboRepairStatus.Items.Clear();
            cboRepairStatus.SelectedIndex = -1;
            dtpDateReceived.Value = DateTime.Today;
            if (cboDeviceType.Items.Count > 0) cboDeviceType.SelectedIndex = 0;
            if (cboDevice.Items.Count > 0) cboDevice.SelectedIndex = 0;
            if (cboAssignedTechnician.Items.Count > 0) cboAssignedTechnician.SelectedIndex = 0;
            dgvRepairJobs.ClearSelection();
            _loading = false;
        }

        // Shows the current status plus the statuses this job is allowed to move to.
        private void LoadStatusChoices(string currentStatus)
        {
            cboRepairStatus.Items.Clear();
            foreach (string status in RepairStatusService.GetSelectableStatuses(currentStatus))
                cboRepairStatus.Items.Add(status);
            cboRepairStatus.SelectedItem = currentStatus;
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedRepairId <= 0)
                    throw new InvalidOperationException("Select a repair job first.");
                if (cboRepairStatus.SelectedItem is not string newStatus)
                    throw new InvalidOperationException("Select a repair status.");

                var job = _repairs.GetById(SelectedRepairId)
                    ?? throw new InvalidOperationException("That repair job no longer exists.");

                if (job.Status == newStatus)
                {
                    string hint = job.Status == "Completed"
                        ? "\nOpen the Payments page to release it once it is fully paid."
                        : "";
                    throw new InvalidOperationException($"This job is already '{newStatus}'.{hint}");
                }

                _repairs.UpdateStatus(job.RepairID, newStatus);
                MessageBox.Show($"Repair job #{job.RepairID} is now '{newStatus}'.", "Status Updated");

                LoadJobs();
                SelectJobRow(job.RepairID);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to Update Status"); }
        }

        // Re-selects a job in the grid (used after the grid is reloaded).
        private void SelectJobRow(int repairId)
        {
            foreach (DataGridViewRow row in dgvRepairJobs.Rows)
            {
                if (Convert.ToInt32(row.Cells["RepairID"].Value) != repairId) continue;
                dgvRepairJobs.CurrentCell = row.Cells["RepairID"];
                row.Selected = true;
                return;
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();
        private void cboDeviceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loading && _allDevices.Count > 0) FillDeviceChoices();
        }

        private void btnDashboard_Click(object sender, EventArgs e) => NavigateTo(new DashboardForm());
        private void btnCustomers_Click(object sender, EventArgs e) => NavigateTo(new CustomerForm());
        private void btnDevices_Click(object sender, EventArgs e) => NavigateTo(new DeviceForm());
        private void btnRepairJobs_Click(object sender, EventArgs e) => LoadJobs();
        private void btnPayments_Click(object sender, EventArgs e) => NavigateTo(new PaymentForm());
        private void btnHistory_Click(object sender, EventArgs e) => NavigateTo(new RepairHistoryForm());
        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();

        private void NavigateTo(Form form)
        {
            form.FormClosed += (_, _) => { Show(); LoadJobs(); };
            form.Show();
            Hide();
        }

        private sealed class DeviceChoice
        {
            public int Id { get; }
            public string Display { get; }
            public DeviceChoice(int id, string display) { Id = id; Display = display; }
        }

        private void lblReportedProblem_Click(object sender, EventArgs e) { }
        private void pnlSidebar_Paint(object sender, PaintEventArgs e) { }
        private void lblRepairID_Click(object sender, EventArgs e) { }
        private void txtRepairID_TextChanged(object sender, EventArgs e) { }
        private void lblDevice_Click(object sender, EventArgs e) { }
        private void txtReportedProblem_TextChanged(object sender, EventArgs e) { }
        private void lblRepairStatus_Click(object sender, EventArgs e) { }
        private void dgvRepairJobs_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblFixFlow_Click(object sender, EventArgs e) { }
        private void pnlRepairJobTitle_Paint(object sender, PaintEventArgs e) { }
        private void lblRepairJobTL_Click(object sender, EventArgs e) { }
        private void lblAssignedTechnician_Click(object sender, EventArgs e) { }
        private void lblDateReceived_Click(object sender, EventArgs e) { }
        private void lblRepairNotes_Click(object sender, EventArgs e) { }
        private void txtRepairNotes_TextChanged(object sender, EventArgs e) { }
        private void lblDiagnosis_Click(object sender, EventArgs e) { }
        private void txtDiagnosis_TextChanged(object sender, EventArgs e) { }
        private void cboAssignedTechnician_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cboDevice_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dtpDateReceived_ValueChanged(object sender, EventArgs e) { }
        private void pnlRepairJobDetails_Paint(object sender, PaintEventArgs e) { }
    }
}
