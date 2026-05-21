// Forms/PasswordRecoveryForm.cs
// Simulates password recovery via email verification.
// Step 1: Enter email → system generates a code (shows it on screen as demo)
// Step 2: Enter the code → enter new password → save

using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BookstoreApp.Database;

namespace BookstoreApp.Forms
{
    public class PasswordRecoveryForm : Form
    {
        // --- Step 1 controls ---
        private Label lblTitle, lblEmail, lblStep1;
        private TextBox txtEmail;
        private Button btnSendCode;

        // --- Step 2 controls (hidden at start) ---
        private Label lblStep2, lblCode, lblNewPass, lblConfirmPass;
        private TextBox txtCode, txtNewPass, txtConfirmPass;
        private Button btnResetPassword;

        // Stores the generated code temporarily
        private string generatedCode = "";

        public PasswordRecoveryForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Password Recovery";
            this.Size = new Size(400, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Title
            lblTitle = new Label
            {
                Text = "🔒 Password Recovery",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                AutoSize = true,
                Location = new Point(90, 20)
            };

            // Step 1 panel
            lblStep1 = new Label
            {
                Text = "STEP 1: Enter your registered email",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(40, 70)
            };
            lblEmail = new Label
            {
                Text = "Email Address:",
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(40, 100)
            };
            txtEmail = new TextBox
            {
                Location = new Point(40, 125),
                Size = new Size(310, 30),
                Font = new Font("Segoe UI", 10)
            };
            btnSendCode = new Button
            {
                Text = "SEND VERIFICATION CODE",
                Location = new Point(40, 170),
                Size = new Size(310, 38),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSendCode.Click += BtnSendCode_Click;

            // Step 2 panel (hidden initially)
            lblStep2 = new Label
            {
                Text = "STEP 2: Enter the code and set new password",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(40, 230),
                Visible = false
            };
            lblCode = new Label
            {
                Text = "Verification Code:",
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(40, 260),
                Visible = false
            };
            txtCode = new TextBox
            {
                Location = new Point(40, 285),
                Size = new Size(310, 30),
                Font = new Font("Segoe UI", 10),
                Visible = false
            };
            lblNewPass = new Label
            {
                Text = "New Password:",
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(40, 325),
                Visible = false
            };
            txtNewPass = new TextBox
            {
                Location = new Point(40, 350),
                Size = new Size(310, 30),
                Font = new Font("Segoe UI", 10),
                PasswordChar = '●',
                Visible = false
            };
            lblConfirmPass = new Label
            {
                Text = "Confirm New Password:",
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(40, 390),
                Visible = false
            };
            txtConfirmPass = new TextBox
            {
                Location = new Point(40, 415),
                Size = new Size(310, 30),
                Font = new Font("Segoe UI", 10),
                PasswordChar = '●',
                Visible = false
            };
            btnResetPassword = new Button
            {
                Text = "RESET PASSWORD",
                Location = new Point(40, 460),
                Size = new Size(310, 38),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = false
            };
            btnResetPassword.Click += BtnResetPassword_Click;

            // Add all controls
            this.Controls.AddRange(new Control[]
            {
                lblTitle,
                lblStep1, lblEmail, txtEmail, btnSendCode,
                lblStep2, lblCode, txtCode,
                lblNewPass, txtNewPass,
                lblConfirmPass, txtConfirmPass,
                btnResetPassword
            });
        }

        // STEP 1: Check if email exists and generate a code
        private void BtnSendCode_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter your email address.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    // Check if email exists in the users table
                    string sql = "SELECT user_id FROM users WHERE email = @email AND is_active = 1";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@email", email);
                    object result = cmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("No account found with that email address.", "Not Found",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Generate a random 6-digit code
                    Random rnd = new Random();
                    generatedCode = rnd.Next(100000, 999999).ToString();

                    // Save the code to the database so we can verify it later
                    string updateSql = "UPDATE users SET reset_code = @code WHERE email = @email";
                    MySqlCommand updateCmd = new MySqlCommand(updateSql, conn);
                    updateCmd.Parameters.AddWithValue("@code", generatedCode);
                    updateCmd.Parameters.AddWithValue("@email", email);
                    updateCmd.ExecuteNonQuery();

                    // In real app, you'd send email. For demo, we show the code.
                    MessageBox.Show($"[DEMO MODE] Your verification code is:\n\n{generatedCode}\n\n" +
                                    "(In a real app, this would be sent to your email.)",
                                    "Verification Code", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Show Step 2 controls
                    ShowStep2Controls();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Make Step 2 controls visible and resize the form
        private void ShowStep2Controls()
        {
            this.Height = 560;
            lblStep2.Visible = true;
            lblCode.Visible = true;
            txtCode.Visible = true;
            lblNewPass.Visible = true;
            txtNewPass.Visible = true;
            lblConfirmPass.Visible = true;
            txtConfirmPass.Visible = true;
            btnResetPassword.Visible = true;
        }

        // STEP 2: Verify code and update password
        private void BtnResetPassword_Click(object sender, EventArgs e)
        {
            string email      = txtEmail.Text.Trim();
            string code       = txtCode.Text.Trim();
            string newPass    = txtNewPass.Text.Trim();
            string confirmPass = txtConfirmPass.Text.Trim();

            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
            {
                MessageBox.Show("Please fill in all fields.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("Passwords do not match.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (code != generatedCode)
            {
                MessageBox.Show("Invalid verification code.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    // Update the password and clear the reset code
                    string sql = "UPDATE users SET password = @pass, reset_code = NULL WHERE email = @email";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@pass", newPass);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Password reset successfully! You can now log in.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
