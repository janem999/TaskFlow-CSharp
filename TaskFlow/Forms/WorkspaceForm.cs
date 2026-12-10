using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TaskFlow
{
    public partial class WorkspaceForm : Form
    {
        private Guid? selectedId;
        private string color = "#6B7280";   // DEFAULT in WORKSPACE.color

        public WorkspaceForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void WorkspaceForm_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadGrid();
        }

        private void LoadGrid()
        {
            try
            {
                Ui.Bind(dgv, Db.Query(@"
                    SELECT w.id, w.name AS [Name], w.color AS [Color], w.position AS [Position],
                           (SELECT COUNT(*) FROM PROJECT p WHERE p.workspace_id = w.id) AS [Projects],
                           (SELECT COUNT(*) FROM TASK t    WHERE t.workspace_id = w.id) AS [Tasks],
                           w.created_at AS [Created]
                    FROM WORKSPACE w
                    WHERE w.user_id = @user_id AND w.name LIKE @search
                    ORDER BY w.position, w.name",
                    Db.UserParam(), Db.P("@search", Ui.Like(txtSearch.Text))));
                dgv.ClearSelection();
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }
        }

        private bool ReadFields(out string name)
        {
            name = txtName.Text.Trim();
            if (name.Length == 0)
            {
                Ui.Error("Name is required.");
                txtName.Focus();
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name;
            if (!ReadFields(out name)) return;
            try
            {
                Db.Execute(@"INSERT INTO WORKSPACE (user_id, name, color, position)
                             VALUES (@user_id, @name, @color, @position)",
                    Db.UserParam(), Db.P("@name", name), Db.P("@color", color),
                    Db.P("@position", (int)nudPosition.Value));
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
            string name;
            if (selectedId == null) { Ui.Error("Select a workspace first."); return; }
            if (!ReadFields(out name)) return;
            try
            {
                Db.Execute(@"UPDATE WORKSPACE
                             SET name = @name, color = @color, position = @position
                             WHERE id = @id AND user_id = @user_id",
                    Db.PGuid("@id", selectedId), Db.UserParam(), Db.P("@name", name),
                    Db.P("@color", color), Db.P("@position", (int)nudPosition.Value));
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
            if (selectedId == null || row == null) { Ui.Error("Select a workspace first."); return; }

            if (!Ui.Confirm("Delete workspace \"" + row["Name"] + "\"?\n\n" +
                            "This also deletes its " + row["Projects"] + " project(s) and " +
                            row["Tasks"] + " task(s) (ON DELETE CASCADE).")) return;
            try
            {
                Db.Execute("DELETE FROM WORKSPACE WHERE id = @id AND user_id = @user_id",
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
            color = Ui.PickColor(this, color);
            pnlColor.BackColor = Ui.FromHex(color);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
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
            txtName.Text = (string)row["Name"];
            color = (string)row["Color"];
            pnlColor.BackColor = Ui.FromHex(color);
            nudPosition.Value = Math.Min((int)row["Position"], (int)nudPosition.Maximum);
        }

        private void ClearFields()
        {
            selectedId = null;
            txtName.Clear();
            color = "#6B7280";
            pnlColor.BackColor = Ui.FromHex(color);
            nudPosition.Value = 0;
            txtName.Focus();
        }
    }
}
