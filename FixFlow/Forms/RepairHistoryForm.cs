using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    public class RepairHistoryForm : Form
    {
        public RepairHistoryForm()
        {
            Name = "RepairHistoryForm";
            Text = "RepairHistory Form - FixFlow";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1000, 650);
            BackColor = Color.FromArgb(243, 245, 247);
            Font = new Font("Segoe UI", 10F);

            var title = new Label
            {
                Name = "lblPageTitle",
                Text = "RepairHistory Form",
                AutoSize = true,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                Location = new Point(24, 24)
            };
            Controls.Add(title);

            var placeholder = new Label
            {
                Name = "lblStarterNote",
                Text = "Repair history screen — search, status filter, and receipt will be added later.",
                AutoSize = false,
                Size = new Size(850, 60),
                Location = new Point(26, 80),
                ForeColor = Color.DimGray
            };
            Controls.Add(placeholder);
        }
    }
}
