// Forms/AboutForm.cs
// Displays information about the program and its developer.

using System;
using System.Drawing;
using System.Windows.Forms;

namespace BookstoreApp.Forms
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "About the Program";
            this.Size = new Size(580, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // ── Top banner ──────────────────────────────────────────
            Panel topPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(580, 90),
                BackColor = Color.FromArgb(41, 128, 185)
            };

            Label lblAppName = new Label
            {
                Text = "📚 Bookstore Management System",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 18)
            };

            Label lblVersion = new Label
            {
                Text = "Version 1.0  |  Academic Year 2025–2026",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.LightCyan,
                AutoSize = true,
                Location = new Point(22, 58)
            };

            topPanel.Controls.Add(lblAppName);
            topPanel.Controls.Add(lblVersion);

            // ── About the Program section ────────────────────────────
            Label lblAboutTitle = MakeSectionHeader("About the Program", 20, 110);

            Label lblAboutText = new Label
            {
                Text =
                    "The Bookstore Management System is a desktop application built with\r\n" +
                    "C# Windows Forms and MySQL. It is designed to help bookstore staff\r\n" +
                    "manage their day-to-day operations efficiently and accurately.\r\n\r\n" +
                    "The system covers the following modules:\r\n\r\n" +
                    "  🔐  User Authentication — Secure login with username and password.\r\n\r\n" +
                    "  🔑  Password Recovery — Email-based verification code to reset passwords.\r\n\r\n" +
                    "  👤  User Management — Add, update, search accounts and toggle\r\n" +
                    "         active/inactive status.\r\n\r\n" +
                    "  🛒  Sales Transaction — Create customer orders with a shopping cart,\r\n" +
                    "         automatic stock deduction, and order recording.\r\n\r\n" +
                    "  📖  Book Management — Add, edit, and delete books in the inventory.\r\n\r\n" +
                    "  🙍  Customer Management — Manage customer profiles and records.\r\n\r\n" +
                    "  📊  Report Generator — Generate sales, inventory, and best-seller\r\n" +
                    "         reports with one-click Excel export (with chart and signature).",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(20, 138),
                Size = new Size(530, 310),
                AutoSize = false
            };

            // ── Divider ──────────────────────────────────────────────
            Panel divider = new Panel
            {
                Location = new Point(20, 455),
                Size = new Size(530, 2),
                BackColor = Color.FromArgb(200, 220, 240)
            };

            // ── Developer section ────────────────────────────────────
            Label lblDevTitle = MakeSectionHeader("Developer", 20, 468);

            Label lblDevInfo = new Label
            {
                Text =
                    "👨‍💻  Daryl James Borjal\r\n" +
                    "       BSIT 3A  |  Academic Year 2025–2026\r\n\r\n" +
                    "💬  \"The owner of this program loves reading classics —\r\n" +
                    "       from Jane Austen to Madeline Miller, a good book is always the best transaction.\" 📖",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(20, 495),
                Size = new Size(530, 95),
                AutoSize = false
            };

            // ── Close button ─────────────────────────────────────────
            Button btnClose = new Button
            {
                Text = "Close",
                Location = new Point(450, 555),
                Size = new Size(100, 34),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => this.Close();

            // ── Add everything ───────────────────────────────────────
            this.Controls.AddRange(new Control[]
            {
                topPanel,
                lblAboutTitle, lblAboutText,
                divider,
                lblDevTitle, lblDevInfo,
                btnClose
            });
        }

        private Label MakeSectionHeader(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                AutoSize = true,
                Location = new Point(x, y)
            };
        }
    }
}
