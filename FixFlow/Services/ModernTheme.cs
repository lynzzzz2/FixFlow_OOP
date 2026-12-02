using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace FixFlow
{
    /// <summary>
    /// RUNTIME-ONLY extras for the modern look.
    ///
    /// The layout, colours and fonts now live in each form's *.Designer.cs file, so the Visual
    /// Studio designer shows exactly what you see when you run the app. This class only adds
    /// the things the designer cannot store:
    ///   - icons drawn in code (sidebar + action buttons)
    ///   - sidebar hover / pressed colours
    ///   - grid behaviour (colour-coded Status/Balance text, column weights, smooth scrolling)
    ///   - "press Enter in the search box = click Search"
    ///
    /// Each form calls ModernTheme.Finish(this) once at the end of its constructor.
    /// It never touches the database, validation, calculations or navigation logic.
    /// </summary>
    internal static class ModernTheme
    {
        private static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);
        private static readonly Color SidebarHot = Color.FromArgb(30, 41, 59);
        private static readonly Color SidebarText = Color.FromArgb(203, 213, 225);
        private static readonly Color SidebarMute = Color.FromArgb(148, 163, 184);
        private static readonly Color Accent = Color.FromArgb(37, 99, 235);
        private static readonly Color Line = Color.FromArgb(226, 232, 240);
        private static readonly Color InkText = Color.FromArgb(15, 23, 42);
        private static readonly Color LabelText = Color.FromArgb(51, 65, 85);
        private static readonly Color MutedText = Color.FromArgb(100, 116, 139);
        private static readonly Color Danger = Color.FromArgb(220, 38, 38);
        private static readonly Color Success = Color.FromArgb(22, 163, 74);
        private static readonly Color Warning = Color.FromArgb(217, 119, 6);

        private static readonly Dictionary<string, Font> FontCache = new Dictionary<string, Font>();

        private static Font Semi(float size)
        {
            string key = "Segoe UI Semibold|" + size;
            Font f;
            if (!FontCache.TryGetValue(key, out f))
            {
                f = new Font("Segoe UI Semibold", size, FontStyle.Regular, GraphicsUnit.Point);
                FontCache[key] = f;
            }
            return f;
        }

        // ------------------------------------------------------------------
        // Entry point - call at the end of each form constructor
        // ------------------------------------------------------------------
        public static void Finish(Form form)
        {
            form.SuspendLayout();

            string navName;
            if (form is DashboardForm) navName = "btnDashboard";
            else if (form is CustomerForm) navName = "btnCustomers";
            else if (form is DeviceForm) navName = "btnDevices";
            else if (form is RepairJobForm) navName = "btnRepairJobs";
            else if (form is PaymentForm) navName = "btnPayments";
            else navName = "btnHistory";

            // Sidebar: icons + hover colours
            string[] names = { "btnDashboard", "btnCustomers", "btnDevices", "btnRepairJobs", "btnPayments", "btnHistory" };
            for (int i = 0; i < names.Length; i++)
                StyleNav(Get<Button>(form, names[i]), i, names[i] == navName, false);
            StyleNav(Get<Button>(form, "btnExit"), 6, false, true);

            if (form is DashboardForm)
            {
                StyleGrid(Get<DataGridView>(form, "dataGridView1"));
            }
            else if (form is CustomerForm)
            {
                Icon(form, "btnSearch", ButtonIconType.Search);
                Icon(form, "btnAdd", ButtonIconType.Add);
                Icon(form, "btnUpdate", ButtonIconType.Update);
                Icon(form, "btnDelete", ButtonIconType.Delete);
                Icon(form, "btnClear", ButtonIconType.Clear);
                EnterToClick(Get<TextBox>(form, "txtSearch"), Get<Button>(form, "btnSearch"));
                StyleGrid(Get<DataGridView>(form, "dgvCustomers"));
                form.ActiveControl = Get<TextBox>(form, "txtFullname");
            }
            else if (form is DeviceForm)
            {
                Icon(form, "btnAdd", ButtonIconType.Add);
                Icon(form, "btnUpdate", ButtonIconType.Update);
                Icon(form, "btnDelete", ButtonIconType.Delete);
                Icon(form, "btnClear", ButtonIconType.Clear);
                Icon(form, "btnSearch", ButtonIconType.Search);
                EnterToClick(Get<TextBox>(form, "txtSearch"), Get<Button>(form, "btnSearch"));
                StyleGrid(Get<DataGridView>(form, "dgvDevices"));
                form.ActiveControl = Get<ComboBox>(form, "cboCustomer");
            }
            else if (form is RepairJobForm)
            {
                Icon(form, "btnUpdate", ButtonIconType.Update);
                Icon(form, "btnClear", ButtonIconType.Clear);
                Icon(form, "btnSaveDetails", ButtonIconType.SaveDetails);
                Icon(form, "btnCreate", ButtonIconType.Create);
                Icon(form, "btnUpdateStatus", ButtonIconType.Update);
                StyleGrid(Get<DataGridView>(form, "dgvRepairJobs"));
                form.ActiveControl = Get<ComboBox>(form, "cboDevice");
            }
            else if (form is PaymentForm)
            {
                Icon(form, "btnAdd", ButtonIconType.RecordPayment);
                Icon(form, "btnClear", ButtonIconType.Clear);
                Icon(form, "btnSaveCost", ButtonIconType.SaveCost);
                Icon(form, "btnRelease", ButtonIconType.Release);
                StyleGrid(Get<DataGridView>(form, "dgvPayments"));

                // colour the payment status as it changes
                TextBox payStatus = Get<TextBox>(form, "txtPaymentStatus");
                payStatus.TextChanged += (s, e) => payStatus.ForeColor = StatusColor(payStatus.Text);
                payStatus.ForeColor = StatusColor(payStatus.Text);
                form.ActiveControl = Get<ComboBox>(form, "cboRepairJob");
            }
            else
            {
                Icon(form, "btnSearch", ButtonIconType.Search);
                Icon(form, "btnClear", ButtonIconType.Clear);
                Icon(form, "btnReset", ButtonIconType.Reset);
                Icon(form, "btnViewReceipt", ButtonIconType.ViewReceipt);
                EnterToClick(Get<TextBox>(form, "txtSearch"), Get<Button>(form, "btnSearch"));
                StyleGrid(Get<DataGridView>(form, "dgvRepairHistory"));
                form.ActiveControl = Get<TextBox>(form, "txtSearch");
            }

            form.ResumeLayout(true);
        }

        private static T Get<T>(Control root, string name) where T : Control
        {
            Control[] found = root.Controls.Find(name, true);
            if (found.Length == 0 || !(found[0] is T))
                throw new InvalidOperationException("ModernTheme: control '" + name + "' was not found on " + root.Name + ".");
            return (T)found[0];
        }

        // ------------------------------------------------------------------
        // Sidebar buttons
        // ------------------------------------------------------------------
        private static void StyleNav(Button b, int iconKind, bool active, bool isExit)
        {
            Color idleBack = active ? Accent : SidebarBg;
            Color idleFore = active ? Color.White : (isExit ? Color.FromArgb(252, 165, 165) : SidebarText);
            Color hotBack = active ? Accent : (isExit ? Color.FromArgb(127, 29, 29) : SidebarHot);
            Color hotFore = Color.White;
            Color idleIconColor = active ? Color.White : (isExit ? Color.FromArgb(252, 165, 165) : SidebarMute);

            Bitmap idleIcon = NavIcon(iconKind, idleIconColor);
            Bitmap hotIcon = NavIcon(iconKind, Color.White);

            b.ImageAlign = ContentAlignment.MiddleLeft;
            b.TextImageRelation = TextImageRelation.ImageBeforeText;

            Action<bool> paint = hover =>
            {
                b.BackColor = hover ? hotBack : idleBack;
                b.ForeColor = hover ? hotFore : idleFore;
                b.Image = (hover || active) ? (active ? idleIcon : hotIcon) : idleIcon;
            };

            // These run AFTER the existing SidebarAnimator handlers, so the new colours win.
            b.MouseEnter += (s, e) => paint(true);
            b.MouseLeave += (s, e) => paint(false);
            b.MouseDown += (s, e) => paint(true);
            b.MouseUp += (s, e) =>
            {
                // A sidebar click can close and dispose this form before MouseUp fires.
                if (b.IsDisposed)
                    return;

                paint(b.ClientRectangle.Contains(b.PointToClient(Cursor.Position)));
            };
            paint(false);
        }

        private static Bitmap NavIcon(int kind, Color color)
        {
            var bmp = new Bitmap(30, 20);
            using (Graphics g = Graphics.FromImage(bmp))
            using (var pen = new Pen(color, 1.7f))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                switch (kind)
                {
                    case 0: // dashboard - 4 tiles
                        g.DrawRectangle(pen, 2, 2, 6, 6);
                        g.DrawRectangle(pen, 11, 2, 6, 6);
                        g.DrawRectangle(pen, 2, 11, 6, 6);
                        g.DrawRectangle(pen, 11, 11, 6, 6);
                        break;
                    case 1: // customers - person
                        g.DrawEllipse(pen, 6, 2, 7, 7);
                        g.DrawArc(pen, 2, 11, 15, 14, 200f, 140f);
                        break;
                    case 2: // devices - laptop
                        g.DrawRectangle(pen, 3, 4, 13, 9);
                        g.DrawLine(pen, 1, 16, 18, 16);
                        break;
                    case 3: // repair jobs - checklist
                        g.DrawRectangle(pen, 3, 3, 13, 15);
                        g.DrawLine(pen, 6, 8, 13, 8);
                        g.DrawLine(pen, 6, 11, 13, 11);
                        g.DrawLine(pen, 6, 14, 10, 14);
                        break;
                    case 4: // payments - card
                        g.DrawRectangle(pen, 1, 4, 17, 12);
                        g.DrawLine(pen, 1, 8, 18, 8);
                        g.DrawLine(pen, 4, 13, 8, 13);
                        break;
                    case 5: // history - clock
                        g.DrawEllipse(pen, 2, 2, 15, 15);
                        g.DrawLine(pen, 9, 5, 9, 10);
                        g.DrawLine(pen, 9, 10, 12, 12);
                        break;
                    default: // exit - arrow out of door
                        g.DrawLines(pen, new[] { new Point(8, 3), new Point(3, 3), new Point(3, 17), new Point(8, 17) });
                        g.DrawLine(pen, 8, 10, 17, 10);
                        g.DrawLines(pen, new[] { new Point(13, 6), new Point(17, 10), new Point(13, 14) });
                        break;
                }
            }
            return bmp;
        }

        // ------------------------------------------------------------------
        // Action button icons (Add, Update, Delete ...)
        // ------------------------------------------------------------------
        private static void Icon(Form form, string buttonName, ButtonIconType type)
        {
            Button b = Get<Button>(form, buttonName);
            ActionButtonIcons.Apply(b, type);
            if (b.Image != null) b.Image = Tint(b.Image, b.ForeColor);

            // ActionButtonIcons.Apply changes the alignment; put back the modern button layout.
            b.ImageAlign = ContentAlignment.MiddleCenter;
            b.TextAlign = ContentAlignment.MiddleCenter;
            b.TextImageRelation = TextImageRelation.ImageBeforeText;
            b.Padding = new Padding(12, 4, 12, 4);
        }

        /// <summary>Re-colours a small icon (keeps its shape) and adds a little gap on the right.</summary>
        private static Bitmap Tint(Image src, Color color)
        {
            var result = new Bitmap(src.Width + 6, src.Height);
            using (var source = new Bitmap(src))
            {
                for (int x = 0; x < source.Width; x++)
                    for (int y = 0; y < source.Height; y++)
                    {
                        Color p = source.GetPixel(x, y);
                        if (p.A > 0) result.SetPixel(x, y, Color.FromArgb(p.A, color));
                    }
            }
            return result;
        }

        private static void EnterToClick(TextBox box, Button button)
        {
            box.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                button.PerformClick();
            };
        }

        // ------------------------------------------------------------------
        // Grids (look is set in the designer; this adds the behaviour)
        // ------------------------------------------------------------------
        private static void StyleGrid(DataGridView g)
        {
            // Smooth scrolling (DoubleBuffered is protected, so use reflection).
            PropertyInfo pi = typeof(DataGridView).GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (pi != null) pi.SetValue(g, true, null);

            TuneColumns(g);
            g.DataBindingComplete += (s, e) => TuneColumns(g);

            // Colour-coded status / balance text.
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
                string col = g.Columns[e.ColumnIndex].Name;
                if (col == "Status" || col == "PaymentStatus")
                {
                    e.CellStyle.ForeColor = StatusColor(Convert.ToString(e.Value) ?? "");
                    e.CellStyle.Font = Semi(10f);
                }
                else if (col == "Balance")
                {
                    try
                    {
                        bool owes = Convert.ToDecimal(e.Value) > 0m;
                        e.CellStyle.ForeColor = owes ? Danger : MutedText;
                        if (owes) e.CellStyle.Font = Semi(10f);
                    }
                    catch (Exception) { }
                }
            };
        }

        private static Color StatusColor(string status)
        {
            switch (status.Trim())
            {
                case "Released":
                case "Paid":
                    return Success;
                case "Completed":
                case "Partial":
                case "Partially Paid":
                case "Waiting for Parts":
                    return Warning;
                case "Unpaid":
                    return Danger;
                case "In Progress":
                case "Diagnosing":
                    return Accent;
                default:
                    return MutedText;
            }
        }

        private static void TuneColumns(DataGridView g)
        {
            foreach (DataGridViewColumn c in g.Columns)
            {
                string key = c.Name;
                if (c.HeaderText == c.Name)
                {
                    if (key == "RepairID") c.HeaderText = "Job #";
                    else if (key == "DateReceived") c.HeaderText = "Date Received";
                    else if (key == "TotalCost") c.HeaderText = "Total Cost";
                    else if (key == "PaymentStatus") c.HeaderText = "Payment";
                }

                string h = (c.HeaderText ?? "").ToLowerInvariant();
                string n = key.ToLowerInvariant();
                bool isMoney = n == "totalcost" || n == "paid" || n == "balance" || h.Contains("amount");
                bool isId = !isMoney && (h == "id" || h.EndsWith(" id") || h.EndsWith("#") || n.EndsWith("id"));

                c.MinimumWidth = 55;
                if (isId) c.FillWeight = 45f;
                else if (isMoney) c.FillWeight = 75f;
                else if (h.Contains("problem") || h.Contains("address") || h.Contains("condition") || h.Contains("email")) c.FillWeight = 150f;
                else if (h.Contains("date") || h.Contains("status") || h.Contains("payment") || h.Contains("method") || h.Contains("type")) c.FillWeight = 85f;
                else c.FillWeight = 110f;

                if (isMoney)
                {
                    c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    if (string.IsNullOrEmpty(c.DefaultCellStyle.Format) && c.ValueType != typeof(string) && c.ValueType != null)
                        c.DefaultCellStyle.Format = "C2";
                }
            }
        }
    }
}
