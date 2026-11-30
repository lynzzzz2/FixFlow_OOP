using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    /// <summary>
    /// Shared helpers that make each form scale with Windows display scaling (DPI)
    /// and resize nicely when the window is maximized.
    /// </summary>
    internal static class ResponsiveLayout
    {
        private const AnchorStyles TL  = AnchorStyles.Top | AnchorStyles.Left;
        private const AnchorStyles TLR = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        private const AnchorStyles TR  = AnchorStyles.Top | AnchorStyles.Right;
        private const AnchorStyles ALL = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        /// <summary>Call right after InitializeComponent().</summary>
        public static void ApplyShell(Form form, Panel sidebar, Panel titleBar, Button exitButton, params Button[] navButtons)
        {
            // DPI scaling: stops labels/text boxes overlapping on 125% / 150% screens
            form.AutoScaleDimensions = new SizeF(96F, 96F);
            form.AutoScaleMode = AutoScaleMode.Dpi;

            // Sidebar: left, full height. Title: across the top, right of the sidebar.
            sidebar.Dock = DockStyle.Left;
            titleBar.Dock = DockStyle.Top;

            foreach (var b in navButtons) b.Anchor = TL;
            // Exit button: docked to the bottom of the sidebar so it can never go off-screen
            sidebar.Padding = new Padding(14, 0, 20, 24);
            exitButton.Dock = DockStyle.Bottom;
            // Docking order: sidebar first, then title bar
            titleBar.SendToBack();
            sidebar.SendToBack();
        }

        /// <summary>Stretch with the window (left + right edges).</summary>
        public static void StretchWidth(params Control[] controls)
        {
            foreach (var c in controls) c.Anchor = TLR;
        }

        /// <summary>Stick to the top-right corner.</summary>
        public static void PinRight(params Control[] controls)
        {
            foreach (var c in controls) c.Anchor = TR;
        }

        /// <summary>Stay at the top-left (default behaviour, set explicitly).</summary>
        public static void PinLeft(params Control[] controls)
        {
            foreach (var c in controls) c.Anchor = TL;
        }

        /// <summary>Grid grows in every direction and columns share the width.</summary>
        public static void FillGrid(DataGridView grid)
        {
            grid.Anchor = ALL;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
