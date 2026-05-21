// Forms/BookManagementForm.cs
// Transaction 2: Add, Edit, and manage book inventory (stock).

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BookstoreApp.Database;

namespace BookstoreApp.Forms
{
    public class BookManagementForm : Form
    {
        private Label lblTitle;
        private DataGridView dgvBooks;
        private TextBox txtSearch, txtTitle, txtYear, txtPrice, txtStock;
        private ComboBox cmbAuthor, cmbCategory;
        private Button btnSearch, btnAdd, btnUpdate, btnDelete, btnClear;
        private Label lblSearch, lblTitle2, lblAuthor, lblCategory, lblYear, lblPrice, lblStock;
        private int selectedBookId = -1;

        public BookManagementForm()
        {
            InitializeComponents();
            LoadBooks("");
            LoadAuthors();
            LoadCategories();
        }

        private void InitializeComponents()
        {
            this.Text = "Book Management";
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            lblTitle = new Label
            {
                Text = "📖 Book Management",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(155, 89, 182),
                AutoSize = true, Location = new Point(20, 15)
            };

            // Search
            lblSearch = new Label { Text = "Search:", Location = new Point(20, 60), AutoSize = true, Font = new Font("Segoe UI", 10) };
            txtSearch = new TextBox { Location = new Point(80, 57), Size = new Size(250, 28), Font = new Font("Segoe UI", 10) };
            btnSearch = MakeButton("Search", 340, 55, Color.FromArgb(155, 89, 182));
            btnSearch.Click += (s, e) => LoadBooks(txtSearch.Text.Trim());

            // Grid
            dgvBooks = new DataGridView
            {
                Location = new Point(20, 95), Size = new Size(850, 200),
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, Font = new Font("Segoe UI", 9),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvBooks.CellClick += DgvBooks_CellClick;

            // Input form
            int fx = 20, fy = 315, fw = 170;

            lblTitle2   = MakeLabel("Title:", fx, fy);
            txtTitle    = new TextBox { Location = new Point(fx, fy + 22), Size = new Size(fw + 50, 28), Font = new Font("Segoe UI", 10) };

            lblAuthor   = MakeLabel("Author:", fx + 240, fy);
            cmbAuthor   = new ComboBox { Location = new Point(fx + 240, fy + 22), Size = new Size(fw, 28), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            lblCategory = MakeLabel("Category:", fx + 430, fy);
            cmbCategory = new ComboBox { Location = new Point(fx + 430, fy + 22), Size = new Size(fw, 28), Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            lblYear  = MakeLabel("Pub. Year:", fx, fy + 60);
            txtYear  = new TextBox { Location = new Point(fx, fy + 82), Size = new Size(100, 28), Font = new Font("Segoe UI", 10) };

            lblPrice = MakeLabel("Price (₱):", fx + 120, fy + 60);
            txtPrice = new TextBox { Location = new Point(fx + 120, fy + 82), Size = new Size(100, 28), Font = new Font("Segoe UI", 10) };

            lblStock = MakeLabel("Stock Qty:", fx + 240, fy + 60);
            txtStock = new TextBox { Location = new Point(fx + 240, fy + 82), Size = new Size(100, 28), Font = new Font("Segoe UI", 10) };

            // Buttons
            btnAdd    = MakeButton("Add Book",   fx,       fy + 130, Color.FromArgb(39, 174, 96));
            btnUpdate = MakeButton("Update",     fx + 120, fy + 130, Color.FromArgb(41, 128, 185));
            btnDelete = MakeButton("Delete",     fx + 240, fy + 130, Color.FromArgb(231, 76, 60));
            btnClear  = MakeButton("Clear",      fx + 360, fy + 130, Color.Gray);

            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += (s, e) => ClearFields();

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblSearch, txtSearch, btnSearch, dgvBooks,
                lblTitle2, txtTitle, lblAuthor, cmbAuthor,
                lblCategory, cmbCategory,
                lblYear, txtYear, lblPrice, txtPrice, lblStock, txtStock,
                btnAdd, btnUpdate, btnDelete, btnClear
            });
        }

        private void LoadBooks(string keyword)
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = @"SELECT b.book_id AS 'ID', b.title AS 'Title',
                                   CONCAT(a.first_name,' ',a.last_name) AS 'Author',
                                   c.category_name AS 'Category',
                                   b.publication_year AS 'Year',
                                   b.price AS 'Price',
                                   b.stock_quantity AS 'Stock'
                                   FROM books b
                                   JOIN authors a ON b.author_id = a.author_id
                                   JOIN categories c ON b.category_id = c.category_id
                                   WHERE b.title LIKE @kw OR a.last_name LIKE @kw
                                   ORDER BY b.title";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvBooks.DataSource = dt;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void LoadAuthors()
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = "SELECT author_id, CONCAT(first_name,' ',last_name) AS name FROM authors";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbAuthor.DataSource = dt;
                    cmbAuthor.DisplayMember = "name";
                    cmbAuthor.ValueMember   = "author_id";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading authors: " + ex.Message); }
        }

