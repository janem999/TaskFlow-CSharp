using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TaskFlow
{
    public partial class RegisterForm : Form
    {
        public string RegisteredEmail { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim().ToLowerInvariant();

            // Same rule as CHECK constraint on USERS.email: something@something.something
            int at = email.IndexOf('@');
            if (at < 1 || email.LastIndexOf('.') < at + 2 || email.EndsWith(".") || email.Length > 254)
            {
                Ui.Error("Enter a valid email address.");
                txtEmail.Focus();
                return;
            }
            if (txtPassword.Text.Length < 8)
            {
                Ui.Error("Password must be at least 8 characters.");
                txtPassword.Focus();
                return;
            }
            if (txtPassword.Text != txtConfirm.Text)
            {
                Ui.Error("Passwords do not match.");
                txtConfirm.Focus();
                return;
            }

            try
            {
                int exists = (int)Db.Scalar("SELECT COUNT(*) FROM USERS WHERE email = @email", Db.P("@email", email));
                if (exists > 0)
                {
                    Ui.Error("An account with this email already exists.");
                    return;
                }

                // Create the user and the default Study / Work workspaces in one transaction.
                Guid userId = Guid.NewGuid();
                Db.Execute(@"
                    SET XACT_ABORT ON;
                    BEGIN TRANSACTION;
                        INSERT INTO USERS (id, email, encrypted_password)
                        VALUES (@id, @email, @password);

                        INSERT INTO WORKSPACE (user_id, name, color, position) VALUES
                            (@id, N'Study', '#4B5563', 0),
                            (@id, N'Work',  '#9CA3AF', 1);
                    COMMIT TRANSACTION;",
                    Db.PGuid("@id", userId),
                    Db.P("@email", email),
                    Db.P("@password", PasswordHasher.Hash(txtPassword.Text)));

                RegisteredEmail = email;
                Ui.Info("Account created. You can now log in.");
                DialogResult = DialogResult.OK;
            }
            catch (SqlException ex)
            {
                Ui.DbError(ex);
            }
        }
    }
}
