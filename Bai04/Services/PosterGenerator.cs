using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Bai04.Services
{
    public static class PosterGenerator
    {
        public static string EnsureDefaultPoster(
            string posterDirectory,
            string fileName,
            string movieTitle,
            string subtitle,
            Color primaryColor,
            Color secondaryColor)
        {
            Directory.CreateDirectory(posterDirectory);
            string fullPath = Path.Combine(posterDirectory, fileName);

            if (File.Exists(fullPath))
            {
                return fullPath;
            }

            using var bitmap = new Bitmap(420, 600);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            var canvas = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            using (var backgroundBrush = new LinearGradientBrush(canvas, primaryColor, secondaryColor, 55f))
            {
                graphics.FillRectangle(backgroundBrush, canvas);
            }

            using (var borderPen = new Pen(Color.FromArgb(140, 255, 215, 128), 4f))
            {
                graphics.DrawRectangle(borderPen, 16, 16, bitmap.Width - 32, bitmap.Height - 32);
            }

            using (var accentBrush = new SolidBrush(Color.FromArgb(45, 255, 255, 255)))
            {
                graphics.FillEllipse(accentBrush, -60, 120, 320, 320);
                graphics.FillEllipse(accentBrush, 200, -40, 280, 280);
            }

            using (var badgeFont = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var titleFont = new Font("Segoe UI", 34F, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var subtitleFont = new Font("Segoe UI", 17F, FontStyle.Italic, GraphicsUnit.Pixel))
            using (var footerFont = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var goldBrush = new SolidBrush(Color.FromArgb(255, 224, 130)))
            using (var whiteBrush = new SolidBrush(Color.White))
            using (var mutedBrush = new SolidBrush(Color.FromArgb(230, 240, 240, 240)))
            {
                var centerFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                graphics.DrawString("UIT CINEMA PRESENTS", badgeFont, goldBrush, new RectangleF(32, 48, 356, 36), centerFormat);
                graphics.DrawString(movieTitle.ToUpperInvariant(), titleFont, whiteBrush, new RectangleF(32, 180, 356, 180), centerFormat);
                graphics.DrawString(subtitle, subtitleFont, mutedBrush, new RectangleF(40, 370, 340, 64), centerFormat);
                graphics.DrawString("NOW SHOWING", footerFont, goldBrush, new RectangleF(32, 512, 356, 36), centerFormat);
            }

            bitmap.Save(fullPath, ImageFormat.Png);
            return fullPath;
        }
    }
}
