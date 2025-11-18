using Library_Final;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using System.IO;


namespace LibraryCGC
{
    public partial class report_module_4 : Form
    {
        SqlConnection con = new SqlConnection(@"  Data Source=(LocalDB)\MSSQLLocalDB;
Initial Catalog=LibraryDB;
Integrated Security=True;
Encrypt=True;
Trust Server Certificate=True;
");

        private string connectionString = " Data Source=(LocalDB)\\MSSQLLocalDB;\r\nInitial Catalog=LibraryDB;\r\nIntegrated Security=True;\r\nEncrypt=True;\r\nTrust Server Certificate=True;\r\n";
        public report_module_4()
        {
            InitializeComponent();
        }

        private void report_module_4_Load(object sender, EventArgs e)// most importanttttttttttttttttttttttttttttttttttttttttttttttttttttttttttttt
        {


            LoadSummary();

            cmbActivityLevel.Items.AddRange(new string[] { "All", "Low Activity", "Medium Activity", "High Activity" });
            cmbHasOverdue.Items.AddRange(new string[] { "All", "Yes", "No" });
            LoadReturnedBooks();


            StyleDataGrid(dataGridReturnBooks);


        }

        private void StyleDataGrid(DataGridView dgv) // dgv usable method for styling any datagridviewvvvvvvvvvvvvvvvvvvvvvvvvv
        {
            // 🧭 General layout
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToResizeColumns = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.BackgroundColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = Color.LightGray;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            // 🧱 Header style
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersHeight = 42;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // 📘 Row style — add padding and center vertically
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // ✨ Center vertically + top & bottom padding (8px total)
            dgv.DefaultCellStyle.Padding = new Padding(5, 6, 5, 6); // left, top, right, bottom
            dgv.RowTemplate.Height = 38; // Adjust height for padding

            // 🪶 Alternating row style
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.Padding = new Padding(5, 6, 5, 6);

            if (dgv is Guna.UI2.WinForms.Guna2DataGridView gunaGrid)
            {
                gunaGrid.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(250, 250, 250);
                gunaGrid.ThemeStyle.RowsStyle.BackColor = Color.White;
                gunaGrid.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(240, 240, 240);
                gunaGrid.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                gunaGrid.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            }


        }

        private void LoadReturnedBooks(string studentName = "", string activityLevel = "", string hasOverdue = "")
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Base query
                string query = @"
            SELECT ClientName,
                   COUNT(ReturnID) AS TotalReturns,
                   SUM(CASE WHEN DATEDIFF(DAY, DueDate, ReturnDate) > 0 THEN 1 ELSE 0 END) AS OverdueCount
            FROM ReturnedBooks
            WHERE 1=1";

                // Add filters dynamically
                if (!string.IsNullOrWhiteSpace(studentName))
                    query += " AND ClientName LIKE @ClientName";

                if (hasOverdue == "Yes")
                    query += " AND DATEDIFF(DAY, DueDate, ReturnDate) > 0";
                else if (hasOverdue == "No")
                    query += " AND DATEDIFF(DAY, DueDate, ReturnDate) <= 0";

                query += " GROUP BY ClientName";

                // Execute query
                SqlCommand cmd = new SqlCommand(query, con);
                if (!string.IsNullOrWhiteSpace(studentName))
                    cmd.Parameters.AddWithValue("@ClientName", "%" + studentName + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Add computed "Activity Level" column
                if (!dt.Columns.Contains("ActivityLevel"))
                    dt.Columns.Add("ActivityLevel", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    int total = Convert.ToInt32(row["TotalReturns"]);
                    string level = total >= 5 ? "High Activity"
                                 : total >= 3 ? "Medium Activity"
                                 : "Low Activity";
                    row["ActivityLevel"] = level;
                }

                // Apply activity level filter
                if (!string.IsNullOrEmpty(activityLevel) && activityLevel != "All")
                {
                    var filtered = dt.AsEnumerable()
                        .Where(r => r.Field<string>("ActivityLevel") == activityLevel);
                    if (filtered.Any())
                        dt = filtered.CopyToDataTable();
                    else
                        dt.Rows.Clear();
                }

                dataGridReturnBooks.DataSource = dt;
            }
        }









        private void LoadSummary()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Total Students (this month)
                string totalReturnedQuery = "SELECT COUNT(*) FROM AddStudentAcc";
                SqlCommand cmdReturned = new SqlCommand(totalReturnedQuery, conn);
                lblTotalStudents.Text = cmdReturned.ExecuteScalar().ToString();



                // With Overdue
                string a = "SELECT COUNT(DISTINCT ClientID) FROM IssueBooks  WHERE Penalty > 0";
                SqlCommand b = new SqlCommand(a, conn);
                lblWithOverdue.Text = b.ExecuteScalar().ToString();

