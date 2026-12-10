using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace TaskFlow
{
    /// <summary>
    /// The TaskFlow logo and the button/card icons. Icons come from the "Segoe MDL2 Assets"
    /// font that ships with Windows 10 and 11, so the project needs no image files.
    /// On a PC without that font the buttons simply keep their text only.
    /// </summary>
    internal static class Icons
    {
        private const string IconFontName = "Segoe MDL2 Assets";
        private const float ButtonIconSize = 10.5F;
        private const int IconTextGap = 6;

        // Glyph code points in Segoe MDL2 Assets.
        public const char Add = '', Edit = '', Delete = '', Clear = '';
        public const char Back = '', ChevronLeft = '', ChevronRight = '';
        public const char Refresh = '', Cancel = '', Palette = '';
        public const char CheckList = '', BulletedList = '', Board = '';
        public const char Briefcase = '', Folder = '', Tag = '';
        public const char Contact = '', AddFriend = '', Power = '';
        public const char CheckMark = '', Warning = '', Calendar = '';

        /// <summary>Icon for each button name; buttons not listed get no icon.</summary>
        private static readonly Dictionary<string, char> ButtonGlyphs = new Dictionary<string, char>
        {
            { "btnAdd", Add }, { "btnUpdate", Edit }, { "btnDelete", Delete }, { "btnClear", Clear },
            { "btnBack", Back }, { "btnRefresh", Refresh }, { "btnCancel", Cancel },
            { "btnColor", Palette }, { "btnNoColor", Cancel }, { "btnSubtasks", BulletedList },
            { "btnMoveLeft", ChevronLeft }, { "btnMoveRight", ChevronRight },
            { "btnLogin", Contact }, { "btnRegister", AddFriend }, { "btnLogout", Power },
            { "btnBoard", Board }, { "btnTasks", CheckList }, { "btnWorkspaces", Briefcase },
            { "btnProjects", Folder }, { "btnTags", Tag }
        };

        /// <summary>Buttons whose icon goes after the text (arrows that point forward).</summary>
        private static readonly HashSet<string> IconAfterText = new HashSet<string> { "btnMoveRight" };

        private static readonly Lazy<bool> HasIconFont = new Lazy<bool>(() =>
        {
            using (var fonts = new InstalledFontCollection())
                foreach (FontFamily family in fonts.Families)
                    if (family.Name == IconFontName) return true;
            return false;
        });

        // ---------- Buttons ----------

        /// <summary>Puts the matching icon on a button, in the button's text color.</summary>
        public static void Attach(Button b)
        {
            char glyph;
            if (!HasIconFont.Value || !ButtonGlyphs.TryGetValue(b.Name, out glyph)) return;

            bool after = IconAfterText.Contains(b.Name);
            b.Image = Render(glyph, b.ForeColor, ButtonIconSize, after);
            b.TextImageRelation = after ? TextImageRelation.TextBeforeImage : TextImageRelation.ImageBeforeText;
            if (b.TextAlign == ContentAlignment.MiddleLeft)
            {
                b.ImageAlign = ContentAlignment.MiddleLeft;   // sidebar buttons
            }
            else
            {
                b.ImageAlign = ContentAlignment.MiddleCenter;
                b.TextAlign = ContentAlignment.MiddleCenter;
            }
        }

        /// <summary>
        /// Draws one glyph onto a transparent bitmap, with a gap on the side that faces the
        /// button text (right side normally, left side when the icon comes after the text).
        /// </summary>
        private static Bitmap Render(char glyph, Color color, float pointSize, bool gapOnLeft)
        {
            using (var font = new Font(IconFontName, pointSize, FontStyle.Regular, GraphicsUnit.Point))
            {
                Size size = TextRenderer.MeasureText(glyph.ToString(), font, Size.Empty, TextFormatFlags.NoPadding);
                var bmp = new Bitmap(size.Width + IconTextGap, size.Height);
                using (Graphics g = Graphics.FromImage(bmp))
                using (var brush = new SolidBrush(color))
                {
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    g.DrawString(glyph.ToString(), font, brush, gapOnLeft ? IconTextGap : 0, 0, StringFormat.GenericTypographic);
                }
                return bmp;
            }
        }

        /// <summary>Draws a glyph centered in a rectangle (for painted panels).</summary>
        public static void Draw(Graphics g, char glyph, Color color, float pointSize, Rectangle area)
        {
            if (!HasIconFont.Value) return;
            using (var font = new Font(IconFontName, pointSize, FontStyle.Regular, GraphicsUnit.Point))
            {
                TextRenderer.DrawText(g, glyph.ToString(), font, area, color,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        // ---------- Logo ----------

        private static readonly Color LogoStart = Color.FromArgb(99, 102, 241);
        private static readonly Color LogoEnd   = Color.FromArgb(139, 92, 246);

        /// <summary>
        /// The TaskFlow mark: a rounded indigo-to-violet tile with a white check and a
        /// "flow" line underneath. Drawn with GDI+, so it is sharp at any size.
        /// </summary>
        public static void DrawLogo(Graphics g, Rectangle r)
        {
            SmoothingMode oldMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath tile = Theme.RoundedRect(r, r.Width / 4))
            using (var fill = new LinearGradientBrush(r, LogoStart, LogoEnd, LinearGradientMode.ForwardDiagonal))
                g.FillPath(fill, tile);

            float u = r.Width / 10f;   // one "unit" of the 10x10 logo grid
            using (var pen = new Pen(Color.White, u * 1.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                g.DrawLines(pen, new[]
                {
                    new PointF(r.X + u * 2.6f, r.Y + u * 4.6f),
                    new PointF(r.X + u * 4.3f, r.Y + u * 6.2f),
                    new PointF(r.X + u * 7.4f, r.Y + u * 2.9f)
                });
            }
            using (var flow = new Pen(Color.FromArgb(170, Color.White), u * 0.9f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLine(flow, r.X + u * 2.6f, r.Y + u * 7.9f, r.X + u * 7.4f, r.Y + u * 7.9f);

            g.SmoothingMode = oldMode;
        }
    }
}
