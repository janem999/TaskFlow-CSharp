using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TaskFlow
{
    /// <summary>
    /// Visual theme for every form. Purely cosmetic: it only changes colors, fonts,
    /// borders and painting. Call Theme.Apply(this) in each form's constructor, right after
    /// InitializeComponent() (not inside it, so the Visual Studio designer leaves it alone).
    /// </summary>
    public static class Theme
    {
        // ---------- Palette ----------
        public static readonly Color Background   = Color.FromArgb(246, 247, 251);
        public static readonly Color Surface      = Color.White;
        public static readonly Color Border       = Color.FromArgb(226, 232, 240);
        public static readonly Color BorderStrong = Color.FromArgb(203, 213, 225);
        public static readonly Color Text         = Color.FromArgb(15, 23, 42);
        public static readonly Color TextSoft     = Color.FromArgb(51, 65, 85);
        public static readonly Color Muted        = Color.FromArgb(100, 116, 139);

        public static readonly Color Header       = Color.FromArgb(30, 41, 59);
        public static readonly Color HeaderMuted  = Color.FromArgb(203, 213, 225);

        public static readonly Color Primary      = Color.FromArgb(79, 70, 229);
        public static readonly Color PrimaryHover = Color.FromArgb(67, 56, 202);
        public static readonly Color PrimaryDown  = Color.FromArgb(55, 48, 163);
        public static readonly Color PrimarySoft  = Color.FromArgb(238, 242, 255);
        public static readonly Color PrimaryTint  = Color.FromArgb(224, 231, 255);

        public static readonly Color Danger       = Color.FromArgb(220, 38, 38);
        public static readonly Color DangerSoft   = Color.FromArgb(254, 242, 242);
        public static readonly Color Warning      = Color.FromArgb(245, 158, 11);
        public static readonly Color Success      = Color.FromArgb(16, 185, 129);
        public static readonly Color Info         = Color.FromArgb(59, 130, 246);
        public static readonly Color Violet       = Color.FromArgb(139, 92, 246);
        public static readonly Color Neutral      = Color.FromArgb(148, 163, 184);

        public static readonly Color GridHeader   = Color.FromArgb(248, 250, 252);
        public static readonly Color GridAltRow   = Color.FromArgb(250, 251, 253);
        public static readonly Color Lane         = Color.FromArgb(238, 241, 246);

        // ---------- Fonts (shared, never disposed) ----------
        public static readonly Font LabelFont     = new Font("Segoe UI Semibold", 9F);
        public static readonly Font ButtonFont    = new Font("Segoe UI Semibold", 9F);
        public static readonly Font GridHeadFont  = new Font("Segoe UI Semibold", 9F);
        public static readonly Font SmallFont     = new Font("Segoe UI", 8.25F);
        public static readonly Font SmallBold     = new Font("Segoe UI", 7.5F, FontStyle.Bold);

        private const int HeaderAccentHeight = 3;
        private const int SidebarWidth = 210;
        private const int FieldLabelHeight = 20;
        private const int GridRowHeight = 30;
        private const int GridHeaderHeight = 36;

        private static readonly HashSet<string> PrimaryButtons =
            new HashSet<string> { "btnLogin", "btnRegister", "btnAdd" };

        private static readonly HashSet<string> NavButtons =
            new HashSet<string> { "btnBoard", "btnTasks", "btnWorkspaces", "btnProjects", "btnTags", "btnLogout" };

        private static readonly Dictionary<string, Color> StatCards = new Dictionary<string, Color>
        {
            { "pnlOpen", Primary }, { "pnlOverdue", Danger },
            { "pnlDueWeek", Warning }, { "pnlDoneWeek", Success }
        };

        private static readonly Dictionary<string, Color> LaneHeaders = new Dictionary<string, Color>
        {
            { "lblColBacklog", Neutral }, { "lblColTodo", Info }, { "lblColInProgress", Warning },
            { "lblColReview", Violet }, { "lblColDone", Success }
        };

        // ---------- Entry point ----------

        public static void Apply(Form form)
        {
            form.BackColor = Background;
            form.ForeColor = Text;
            form.HandleCreated += (s, e) => StyleTitleBar((Form)s);

            if (form.Name == "MainForm") form.Paint += PaintSidebar;

            StyleChildren(form.Controls);
        }

        private static void StyleChildren(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                StyleControl(c);
                if (c.HasChildren) StyleChildren(c.Controls);
            }
        }

        private static void StyleControl(Control c)
        {
            if (c is Button)               StyleButton((Button)c);
            else if (c is DataGridView)    StyleGrid((DataGridView)c);
            else if (c is LinkLabel)       StyleLink((LinkLabel)c);
            else if (c is Label)           StyleLabel((Label)c);
            else if (c is Panel)           StylePanel((Panel)c);
            else if (c is TextBox)         ((TextBox)c).BorderStyle = BorderStyle.FixedSingle;
            else if (c is NumericUpDown)   ((NumericUpDown)c).BorderStyle = BorderStyle.FixedSingle;
            else if (c is CheckedListBox)  ((CheckedListBox)c).BorderStyle = BorderStyle.FixedSingle;
            else if (c is ListBox)         BoardCards.Style((ListBox)c);
            else if (c is CheckBox)        c.ForeColor = TextSoft;
        }

        // ---------- Panels ----------

        private static void StylePanel(Panel p)
        {
            if (p.Name == "pnlHeader")
            {
                p.BackColor = Header;
                p.Paint += PaintHeaderAccent;
                return;
            }

            Color accent;
            if (StatCards.TryGetValue(p.Name, out accent))
            {
                p.BackColor = Surface;
                p.Tag = accent;
                p.Paint += PaintStatCard;
            }
        }

        private static void PaintHeaderAccent(object sender, PaintEventArgs e)
        {
            var p = (Panel)sender;
            using (var b = new SolidBrush(Primary))
                e.Graphics.FillRectangle(b, 0, p.Height - HeaderAccentHeight, p.Width, HeaderAccentHeight);
        }

        private static void PaintStatCard(object sender, PaintEventArgs e)
        {
            var p = (Panel)sender;
            using (var pen = new Pen(Border))
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            using (var b = new SolidBrush((Color)p.Tag))
                e.Graphics.FillRectangle(b, 0, 0, 4, p.Height);
        }

        private static void PaintSidebar(object sender, PaintEventArgs e)
        {
            var f = (Form)sender;
            const int top = 56;
            using (var b = new SolidBrush(Surface))
                e.Graphics.FillRectangle(b, 0, top, SidebarWidth, f.ClientSize.Height - top);
            using (var pen = new Pen(Border))
                e.Graphics.DrawLine(pen, SidebarWidth, top, SidebarWidth, f.ClientSize.Height);
        }

        // ---------- Labels ----------

        private static void StyleLabel(Label l)
        {
            if (l.Parent != null && l.Parent.Name == "pnlHeader")
            {
                if (l.Name != "lblHeader") l.ForeColor = HeaderMuted;
                return;
            }

            Color lane;
            if (LaneHeaders.TryGetValue(l.Name, out lane))
            {
                l.BackColor = Lane;
                l.ForeColor = TextSoft;
                l.Tag = lane;
                l.Paint += PaintLaneHeader;
                return;
            }

            if (l.ForeColor == Color.DimGray)
            {
                l.ForeColor = Muted;
                return;
            }

            l.ForeColor = Text;
            // Plain field labels ("Email", "Name", ...) become semibold; custom fonts are kept.
            if (l.Font.Size == 9F && l.Font.Style == FontStyle.Regular)
            {
                l.Font = LabelFont;
                l.ForeColor = TextSoft;
                // Field labels sit 20px above their input; keep them from covering its top border.
                if (l.AutoSize)
                {
                    Size preferred = l.GetPreferredSize(Size.Empty);
                    l.AutoSize = false;
                    l.Size = new Size(preferred.Width, Math.Min(preferred.Height, FieldLabelHeight));
                }
            }
        }

        private static void PaintLaneHeader(object sender, PaintEventArgs e)
        {
            var l = (Label)sender;
            using (var b = new SolidBrush((Color)l.Tag))
                e.Graphics.FillRectangle(b, 0, 0, l.Width, 3);
        }

        private static void StyleLink(LinkLabel l)
        {
            l.LinkColor = Primary;
            l.ActiveLinkColor = PrimaryDown;
            l.VisitedLinkColor = Primary;
            l.LinkBehavior = LinkBehavior.HoverUnderline;
            l.Cursor = Cursors.Hand;
        }

        // ---------- Buttons ----------

        private static void StyleButton(Button b)
        {
            b.UseVisualStyleBackColor = false;
            b.FlatStyle = FlatStyle.Flat;
            b.Font = ButtonFont;
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 1;

            if (NavButtons.Contains(b.Name))         StyleNavButton(b);
            else if (PrimaryButtons.Contains(b.Name)) SetButtonColors(b, Primary, Color.White, Primary, PrimaryHover, PrimaryDown);
            else if (b.Name == "btnDelete")          SetButtonColors(b, Surface, Danger, Color.FromArgb(252, 165, 165), DangerSoft, Color.FromArgb(254, 226, 226));
            else                                     SetButtonColors(b, Surface, TextSoft, BorderStrong, Background, Border);
        }

        private static void StyleNavButton(Button b)
        {
            bool isLogout = b.Name == "btnLogout";
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(12, 0, 0, 0);
            b.FlatAppearance.BorderSize = 0;
            SetButtonColors(b, Surface, isLogout ? Danger : TextSoft, Surface,
                            isLogout ? DangerSoft : PrimarySoft, isLogout ? Color.FromArgb(254, 226, 226) : PrimaryTint);
        }

        private static void SetButtonColors(Button b, Color back, Color fore, Color border, Color hover, Color down)
        {
            b.BackColor = back;
            b.ForeColor = fore;
            b.FlatAppearance.BorderColor = border;
            b.FlatAppearance.MouseOverBackColor = hover;
            b.FlatAppearance.MouseDownBackColor = down;
        }

        // ---------- Grids ----------

        private static void StyleGrid(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Surface;
            g.GridColor = Border;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.EnableHeadersVisualStyles = false;

            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = GridHeaderHeight;
            DataGridViewCellStyle head = g.ColumnHeadersDefaultCellStyle;
            head.BackColor = GridHeader;
            head.ForeColor = Muted;
            head.SelectionBackColor = GridHeader;
            head.SelectionForeColor = Muted;
            head.Font = GridHeadFont;
            head.Padding = new Padding(8, 0, 0, 0);

            DataGridViewCellStyle cell = g.DefaultCellStyle;
            cell.BackColor = Surface;
            cell.ForeColor = Text;
            cell.SelectionBackColor = PrimaryTint;
            cell.SelectionForeColor = Text;
            cell.Padding = new Padding(8, 0, 4, 0);

            g.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;
            g.RowTemplate.Height = GridRowHeight;
        }

        // ---------- Title bar (Windows 11: caption matches the header) ----------

        private const int DwmCaptionColor = 35;
        private const int DwmTextColor = 36;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        private static void StyleTitleBar(Form form)
        {
            try
            {
                int caption = ToColorRef(Header);
                int text = ToColorRef(Color.White);
                // Returns an error code on Windows 10 and older; the default title bar is kept.
                DwmSetWindowAttribute(form.Handle, DwmCaptionColor, ref caption, sizeof(int));
                DwmSetWindowAttribute(form.Handle, DwmTextColor, ref text, sizeof(int));
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
        }

        private static int ToColorRef(Color c)
        {
            return c.R | (c.G << 8) | (c.B << 16);
        }

        // ---------- Drawing helpers ----------

        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
