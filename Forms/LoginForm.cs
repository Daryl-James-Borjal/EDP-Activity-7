// Forms/LoginForm.cs
// This is the first form the user sees.
// It checks the username and password against the database.

using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BookstoreApp.Database;

namespace BookstoreApp.Forms
{
    public class LoginForm : Form
    {
        // --- Controls ---
        private Label lblTitle, lblUsername, lblPassword, lblStatus;
        private TextBox txtUsername, txtPassword;
        private Button btnLogin;
        private LinkLabel lnkForgotPassword;

        // This stores the logged-in username so other forms can use it
        public static string LoggedInUser = "";
        public static string LoggedInRole = "";

        public LoginForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Form settings
            this.Text = "Bookstore - Login";
            this.Size = new Size(400, 380);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Title label
            lblTitle = new Label
            {
                Text = "📚 Bookstore System",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                AutoSize = true,
                Location = new Point(80, 30)
            };

            // Username label and textbox
            lblUsername = new Label
            {
                Text = "Username:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(60, 110),
                AutoSize = true
            };
            txtUsername = new TextBox
            {
                Location = new Point(60, 135),
                Size = new Size(280, 30),
                Font = new Font("Segoe UI", 10)
            };

            // Password label and textbox
            lblPassword = new Label
            {
                Text = "Password:",
                Font = new Font("Segoe UI", 10),
                Location = new Point(60, 175),
                AutoSize = true
            };
            txtPassword = new TextBox
            {
                Location = new Point(60, 200),
                Size = new Size(280, 30),
                Font = new Font("Segoe UI", 10),
                PasswordChar = '●'   // hides the password characters
            };

            // Login button
            btnLogin = new Button
            {
                Text = "LOGIN",
                Location = new Point(60, 250),
                Size = new Size(280, 40),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.Click += BtnLogin_Click;

            // Forgot password link
            lnkForgotPassword = new LinkLabel
            {
                Text = "Forgot Password?",
                Location = new Point(140, 300),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };
            lnkForgotPassword.Click += LnkForgotPassword_Click;

            // Status label (shows error messages)
            lblStatus = new Label
            {
                Text = "",
                Location = new Point(60, 320),
                Size = new Size(280, 20),
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 9),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Add all controls to the form
            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblUsername, txtUsername,
                lblPassword, txtPassword,
                btnLogin, lnkForgotPassword, lblStatus
            });
        }

        // Called when the Login button is clicked
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Basic validation - make sure fields are not empty
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblStatus.Text = "Please enter username and password.";
                return;
            }

            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    // SQL query: find user with matching username and password
                    // AND is_active = 1 means only active accounts can log in
                    string sql = "SELECT username, role FROM users " +
                                 "WHERE username = @u AND password = @p AND is_active = 1";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Login successful - save the logged-in user info
                        LoggedInUser = reader["username"].ToString();
                        LoggedInRole = reader["role"].ToString();
                        reader.Close();

                        // Open the Dashboard and close the Login form
                        DashboardForm dashboard = new DashboardForm();
                        dashboard.Show();
                        this.Hide();
                    }
                    else
                    {
                        lblStatus.Text = "Invalid username/password or account is inactive.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Called when "Forgot Password?" is clicked
        private void LnkForgotPassword_Click(object sender, EventArgs e)
        {
            PasswordRecoveryForm prf = new PasswordRecoveryForm();
            prf.ShowDialog(); // ShowDialog means it opens on top of LoginForm
        }
    }
}
