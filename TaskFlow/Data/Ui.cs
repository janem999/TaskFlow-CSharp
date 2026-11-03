using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TaskFlow
{
    /// <summary>Small helpers shared by all forms.</summary>
    public static class Ui
    {
        // Values allowed by the CHECK constraints in TaskFlow.sql
        public static readonly string[] Statuses   = { "backlog", "todo", "in_progress", "review", "done" };
        public static readonly string[] Priorities = { "low", "medium", "high", "urgent" };

        public static void Error(string message)
        {
            MessageBox.Show(message, "TaskFlow", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Info(string message)
        {
            MessageBox.Show(message, "TaskFlow", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, "TaskFlow", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                   == DialogResult.Yes;
        }

        /// <summary>Turns SQL Server error numbers into readable messages.</summary>
        public static void DbError(SqlException ex)
        {
            string message;
            switch (ex.Number)
            {
                case 2627:   // UNIQUE constraint
                case 2601:   // UNIQUE index
                    message = "That name already exists. Please use a different one.";
                    break;
                case 547:    // FOREIGN KEY or CHECK constraint
                    message = "This breaks a database rule (a related record or a CHECK constraint).\n\n" + ex.Message;
                    break;
                case 2:
                case 53:
                case -1:
                case 4060:   // cannot open database
                case 18456:  // login failed
                    message = "Cannot connect to the database.\n\n" +
                              "1. Run TaskFlow.sql in SSMS first.\n" +
                              "2. Check the server name in Data\\Db.cs.\n\n" + ex.Message;
                    break;
                default:
                    message = ex.Message;
                    break;
            }
            MessageBox.Show(message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ---------- Colors (stored as "#RRGGBB" in VARCHAR(7)) ----------

        public static string ToHex(Color c)
        {
            return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");
        }

        public static Color FromHex(object value)
        {
            string s = value as string;
            if (string.IsNullOrEmpty(s)) return SystemColors.Control;
            try { return ColorTranslator.FromHtml(s); }
            catch { return SystemColors.Control; }
        }

        /// <summary>Opens a color picker; returns the new hex or the current one if cancelled.</summary>
        public static string PickColor(IWin32Window owner, string current)
        {
            using (var dialog = new ColorDialog())
            {
                dialog.FullOpen = true;
                if (!string.IsNullOrEmpty(current)) dialog.Color = FromHex(current);
                return dialog.ShowDialog(owner) == DialogResult.OK ? ToHex(dialog.Color) : current;
            }
        }

        // ---------- Grids ----------

        /// <summary>
        /// Shows a DataTable in a grid, hides id columns, formats dates and paints color cells.
        /// </summary>
        public static void Bind(DataGridView grid, DataTable table)
        {
            grid.DataSource = table;

            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Name == "id" || col.Name.EndsWith("_id") || col.Name == "description")
                    col.Visible = false;
            }

            if (!"ready".Equals(grid.Tag))
            {
                grid.Tag = "ready";
                grid.CellFormatting += FormatCell;
            }
        }

        private static void FormatCell(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var grid = (DataGridView)sender;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (e.Value is DateTimeOffset)
            {
                e.Value = ((DateTimeOffset)e.Value).ToLocalTime().ToString("MMM d, yyyy h:mm tt");
                e.FormattingApplied = true;
            }
            else if (grid.Columns[e.ColumnIndex].Name == "Color" && e.Value is string)
            {
                Color c = FromHex(e.Value);
                Color text = c.GetBrightness() < 0.5f ? Color.White : Color.Black;
                e.CellStyle.BackColor = c;
                e.CellStyle.SelectionBackColor = c;
                e.CellStyle.ForeColor = text;
                e.CellStyle.SelectionForeColor = text;
            }
        }

        /// <summary>The DataRow behind the selected grid row, or null.</summary>
        public static DataRow SelectedRow(DataGridView grid)
        {
            if (grid.CurrentRow == null) return null;
            var view = grid.CurrentRow.DataBoundItem as DataRowView;
            return view == null ? null : view.Row;
        }

        // ---------- Combo boxes ----------

        /// <summary>Binds a combo to a table with "id" and "name" columns.
        /// If firstItem is given (e.g. "(All)"), it is added at the top with a NULL id.</summary>
        public static void BindCombo(ComboBox combo, DataTable table, string firstItem)
        {
            if (firstItem != null)
            {
                DataRow row = table.NewRow();
                row["name"] = firstItem;
                row["id"] = DBNull.Value;
                table.Rows.InsertAt(row, 0);
            }
            combo.DisplayMember = "name";
            combo.ValueMember = "id";
            combo.DataSource = table;
        }

        /// <summary>The selected id of a combo, or null for "(All)" / "(None)".</summary>
        public static Guid? SelectedGuid(ComboBox combo)
        {
            object value = combo.SelectedValue;
            if (value is Guid) return (Guid)value;
            return null;
        }

        /// <summary>Fills a combo with plain text values, optionally with "(All)" first.</summary>
        public static void FillCombo(ComboBox combo, string[] values, string firstItem)
        {
            combo.Items.Clear();
            if (firstItem != null) combo.Items.Add(firstItem);
            combo.Items.AddRange(values);
            combo.SelectedIndex = 0;
        }

        /// <summary>The selected text of a combo, or null when "(All)" is selected.</summary>
        public static string SelectedText(ComboBox combo, string firstItem)
        {
            string value = combo.SelectedItem as string;
            if (value == null || value == firstItem) return null;
            return value;
        }

        /// <summary>Makes a "LIKE" pattern from a search box.</summary>
        public static string Like(string text)
        {
            return "%" + text.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";
        }
    }
}
