// Forms/SalesTransactionForm.cs
// Transaction 1: Create a new sales order.
// User selects a customer, adds books to a cart, then confirms the order.

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BookstoreApp.Database;

namespace BookstoreApp.Forms
{
    public class SalesTransactionForm : Form
    {
        private Label lblTitle, lblCustomer, lblBook, lblQty, lblCartTitle;
        private ComboBox cmbCustomer, cmbBook;
        private NumericUpDown nudQty;
        private Button btnAddToCart, btnRemoveFromCart, btnConfirmOrder, btnClear;
        private DataGridView dgvCart;
        private Label lblTotal;

        // DataTable acts as the "cart" in memory
        private DataTable cartTable;

        public SalesTransactionForm()
        {
            InitializeComponents();
            LoadCustomers();
            LoadBooks();
        }

        private void InitializeComponents()
        {
            this.Text = "Sales Transaction";
            this.Size = new Size(800, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            lblTitle = new Label
            {
                Text = "🛒 New Sales Transaction",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(39, 174, 96),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            // Customer selection
            lblCustomer = new Label { Text = "Customer:", Location = new Point(20, 60), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbCustomer = new ComboBox
            {
                Location = new Point(20, 82), Size = new Size(280, 28),
                Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Book selection
            lblBook = new Label { Text = "Book:", Location = new Point(20, 120), AutoSize = true, Font = new Font("Segoe UI", 10) };
            cmbBook = new ComboBox
            {
                Location = new Point(20, 142), Size = new Size(400, 28),
                Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Quantity
            lblQty = new Label { Text = "Qty:", Location = new Point(435, 120), AutoSize = true, Font = new Font("Segoe UI", 10) };
            nudQty = new NumericUpDown
            {
                Location = new Point(435, 142), Size = new Size(70, 28),
                Font = new Font("Segoe UI", 10), Minimum = 1, Maximum = 100, Value = 1
            };

            btnAddToCart = new Button
            {
                Text = "+ Add to Cart",
                Location = new Point(520, 140), Size = new Size(130, 32),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnAddToCart.Click += BtnAddToCart_Click;

            // Cart grid
            lblCartTitle = new Label
            {
                Text = "Shopping Cart:",
                Location = new Point(20, 190), AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            // Set up the cart DataTable
            cartTable = new DataTable();
            cartTable.Columns.Add("book_id",    typeof(int));
            cartTable.Columns.Add("Book Title", typeof(string));
            cartTable.Columns.Add("Qty",        typeof(int));
            cartTable.Columns.Add("Unit Price", typeof(decimal));
            cartTable.Columns.Add("Subtotal",   typeof(decimal));

            dgvCart = new DataGridView
            {
                Location = new Point(20, 215),
                Size = new Size(740, 200),
                DataSource = cartTable,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 9),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            // Hide the internal book_id column from the user
            dgvCart.ColumnAdded += (s, e) =>
            {
                if (e.Column.Name == "book_id") e.Column.Visible = false;
            };

            lblTotal = new Label
            {
                Text = "TOTAL: ₱0.00",
                Location = new Point(560, 425),
                AutoSize = true,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(231, 76, 60)
            };

            btnRemoveFromCart = new Button
            {
                Text = "Remove Selected",
                Location = new Point(20, 425), Size = new Size(150, 34),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnRemoveFromCart.Click += (s, e) =>
            {
                if (dgvCart.SelectedRows.Count > 0)
                {
                    int idx = dgvCart.SelectedRows[0].Index;
                    cartTable.Rows.RemoveAt(idx);
                    UpdateTotal();
                }
            };

            btnConfirmOrder = new Button
            {
                Text = "✔ CONFIRM ORDER",
                Location = new Point(20, 480), Size = new Size(740, 45),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(41, 128, 185), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnConfirmOrder.Click += BtnConfirmOrder_Click;

            this.Controls.AddRange(new Control[]
            {
                lblTitle,
                lblCustomer, cmbCustomer,
                lblBook, cmbBook, lblQty, nudQty, btnAddToCart,
                lblCartTitle, dgvCart,
                lblTotal, btnRemoveFromCart,
                btnConfirmOrder
            });
        }

        private void LoadCustomers()
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = "SELECT customer_id, CONCAT(first_name,' ',last_name) AS name FROM customers";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbCustomer.DataSource    = dt;
                    cmbCustomer.DisplayMember = "name";
                    cmbCustomer.ValueMember   = "customer_id";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading customers: " + ex.Message); }
        }

        private void LoadBooks()
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = "SELECT book_id, CONCAT(title,' - ₱',price,' [Stock: ',stock_quantity,']') AS info, price FROM books WHERE stock_quantity > 0";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbBook.DataSource    = dt;
                    cmbBook.DisplayMember = "info";
                    cmbBook.ValueMember   = "book_id";
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading books: " + ex.Message); }
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            if (cmbBook.SelectedItem == null) return;

            DataRowView row   = (DataRowView)cmbBook.SelectedItem;
            int bookId        = Convert.ToInt32(row["book_id"]);
            string bookTitle  = row["info"].ToString().Split('-')[0].Trim();
            decimal unitPrice = Convert.ToDecimal(row["price"]);
            int qty           = (int)nudQty.Value;
            decimal subtotal  = unitPrice * qty;

            // Check if this book is already in the cart
            foreach (DataRow cr in cartTable.Rows)
            {
                if (Convert.ToInt32(cr["book_id"]) == bookId)
                {
                    cr["Qty"]      = Convert.ToInt32(cr["Qty"]) + qty;
                    cr["Subtotal"] = Convert.ToDecimal(cr["Unit Price"]) * Convert.ToInt32(cr["Qty"]);
                    UpdateTotal();
                    return;
                }
            }

            cartTable.Rows.Add(bookId, bookTitle, qty, unitPrice, subtotal);
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in cartTable.Rows)
                total += Convert.ToDecimal(row["Subtotal"]);
            lblTotal.Text = $"TOTAL: ₱{total:N2}";
        }

        private void BtnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty. Add books first.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCustomer.SelectedItem == null)
            {
                MessageBox.Show("Please select a customer.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int customerId = Convert.ToInt32(cmbCustomer.SelectedValue);
            decimal total  = 0;
            foreach (DataRow row in cartTable.Rows)
                total += Convert.ToDecimal(row["Subtotal"]);

            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    // Start a transaction so either everything saves or nothing does
                    MySqlTransaction trans = conn.BeginTransaction();
                    try
                    {
                        // 1. Insert into orders table
                        string insertOrder = @"INSERT INTO orders (customer_id, order_date, total_amount)
                                               VALUES (@cid, NOW(), @total)";
                        MySqlCommand cmd = new MySqlCommand(insertOrder, conn, trans);
                        cmd.Parameters.AddWithValue("@cid",   customerId);
                        cmd.Parameters.AddWithValue("@total", total);
                        cmd.ExecuteNonQuery();

                        // 2. Get the new order's ID
                        long orderId = cmd.LastInsertedId;

                        // 3. Insert each cart item into order_details and reduce stock
                        foreach (DataRow row in cartTable.Rows)
                        {
                            int     bookId    = Convert.ToInt32(row["book_id"]);
                            int     qty       = Convert.ToInt32(row["Qty"]);
                            decimal unitPrice = Convert.ToDecimal(row["Unit Price"]);

                            string insertDetail = @"INSERT INTO order_details (order_id, book_id, quantity, unit_price)
                                                    VALUES (@oid, @bid, @qty, @up)";
                            MySqlCommand detailCmd = new MySqlCommand(insertDetail, conn, trans);
                            detailCmd.Parameters.AddWithValue("@oid", orderId);
                            detailCmd.Parameters.AddWithValue("@bid", bookId);
                            detailCmd.Parameters.AddWithValue("@qty", qty);
                            detailCmd.Parameters.AddWithValue("@up",  unitPrice);
                            detailCmd.ExecuteNonQuery();

                            // Reduce stock quantity in books table
                            string updateStock = "UPDATE books SET stock_quantity = stock_quantity - @qty WHERE book_id = @bid";
                            MySqlCommand stockCmd = new MySqlCommand(updateStock, conn, trans);
                            stockCmd.Parameters.AddWithValue("@qty", qty);
                            stockCmd.Parameters.AddWithValue("@bid", bookId);
                            stockCmd.ExecuteNonQuery();
                        }

                        trans.Commit(); // Save all changes
                        MessageBox.Show($"Order #{orderId} placed successfully!\nTotal: ₱{total:N2}",
                            "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Clear the cart
                        cartTable.Rows.Clear();
                        UpdateTotal();
                        LoadBooks(); // Refresh book list to show updated stock
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback(); // Undo everything if there was an error
                        MessageBox.Show("Order failed: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection error: " + ex.Message);
            }
        }
    }
}
