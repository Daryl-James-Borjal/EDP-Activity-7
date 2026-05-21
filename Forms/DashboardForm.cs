// Forms/DashboardForm.cs
// Main menu after login. Shows navigation cards/buttons to all modules.

using System;
using System.Drawing;
using System.Windows.Forms;

namespace BookstoreApp.Forms
{
    public class DashboardForm : Form
    {
        private Label lblWelcome, lblTitle;
        private Button btnUserMgmt, btnSales, btnBooks, btnCustomers, btnReports, btnLogout, btnAbout;
        private Panel topPanel;

        public DashboardForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Bookstore - Dashboard";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Top blue banner
            topPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(700, 80),
                BackColor = Color.FromArgb(41, 128, 185)
            };

            lblTitle = new Label
            {
                Text = "📚 Bookstore Management System",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            lblWelcome = new Label
            {
                Text = $"Welcome, {LoginForm.LoggedInUser}  |  Role: {LoginForm.LoggedInRole}",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.LightCyan,
                AutoSize = true,
                Location = new Point(22, 52)
            };

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblWelcome);

            // --- Navigation buttons (module cards) ---
            int btnW = 180, btnH = 100, startX = 40, startY = 120, gap = 30;

            btnUserMgmt = MakeCard("👤\nUser Management", startX, startY, Color.FromArgb(52, 152, 219));
            btnSales    = MakeCard("🛒\nSales Transaction", startX + btnW + gap, startY, Color.FromArgb(39, 174, 96));
            btnBooks    = MakeCard("📖\nBook Management", startX + (btnW + gap) * 2, startY, Color.FromArgb(155, 89, 182));
            btnCustomers = MakeCard("🙍\nCustomers", startX, startY + btnH + gap, Color.FromArgb(230, 126, 34));
            btnReports  = MakeCard("📊\nReports & Export", startX + btnW + gap, startY + btnH + gap, Color.FromArgb(231, 76, 60));
            btnLogout   = MakeCard("🔓\nLogout", startX + (btnW + gap) * 2, startY + btnH + gap, Color.FromArgb(127, 140, 141));
            btnAbout    = MakeCard("ℹ️\nAbout", startX + (btnW + gap) * 3, startY, Color.FromArgb(22, 160, 133));

            // Wire up click events
            btnUserMgmt.Click  += (s, e) => new UserManagementForm().Show();
            btnSales.Click     += (s, e) => new SalesTransactionForm().Show();
            btnBooks.Click     += (s, e) => new BookManagementForm().Show();
            btnCustomers.Click += (s, e) => new CustomerManagementForm().Show();
            btnReports.Click   += (s, e) => new ReportForm().Show();
            btnAbout.Click     += (s, e) => new AboutForm().Show();
            btnLogout.Click    += BtnLogout_Click;

            this.Controls.Add(topPanel);
            this.Controls.AddRange(new Control[]
            {
                btnUserMgmt, btnSales, btnBooks,
                btnCustomers, btnReports, btnLogout, btnAbout
            });
        }

        // Helper method to create a styled card button
        private Button MakeCard(string text, int x, int y, Color color)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(180, 100),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Clear the logged-in user and return to login
                LoginForm.LoggedInUser = "";
                LoginForm.LoggedInRole = "";
                new LoginForm().Show();
                this.Close();
            }
        }
    }
}
