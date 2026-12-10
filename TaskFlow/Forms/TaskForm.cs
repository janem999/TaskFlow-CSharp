using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TaskFlow
{
    public partial class TaskForm : Form
    {
        private const string All = "(All)";
        private static readonly string[] DueFilters = { All, "Overdue", "Due today", "Due in 7 days", "No deadline" };

        private Guid? selectedId;
        private bool loading;   // stops filter events from firing while the form fills its combos

        /// <summary>An item in the Tags checklist.</summary>
        private class TagItem
        {
            public Guid Id;
            public string Name;
            public override string ToString() { return Name; }
        }

        public TaskForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void TaskForm_Load(object sender, EventArgs e)
        {
            loading = true;
            try
            {
                const string wsSql = "SELECT id, name FROM WORKSPACE WHERE user_id = @user_id ORDER BY position, name";
                Ui.BindCombo(cboWorkspace, Db.Query(wsSql, Db.UserParam()), null);
                Ui.BindCombo(cboFilterWorkspace, Db.Query(wsSql, Db.UserParam()), All);

                Ui.FillCombo(cboStatus, Ui.Statuses, null);
                Ui.FillCombo(cboPriority, Ui.Priorities, null);
                Ui.FillCombo(cboFilterStatus, Ui.Statuses, All);
                Ui.FillCombo(cboFilterPriority, Ui.Priorities, All);
                Ui.FillCombo(cboFilterDue, DueFilters, null);

                clbTags.Items.Clear();
                foreach (DataRow r in Db.Query("SELECT id, name FROM TAG WHERE user_id = @user_id ORDER BY name",
                                               Db.UserParam()).Rows)
                {
                    clbTags.Items.Add(new TagItem { Id = (Guid)r["id"], Name = (string)r["name"] });
                }
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }
            loading = false;

            if (cboWorkspace.Items.Count == 0)
            {
                Ui.Error("Create a workspace first.");
                Close();
                return;
            }

            dgv.CellFormatting += dgv_CellFormatting;
            ClearFields();
            LoadGrid();
        }

        // ---------------------------------------------------------------- grid

        private void LoadGrid()
        {
            if (loading) return;

            int due = Array.IndexOf(DueFilters, cboFilterDue.SelectedItem as string);
            try
            {
                Ui.Bind(dgv, Db.Query(@"
                    SELECT t.id, t.workspace_id, t.project_id, t.description,
                           t.title     AS [Title],
                           w.name      AS [Workspace],
                           p.name      AS [Project],
                           t.status    AS [Status],
                           t.priority  AS [Priority],
                           t.due_at    AS [Due],
                           CONCAT((SELECT COUNT(*) FROM SUBTASK s WHERE s.task_id = t.id AND s.done = 1), '/',
                                  (SELECT COUNT(*) FROM SUBTASK s WHERE s.task_id = t.id)) AS [Subtasks],
                           (SELECT STRING_AGG(g.name, ', ')
                              FROM TASK_TAG tt JOIN TAG g ON g.id = tt.tag_id
                             WHERE tt.task_id = t.id) AS [Tags],
                           t.completed_at AS [Completed]
                    FROM TASK t
                    JOIN WORKSPACE w      ON w.id = t.workspace_id
                    LEFT JOIN PROJECT p   ON p.id = t.project_id
                    WHERE t.user_id = @user_id
                      AND (@workspace_id IS NULL OR t.workspace_id = @workspace_id)
                      AND (@status   IS NULL OR t.status   = @status)
                      AND (@priority IS NULL OR t.priority = @priority)
                      AND t.title LIKE @search
                      AND (   @due = 0
                           OR (@due = 1 AND t.status <> 'done' AND t.due_at < SYSDATETIMEOFFSET())
                           OR (@due = 2 AND CAST(t.due_at AS DATE) = CAST(SYSDATETIMEOFFSET() AS DATE))
                           OR (@due = 3 AND t.due_at >= SYSDATETIMEOFFSET()
                                        AND t.due_at <  DATEADD(DAY, 7, SYSDATETIMEOFFSET()))
                           OR (@due = 4 AND t.due_at IS NULL))
                    ORDER BY CASE WHEN t.due_at IS NULL THEN 1 ELSE 0 END, t.due_at, t.title",
                    Db.UserParam(),
                    Db.PGuid("@workspace_id", Ui.SelectedGuid(cboFilterWorkspace)),
                    Db.P("@status", Ui.SelectedText(cboFilterStatus, All)),
                    Db.P("@priority", Ui.SelectedText(cboFilterPriority, All)),
                    Db.P("@search", Ui.Like(txtSearch.Text)),
                    Db.P("@due", Math.Max(due, 0))));
                dgv.ClearSelection();
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }
        }

        // Overdue tasks are shown in red.
        private void dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var view = dgv.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (view == null) return;

            object due = view.Row["Due"];
            if (due is DateTimeOffset && (DateTimeOffset)due < DateTimeOffset.Now && (string)view.Row["Status"] != "done")
            {
                e.CellStyle.ForeColor = Color.Firebrick;
            }
        }

        private void filter_Changed(object sender, EventArgs e)
        {
            LoadGrid();
        }

        // Clicking a cell always loads that row into the fields.
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) dgv_SelectionChanged(sender, EventArgs.Empty);
        }

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            // Only react to the user clicking a row, not to the grid being reloaded.
            if (!dgv.Focused) return;
            DataRow row = Ui.SelectedRow(dgv);
            if (row == null) return;

            selectedId = (Guid)row["id"];
            txtTitle.Text = (string)row["Title"];
            txtDescription.Text = row["description"] as string ?? "";

            Guid workspaceId = (Guid)row["workspace_id"];
            Guid? projectId = row["project_id"] is Guid ? (Guid?)row["project_id"] : null;
            cboWorkspace.SelectedValue = workspaceId;
            LoadProjects(workspaceId, projectId);

            cboStatus.SelectedItem = (string)row["Status"];
            cboPriority.SelectedItem = (string)row["Priority"];

            if (row["Due"] is DateTimeOffset)
            {
                dtpDue.Value = ((DateTimeOffset)row["Due"]).LocalDateTime;
                dtpDue.Checked = true;
            }
            else
            {
                dtpDue.Checked = false;
            }

            LoadTaskTags(selectedId.Value);
        }

        // ------------------------------------------------------------ combos

        private void cboWorkspace_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading) return;
            LoadProjects(Ui.SelectedGuid(cboWorkspace), null);
        }

        /// <summary>Only shows projects of the chosen workspace, so a task's project
        /// is always in the same workspace as the task.</summary>
        private void LoadProjects(Guid? workspaceId, Guid? selectProject)
        {
            try
            {
                DataTable projects = Db.Query(@"
                    SELECT id, name FROM PROJECT
                    WHERE user_id = @user_id AND workspace_id = @workspace_id
                      AND (archived = 0 OR id = @keep)
                    ORDER BY name",
                    Db.UserParam(), Db.PGuid("@workspace_id", workspaceId), Db.PGuid("@keep", selectProject));
                Ui.BindCombo(cboProject, projects, "(None)");

                if (selectProject.HasValue) cboProject.SelectedValue = selectProject.Value;
                else cboProject.SelectedIndex = 0;
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }
        }

        private void LoadTaskTags(Guid taskId)
        {
            var tagIds = new HashSet<Guid>();
            try
            {
                foreach (DataRow r in Db.Query("SELECT tag_id FROM TASK_TAG WHERE task_id = @id",
                                               Db.PGuid("@id", taskId)).Rows)
                {
                    tagIds.Add((Guid)r["tag_id"]);
                }
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }

            for (int i = 0; i < clbTags.Items.Count; i++)
            {
                clbTags.SetItemChecked(i, tagIds.Contains(((TagItem)clbTags.Items[i]).Id));
            }
        }

        // ------------------------------------------------------------ save

        /// <summary>Reads the form into SQL parameters. Returns null if something is missing.</summary>
        private List<SqlParameter> ReadFields(Guid taskId)
        {
            string title = txtTitle.Text.Trim();
            Guid? workspaceId = Ui.SelectedGuid(cboWorkspace);

            if (title.Length == 0) { Ui.Error("Title is required."); txtTitle.Focus(); return null; }
            if (workspaceId == null) { Ui.Error("Choose a workspace."); return null; }

            DateTimeOffset? due = null;
            if (dtpDue.Checked)
            {
                DateTime v = dtpDue.Value;
                due = new DateTimeOffset(new DateTime(v.Year, v.Month, v.Day, v.Hour, v.Minute, 0));
            }

            string description = txtDescription.Text.Trim();
            return new List<SqlParameter>
            {
                Db.PGuid("@id", taskId),
                Db.UserParam(),
                Db.PGuid("@workspace_id", workspaceId),
                Db.PGuid("@project_id", Ui.SelectedGuid(cboProject)),
                Db.P("@title", title),
                Db.P("@description", description.Length == 0 ? null : description),
                Db.P("@status", (string)cboStatus.SelectedItem),
                Db.P("@priority", (string)cboPriority.SelectedItem),
                Db.PDate("@due_at", due)
            };
        }

        /// <summary>SQL that replaces the task's rows in TASK_TAG with the checked tags.</summary>
        private string TagSql(List<SqlParameter> parameters)
        {
            string sql = "DELETE FROM TASK_TAG WHERE task_id = @id;\n";
            for (int i = 0; i < clbTags.CheckedItems.Count; i++)
            {
                sql += "INSERT INTO TASK_TAG (task_id, tag_id) VALUES (@id, @tag" + i + ");\n";
                parameters.Add(Db.PGuid("@tag" + i, ((TagItem)clbTags.CheckedItems[i]).Id));
            }
            return sql;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            List<SqlParameter> p = ReadFields(Guid.NewGuid());
            if (p == null) return;
            try
            {
                // New task goes to the bottom of its Kanban column (position = max + 1).
                // completed_at / updated_at are set by trigger trg_task_timestamps.
                Db.Execute(@"
                    SET XACT_ABORT ON;
                    BEGIN TRANSACTION;
                        INSERT INTO TASK (id, user_id, workspace_id, project_id, title, description,
                                          status, priority, due_at, position)
                        SELECT @id, @user_id, @workspace_id, @project_id, @title, @description,
                               @status, @priority, @due_at, ISNULL(MAX(position) + 1, 0)
                        FROM TASK WHERE user_id = @user_id AND status = @status;
                        " + TagSql(p) + @"
                    COMMIT TRANSACTION;", p.ToArray());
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
            if (selectedId == null) { Ui.Error("Select a task first."); return; }
            List<SqlParameter> p = ReadFields(selectedId.Value);
            if (p == null) return;
            try
            {
                Db.Execute(@"
                    SET XACT_ABORT ON;
                    BEGIN TRANSACTION;
                        UPDATE TASK
                        SET workspace_id = @workspace_id,
                            project_id   = @project_id,
                            title        = @title,
                            description  = @description,
                            priority     = @priority,
                            due_at       = @due_at,
                            position     = CASE WHEN status = @status THEN position
                                                ELSE (SELECT ISNULL(MAX(position) + 1, 0) FROM TASK
                                                      WHERE user_id = @user_id AND status = @status) END,
                            status       = @status
                        WHERE id = @id AND user_id = @user_id;
                        " + TagSql(p) + @"
                    COMMIT TRANSACTION;", p.ToArray());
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
            if (selectedId == null) { Ui.Error("Select a task first."); return; }
            if (!Ui.Confirm("Delete task \"" + txtTitle.Text + "\"?\n\nIts subtasks and tag links are deleted too.")) return;
            try
            {
                Db.Execute("DELETE FROM TASK WHERE id = @id AND user_id = @user_id",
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

        private void btnSubtasks_Click(object sender, EventArgs e)
        {
            if (selectedId == null) { Ui.Error("Select a task first."); return; }
            using (var f = new SubtaskForm(selectedId.Value, txtTitle.Text))
            {
                f.ShowDialog(this);
            }
            LoadGrid();
        }

        private void ClearFields()
        {
            selectedId = null;
            txtTitle.Clear();
            txtDescription.Clear();
            cboWorkspace.SelectedIndex = 0;
            LoadProjects(Ui.SelectedGuid(cboWorkspace), null);
            cboStatus.SelectedItem = "todo";       // DEFAULT in TASK.status
            cboPriority.SelectedItem = "medium";   // DEFAULT in TASK.priority
            dtpDue.Value = DateTime.Today.AddDays(1).AddMinutes(-1);
            dtpDue.Checked = false;
            for (int i = 0; i < clbTags.Items.Count; i++) clbTags.SetItemChecked(i, false);
            txtTitle.Focus();
        }
    }
}
