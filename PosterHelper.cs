using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CinemaApp
{
    public static class PosterHelper
    {
        private static readonly Color[] Palette =
        {
            Color.FromArgb(41, 98, 255),
            Color.FromArgb(155, 39, 176),
            Color.FromArgb(0, 150, 136),
            Color.FromArgb(230, 81, 0),
            Color.FromArgb(96, 125, 139),
            Color.FromArgb(175, 35, 60)
        };

        // Заглушка-постер: градиент + жанр + название  
        public static Image CreatePlaceholder(string title, string genre, int seed)
        {
            const int w = 300, h = 420;
            var bmp = new Bitmap(w, h);

            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                Color c1 = Palette[Math.Abs(seed) % Palette.Length];
                Color c2 = ControlPaint.Dark(c1, 0.45f);

                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, w, h), c1, c2, LinearGradientMode.Vertical))
                    g.FillRectangle(brush, 0, 0, w, h);

                using (var pen = new Pen(Color.FromArgb(90, 255, 255, 255), 2))
                    g.DrawRectangle(pen, 10, 10, w - 21, h - 21);

                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    using (var fGenre = new Font("Segoe UI", 11, FontStyle.Regular))
                        g.DrawString((genre ?? "").ToUpperInvariant(), fGenre, Brushes.WhiteSmoke,
                                     new RectangleF(20, 24, w - 40, 30), sf);

                    using (var fTitle = new Font("Segoe UI", 20, FontStyle.Bold))
                        g.DrawString(title ?? "", fTitle, Brushes.White,
                                     new RectangleF(20, 130, w - 40, 160), sf);

                    using (var fFooter = new Font("Segoe UI", 10, FontStyle.Italic))
                        g.DrawString("КИНОТЕАТР", fFooter, Brushes.WhiteSmoke,
                                     new RectangleF(20, h - 60, w - 40, 30), sf);
                }
            }
            return bmp;
        }

        // Загрузка файла с копированием в память (файл не блокируется)  
        public static Image LoadFromFile(string path)
        {
            using (var img = Image.FromFile(path))
                return new Bitmap(img);
        }
    }
}
