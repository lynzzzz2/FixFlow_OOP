using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FixFlow
{
    /// <summary>
    /// White rounded "card" used by every page. It is a real control (not code that runs
    /// at start-up), so Visual Studio's designer can draw it and you can edit it visually.
    /// Set AccentBar to get the coloured stripe on the left (used by the dashboard stat cards).
    /// </summary>
    public class CardPanel : TableLayoutPanel
    {
        private static readonly Color PageBg = Color.FromArgb(241, 245, 249);
        private static readonly Color DefaultEdge = Color.FromArgb(226, 232, 240);

        private Color _fillColor = Color.White;
        private Color _edgeColor = DefaultEdge;
        private Color _accentBar = Color.Empty;

        public CardPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            ColumnCount = 1;
            Padding = new Padding(20, 16, 20, 16);
            Margin = new Padding(0, 0, 0, 16);
            BackColor = Color.Transparent;
        }

        [Category("Appearance"), Description("Background colour of the card.")]
        public Color FillColor
        {
            get => _fillColor;
            set { _fillColor = value; Invalidate(); }
        }
        private bool ShouldSerializeFillColor() => _fillColor != Color.White;
        private void ResetFillColor() => FillColor = Color.White;

        [Category("Appearance"), Description("Colour of the thin border around the card.")]
        public Color EdgeColor
        {
            get => _edgeColor;
            set { _edgeColor = value; Invalidate(); }
        }
        private bool ShouldSerializeEdgeColor() => _edgeColor != DefaultEdge;
        private void ResetEdgeColor() => EdgeColor = DefaultEdge;

        [Category("Appearance"), Description("Colour of the stripe on the left edge. Leave empty for no stripe.")]
        public Color AccentBar
        {
            get => _accentBar;
            set { _accentBar = value; Invalidate(); }
        }
        private bool ShouldSerializeAccentBar() => _accentBar != Color.Empty;
        private void ResetAccentBar() => AccentBar = Color.Empty;

        private GraphicsPath RoundedPath()
        {
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            int d = 12;
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(PageBg);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = RoundedPath())
            using (var fill = new SolidBrush(_fillColor))
            using (var pen = new Pen(_edgeColor))
            {
                e.Graphics.FillPath(fill, path);
                if (_accentBar != Color.Empty)
                {
                    e.Graphics.SetClip(path);
                    using (var bar = new SolidBrush(_accentBar))
                        e.Graphics.FillRectangle(bar, 0, 0, 5, Height);
                    e.Graphics.ResetClip();
                }
                e.Graphics.DrawPath(pen, path);
            }
        }
    }
}
