using Library_Final;
using Microsoft.Data.SqlClient;
using PdfSharp.Drawing;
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
    public partial class report_module_5 : Form
    {
        SqlConnection con = new SqlConnection(@"  Data Source=(LocalDB)\MSSQLLocalDB;
Initial Catalog=LibraryDB;
Integrated Security=True;
Encrypt=True;
Trust Server Certificate=True;
");

        private string connectionString = " Data Source=(LocalDB)\\MSSQLLocalDB;\r\nInitial Catalog=LibraryDB;\r\nIntegrated Security=True;\r\nEncrypt=True;\r\nTrust Server Certificate=True;\r\n";




        public report_module_5()
        {
            InitializeComponent();
            LoadSummaryData();


            // Default
            comboReportType.Items.AddRange(new string[] { "Daily", "Weekly", "Monthly", "Custom" });
            comboReportType.SelectedIndex = 0;

        }




        private void LoadSummaryData()
        {
            DateTime startDate = dateFrom.Value.Date;
            DateTime endDate = dateTo.Value.Date.AddDays(1).AddSeconds(-1);

            // Get previous period (based on range length)
            TimeSpan rangeLength = endDate - startDate;
            DateTime prevStart = startDate - rangeLength - TimeSpan.FromSeconds(1);
            DateTime prevEnd = startDate - TimeSpan.FromSeconds(1);

            // Current period
            int borrowed = GetCount("IssueBooks", "IssueDate", startDate, endDate, "Status = 'Issued'");
            int returned = GetCount("ReturnedBooks", "ReturnDate", startDate, endDate, "Status = 'Returned'");
            int booksAdded = GetCount("BooksAcq", "DateAdded", startDate, endDate);
            int accounts = GetCount("AddStudentAcc", "DateCreated", startDate, endDate);


            // Previous period
            int borrowedPrev = GetCount("IssueBooks", "IssueDate", prevStart, prevEnd, "Status = 'Issued'");
            int returnedPrev = GetCount("ReturnedBooks", "ReturnDate", prevStart, prevEnd, "Status = 'Returned'");
            int booksAddedPrev = GetCount("BooksAcq", null, prevStart, prevEnd);
            int accountsPrev = GetCount("AddStudentAcc", null, prevStart, prevEnd);

            // Display totals
            lblBooksBorrowed.Text = borrowed.ToString();
            lblBooksReturned.Text = returned.ToString();
            lblBooksAdded.Text = booksAdded.ToString();
            lblAccountsCreated.Text = accounts.ToString();

            // Display growth
            ShowGrowth(lblBorrowedChange, borrowed, borrowedPrev);
            ShowGrowth(lblReturnedChange, returned, returnedPrev);
            ShowGrowth(lblAddedChange, booksAdded, booksAddedPrev);
            ShowGrowth(lblAccountsChange, accounts, accountsPrev);
        }

        private void ShowGrowth(Label lbl, int current, int previous)
        {
            double change = 0;
            if (previous > 0)
                change = ((double)(current - previous) / previous) * 100;
            else if (current > 0)
                change = 100;

            if (change > 0)
            {
                lbl.ForeColor = Color.Green;
                lbl.Text = $"↑ +{change:F1}%";
            }
            else if (change < 0)
            {
                lbl.ForeColor = Color.Red;
                lbl.Text = $"↓ {change:F1}%";
            }
            else
            {
                lbl.ForeColor = Color.Gray;
                lbl.Text = "— 0%";
            }
        }

        private int GetCount(string tableName, string dateColumn, DateTime startDate, DateTime endDate, string extraCondition = null)
        {
            int count = 0;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = $"SELECT COUNT(*) FROM {tableName}";
                string whereClause = "";

                if (!string.IsNullOrEmpty(dateColumn))
                {
                    whereClause += $"{dateColumn} BETWEEN @startDate AND @endDate";
                }

                if (!string.IsNullOrEmpty(extraCondition))
                {
                    if (whereClause.Length > 0)
                        whereClause += " AND ";
                    whereClause += extraCondition;
                }

                if (whereClause.Length > 0)
                    query += " WHERE " + whereClause;

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(dateColumn))
                    {
                        cmd.Parameters.AddWithValue("@startDate", startDate);
                        cmd.Parameters.AddWithValue("@endDate", endDate);
                    }

                    conn.Open();
                    count = (int)cmd.ExecuteScalar();
                }
            }
            return count;
        }



        private void guna2Button1_Click(object sender, EventArgs e)
        {
            LoadSummaryData();
        }

        private void comboReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string reportType = comboReportType.SelectedItem.ToString();
            DateTime now = DateTime.Now;

            switch (reportType)
            {
                case "Daily":
                    dateFrom.Value = now.Date;
                    dateTo.Value = now.Date;
                    break;

                case "Weekly":
                    int diff = now.DayOfWeek - DayOfWeek.Monday;
                    if (diff < 0) diff += 7;
                    DateTime startOfWeek = now.AddDays(-1 * diff).Date;
                    DateTime endOfWeek = startOfWeek.AddDays(6);
                    dateFrom.Value = startOfWeek;
                    dateTo.Value = endOfWeek;
                    break;

                case "Monthly":
                    DateTime startOfMonth = new DateTime(now.Year, now.Month, 1);
                    DateTime endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
                    dateFrom.Value = startOfMonth;
                    dateTo.Value = endOfMonth;
                    break;

                case "Custom":
                    // user sets manually
                    break;
            }

            LoadSummaryData();

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Report report = new Report();
            report.Show();
            this.Hide();
        }

        private void arthanButton2_Click(object sender, EventArgs e)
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

            // ✅ Use SessionData when creating new Form1
            Report report = new Report();
            report.Show();
            this.Hide();
        }

        private void ExportSummaryReportToPDF()
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "PDF Files|*.pdf",
                    FileName = $"SummaryReport_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                    Title = "Export Summary Report to PDF"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    PdfDocument pdf = new PdfDocument();
                    PdfPage page = pdf.AddPage();
                    page.Orientation = PdfSharp.PageOrientation.Portrait;
                    page.Width = XUnit.FromMillimeter(210);  // A4 Portrait
                    page.Height = XUnit.FromMillimeter(297);
                    XGraphics gfx = XGraphics.FromPdfPage(page);

                    // FONTS
                    var fontTitle = new XFont("Arial", 16, XFontStyle.Bold);
                    var fontSubtitle = new XFont("Arial", 12, XFontStyle.Bold);
                    var fontHeader = new XFont("Arial", 10, XFontStyle.Bold);
                    var fontRegular = new XFont("Arial", 9);
                    var fontSmall = new XFont("Arial", 8);

                    double margin = XUnit.FromMillimeter(15);
                    double pageWidth = page.Width - (margin * 2);
                    double currentY = margin;

                    // Title
                    gfx.DrawString("CGC LIBRARY SYSTEM", fontTitle, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 20), XStringFormats.TopCenter);
                    currentY += 25;

                    gfx.DrawString("Library Summary Report", fontSubtitle, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 18), XStringFormats.TopCenter);
                    currentY += 22;

                    // Report Period
                    string reportType = comboReportType.SelectedItem?.ToString() ?? "Custom";
                    string periodText = $"Report Period: {reportType} ({dateFrom.Value:MMM dd, yyyy} - {dateTo.Value:MMM dd, yyyy})";
                    gfx.DrawString(periodText, fontRegular, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 12), XStringFormats.TopCenter);
                    currentY += 15;

                    // Date Generated
                    gfx.DrawString($"Generated: {DateTime.Now:MMMM dd, yyyy HH:mm:ss}", fontSmall, XBrushes.Gray,
                        new XRect(margin, currentY, pageWidth, 10), XStringFormats.TopRight);
                    currentY += 15;

                    // Separator
                    gfx.DrawLine(new XPen(XColors.Gray, 1), margin, currentY, page.Width - margin, currentY);
                    currentY += 20;

                    // === SUMMARY STATISTICS SECTION ===
                    gfx.DrawString("Summary Statistics", fontHeader, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 15), XStringFormats.TopLeft);
                    currentY += 20;

                    // Box settings
                    double boxWidth = (pageWidth - 10) / 2;  // Two columns
                    double boxHeight = 70;
                    double boxSpacing = 10;
                    double boxX = margin;

                    // Get the growth text without colors (for PDF)
                    string borrowedChange = lblBorrowedChange.Text;
                    string returnedChange = lblReturnedChange.Text;
                    string addedChange = lblAddedChange.Text;
                    string accountsChange = lblAccountsChange.Text;

                    // ROW 1: Books Borrowed and Books Returned
                    DrawStatBox(gfx, boxX, currentY, boxWidth, boxHeight,
                        "Books Borrowed", lblBooksBorrowed.Text, borrowedChange,
                        fontHeader, fontRegular, fontSmall);

                    DrawStatBox(gfx, boxX + boxWidth + boxSpacing, currentY, boxWidth, boxHeight,
                        "Books Returned", lblBooksReturned.Text, returnedChange,
                        fontHeader, fontRegular, fontSmall);

                    currentY += boxHeight + boxSpacing;

                    // ROW 2: Books Added and Accounts Created
                    DrawStatBox(gfx, boxX, currentY, boxWidth, boxHeight,
                        "Books Added", lblBooksAdded.Text, addedChange,
                        fontHeader, fontRegular, fontSmall);

                    DrawStatBox(gfx, boxX + boxWidth + boxSpacing, currentY, boxWidth, boxHeight,
                        "Accounts Created", lblAccountsCreated.Text, accountsChange,
                        fontHeader, fontRegular, fontSmall);

                    currentY += boxHeight + 20;

                    // Separator
                    gfx.DrawLine(new XPen(XColors.Gray, 1), margin, currentY, page.Width - margin, currentY);
                    currentY += 15;

                    // === INSIGHTS SECTION ===
                    gfx.DrawString("Key Insights", fontHeader, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 15), XStringFormats.TopLeft);
                    currentY += 20;

                    // Calculate insights
                    int borrowed = int.Parse(lblBooksBorrowed.Text);
                    int returned = int.Parse(lblBooksReturned.Text);
                    int added = int.Parse(lblBooksAdded.Text);
                    int accounts = int.Parse(lblAccountsCreated.Text);

                    List<string> insights = new List<string>();

                    if (borrowed > returned)
                        insights.Add($"• {borrowed - returned} more books were borrowed than returned during this period.");
                    else if (returned > borrowed)
                        insights.Add($"• {returned - borrowed} more books were returned than borrowed during this period.");
                    else
                        insights.Add("• Books borrowed and returned are balanced for this period.");

                    if (borrowed > 0)
                        insights.Add($"• Average daily borrowing rate: {(borrowed / ((dateTo.Value - dateFrom.Value).Days + 1)):F1} books per day.");

                    if (added > 0)
                        insights.Add($"• {added} new books were added to the library collection.");

                    if (accounts > 0)
                        insights.Add($"• {accounts} new user accounts were created during this period.");

                    if (borrowedChange.Contains("↑"))
                        insights.Add("• Borrowing activity has increased compared to the previous period.");
                    else if (borrowedChange.Contains("↓"))
                        insights.Add("• Borrowing activity has decreased compared to the previous period.");

                    // Draw insights
                    double lineHeight = 14;
                    foreach (string insight in insights)
                    {
                        if (currentY + lineHeight > page.Height - margin - 30)
                        {
                            // Need new page
                            page = pdf.AddPage();
                            page.Width = XUnit.FromMillimeter(210);
                            page.Height = XUnit.FromMillimeter(297);
                            gfx = XGraphics.FromPdfPage(page);
                            currentY = margin;
                        }

                        gfx.DrawString(insight, fontRegular, XBrushes.Black,
                            new XRect(margin, currentY, pageWidth, lineHeight), XStringFormats.TopLeft);
                        currentY += lineHeight;
                    }

                    currentY += 15;

                    // === FOOTER ===
                    currentY = page.Height - margin - 20;
                    gfx.DrawLine(new XPen(XColors.Gray, 0.5), margin, currentY, page.Width - margin, currentY);
                    currentY += 8;

                    gfx.DrawString("CGC Library System - Summary Report", fontSmall, XBrushes.Gray,
                        new XRect(margin, currentY, pageWidth, 10), XStringFormats.TopCenter);
                    gfx.DrawString($"Page {pdf.PageCount}", fontSmall, XBrushes.Gray,
                        new XRect(margin, currentY, pageWidth, 10), XStringFormats.TopRight);

                    // Save PDF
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

        // Helper method to draw statistic boxes
        private void DrawStatBox(XGraphics gfx, double x, double y, double width, double height,
            string title, string value, string change, XFont fontHeader, XFont fontRegular, XFont fontSmall)
        {
            // Draw box border and background
            gfx.DrawRectangle(new XPen(XColors.LightGray, 1), new XSolidBrush(XColor.FromArgb(250, 250, 250)),
                x, y, width, height);

            // Draw title
            gfx.DrawString(title, fontSmall, XBrushes.Gray,
                new XRect(x + 10, y + 10, width - 20, 12), XStringFormats.TopLeft);

            // Draw value (large)
            gfx.DrawString(value, fontHeader, XBrushes.Black,
                new XRect(x + 10, y + 28, width - 20, 18), XStringFormats.TopLeft);

            // Draw change indicator
            XBrush changeBrush = XBrushes.Gray;
            if (change.Contains("↑"))
                changeBrush = XBrushes.Green;
            else if (change.Contains("↓"))
                changeBrush = XBrushes.Red;

            gfx.DrawString(change, fontSmall, changeBrush,
                new XRect(x + 10, y + 50, width - 20, 10), XStringFormats.TopLeft);
        }
        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            ExportSummaryReportToPDF();
        }
    }
}
