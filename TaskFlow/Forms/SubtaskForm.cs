using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TaskFlow
{
    public partial class SubtaskForm : Form
    {
        private readonly Guid taskId;
        private Guid? selectedId;

        // Needed by the Visual Studio designer.
        public SubtaskForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        public SubtaskForm(Guid taskId, string taskTitle) : this()
        {
            this.taskId = taskId;
            lblTask.Text = "Task: " + taskTitle;
        }

        private void SubtaskForm_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadGrid();
        }

        private void LoadGrid()
        {
            try
            {
                DataTable rows = Db.Query(@"
                    SELECT id, title AS [Step], done AS [Done], position AS [Order]
                    FROM SUBTASK
                    WHERE task_id = @task_id AND user_id = @user_id
                    ORDER BY position",
                    Db.PGuid("@task_id", taskId), Db.UserParam());
                Ui.Bind(dgv, rows);
                dgv.ClearSelection();

                int done = 0;
                foreach (DataRow r in rows.Rows) if ((bool)r["Done"]) done++;
                lblProgress.Text = "Progress: " + done + "/" + rows.Rows.Count + " steps done";
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }
        }

        private bool ReadFields(out string title)
        {
            title = txtTitle.Text.Trim();
            if (title.Length == 0)
            {
                Ui.Error("Step text is required.");
                txtTitle.Focus();
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string title;
            if (!ReadFields(out title)) return;
            try
            {
                // New step goes to the end of the checklist.
                Db.Execute(@"
                    INSERT INTO SUBTASK (user_id, task_id, title, done, position)
                    SELECT @user_id, @task_id, @title, @done, ISNULL(MAX(position) + 1, 0)
                    FROM SUBTASK WHERE task_id = @task_id",
                    Db.UserParam(), Db.PGuid("@task_id", taskId), Db.P("@title", title), Db.P("@done", chkDone.Checked));
                ClearFields();
                LoadGrid();
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string title;
            if (selectedId == null) { Ui.Error("Select a step first."); return; }
            if (!ReadFields(out title)) return;
            try
            {
                Db.Execute("UPDATE SUBTASK SET title = @title, done = @done WHERE id = @id AND user_id = @user_id",
                    Db.PGuid("@id", selectedId), Db.UserParam(), Db.P("@title", title), Db.P("@done", chkDone.Checked));
                ClearFields();
                LoadGrid();
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == null) { Ui.Error("Select a step first."); return; }
            if (!Ui.Confirm("Delete step \"" + txtTitle.Text + "\"?")) return;
            try
            {
                Db.Execute("DELETE FROM SUBTASK WHERE id = @id AND user_id = @user_id",
                    Db.PGuid("@id", selectedId), Db.UserParam());
                ClearFields();
                LoadGrid();
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgv.ClearSelection();
        }

        // Clicking a cell always loads that row into the fields.
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) dgv_SelectionChanged(sender, EventArgs.Empty);
        }

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (!dgv.Focused) return;
            DataRow row = Ui.SelectedRow(dgv);
            if (row == null) return;

            selectedId = (Guid)row["id"];
            txtTitle.Text = (string)row["Step"];
            chkDone.Checked = (bool)row["Done"];
        }

        private void ClearFields()
        {
            selectedId = null;
            txtTitle.Clear();
            chkDone.Checked = false;
            txtTitle.Focus();
        }
    }
}
