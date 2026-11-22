 using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class RepairHistoryForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Label lblTitle = null!;
        private Label lblSearch = null!;
        private TextBox txtSearch = null!;
        private DataGridView dgvRecords = null!;
        private Button btnSearch = null!;
        private Button btnClear = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Repair History";
            lblTitle.Location = new Point(28, 22);
            lblTitle.AutoSize = true;
            lblSearch = new Label();
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Search Customer / Job";
            lblSearch.Location = new Point(30, 90);
            lblSearch.AutoSize = true;
            txtSearch = new TextBox();
            txtSearch.Name = "txtSearch";
            txtSearch.Location = new Point(220, 86);
            txtSearch.Size = new Size(300, 28);
            dgvRecords = new DataGridView();
            dgvRecords.Name = "dgvRecords";
            dgvRecords.Location = new Point(30, 145);
            dgvRecords.Size = new Size(920, 430);
            dgvRecords.ReadOnly = true;
            dgvRecords.AllowUserToAddRows = false;
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.RowHeadersVisible = false;
            dgvRecords.Columns.Add("ID", "ID");
            dgvRecords.Columns.Add("Name", "Name");
            dgvRecords.Columns.Add("Details", "Details");
            dgvRecords.Columns.Add("Status", "Status");
            btnSearch = new Button();
            btnSearch.Name = "btnSearch";
            btnSearch.Text = "Search";
            btnSearch.Location = new Point(550, 86);
            btnSearch.Size = new Size(100, 34);
            btnClear = new Button();
            btnClear.Name = "btnClear";
            btnClear.Text = "Clear";
            btnClear.Location = new Point(650, 86);
            btnClear.Size = new Size(100, 34);

            SuspendLayout();

            Text = "Repair History | FixFlow";
            Name = "RepairHistoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1000, 650);
            MinimumSize = new Size(800, 500);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 247, 250);

            Controls.Add(lblTitle);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvRecords);
            Controls.Add(btnSearch);
            Controls.Add(btnClear);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
