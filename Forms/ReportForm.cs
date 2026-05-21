// Forms/ReportForm.cs
// Shows data in a DataGridView and exports to Excel with:
//   Sheet 1: Header (company name), data table, signature line
//   Sheet 2: Bar chart of the data

using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using OfficeOpenXml;                        // EPPlus
using OfficeOpenXml.Drawing.Chart;          // For charts
using OfficeOpenXml.Style;
using BookstoreApp.Database;

namespace BookstoreApp.Forms
{
    public class ReportForm : Form
    {
        private Label lblTitle;
        private ComboBox cmbReportType;
        private Button btnGenerate, btnExportExcel;
        private DataGridView dgvReport;
        private DataTable reportData;

        public ReportForm()
        {
            // Required for EPPlus 6+ (set license to NonCommercial for personal/educational use)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Report Generator";
            this.Size = new Size(900, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            lblTitle = new Label
            {
                Text = "📊 Report Generator",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(231, 76, 60),
                AutoSize = true, Location = new Point(20, 15)
            };

            Label lblType = new Label { Text = "Report Type:", Location = new Point(20, 60), AutoSize = true, Font = new Font("Segoe UI", 10) };

            cmbReportType = new ComboBox
            {
                Location = new Point(120, 57), Size = new Size(280, 28),
                Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList
            };
            // Three report types to choose from
            cmbReportType.Items.AddRange(new string[]
            {
                "Sales Summary (Orders)",
                "Best Selling Books (by Quantity)",
                "Books Inventory Report"
            });
            cmbReportType.SelectedIndex = 0;

            btnGenerate = new Button
            {
                Text = "Generate Report",
                Location = new Point(415, 55), Size = new Size(150, 34),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(41, 128, 185), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnGenerate.Click += BtnGenerate_Click;

            btnExportExcel = new Button
            {
                Text = "📥 Export to Excel",
                Location = new Point(575, 55), Size = new Size(160, 34),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnExportExcel.Click += BtnExportExcel_Click;

            dgvReport = new DataGridView
            {
                Location = new Point(20, 105), Size = new Size(850, 440),
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, Font = new Font("Segoe UI", 9),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblType, cmbReportType,
                btnGenerate, btnExportExcel, dgvReport
            });
        }

        // Load data based on selected report type
        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBConnection.GetConnection())
                {
                    string sql = "";

                    switch (cmbReportType.SelectedIndex)
                    {
                        case 0: // Sales Summary
                            sql = @"SELECT o.order_id AS 'Order ID',
                                    CONCAT(c.first_name,' ',c.last_name) AS 'Customer',
                                    o.order_date AS 'Date',
                                    o.total_amount AS 'Total (₱)'
                                    FROM orders o
                                    JOIN customers c ON o.customer_id = c.customer_id
                                    ORDER BY o.order_date DESC";
                            break;

                        case 1: // Best Selling Books
                            sql = @"SELECT b.title AS 'Book Title',
                                    SUM(od.quantity) AS 'Total Sold',
                                    SUM(od.quantity * od.unit_price) AS 'Revenue (₱)'
                                    FROM order_details od
                                    JOIN books b ON od.book_id = b.book_id
                                    GROUP BY b.book_id, b.title
                                    ORDER BY SUM(od.quantity) DESC";
                            break;

                        case 2: // Inventory
                            sql = @"SELECT b.title AS 'Title',
                                    CONCAT(a.first_name,' ',a.last_name) AS 'Author',
                                    c.category_name AS 'Category',
                                    b.price AS 'Price (₱)',
                                    b.stock_quantity AS 'Stock'
                                    FROM books b
                                    JOIN authors a ON b.author_id = a.author_id
                                    JOIN categories c ON b.category_id = c.category_id
                                    ORDER BY b.title";
                            break;
                    }

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    reportData = new DataTable();
                    da.Fill(reportData);
                    dgvReport.DataSource = reportData;

                    MessageBox.Show($"Report loaded: {reportData.Rows.Count} records found.",
                        "Report Ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { MessageBox.Show("Error generating report: " + ex.Message); }
        }

        // Export the loaded data to Excel
        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (reportData == null || reportData.Rows.Count == 0)
            {
                MessageBox.Show("Please generate a report first.", "No Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Let user choose where to save the file
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter   = "Excel Files|*.xlsx",
                FileName = $"BookstoreReport_{DateTime.Now:yyyyMMdd_HHmm}.xlsx",
                Title    = "Save Excel Report"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (ExcelPackage package = new ExcelPackage())
                {
                    // ===================================================
                    // SHEET 1 - Data with header and signature
                    // ===================================================
                    ExcelWorksheet ws = package.Workbook.Worksheets.Add("Report");

                    string reportTitle = cmbReportType.Text;
                    int    totalCols   = reportData.Columns.Count;

                    // --- Logo image ---
                    string logoPath = Path.Combine(Application.StartupPath, "logo.png");
                    if (File.Exists(logoPath))
                    {
                        var logo = ws.Drawings.AddPicture("Logo", new FileInfo(logoPath));
                        logo.SetPosition(0, 5, 0, 5);   // row 0, col 0 with small offset
                        logo.SetSize(60, 60);           // 60x60 pixels
                    }

                    // Row 1: Company name (big header)
                    ws.Cells[2, 2].Value = "📚 BOOKSTORE MANAGEMENT SYSTEM";
                    ws.Cells[2, 2, 2, totalCols].Merge = true;
                    ws.Cells[2, 2].Style.Font.Size      = 16;
                    ws.Cells[2, 2].Style.Font.Bold      = true;
                    ws.Cells[2, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[2, 2].Style.Font.Color.SetColor(Color.FromArgb(41, 128, 185));

                    // Row 2: Report type name
                    ws.Cells[2, 2].Value = reportTitle;
                    ws.Cells[2, 2, 2, totalCols].Merge = true;
                    ws.Cells[2, 2].Style.Font.Size = 12;
                    ws.Cells[2, 2].Style.Font.Bold = true;
                    ws.Cells[2, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    // Row 3: Generated date and user
                    ws.Cells[3, 2].Value = $"Generated: {DateTime.Now:MMMM dd, yyyy hh:mm tt}   |   By: {LoginForm.LoggedInUser}";
                    ws.Cells[3, 2, 3, totalCols].Merge = true;
                    ws.Cells[3, 2].Style.Font.Size = 9;
                    ws.Cells[3, 2].Style.Font.Italic = true;
                    ws.Cells[3, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[3, 2].Style.Font.Color.SetColor(Color.Gray);

                    // Row 5: Column headers
                    int headerRow = 5;
                    for (int col = 0; col < reportData.Columns.Count; col++)
                    {
                        ws.Cells[headerRow, col + 1].Value = reportData.Columns[col].ColumnName;
                        ws.Cells[headerRow, col + 1].Style.Font.Bold = true;
                        ws.Cells[headerRow, col + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[headerRow, col + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(41, 128, 185));
                        ws.Cells[headerRow, col + 1].Style.Font.Color.SetColor(Color.White);
                        ws.Cells[headerRow, col + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    }

                    // Data rows start at row 6
                    int dataStartRow = headerRow + 1;
                    for (int row = 0; row < reportData.Rows.Count; row++)
                    {
                        for (int col = 0; col < reportData.Columns.Count; col++)
                        {
                            ws.Cells[dataStartRow + row, col + 1].Value = reportData.Rows[row][col];
                            ws.Cells[dataStartRow + row, col + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                            // Alternate row shading
                            if (row % 2 == 0)
                            {
                                ws.Cells[dataStartRow + row, col + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                ws.Cells[dataStartRow + row, col + 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(235, 245, 255));
                            }
                        }
                    }

                    // Auto-fit column widths
                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    // Signature section (3 rows below the data)
                    int signatureRow = dataStartRow + reportData.Rows.Count + 3;
                    ws.Cells[signatureRow, 1].Value     = "Prepared by:";
                    ws.Cells[signatureRow + 1, 1].Value = LoginForm.LoggedInUser;
                    ws.Cells[signatureRow + 1, 1].Style.Font.Bold = true;
                    ws.Cells[signatureRow + 2, 1].Value = "____________________________";
                    ws.Cells[signatureRow + 3, 1].Value = "Signature over Printed Name";
                    ws.Cells[signatureRow + 3, 1].Style.Font.Italic = true;
                    ws.Cells[signatureRow + 3, 1].Style.Font.Size   = 9;

                    ws.Cells[signatureRow, totalCols - 1].Value = "Approved by:";
                    ws.Cells[signatureRow + 2, totalCols - 1].Value = "____________________________";
                    ws.Cells[signatureRow + 3, totalCols - 1].Value = "Signature over Printed Name";
                    ws.Cells[signatureRow + 3, totalCols - 1].Style.Font.Italic = true;
                    ws.Cells[signatureRow + 3, totalCols - 1].Style.Font.Size   = 9;

                    // ===================================================
                    // SHEET 2 - Chart
                    // ===================================================
                    ExcelWorksheet wsChart = package.Workbook.Worksheets.Add("Chart");

                    wsChart.Cells[1, 1].Value = "Label";
                    wsChart.Cells[1, 2].Value = "Value";
                    wsChart.Cells[1, 1].Style.Font.Bold = true;
                    wsChart.Cells[1, 2].Style.Font.Bold = true;

                    // Use first column as labels and last numeric column as values
                    int lastCol = reportData.Columns.Count - 1;
                    for (int i = 0; i < Math.Min(reportData.Rows.Count, 15); i++) // max 15 rows in chart
                    {
                        wsChart.Cells[i + 2, 1].Value = reportData.Rows[i][0].ToString();
                        // Try to get a numeric value for the last column
                        double val = 0;
                        double.TryParse(reportData.Rows[i][lastCol].ToString(), out val);
                        wsChart.Cells[i + 2, 2].Value = val;
                    }

                    // Create a bar chart
                    ExcelBarChart chart = wsChart.Drawings.AddChart("ReportChart", eChartType.ColumnClustered) as ExcelBarChart;
                    chart.Title.Text = reportTitle;
                    chart.SetPosition(3, 0, 0, 0);
                    chart.SetSize(700, 400);

                    int dataRows = Math.Min(reportData.Rows.Count, 15);
                    ExcelChartSerie serie = chart.Series.Add(
                        wsChart.Cells[2, 2, dataRows + 1, 2],    // values
                        wsChart.Cells[2, 1, dataRows + 1, 1]);   // labels
                    serie.Header = reportData.Columns[lastCol].ColumnName;

                    // Save the file
                    FileInfo fileInfo = new FileInfo(saveDialog.FileName);
                    package.SaveAs(fileInfo);
                }

                MessageBox.Show($"Report exported successfully!\n\nSaved to:\n{saveDialog.FileName}",
                    "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Ask if user wants to open the file
                if (MessageBox.Show("Open the file now?", "Open File", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    System.Diagnostics.Process.Start(saveDialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
