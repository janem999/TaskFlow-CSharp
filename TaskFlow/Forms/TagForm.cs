using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TaskFlow
{
    public partial class TagForm : Form
    {
        private Guid? selectedId;
        private string color = "#9CA3AF";   // DEFAULT in TAG.color

        public TagForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void TagForm_Load(object sender, EventArgs e)
        {
            ClearFields();
            LoadGrid();
        }

        private void LoadGrid()
        {
            try
            {
                Ui.Bind(dgv, Db.Query(@"
                    SELECT g.id, g.name AS [Name], g.color AS [Color],
                           (SELECT COUNT(*) FROM TASK_TAG tt WHERE tt.tag_id = g.id) AS [Used On Tasks]
                    FROM TAG g
                    WHERE g.user_id = @user_id AND g.name LIKE @search
                    ORDER BY g.name",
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
                Db.Execute("INSERT INTO TAG (user_id, name, color) VALUES (@user_id, @name, @color)",
                    Db.UserParam(), Db.P("@name", name), Db.P("@color", color));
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
            if (selectedId == null) { Ui.Error("Select a tag first."); return; }
            if (!ReadFields(out name)) return;
            try
            {
                Db.Execute("UPDATE TAG SET name = @name, color = @color WHERE id = @id AND user_id = @user_id",
                    Db.PGuid("@id", selectedId), Db.UserParam(), Db.P("@name", name), Db.P("@color", color));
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
            if (selectedId == null || row == null) { Ui.Error("Select a tag first."); return; }

            if (!Ui.Confirm("Delete tag \"" + row["Name"] + "\"?\n\n" +
                            "It will be removed from " + row["Used On Tasks"] + " task(s). The tasks are kept.")) return;
            try
            {
                Db.Execute("DELETE FROM TAG WHERE id = @id AND user_id = @user_id",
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
        }

        private void ClearFields()
        {
            selectedId = null;
            txtName.Clear();
            color = "#9CA3AF";
            pnlColor.BackColor = Ui.FromHex(color);
            txtName.Focus();
        }
    }
}