                // Active Borrowers
                string ac = "SELECT COUNT(DISTINCT ClientID) FROM IssueBooks WHERE Status = 'Issued'";
                SqlCommand bd = new SqlCommand(ac, conn);
                lblHighActivity.Text = bd.ExecuteScalar().ToString();



            }
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            string name = txtStudentName.Text.Trim();
            string activity = cmbActivityLevel.SelectedItem?.ToString() ?? "";
            string overdue = cmbHasOverdue.SelectedItem?.ToString() ?? "";

            LoadReturnedBooks(name, activity, overdue);
        }



        private void btnReset_Click(object sender, EventArgs e)
        {
            txtStudentName.Clear();
            cmbActivityLevel.SelectedIndex = -1;
            cmbHasOverdue.SelectedIndex = -1;
            LoadReturnedBooks(); // Load all
        }

        private void guna2CustomGradientPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblWithOverdue_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is Report)
                {
                    openForm.Show();
                    this.Hide();
                    return;
                }
            }



            Report report = new Report();
            report.ShowDialog();
            this.Hide();
        }


        private void ExportStudentActivityToPDF()
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "PDF Files|*.pdf",
                    FileName = $"StudentActivity_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                    Title = "Export Student Activity to PDF"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    PdfDocument pdf = new PdfDocument();
                    PdfPage page = pdf.AddPage();
                    page.Orientation = PdfSharp.PageOrientation.Landscape;
                    page.Width = XUnit.FromMillimeter(297);
                    page.Height = XUnit.FromMillimeter(210);
                    XGraphics gfx = XGraphics.FromPdfPage(page);

                    // FONTS
                    var fontTitle = new XFont("Arial", 14, XFontStyle.Bold);
                    var fontHeader = new XFont("Arial", 7, XFontStyle.Bold);
                    var fontRegular = new XFont("Arial", 6);
                    var fontSmall = new XFont("Arial", 5);

                    double margin = XUnit.FromMillimeter(8);
                    double pageWidth = page.Width - (margin * 2);
                    double currentY = margin;

                    // Title
                    gfx.DrawString("CGC LIBRARY SYSTEM", fontTitle, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 18), XStringFormats.TopCenter);
                    currentY += 20;

                    gfx.DrawString("Student Activity Report", fontHeader, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 12), XStringFormats.TopCenter);
                    currentY += 14;

                    // Statistics Summary
                    gfx.DrawString($"Total Students: {lblTotalStudents.Text}  |  " +
                                  $"With Overdue: {lblWithOverdue.Text}  |  " +
                                  $"Active Borrowers: {lblHighActivity.Text}", fontSmall, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 8), XStringFormats.TopCenter);
                    currentY += 10;

                    // Date
                    gfx.DrawString($"Generated: {DateTime.Now:MMMM dd, yyyy HH:mm:ss}", fontSmall, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 8), XStringFormats.TopRight);
                    currentY += 10;

                    // Separator
                    gfx.DrawLine(new XPen(XColors.Gray, 0.5), margin, currentY, page.Width - margin, currentY);
                    currentY += 6;

                    // Get visible columns
                    var visibleColumns = dataGridReturnBooks.Columns.Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .ToList();

                    if (visibleColumns.Count == 0)
                    {
                        MessageBox.Show("No visible columns to export.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    double availableWidth = pageWidth - 5;
                    double[] columnWidths = new double[visibleColumns.Count];

                    // Define column widths
                    for (int i = 0; i < visibleColumns.Count; i++)
                    {
                        string colName = visibleColumns[i].Name.ToLower();
                        string headerText = visibleColumns[i].HeaderText.ToLower();

                        if (colName.Contains("clientname") || headerText.Contains("client") || headerText.Contains("name"))
                            columnWidths[i] = availableWidth * 0.40;  // Student name gets largest width
                        else if (colName.Contains("totalreturns") || headerText.Contains("total"))
                            columnWidths[i] = availableWidth * 0.20;
                        else if (colName.Contains("overduecount") || headerText.Contains("overdue"))
                            columnWidths[i] = availableWidth * 0.20;
                        else if (colName.Contains("activitylevel") || headerText.Contains("activity"))
                            columnWidths[i] = availableWidth * 0.20;
                        else
                            columnWidths[i] = availableWidth * 0.25;
                    }

                    // Normalize widths
                    double totalWidth = columnWidths.Sum();
                    for (int i = 0; i < columnWidths.Length; i++)
                    {
                        columnWidths[i] = (columnWidths[i] / totalWidth) * availableWidth;
                    }

                    double rowHeight = 13;
                    double headerHeight = 15;

                    // Draw headers
                    double currentX = margin + 2;
                    gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(240, 240, 240)),
                        currentX, currentY, availableWidth, headerHeight);

                    for (int i = 0; i < visibleColumns.Count; i++)
                    {
                        gfx.DrawRectangle(new XPen(XColors.Gray, 0.3), currentX, currentY, columnWidths[i], headerHeight);
                        string headerText = visibleColumns[i].HeaderText;

                        if (headerText.Length > 18)
                            headerText = headerText.Substring(0, 16) + "..";

                        gfx.DrawString(headerText, fontHeader, XBrushes.Black,
                            new XRect(currentX + 1, currentY + 2, columnWidths[i] - 2, headerHeight),
                            XStringFormats.TopCenter);
                        currentX += columnWidths[i];
                    }
                    currentY += headerHeight;

                    // Draw data rows
                    int rowCount = 0;
                    foreach (DataGridViewRow row in dataGridReturnBooks.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            if (currentY + rowHeight > page.Height - margin - 12)
                            {
                                gfx.DrawString($"Page {pdf.PageCount}", fontSmall, XBrushes.Gray,
                                    new XRect(margin, page.Height - margin - 6, pageWidth, 8), XStringFormats.TopRight);

                                page = pdf.AddPage();
                                page.Orientation = PdfSharp.PageOrientation.Landscape;
                                page.Width = XUnit.FromMillimeter(297);
                                page.Height = XUnit.FromMillimeter(210);
                                gfx = XGraphics.FromPdfPage(page);
                                currentY = margin;

                                // Redraw headers
                                currentX = margin + 2;
                                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(240, 240, 240)),
                                    currentX, currentY, availableWidth, headerHeight);

                                for (int i = 0; i < visibleColumns.Count; i++)
                                {
                                    gfx.DrawRectangle(new XPen(XColors.Gray, 0.3), currentX, currentY, columnWidths[i], headerHeight);
                                    string headerText = visibleColumns[i].HeaderText;
                                    if (headerText.Length > 18)
                                        headerText = headerText.Substring(0, 16) + "..";

                                    gfx.DrawString(headerText, fontHeader, XBrushes.Black,
                                        new XRect(currentX + 1, currentY + 2, columnWidths[i] - 2, headerHeight),
                                        XStringFormats.TopCenter);
                                    currentX += columnWidths[i];
                                }
                                currentY += headerHeight;
                            }

                            currentX = margin + 2;

                            if (rowCount % 2 == 1)
                            {
                                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(250, 250, 250)),
                                    currentX, currentY, availableWidth, rowHeight);
                            }

                            for (int i = 0; i < visibleColumns.Count; i++)
                            {
                                gfx.DrawRectangle(new XPen(XColors.LightGray, 0.3), currentX, currentY, columnWidths[i], rowHeight);
                                string cellValue = row.Cells[visibleColumns[i].Index].Value?.ToString() ?? "";

                                // Dynamic truncation
                                int maxLength = (int)(columnWidths[i] / 2.5);
                                if (cellValue.Length > maxLength)
                                    cellValue = cellValue.Substring(0, Math.Max(maxLength - 2, 1)) + "..";

                                // Center align for numbers, left align for text
                                XStringFormat format = XStringFormats.CenterLeft;
                                if (visibleColumns[i].HeaderText.Contains("Total") ||
                                    visibleColumns[i].HeaderText.Contains("Overdue") ||
                                    visibleColumns[i].HeaderText.Contains("Count"))
                                {
                                    format = XStringFormats.Center;
                                }

                                gfx.DrawString(cellValue, fontRegular, XBrushes.Black,
                                    new XRect(currentX + 1, currentY + 1, columnWidths[i] - 2, rowHeight),
                                    format);
                                currentX += columnWidths[i];
                            }
                            currentY += rowHeight;
                            rowCount++;
                        }
                    }

                    // Footer
                    currentY = page.Height - margin - 8;
                    gfx.DrawString($"Total Records: {rowCount}", fontSmall, XBrushes.Gray,
                        new XRect(margin, currentY, pageWidth / 3, 8), XStringFormats.TopLeft);
                    gfx.DrawString("CGC Library System - Student Activity Report", fontSmall, XBrushes.Gray,
                        new XRect(margin, currentY, pageWidth, 8), XStringFormats.TopCenter);
                    gfx.DrawString($"Page {pdf.PageCount}", fontSmall, XBrushes.Gray,
                        new XRect(margin, currentY, pageWidth, 8), XStringFormats.TopRight);

                    string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                        "Library_Reports");
                    Directory.CreateDirectory(folderPath);
                    string pdfPath = Path.Combine(folderPath, Path.GetFileName(sfd.FileName));

                    pdf.Save(pdfPath);
                    pdf.Close();

                    MessageBox.Show($"PDF exported successfully!\n{pdfPath}", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                    {
                        FileName = pdfPath,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to PDF: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            ExportStudentActivityToPDF();
        }
    }
}
