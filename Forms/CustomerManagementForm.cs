// Forms/CustomerManagementForm.cs
// Transaction 3: Add, Edit, and search customers.

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BookstoreApp.Database;

namespace BookstoreApp.Forms
{
    public class CustomerManagementForm : Form
    {
        private Label lblTitle, lblSearch, lblFirstName, lblLastName, lblPhone;
        private TextBox txtSearch, txtFirstName, txtLastName, txtPhone;
        private Button btnSearch, btnAdd, btnUpdate, btnClear;
        private DataGridView dgvCustomers;
        private int selectedCustomerId = -1;

        public CustomerManagementForm()
        {
            InitializeComponents();
            LoadCustomers("");
        }

        private void InitializeComponents()
        {
            this.Text = "Customer Management";
            this.Size = new Size(750, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            lblTitle = new Label
            {
                Text = "🙍 Customer Management",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(230, 126, 34),
                AutoSize = true, Location = new Point(20, 15)
            };

            // Search
            lblSearch  = new Label { Text = "Search:", Location = new Point(20, 60), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtSearch  = new TextBox { Location = new Point(80, 57), Size = new Size(250, 28), Font = new Font("Segoe UI", 10) };
            btnSearch  = MakeButton("Search", 340, 55, Color.FromArgb(230, 126, 34));
            btnSearch.Click += (s, e) => LoadCustomers(txtSearch.Text.Trim());

            dgvCustomers = new DataGridView
            {
                Location = new Point(20, 95), Size = new Size(700, 220),
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, Font = new Font("Segoe UI", 9),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvCustomers.CellClick += DgvCustomers_CellClick;

            // Input fields
            int fx = 20, fy = 335;
            lblFirstName = MakeLabel("First Name:", fx, fy);
            txtFirstName = new TextBox { Location = new Point(fx, fy + 22), Size = new Size(180, 28), Font = new Font("Segoe UI", 10) };

            lblLastName = MakeLabel("Last Name:", fx + 200, fy);
            txtLastName = new TextBox { Location = new Point(fx + 200, fy + 22), Size = new Size(180, 28), Font = new Font("Segoe UI", 10) };

            lblPhone = MakeLabel("Phone Number:", fx + 400, fy);
            txtPhone = new TextBox { Location = new Point(fx + 400, fy + 22), Size = new Size(180, 28), Font = new Font("Segoe UI", 10) };

            btnAdd    = MakeButton("Add Customer",    fx,        fy + 70, Color.FromArgb(39, 174, 96),  130);
            btnUpdate = MakeButton("Update Customer", fx + 140,  fy + 70, Color.FromArgb(41, 128, 185), 150);
            btnClear  = MakeButton("Clear",           fx + 300,  fy + 70, Color.Gray,                   80);

            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnClear.Click  += (s, e) => ClearFields();

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblSearch, txtSearch, btnSearch,
                dgvCustomers,
                lblFirstName, txtFirstName,
                lblLastName, txtLastName,
                lblPhone, txtPhone,
                btnAdd, btnUpdate, btnClear
            });
        }

        private void LoadCustomers(string keyword)
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = @"SELECT customer_id AS 'ID',
                                   first_name AS 'First Name',
                                   last_name AS 'Last Name',
                                   phone_number AS 'Phone'
                                   FROM customers
                                   WHERE first_name LIKE @kw OR last_name LIKE @kw
                                   ORDER BY last_name";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCustomers.DataSource = dt;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void DgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
            selectedCustomerId   = Convert.ToInt32(row.Cells["ID"].Value);
            txtFirstName.Text    = row.Cells["First Name"].Value.ToString();
            txtLastName.Text     = row.Cells["Last Name"].Value.ToString();
            txtPhone.Text        = row.Cells["Phone"].Value.ToString();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFirstName.Text) || string.IsNullOrEmpty(txtLastName.Text))
            {
                MessageBox.Show("First and Last name are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = "INSERT INTO customers (first_name, last_name, phone_number) VALUES (@f, @l, @p)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@f", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@l", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPhone.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Customer added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); LoadCustomers("");
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == -1) { MessageBox.Show("Please select a customer to update."); return; }
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = "UPDATE customers SET first_name=@f, last_name=@l, phone_number=@p WHERE customer_id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@f",  txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@l",  txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@p",  txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", selectedCustomerId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Customer updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); LoadCustomers("");
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void ClearFields()
        {
            selectedCustomerId = -1;
            txtFirstName.Text = txtLastName.Text = txtPhone.Text = "";
        }

        private Button MakeButton(string text, int x, int y, Color color, int w = 100)
        {
            return new Button
            {
                Text = text, Location = new Point(x, y), Size = new Size(w, 34),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label { Text = text, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        }
    }
}
