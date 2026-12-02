using System.Drawing;
using System.Windows.Forms;

namespace FixFlow
{
    internal static class SidebarAnimator
    {
        private static readonly Color NormalColor = Color.FromArgb(0, 0, 64);
        private static readonly Color HoverColor = Color.FromArgb(24, 24, 96);
        private static readonly Color PressedColor = Color.FromArgb(40, 40, 112);

        public static void Attach(params Button[] buttons)
        {
            foreach (Button button in buttons)
            {
                button.MouseEnter += (_, _) =>
                {
                    button.BackColor = HoverColor;
                    button.Cursor = Cursors.Hand;
                };

                button.MouseLeave += (_, _) =>
                {
                    button.BackColor = NormalColor;

                    if (button.Tag is Point originalLocation)
                    {
                        button.Location = originalLocation;
                        button.Tag = null;
                    }
                };

                button.MouseDown += (_, _) =>
                {
                    button.BackColor = PressedColor;
                    button.Tag = button.Location;
                    button.Left += 2;
                };

                button.MouseUp += (_, _) =>
                {
                    // A sidebar click can close and dispose this form before MouseUp fires.
                    if (button.IsDisposed)
                        return;

                    if (button.Tag is Point originalLocation)
                    {
                        button.Location = originalLocation;
                        button.Tag = null;
                    }

                    button.BackColor = button.ClientRectangle.Contains(button.PointToClient(Cursor.Position))
                        ? HoverColor
                        : NormalColor;
                };
            }
        }
    }
}
