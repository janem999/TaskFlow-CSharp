using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TaskFlow
{
    public partial class BoardForm : Form
    {
        private const string All = "(All)";

        private static readonly Dictionary<string, string> ColumnTitles = new Dictionary<string, string>
        {
            { "backlog", "Backlog" }, { "todo", "To Do" }, { "in_progress", "In Progress" },
            { "review", "Review" }, { "done", "Done" }
        };

        private readonly Dictionary<string, ListBox> lists = new Dictionary<string, ListBox>();
        private readonly Dictionary<string, Label> headers = new Dictionary<string, Label>();
        private bool loading;
        private bool changingSelection;
        private Rectangle dragBox = Rectangle.Empty;

        /// <summary>One card on the board.</summary>
        private class BoardItem
        {
            public Guid Id;
            public string Status;
            public string Text;
            public override string ToString() { return Text; }
        }

        public BoardForm()
        {
            InitializeComponent();
            Theme.Apply(this);

            // Each ListBox's Tag holds its TASK.status value (set in the designer).
            foreach (ListBox lb in new[] { lstBacklog, lstTodo, lstInProgress, lstReview, lstDone })
                lists[(string)lb.Tag] = lb;
            headers["backlog"] = lblColBacklog;
            headers["todo"] = lblColTodo;
            headers["in_progress"] = lblColInProgress;
            headers["review"] = lblColReview;
            headers["done"] = lblColDone;
        }

        private void BoardForm_Load(object sender, EventArgs e)
        {
            loading = true;
            try
            {
                Ui.BindCombo(cboWorkspace, Db.Query(
                    "SELECT id, name FROM WORKSPACE WHERE user_id = @user_id ORDER BY position, name",
                    Db.UserParam()), All);
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }
            loading = false;
            LoadBoard(null);
        }

        private void LoadBoard(Guid? reselect)
        {
            if (loading) return;
            foreach (ListBox lb in lists.Values) lb.Items.Clear();

            try
            {
                DataTable tasks = Db.Query(@"
                    SELECT id, title, status, priority, due_at
                    FROM TASK
                    WHERE user_id = @user_id
                      AND (@workspace_id IS NULL OR workspace_id = @workspace_id)
                      AND (status <> 'done' OR @show_older = 1
                           OR completed_at >= DATEADD(DAY, -7, SYSDATETIMEOFFSET()))
                    ORDER BY status, position",
                    Db.UserParam(), Db.PGuid("@workspace_id", Ui.SelectedGuid(cboWorkspace)),
                    Db.P("@show_older", chkShowOlder.Checked));

                foreach (DataRow r in tasks.Rows)
                {
                    var item = new BoardItem
                    {
                        Id = (Guid)r["id"],
                        Status = (string)r["status"],
                        Text = CardText(r)
                    };
                    ListBox lb = lists[item.Status];
                    lb.Items.Add(item);
                    if (reselect.HasValue && item.Id == reselect.Value) lb.SelectedItem = item;
                }
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }

            foreach (var pair in lists)
                headers[pair.Key].Text = ColumnTitles[pair.Key] + " (" + pair.Value.Items.Count + ")";
        }

        private static string CardText(DataRow r)
        {
            string priority = (string)r["priority"];
            string text = (priority == "urgent" ? "[URGENT] " : priority == "high" ? "[HIGH] " : "") + r["title"];

            if (r["due_at"] is DateTimeOffset && (string)r["status"] != "done")
            {
                var due = (DateTimeOffset)r["due_at"];
                text += "  -  due " + due.ToLocalTime().ToString("MMM d");
                if (due < DateTimeOffset.Now) text += " (OVERDUE)";
            }
            return text;
        }

        private void MoveTask(BoardItem item, string newStatus)
        {
            if (item == null || item.Status == newStatus) return;
            try
            {
                // Goes to the bottom of the new column. trg_task_timestamps fills completed_at for 'done'.
                Db.Execute(@"
                    UPDATE TASK
                    SET status = @status,
                        position = (SELECT ISNULL(MAX(position) + 1, 0) FROM TASK
                                    WHERE user_id = @user_id AND status = @status)
                    WHERE id = @id AND user_id = @user_id",
                    Db.PGuid("@id", item.Id), Db.UserParam(), Db.P("@status", newStatus));
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }
            LoadBoard(item.Id);
        }

        private BoardItem SelectedItem()
        {
            foreach (ListBox lb in lists.Values)
                if (lb.SelectedItem != null) return (BoardItem)lb.SelectedItem;
            return null;
        }

        private void MoveSelected(int direction)
        {
            BoardItem item = SelectedItem();
            if (item == null) { Ui.Error("Select a task on the board first."); return; }

            int index = Array.IndexOf(Ui.Statuses, item.Status) + direction;
            if (index < 0 || index >= Ui.Statuses.Length) return;
            MoveTask(item, Ui.Statuses[index]);
        }

        private void btnMoveLeft_Click(object sender, EventArgs e) { MoveSelected(-1); }
        private void btnMoveRight_Click(object sender, EventArgs e) { MoveSelected(+1); }
        private void btnRefresh_Click(object sender, EventArgs e) { LoadBoard(null); }
        private void filter_Changed(object sender, EventArgs e) { LoadBoard(null); }

        // Only one card can be selected across all columns.
        private void list_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (changingSelection) return;
            var current = (ListBox)sender;
            if (current.SelectedIndex < 0) return;

            changingSelection = true;
            foreach (ListBox lb in lists.Values)
                if (lb != current) lb.ClearSelected();
            changingSelection = false;
        }

        // ---------------- drag and drop between columns ----------------

        private void list_MouseDown(object sender, MouseEventArgs e)
        {
            var lb = (ListBox)sender;
            if (lb.IndexFromPoint(e.Location) == ListBox.NoMatches)
            {
                dragBox = Rectangle.Empty;
                return;
            }
            Size size = SystemInformation.DragSize;
            dragBox = new Rectangle(new Point(e.X - size.Width / 2, e.Y - size.Height / 2), size);
        }

        private void list_MouseMove(object sender, MouseEventArgs e)
        {
            if ((e.Button & MouseButtons.Left) == 0 || dragBox == Rectangle.Empty || dragBox.Contains(e.Location))
                return;

            var lb = (ListBox)sender;
            int index = lb.IndexFromPoint(dragBox.X + dragBox.Width / 2, dragBox.Y + dragBox.Height / 2);
            dragBox = Rectangle.Empty;
            if (index == ListBox.NoMatches) return;

            lb.DoDragDrop(lb.Items[index], DragDropEffects.Move);
        }

        private void list_DragOver(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(typeof(BoardItem)) ? DragDropEffects.Move : DragDropEffects.None;
        }

        private void list_DragDrop(object sender, DragEventArgs e)
        {
            var item = e.Data.GetData(typeof(BoardItem)) as BoardItem;
            MoveTask(item, (string)((ListBox)sender).Tag);
        }
    }
}
