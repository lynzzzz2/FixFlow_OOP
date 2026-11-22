using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    public class CustomerForm : Form
    {
        public CustomerForm()
        {
            Name = "CustomerForm";
            Text = "Customer Form - FixFlow";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1000, 650);
            BackColor = Color.FromArgb(243, 245, 247);
            Font = new Font("Segoe UI", 10F);

            var title = new Label
            {
                Name = "lblPageTitle",
                Text = "Customer Form",
                AutoSize = true,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                Location = new Point(24, 24)
            };
            Controls.Add(title);

            var placeholder = new Label
            {
                Name = "lblStarterNote",
                Text = "Customer management screen — controls and CRUD will be added in the next stages.",
                AutoSize = false,
                Size = new Size(850, 60),
                Location = new Point(26, 80),
                ForeColor = Color.DimGray
            };
            Controls.Add(placeholder);
        }
    }
}
