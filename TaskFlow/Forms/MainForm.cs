using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TaskFlow
{
    public partial class MainForm : Form
    {
        /// <summary>True when the user clicked Log Out (go back to the login screen).</summary>
        public bool LoggedOut { get; private set; }

        public MainForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            lblUser.Text = "Signed in as " + Session.Email;
        }

        // Refreshes every time the dashboard gets focus again (e.g. after closing the Tasks form).
        private bool loadingDashboard;
        private bool connectionFailed;

        private void MainForm_Activated(object sender, EventArgs e)
        {
            // Guard: closing an error message re-activates the form, which must not reload again.
            if (loadingDashboard || connectionFailed) return;
            loadingDashboard = true;
            try { LoadDashboard(); }
            finally { loadingDashboard = false; }
        }

        private void LoadDashboard()
        {
            try
            {
                DataTable stats = Db.Query(@"
                    SELECT
                      ISNULL(SUM(CASE WHEN status <> 'done' THEN 1 ELSE 0 END), 0) AS open_tasks,
                      ISNULL(SUM(CASE WHEN status <> 'done' AND due_at < SYSDATETIMEOFFSET()
                                      THEN 1 ELSE 0 END), 0) AS overdue,
                      ISNULL(SUM(CASE WHEN status <> 'done' AND due_at >= SYSDATETIMEOFFSET()
                                       AND due_at < DATEADD(DAY, 7, SYSDATETIMEOFFSET())
                                      THEN 1 ELSE 0 END), 0) AS due_week,
                      ISNULL(SUM(CASE WHEN status = 'done'
                                       AND completed_at >= DATEADD(DAY, -7, SYSDATETIMEOFFSET())
                                      THEN 1 ELSE 0 END), 0) AS done_week
                    FROM TASK
                    WHERE user_id = @user_id", Db.UserParam());

                DataRow r = stats.Rows[0];
                lblOpenValue.Text = r["open_tasks"].ToString();
                lblOverdueValue.Text = r["overdue"].ToString();
                lblDueWeekValue.Text = r["due_week"].ToString();
                lblDoneWeekValue.Text = r["done_week"].ToString();
                lblOverdueValue.ForeColor = (int)r["overdue"] > 0 ? System.Drawing.Color.Firebrick : System.Drawing.Color.Black;

                // Study vs Work split of open tasks
                DataTable split = Db.Query(@"
                    SELECT w.name, COUNT(t.id) AS open_tasks
                    FROM WORKSPACE w
                    LEFT JOIN TASK t ON t.workspace_id = w.id AND t.status <> 'done'
                    WHERE w.user_id = @user_id
                    GROUP BY w.name, w.position
                    ORDER BY w.position, w.name", Db.UserParam());

                var parts = new List<string>();
                foreach (DataRow row in split.Rows)
                    parts.Add(row["name"] + ": " + row["open_tasks"]);
                lblSplit.Text = "Open tasks by workspace:   " + (parts.Count == 0 ? "none" : string.Join("   |   ", parts));

                // Next 15 deadlines
                Ui.Bind(dgvUpcoming, Db.Query(@"
                    SELECT TOP 15
                           t.id, t.title AS [Task], w.name AS [Workspace], p.name AS [Project],
                           t.status AS [Status], t.priority AS [Priority], t.due_at AS [Due]
                    FROM TASK t
                    JOIN WORKSPACE w ON w.id = t.workspace_id
                    LEFT JOIN PROJECT p ON p.id = t.project_id
                    WHERE t.user_id = @user_id AND t.status <> 'done' AND t.due_at IS NOT NULL
                    ORDER BY t.due_at", Db.UserParam()));
            }
            catch (SqlException ex)
            {
                connectionFailed = true;
                Ui.DbError(ex);
            }
        }

        private void btnBoard_Click(object sender, EventArgs e)
        {
            using (var f = new BoardForm()) f.ShowDialog(this);
        }

        private void btnTasks_Click(object sender, EventArgs e)
        {
            using (var f = new TaskForm()) f.ShowDialog(this);
        }

        private void btnWorkspaces_Click(object sender, EventArgs e)
        {
            using (var f = new WorkspaceForm()) f.ShowDialog(this);
        }

        private void btnProjects_Click(object sender, EventArgs e)
        {
            using (var f = new ProjectForm()) f.ShowDialog(this);
        }

        private void btnTags_Click(object sender, EventArgs e)
        {
            using (var f = new TagForm()) f.ShowDialog(this);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoggedOut = true;
            Close();
        }
    }
}