        private void LoadCategories()
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = "SELECT category_id, category_name FROM categories";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbCategory.DataSource = dt;
                    cmbCategory.DisplayMember = "category_name";
                    cmbCategory.ValueMember   = "category_id";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading categories: " + ex.Message); }
        }

        private void DgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvBooks.Rows[e.RowIndex];
            selectedBookId  = Convert.ToInt32(row.Cells["ID"].Value);
            txtTitle.Text   = row.Cells["Title"].Value.ToString();
            txtYear.Text    = row.Cells["Year"].Value.ToString();
            txtPrice.Text   = row.Cells["Price"].Value.ToString();
            txtStock.Text   = row.Cells["Stock"].Value.ToString();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = @"INSERT INTO books (title, author_id, category_id, publication_year, price, stock_quantity)
                                   VALUES (@t, @a, @c, @y, @p, @s)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@t", txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@a", cmbAuthor.SelectedValue);
                    cmd.Parameters.AddWithValue("@c", cmbCategory.SelectedValue);
                    cmd.Parameters.AddWithValue("@y", txtYear.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPrice.Text.Trim());
                    cmd.Parameters.AddWithValue("@s", txtStock.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Book added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); LoadBooks("");
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBookId == -1) { MessageBox.Show("Please select a book to update."); return; }
            if (!ValidateFields()) return;
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = @"UPDATE books SET title=@t, author_id=@a, category_id=@c,
                                   publication_year=@y, price=@p, stock_quantity=@s
                                   WHERE book_id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@t",  txtTitle.Text.Trim());
                    cmd.Parameters.AddWithValue("@a",  cmbAuthor.SelectedValue);
                    cmd.Parameters.AddWithValue("@c",  cmbCategory.SelectedValue);
                    cmd.Parameters.AddWithValue("@y",  txtYear.Text.Trim());
                    cmd.Parameters.AddWithValue("@p",  txtPrice.Text.Trim());
                    cmd.Parameters.AddWithValue("@s",  txtStock.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", selectedBookId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Book updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); LoadBooks("");
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBookId == -1) { MessageBox.Show("Please select a book to delete."); return; }
            if (MessageBox.Show("Delete this book?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = DBConnection.GetConnection())
                    {
                        string sql = "DELETE FROM books WHERE book_id = @id";
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", selectedBookId);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Book deleted.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields(); LoadBooks("");
                }
                catch (Exception ex) { MessageBox.Show("Error (book may have linked orders): " + ex.Message); }
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrEmpty(txtTitle.Text) || string.IsNullOrEmpty(txtPrice.Text) || string.IsNullOrEmpty(txtStock.Text))
            {
                MessageBox.Show("Title, Price, and Stock are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearFields()
        {
            selectedBookId = -1;
            txtTitle.Text = txtYear.Text = txtPrice.Text = txtStock.Text = "";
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
