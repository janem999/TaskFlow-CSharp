using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TaskFlow
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            if (email.Length == 0 || txtPassword.Text.Length == 0)
            {
                Ui.Error("Enter your email and password.");
                return;
            }

            try
            {
                DataTable user = Db.Query(
                    "SELECT id, encrypted_password FROM USERS WHERE email = @email",
                    Db.P("@email", email));

                if (user.Rows.Count == 0 ||
                    !PasswordHasher.Verify(txtPassword.Text, (string)user.Rows[0]["encrypted_password"]))
                {
                    Ui.Error("Invalid email or password.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                Session.Start((Guid)user.Rows[0]["id"], email);
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
                return;
            }

            // Open the dashboard. When it closes, either log out (show login again) or exit.
            txtPassword.Clear();
            Hide();
            using (var main = new MainForm())
            {
                main.ShowDialog();
                if (!main.LoggedOut)
                {
                    Close();
                    return;
                }
            }
            Session.End();
            Show();
            txtPassword.Focus();
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var form = new RegisterForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    txtEmail.Text = form.RegisteredEmail;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }
    }
}
