// Forms/UserManagementForm.cs
// Handles: View users list, Add user, Edit user, Toggle Active/Inactive, Search

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BookstoreApp.Database;

namespace BookstoreApp.Forms
{
    public class UserManagementForm : Form
    {
        // Top section - search
        private Label lblTitle, lblSearch;
        private TextBox txtSearch;
        private Button btnSearch, btnRefresh;

        // DataGridView to display users
        private DataGridView dgvUsers;

        // Bottom section - form for add/edit
        private Label lblUsername, lblPassword, lblEmail, lblFullName, lblRole;
        private TextBox txtUsername, txtPassword, txtEmail, txtFullName;
        private ComboBox cmbRole;
        private Button btnAdd, btnUpdate, btnToggleActive, btnClear;

        // Stores the selected user_id when editing
        private int selectedUserId = -1;

        public UserManagementForm()
        {
            InitializeComponents();
            LoadUsers(""); // load all users on startup
        }

        private void InitializeComponents()
        {
            this.Text = "User Management";
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Title
            lblTitle = new Label
            {
                Text = "👤 User Management",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            // Search bar
            lblSearch = new Label { Text = "Search:", Font = new Font("Segoe UI", 10), Location = new Point(20, 60), AutoSize = true };
            txtSearch  = new TextBox { Location = new Point(80, 57), Size = new Size(250, 28), Font = new Font("Segoe UI", 10) };
            btnSearch  = MakeButton("Search", 340, 55, Color.FromArgb(41, 128, 185), 90);
            btnRefresh = MakeButton("Refresh", 440, 55, Color.Gray, 90);

            btnSearch.Click  += (s, e) => LoadUsers(txtSearch.Text.Trim());
            btnRefresh.Click += (s, e) => { txtSearch.Text = ""; LoadUsers(""); };

            // DataGridView
            dgvUsers = new DataGridView
            {
                Location = new Point(20, 95),
                Size = new Size(850, 230),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvUsers.CellClick += DgvUsers_CellClick; // when user clicks a row

            // --- Input form below the grid ---
            int fx = 20, fy = 345, fw = 200, fh = 28, gap = 55;

            lblUsername = MakeLabel("Username:", fx, fy);
            txtUsername = new TextBox { Location = new Point(fx, fy + 22), Size = new Size(fw, fh), Font = new Font("Segoe UI", 10) };

            lblPassword = MakeLabel("Password:", fx + fw + 20, fy);
            txtPassword = new TextBox { Location = new Point(fx + fw + 20, fy + 22), Size = new Size(fw, fh), Font = new Font("Segoe UI", 10) };

            lblEmail = MakeLabel("Email:", fx, fy + gap);
            txtEmail = new TextBox { Location = new Point(fx, fy + gap + 22), Size = new Size(fw, fh), Font = new Font("Segoe UI", 10) };

            lblFullName = MakeLabel("Full Name:", fx + fw + 20, fy + gap);
            txtFullName = new TextBox { Location = new Point(fx + fw + 20, fy + gap + 22), Size = new Size(fw, fh), Font = new Font("Segoe UI", 10) };

            lblRole = MakeLabel("Role:", fx + (fw + 20) * 2, fy);
            cmbRole = new ComboBox
            {
                Location = new Point(fx + (fw + 20) * 2, fy + 22),
                Size = new Size(120, fh),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRole.Items.AddRange(new string[] { "Admin", "Staff" });
            cmbRole.SelectedIndex = 1; // default to Staff

            // Action buttons
            btnAdd          = MakeButton("Add User",        fx,           fy + gap * 2 + 10, Color.FromArgb(39, 174, 96),  120);
            btnUpdate       = MakeButton("Update User",     fx + 130,     fy + gap * 2 + 10, Color.FromArgb(41, 128, 185), 130);
            btnToggleActive = MakeButton("Toggle Active",   fx + 270,     fy + gap * 2 + 10, Color.FromArgb(230, 126, 34), 130);
            btnClear        = MakeButton("Clear Fields",    fx + 410,     fy + gap * 2 + 10, Color.Gray,                   120);

            btnAdd.Click          += BtnAdd_Click;
            btnUpdate.Click       += BtnUpdate_Click;
            btnToggleActive.Click += BtnToggleActive_Click;
            btnClear.Click        += (s, e) => ClearFields();

            // Add everything to form
            this.Controls.AddRange(new Control[]
            {
                lblTitle,
                lblSearch, txtSearch, btnSearch, btnRefresh,
                dgvUsers,
                lblUsername, txtUsername, lblPassword, txtPassword,
                lblEmail, txtEmail, lblFullName, txtFullName,
                lblRole, cmbRole,
                btnAdd, btnUpdate, btnToggleActive, btnClear
            });
        }

        // Loads users from database into the grid
        // If keyword is provided, searches by username or full_name
        private void LoadUsers(string keyword)
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = @"SELECT user_id AS 'ID', username AS 'Username',
                                   full_name AS 'Full Name', email AS 'Email',
                                   role AS 'Role',
                                   IF(is_active=1,'Active','Inactive') AS 'Status'
                                   FROM users
                                   WHERE username LIKE @kw OR full_name LIKE @kw
                                   ORDER BY user_id";

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvUsers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message);
            }
        }

        // When a row is clicked, fill the input fields for editing
        private void DgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

            selectedUserId    = Convert.ToInt32(row.Cells["ID"].Value);
            txtUsername.Text  = row.Cells["Username"].Value.ToString();
            txtPassword.Text  = ""; // don't show password
            txtFullName.Text  = row.Cells["Full Name"].Value.ToString();
            txtEmail.Text     = row.Cells["Email"].Value.ToString();
            cmbRole.Text      = row.Cells["Role"].Value.ToString();
        }

        // ADD a new user
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = @"INSERT INTO users (username, password, email, full_name, role, is_active)
                                   VALUES (@u, @p, @e, @fn, @r, 1)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@u",  txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@p",  txtPassword.Text.Trim());
                    cmd.Parameters.AddWithValue("@e",  txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@fn", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@r",  cmbRole.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadUsers("");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding user: " + ex.Message);
            }
        }

        // UPDATE selected user
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserId == -1) { MessageBox.Show("Please select a user to update."); return; }
            if (!ValidateFields()) return;

            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = @"UPDATE users SET full_name=@fn, email=@e, role=@r,
                                   password=IF(@p='', password, @p)
                                   WHERE user_id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@fn", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@e",  txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@r",  cmbRole.Text);
                    cmd.Parameters.AddWithValue("@p",  txtPassword.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", selectedUserId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadUsers("");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating user: " + ex.Message);
            }
        }

        // TOGGLE Active/Inactive for selected user
        private void BtnToggleActive_Click(object sender, EventArgs e)
        {
            if (selectedUserId == -1) { MessageBox.Show("Please select a user first."); return; }

            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    // Flip is_active: 1 becomes 0, 0 becomes 1
                    string sql = "UPDATE users SET is_active = 1 - is_active WHERE user_id = @id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", selectedUserId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Account status toggled!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadUsers("");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Validates required fields
        private bool ValidateFields()
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtFullName.Text))
            {
                MessageBox.Show("Username and Full Name are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearFields()
        {
            selectedUserId = -1;
            txtUsername.Text = txtPassword.Text = txtEmail.Text = txtFullName.Text = "";
            cmbRole.SelectedIndex = 1;
        }

        // Helper methods
        private Button MakeButton(string text, int x, int y, Color color, int width = 110)
        {
            return new Button
            {
                Text = text, Location = new Point(x, y), Size = new Size(width, 34),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text, Location = new Point(x, y),
                AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
        }
    }
}
