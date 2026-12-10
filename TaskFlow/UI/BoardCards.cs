using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TaskFlow
{
    /// <summary>
    /// Draws Kanban board items as cards. Purely visual: it reads the text the board
    /// already shows (e.g. "[URGENT] Title  -  due Mar 3 (OVERDUE)") and lays it out.
    /// </summary>
    internal static class BoardCards
    {
        private const string UrgentPrefix = "[URGENT] ";
        private const string HighPrefix = "[HIGH] ";
        private const string DueSeparator = "  -  due ";
        private const string OverdueSuffix = " (OVERDUE)";

        private const int MarginX = 6;
        private const int MarginY = 4;
        private const int PadX = 12;
        private const int PadY = 8;
        private const int StripeWidth = 4;
        private const int Radius = 6;
        private const int MetaGap = 4;
        private const int MetaHeight = 16;
        private const int BadgeGap = 6;

        private const TextFormatFlags TitleFlags =
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl;
        private const TextFormatFlags MetaFlags =
            TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;

        /// <summary>Only the board's status lanes (Tag = status) are turned into card lists.</summary>
        public static void Style(ListBox lb)
        {
            string status = lb.Tag as string;
            if (status == null || Array.IndexOf(Ui.Statuses, status) < 0) return;

            lb.BorderStyle = BorderStyle.None;
            lb.BackColor = Theme.Lane;
            lb.HorizontalScrollbar = false;
            lb.DrawMode = DrawMode.OwnerDrawVariable;
            lb.MeasureItem += MeasureItem;
            lb.DrawItem += DrawItem;
            lb.Resize += (s, e) => ((ListBox)s).Invalidate();
        }

        // ---------- Parsing the display text ----------

        private struct Card
        {
            public string Title;
            public string Badge;
            public Color Accent;
            public string Due;
            public bool Overdue;
        }

        private static Card Parse(string text)
        {
            var card = new Card { Title = text ?? "", Accent = Theme.Primary };

            if (card.Title.StartsWith(UrgentPrefix))
            {
                card.Badge = "URGENT";
                card.Accent = Theme.Danger;
                card.Title = card.Title.Substring(UrgentPrefix.Length);
            }
            else if (card.Title.StartsWith(HighPrefix))
            {
                card.Badge = "HIGH";
                card.Accent = Theme.Warning;
                card.Title = card.Title.Substring(HighPrefix.Length);
            }

            int due = card.Title.LastIndexOf(DueSeparator, StringComparison.Ordinal);
            if (due >= 0)
            {
                card.Due = card.Title.Substring(due + DueSeparator.Length);
                card.Title = card.Title.Substring(0, due);
                if (card.Due.EndsWith(OverdueSuffix))
                {
                    card.Overdue = true;
                    card.Due = card.Due.Substring(0, card.Due.Length - OverdueSuffix.Length);
                }
            }
            return card;
        }

        private static bool HasMeta(Card c) { return c.Badge != null || c.Due != null; }

        private static int TextWidth(ListBox lb)
        {
            return Math.Max(40, lb.ClientSize.Width - 2 * MarginX - StripeWidth - 2 * PadX);
        }

        // ---------- Owner draw ----------

        private static void MeasureItem(object sender, MeasureItemEventArgs e)
        {
            var lb = (ListBox)sender;
            if (e.Index < 0 || e.Index >= lb.Items.Count) return;

            Card card = Parse(lb.GetItemText(lb.Items[e.Index]));
            Size title = TextRenderer.MeasureText(card.Title, lb.Font, new Size(TextWidth(lb), 0), TitleFlags);
            int height = 2 * MarginY + 2 * PadY + title.Height;
            if (HasMeta(card)) height += MetaGap + MetaHeight;
            e.ItemHeight = Math.Min(255, height);
        }

        private static void DrawItem(object sender, DrawItemEventArgs e)
        {
            var lb = (ListBox)sender;
            using (var lane = new SolidBrush(Theme.Lane))
                e.Graphics.FillRectangle(lane, e.Bounds);
            if (e.Index < 0 || e.Index >= lb.Items.Count) return;

            Card card = Parse(lb.GetItemText(lb.Items[e.Index]));
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            var rect = new Rectangle(e.Bounds.X + MarginX, e.Bounds.Y + MarginY,
                                     e.Bounds.Width - 2 * MarginX - 1, e.Bounds.Height - 2 * MarginY - 1);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Theme.RoundedRect(rect, Radius))
            {
                using (var fill = new SolidBrush(selected ? Theme.PrimarySoft : Theme.Surface))
                    g.FillPath(fill, path);

                Region oldClip = g.Clip;
                g.SetClip(path, CombineMode.Intersect);
                using (var stripe = new SolidBrush(card.Accent))
                    g.FillRectangle(stripe, rect.X, rect.Y, StripeWidth, rect.Height);
                g.Clip = oldClip;

                using (var pen = new Pen(selected ? Theme.Primary : Theme.Border, selected ? 1.5f : 1f))
                    g.DrawPath(pen, path);
            }
            g.SmoothingMode = SmoothingMode.Default;

            int x = rect.X + StripeWidth + PadX;
            int width = TextWidth(lb);
            Size title = TextRenderer.MeasureText(card.Title, lb.Font, new Size(width, 0), TitleFlags);
            var titleRect = new Rectangle(x, rect.Y + PadY, width, title.Height);
            TextRenderer.DrawText(g, card.Title, lb.Font, titleRect, Theme.Text, TitleFlags);

            if (HasMeta(card))
                DrawMeta(g, card, x, titleRect.Bottom + MetaGap, width);
        }

        private static void DrawMeta(Graphics g, Card card, int left, int y, int width)
        {
            int x = left;
            if (card.Badge != null)
            {
                Size size = TextRenderer.MeasureText(card.Badge, Theme.SmallBold);
                var badge = new Rectangle(x, y, size.Width + 6, MetaHeight);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath pill = Theme.RoundedRect(badge, 4))
                using (var b = new SolidBrush(card.Accent))
                    g.FillPath(b, pill);
                g.SmoothingMode = SmoothingMode.Default;
                TextRenderer.DrawText(g, card.Badge, Theme.SmallBold, badge, Color.White,
                                      MetaFlags | TextFormatFlags.HorizontalCenter);
                x = badge.Right + BadgeGap;
            }

            if (card.Due != null)
            {
                string text = card.Overdue ? "Overdue · " + card.Due : "Due " + card.Due;
                var rect = new Rectangle(x, y, Math.Max(0, width - (x - left)), MetaHeight);
                TextRenderer.DrawText(g, text, Theme.SmallFont, rect,
                                      card.Overdue ? Theme.Danger : Theme.Muted,
                                      MetaFlags | TextFormatFlags.EndEllipsis);
            }
        }
    }
}
