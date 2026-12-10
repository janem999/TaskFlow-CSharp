using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TaskFlow
{
    public partial class ProjectForm : Form
    {
        private Guid? selectedId;
        private string color;   // PROJECT.color is NULL-able: null = use the workspace color

        public ProjectForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void ProjectForm_Load(object sender, EventArgs e)
        {
            try
            {
                Ui.BindCombo(cboWorkspace, Db.Query(
                    "SELECT id, name FROM WORKSPACE WHERE user_id = @user_id ORDER BY position, name",
                    Db.UserParam()), null);
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }

            if (cboWorkspace.Items.Count == 0)
            {
                Ui.Error("Create a workspace first.");
                Close();
                return;
            }
            ClearFields();
            LoadGrid();
        }

        private void LoadGrid()
        {
            try
            {
                Ui.Bind(dgv, Db.Query(@"
                    SELECT p.id, p.workspace_id, p.name AS [Name], w.name AS [Workspace],
                           p.color AS [Color], p.archived AS [Archived],
                           (SELECT COUNT(*) FROM TASK t WHERE t.project_id = p.id) AS [Tasks],
                           p.created_at AS [Created]
                    FROM PROJECT p
                    JOIN WORKSPACE w ON w.id = p.workspace_id
                    WHERE p.user_id = @user_id
                      AND p.name LIKE @search
                      AND (@show_archived = 1 OR p.archived = 0)
                    ORDER BY w.position, p.name",
                    Db.UserParam(), Db.P("@search", Ui.Like(txtSearch.Text)),
                    Db.P("@show_archived", chkShowArchived.Checked)));
                dgv.ClearSelection();
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }
        }

        private bool ReadFields(out string name, out Guid workspaceId)
        {
            name = txtName.Text.Trim();
            workspaceId = Guid.Empty;
            Guid? ws = Ui.SelectedGuid(cboWorkspace);
            if (ws == null) { Ui.Error("Choose a workspace."); return false; }
            workspaceId = ws.Value;
            if (name.Length == 0) { Ui.Error("Name is required."); txtName.Focus(); return false; }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name; Guid workspaceId;
            if (!ReadFields(out name, out workspaceId)) return;
            try
            {
                Db.Execute(@"INSERT INTO PROJECT (user_id, workspace_id, name, color, archived)
                             VALUES (@user_id, @workspace_id, @name, @color, @archived)",
                    Db.UserParam(), Db.PGuid("@workspace_id", workspaceId), Db.P("@name", name),
                    Db.P("@color", color), Db.P("@archived", chkArchived.Checked));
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
            string name; Guid workspaceId;
            if (selectedId == null) { Ui.Error("Select a project first."); return; }
            if (!ReadFields(out name, out workspaceId)) return;
            try
            {
                // Moving a project to another workspace also moves its tasks,
                // so a task's project is always in the same workspace as the task.
                Db.Execute(@"
                    SET XACT_ABORT ON;
                    BEGIN TRANSACTION;
                        UPDATE PROJECT
                        SET workspace_id = @workspace_id, name = @name, color = @color, archived = @archived
                        WHERE id = @id AND user_id = @user_id;

                        UPDATE TASK SET workspace_id = @workspace_id
                        WHERE project_id = @id AND user_id = @user_id;
                    COMMIT TRANSACTION;",
                    Db.PGuid("@id", selectedId), Db.UserParam(), Db.PGuid("@workspace_id", workspaceId),
                    Db.P("@name", name), Db.P("@color", color), Db.P("@archived", chkArchived.Checked));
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
            DataRow row = Ui.SelectedRow(dgv);
            if (selectedId == null || row == null) { Ui.Error("Select a project first."); return; }

            if (!Ui.Confirm("Delete project \"" + row["Name"] + "\"?\n\n" +
                            "Its " + row["Tasks"] + " task(s) will be kept, just without a project.")) return;
            try
            {
                // TASK.project_id uses NO ACTION (SQL Server allows only one cascade path to TASK),
                // so clear it first, then delete the project.
                Db.Execute(@"
                    SET XACT_ABORT ON;
                    BEGIN TRANSACTION;
                        UPDATE TASK SET project_id = NULL WHERE project_id = @id AND user_id = @user_id;
                        DELETE FROM PROJECT WHERE id = @id AND user_id = @user_id;
                    COMMIT TRANSACTION;",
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

        private void btnColor_Click(object sender, EventArgs e)
        {
            color = Ui.PickColor(this, color ?? "#6B7280");
            pnlColor.BackColor = Ui.FromHex(color);
        }

        private void btnNoColor_Click(object sender, EventArgs e)
        {
            color = null;
            pnlColor.BackColor = Ui.FromHex(null);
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
            cboWorkspace.SelectedValue = (Guid)row["workspace_id"];
            txtName.Text = (string)row["Name"];
            color = row["Color"] as string;
            pnlColor.BackColor = Ui.FromHex(color);
            chkArchived.Checked = (bool)row["Archived"];
        }

        private void ClearFields()
        {
            selectedId = null;
            txtName.Clear();
            color = null;
            pnlColor.BackColor = Ui.FromHex(null);
            chkArchived.Checked = false;
            if (cboWorkspace.Items.Count > 0) cboWorkspace.SelectedIndex = 0;
            txtName.Focus();
        }
    }
}
