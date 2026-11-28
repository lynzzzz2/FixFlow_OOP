using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FixFlow
{
    internal static class ActionButtonIcons
    {
        public static void Apply(Button button, ButtonIconType iconType)
        {
            button.Image = iconType switch
            {
                ButtonIconType.Add => CreateAddIcon(),
                ButtonIconType.Update => CreateSaveIcon(),
                ButtonIconType.Delete => CreateDeleteIcon(),
                ButtonIconType.Clear => CreateClearIcon(),
                ButtonIconType.Search => CreateSearchIcon(),
                ButtonIconType.SaveDetails => CreateSaveDetailsIcon(),
                ButtonIconType.Create => CreateCreateIcon(),
                ButtonIconType.SaveCost => CreateSaveCostIcon(),
                ButtonIconType.Release => CreateReleaseIcon(),
                ButtonIconType.Reset => CreateResetIcon(),
                ButtonIconType.ViewReceipt => CreateViewReceiptIcon(),
                ButtonIconType.RecordPayment => CreateRecordPaymentIcon(),
                _ => null
            };

            button.ImageAlign = ContentAlignment.MiddleLeft;
            button.TextAlign = ContentAlignment.MiddleRight;
            button.TextImageRelation = TextImageRelation.Overlay;
            button.Padding = new Padding(14, 0, 14, 0);
        }

        private static Bitmap CreateAddIcon()
        {
            return DrawIcon((graphics, pen) =>
            {
                graphics.DrawLine(pen, 10, 3, 10, 17);
                graphics.DrawLine(pen, 3, 10, 17, 10);
            });
        }

        private static Bitmap CreateSaveIcon()
        {
            return DrawIcon((graphics, pen) =>
            {
                graphics.DrawRectangle(pen, 2, 2, 15, 16);
                graphics.DrawRectangle(pen, 6, 2, 7, 5);
                graphics.DrawRectangle(pen, 5, 11, 9, 6);
                graphics.DrawLine(pen, 8, 3, 8, 5);
            });
        }

        private static Bitmap CreateDeleteIcon()
        {
            return DrawIcon((graphics, pen) =>
            {
                graphics.DrawLine(pen, 3, 5, 17, 5);
                graphics.DrawLine(pen, 7, 3, 13, 3);
                graphics.DrawLine(pen, 5, 6, 6, 17);
                graphics.DrawLine(pen, 15, 6, 14, 17);
                graphics.DrawLine(pen, 6, 17, 14, 17);
                graphics.DrawLine(pen, 8, 8, 8, 14);
                graphics.DrawLine(pen, 12, 8, 12, 14);
            });
        }

        private static Bitmap CreateClearIcon()
        {
            return DrawIcon((graphics, pen) =>
            {
                graphics.DrawLine(pen, 4, 4, 16, 16);
                graphics.DrawLine(pen, 16, 4, 4, 16);
            });
        }

        private static Bitmap CreateSearchIcon()
        {
            return DrawIcon((graphics, pen) =>
            {
                graphics.DrawEllipse(pen, 2, 2, 11, 11);
                graphics.DrawLine(pen, 11, 11, 18, 18);
            });
        }

        private static Bitmap CreateSaveDetailsIcon()
        {
            return DrawIcon((graphics, pen) =>
            {
                graphics.DrawRectangle(pen, 4, 2, 12, 16);
                graphics.DrawLine(pen, 7, 7, 13, 7);
                graphics.DrawLine(pen, 7, 11, 13, 11);
                graphics.DrawLine(pen, 7, 15, 11, 15);
            });
        }

        private static Bitmap CreateCreateIcon()
        {
            return DrawIcon((graphics, pen) =>
            {
                graphics.DrawEllipse(pen, 3, 3, 14, 14);
                graphics.DrawLine(pen, 10, 6, 10, 14);
                graphics.DrawLine(pen, 6, 10, 14, 10);
            });
        }

        private static Bitmap CreateSaveCostIcon()
        {
            return DrawIcon((graphics, pen) =>
            {
                graphics.DrawEllipse(pen, 3, 3, 14, 14);
                graphics.DrawString("$", new Font(FontFamily.GenericSansSerif, 9, FontStyle.Bold), Brushes.DarkBlue, 6, 3);
            });
        }

        private static Bitmap CreateReleaseIcon()
        {
            return DrawIcon((graphics, pen) =>
            {
                graphics.DrawLine(pen, 3, 10, 16, 10);
                graphics.DrawLine(pen, 11, 5, 16, 10);
                graphics.DrawLine(pen, 11, 15, 16, 10);
            });
        }

        private static Bitmap CreateResetIcon()
        {
            return DrawIcon((graphics, pen) =>
            {
                graphics.DrawArc(pen, 3, 3, 14, 14, 35, 260);
                graphics.DrawArc(pen, 3, 3, 14, 14, 215, 260);

                graphics.DrawLine(pen, 14, 3, 16, 6);
                graphics.DrawLine(pen, 14, 3, 11, 5);

                graphics.DrawLine(pen, 6, 17, 3, 14);
                graphics.DrawLine(pen, 6, 17, 9, 15);
            });
        }

        private static Bitmap CreateViewReceiptIcon()
        {
            return DrawIcon((graphics, pen) =>
            {
                graphics.DrawRectangle(pen, 5, 2, 11, 16);
                graphics.DrawEllipse(pen, 7, 7, 7, 4);
                graphics.DrawLine(pen, 10.5f, 7.5f, 10.5f, 10.5f);
            });
        }

        private static Bitmap CreateRecordPaymentIcon()
        {
            return DrawIcon((graphics, pen) =>
            {
                graphics.DrawRectangle(pen, 3, 2, 14, 16);
                graphics.DrawLine(pen, 6, 6, 14, 6);
                graphics.DrawLine(pen, 6, 10, 14, 10);
                graphics.DrawLine(pen, 6, 14, 11, 14);
            });
        }

        private static Bitmap DrawIcon(Action<Graphics, Pen> draw)
        {
            var icon = new Bitmap(20, 20);

            using (var graphics = Graphics.FromImage(icon))
            {
                graphics.Clear(Color.Transparent);
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using var pen = new Pen(Color.DarkBlue, 1.8f);
                draw(graphics, pen);
            }

            return icon;
        }
    }

    internal enum ButtonIconType
    {
        Add,
        Update,
        Delete,
        Clear,
        Search,
        SaveDetails,
        Create,
        SaveCost,
        Release,
        Reset,
        ViewReceipt,
        RecordPayment
    }
}
