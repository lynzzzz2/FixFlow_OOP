using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    partial class PaymentForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Label lblTitle = null!;
        private Label lblField0 = null!;
        private TextBox txtField0 = null!;
        private Label lblField1 = null!;
        private TextBox txtField1 = null!;
        private Label lblField2 = null!;
        private TextBox txtField2 = null!;
        private Label lblField3 = null!;
        private TextBox txtField3 = null!;
        private DataGridView dgvRecords = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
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
            lblTitle.Text = "Billing and Payments";
            lblTitle.Location = new Point(28, 22);
            lblTitle.AutoSize = true;
            lblField0 = new Label();
            lblField0.Name = "lblField0";
            lblField0.Text = "Payment ID";
            lblField0.Location = new Point(30, 90);
            lblField0.AutoSize = true;
            txtField0 = new TextBox();
            txtField0.Name = "txtField0";
            txtField0.Location = new Point(150, 86);
            txtField0.Size = new Size(250, 28);
            lblField1 = new Label();
            lblField1.Name = "lblField1";
            lblField1.Text = "Repair Job ID";
            lblField1.Location = new Point(30, 130);
            lblField1.AutoSize = true;
            txtField1 = new TextBox();
            txtField1.Name = "txtField1";
            txtField1.Location = new Point(150, 126);
            txtField1.Size = new Size(250, 28);
            lblField2 = new Label();
            lblField2.Name = "lblField2";
            lblField2.Text = "Amount";
            lblField2.Location = new Point(30, 170);
            lblField2.AutoSize = true;
            txtField2 = new TextBox();
            txtField2.Name = "txtField2";
            txtField2.Location = new Point(150, 166);
            txtField2.Size = new Size(250, 28);
            lblField3 = new Label();
            lblField3.Name = "lblField3";
            lblField3.Text = "Payment Method";
            lblField3.Location = new Point(30, 210);
            lblField3.AutoSize = true;
            txtField3 = new TextBox();
            txtField3.Name = "txtField3";
            txtField3.Location = new Point(150, 206);
            txtField3.Size = new Size(250, 28);
            dgvRecords = new DataGridView();
            dgvRecords.Name = "dgvRecords";
            dgvRecords.Location = new Point(30, 300);
            dgvRecords.Size = new Size(860, 270);
            dgvRecords.ReadOnly = true;
            dgvRecords.AllowUserToAddRows = false;
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.RowHeadersVisible = false;
            dgvRecords.Columns.Add("ID", "ID");
            dgvRecords.Columns.Add("Name", "Name");
            dgvRecords.Columns.Add("Details", "Details");
            dgvRecords.Columns.Add("Status", "Status");
            btnAdd = new Button();
            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Record Payment";
            btnAdd.Location = new Point(430, 86);
            btnAdd.Size = new Size(100, 34);
            btnUpdate = new Button();
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Update";
            btnUpdate.Location = new Point(570, 86);
            btnUpdate.Size = new Size(100, 34);
            btnDelete = new Button();
            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(670, 86);
            btnDelete.Size = new Size(100, 34);
            btnClear = new Button();
            btnClear.Name = "btnClear";
            btnClear.Text = "Clear";
            btnClear.Location = new Point(770, 86);
            btnClear.Size = new Size(100, 34);

            SuspendLayout();

            Text = "Billing / Payments | FixFlow";
            Name = "PaymentForm";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(950, 620);
            MinimumSize = new Size(800, 500);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 247, 250);

            Controls.Add(lblTitle);
            Controls.Add(lblField0);
            Controls.Add(txtField0);
            Controls.Add(lblField1);
            Controls.Add(txtField1);
            Controls.Add(lblField2);
            Controls.Add(txtField2);
            Controls.Add(lblField3);
            Controls.Add(txtField3);
            Controls.Add(dgvRecords);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
