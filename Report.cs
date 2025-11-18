using LibraryCGC;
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

// Add these using statements at the top of Report.cs
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using System.IO;

namespace Library_Final
{
    public partial class Report : Form
    {
        SqlConnection con = new SqlConnection(@"  Data Source=(LocalDB)\MSSQLLocalDB;
Initial Catalog=LibraryDB;
Integrated Security=True;
Encrypt=True;
Trust Server Certificate=True;
");

        private string connectionString = " Data Source=(LocalDB)\\MSSQLLocalDB;\r\nInitial Catalog=LibraryDB;\r\nIntegrated Security=True;\r\nEncrypt=True;\r\nTrust Server Certificate=True;\r\n";

        public Report()
        {
            InitializeComponent();
        }

        private void BorrowedBUTTON_Click(object sender, EventArgs e)
        {
            BorrowedPANEL.Visible = true;
            ReturnedPANEL.Visible = false;
            InventoryPANEL.Visible = false;
        }

        private void Report_Load(object sender, EventArgs e)
        {
            //live data
            lblTotalReturned.Text = GlobalEvents.GetTotalReturnedBooks().ToString();
            lblWithPenalties.Text = GlobalEvents.GetStudentsWithPenalties().ToString();
            lblTotalPenalties.Text = "₱" + GlobalEvents.GetTotalPenalties().ToString("N2");

            //load combo boxes for inventory filter
            LoadCategoryCombo();
            LoadStatusCombo();

            LoadBookStats();
            LoadReturnStats();

            // ✅ Set date range to show ALL data (e.g., last 30 days or all time)
            dtpReturnStart.Value = DateTime.Now.AddMonths(-6); // Last 6 months
            dtpReturnEnd.Value = DateTime.Now;

            dtpStart.Value = DateTime.Now;
            dtpEnd.Value = DateTime.Now;

            BorrowedPANEL.Visible = true;
            ReturnedPANEL.Visible = false;
            InventoryPANEL.Visible = false;

            LoadAllBorrowedBooks();
            LoadAllReturnedBooks();
            LoadAllBooks();

            StyleDataGrid(dgvBorrowedBooks);
            StyleDataGrid(dgvReturnedBooks);
            StyleDataGrid(dataGridBooks);

            // ✅ Setup combo boxes AFTER loading data
            cmbClientType.Items.Add("All");
            cmbClientType.Items.Add("Student");
            cmbClientType.Items.Add("Faculty");
            cmbClientType.SelectedIndex = 0;



            cmbSource.Items.Add("All");
            cmbSource.Items.Add("Purchased");
            cmbSource.Items.Add("Donate");
            cmbSource.SelectedIndex = 0;
        }

        // 1. Export Borrowed Books to PDF
        // 2. Export Returned Books to PDF (FIXED VERSION)
        // Export Returned Books to PDF - OPTIMIZED VERSION
        private void ExportReturnedBooksToPDF()
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "PDF Files|*.pdf",
                    FileName = $"ReturnedBooks_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                    Title = "Export Returned Books to PDF"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    PdfDocument pdf = new PdfDocument();
                    PdfPage page = pdf.AddPage();
                    page.Orientation = PdfSharp.PageOrientation.Landscape;
                    page.Width = XUnit.FromMillimeter(297);
                    page.Height = XUnit.FromMillimeter(210);
                    XGraphics gfx = XGraphics.FromPdfPage(page);

                    // SMALLER FONTS for better fit
                    var fontTitle = new XFont("Arial", 14, XFontStyle.Bold);
                    var fontHeader = new XFont("Arial", 7, XFontStyle.Bold);
                    var fontRegular = new XFont("Arial", 6);
                    var fontSmall = new XFont("Arial", 5);

                    double margin = XUnit.FromMillimeter(8);  // Reduced margin
                    double pageWidth = page.Width - (margin * 2);
                    double currentY = margin;

                    // Title
                    gfx.DrawString("CGC LIBRARY SYSTEM", fontTitle, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 18), XStringFormats.TopCenter);
                    currentY += 20;

                    gfx.DrawString("Returned Books Report", fontHeader, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 12), XStringFormats.TopCenter);
                    currentY += 14;

                    // Statistics
                    gfx.DrawString($"Total Returns: {lblTotalReturned.Text}  |  " +
                                  $"With Penalties: {lblWithPenalties.Text}  |  " +
                                  $"Total Penalties: {lblTotalPenalties.Text}", fontSmall, XBrushes.Black,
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
                    var visibleColumns = dgvReturnedBooks.Columns.Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .ToList();

                    if (visibleColumns.Count == 0)
                    {
                        MessageBox.Show("No visible columns to export.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    double availableWidth = pageWidth - 5;
                    double[] columnWidths = new double[visibleColumns.Count];

                    // TIGHTER column width allocation
                    for (int i = 0; i < visibleColumns.Count; i++)
                    {
                        string colName = visibleColumns[i].Name.ToLower();

                        if (colName.Contains("returnid") || colName.Contains("issueid"))
                            columnWidths[i] = availableWidth * 0.05;
                        else if (colName.Contains("date"))
                            columnWidths[i] = availableWidth * 0.08;  // Reduced from 0.10
                        else if (colName.Contains("clientname") || colName.Contains("name"))
                            columnWidths[i] = availableWidth * 0.11;  // Reduced from 0.13
                        else if (colName.Contains("clienttype") || colName.Contains("type"))
                            columnWidths[i] = availableWidth * 0.07;  // Reduced from 0.08
                        else if (colName.Contains("penalty") || colName.Contains("fine"))
                            columnWidths[i] = availableWidth * 0.06;  // Reduced from 0.07
                        else if (colName.Contains("source") || colName.Contains("condition"))
                            columnWidths[i] = availableWidth * 0.07;  // Reduced from 0.08
                        else if (colName.Contains("booktitle") || colName.Contains("title"))
                            columnWidths[i] = availableWidth * 0.14;  // Reduced from 0.15
                        else if (colName.Contains("clientid"))
                            columnWidths[i] = availableWidth * 0.06;  // Reduced from 0.07
                        else if (colName.Contains("isbn"))
                            columnWidths[i] = availableWidth * 0.09;  // Reduced from 0.10
                        else
                            columnWidths[i] = availableWidth * 0.07;
                    }

                    double totalWidth = columnWidths.Sum();
                    for (int i = 0; i < columnWidths.Length; i++)
                    {
                        columnWidths[i] = (columnWidths[i] / totalWidth) * availableWidth;
                    }

                    double rowHeight = 13;  // Reduced from 16
                    double headerHeight = 15;  // Reduced from 18

                    // Draw headers
                    double currentX = margin + 2;
                    gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(240, 240, 240)),
                        currentX, currentY, availableWidth, headerHeight);

                    for (int i = 0; i < visibleColumns.Count; i++)
                    {
                        gfx.DrawRectangle(new XPen(XColors.Gray, 0.3), currentX, currentY, columnWidths[i], headerHeight);
                        string headerText = visibleColumns[i].HeaderText;

                        // More aggressive truncation
                        if (headerText.Length > 12)
                            headerText = headerText.Substring(0, 10) + "..";

                        gfx.DrawString(headerText, fontHeader, XBrushes.Black,
                            new XRect(currentX + 1, currentY + 2, columnWidths[i] - 2, headerHeight),
                            XStringFormats.TopCenter);
                        currentX += columnWidths[i];
                    }
                    currentY += headerHeight;

                    // Draw data rows
                    int rowCount = 0;
                    foreach (DataGridViewRow row in dgvReturnedBooks.Rows)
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

                                currentX = margin + 2;
                                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(240, 240, 240)),
                                    currentX, currentY, availableWidth, headerHeight);

                                for (int i = 0; i < visibleColumns.Count; i++)
                                {
                                    gfx.DrawRectangle(new XPen(XColors.Gray, 0.3), currentX, currentY, columnWidths[i], headerHeight);
                                    string headerText = visibleColumns[i].HeaderText;
                                    if (headerText.Length > 12)
                                        headerText = headerText.Substring(0, 10) + "..";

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

                                // Dynamic truncation based on actual column width
                                int maxLength = (int)(columnWidths[i] / 2.5);  // More aggressive
                                if (cellValue.Length > maxLength)
                                    cellValue = cellValue.Substring(0, Math.Max(maxLength - 2, 1)) + "..";

                                gfx.DrawString(cellValue, fontRegular, XBrushes.Black,
                                    new XRect(currentX + 1, currentY + 1, columnWidths[i] - 2, rowHeight),
                                    XStringFormats.CenterLeft);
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
                    gfx.DrawString("CGC Library System - Returned Books Report", fontSmall, XBrushes.Gray,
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

        // Complete Export Inventory Books to PDF Method
        // Complete Export Inventory Books to PDF Method - OPTIMIZED VERSION
        private void ExportInventoryBooksToPDF()
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "PDF Files|*.pdf",
                    FileName = $"InventoryBooks_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                    Title = "Export Inventory Books to PDF"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    PdfDocument pdf = new PdfDocument();
                    PdfPage page = pdf.AddPage();
                    page.Orientation = PdfSharp.PageOrientation.Landscape;
                    page.Width = XUnit.FromMillimeter(297);
                    page.Height = XUnit.FromMillimeter(210);
                    XGraphics gfx = XGraphics.FromPdfPage(page);

                    // SMALLER FONTS for better fit
                    var fontTitle = new XFont("Arial", 14, XFontStyle.Bold);
                    var fontHeader = new XFont("Arial", 7, XFontStyle.Bold);
                    var fontRegular = new XFont("Arial", 6);
                    var fontSmall = new XFont("Arial", 5);

                    double margin = XUnit.FromMillimeter(8);  // Reduced margin
                    double pageWidth = page.Width - (margin * 2);
                    double currentY = margin;

                    // Title
                    gfx.DrawString("CGC LIBRARY SYSTEM", fontTitle, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 18), XStringFormats.TopCenter);
                    currentY += 20;

                    gfx.DrawString("Complete Book Inventory Report", fontHeader, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 12), XStringFormats.TopCenter);
                    currentY += 14;

                    // Statistics
                    gfx.DrawString($"Total Books: {TotalBooks.Text}  |  " +
                                  $"Available: {Available.Text}  |  " +
                                  $"Issue Books: {Lowstack.Text}  |  " +
                                  $"Archived: {Archived.Text}", fontSmall, XBrushes.Black,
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
                    var visibleColumns = dataGridBooks.Columns.Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .ToList();

                    if (visibleColumns.Count == 0)
                    {
                        MessageBox.Show("No visible columns to export.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    double availableWidth = pageWidth - 5;
                    double[] columnWidths = new double[visibleColumns.Count];

                    // TIGHTER column width allocation
                    for (int i = 0; i < visibleColumns.Count; i++)
                    {
                        string colName = visibleColumns[i].Name.ToLower();

                        if (colName.Contains("bookid"))
                            columnWidths[i] = availableWidth * 0.06;  // Reduced from 0.08
                        else if (colName.Contains("title"))
                            columnWidths[i] = availableWidth * 0.16;  // Reduced from 0.18
                        else if (colName.Contains("author"))
                            columnWidths[i] = availableWidth * 0.11;  // Reduced from 0.12
                        else if (colName.Contains("isbn"))
                            columnWidths[i] = availableWidth * 0.09;  // Reduced from 0.10
                        else if (colName.Contains("publisher"))
                            columnWidths[i] = availableWidth * 0.11;  // Reduced from 0.12
                        else if (colName.Contains("source") || colName.Contains("category") || colName.Contains("booktype"))
                            columnWidths[i] = availableWidth * 0.07;  // Reduced from 0.08
                        else if (colName.Contains("quantity") || colName.Contains("published"))
                            columnWidths[i] = availableWidth * 0.05;  // Reduced from 0.06
                        else
                            columnWidths[i] = availableWidth * 0.07;
                    }

                    double totalWidth = columnWidths.Sum();
                    for (int i = 0; i < columnWidths.Length; i++)
                    {
                        columnWidths[i] = (columnWidths[i] / totalWidth) * availableWidth;
                    }

                    double rowHeight = 13;  // Reduced from 16
                    double headerHeight = 15;  // Reduced from 18

                    // Draw headers
                    double currentX = margin + 2;
                    gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(240, 240, 240)),
                        currentX, currentY, availableWidth, headerHeight);

                    for (int i = 0; i < visibleColumns.Count; i++)
                    {
                        gfx.DrawRectangle(new XPen(XColors.Gray, 0.3), currentX, currentY, columnWidths[i], headerHeight);
                        string headerText = visibleColumns[i].HeaderText;

                        // More aggressive truncation
                        if (headerText.Length > 12)
                            headerText = headerText.Substring(0, 10) + "..";

                        gfx.DrawString(headerText, fontHeader, XBrushes.Black,
                            new XRect(currentX + 1, currentY + 2, columnWidths[i] - 2, headerHeight),
                            XStringFormats.TopCenter);
                        currentX += columnWidths[i];
                    }
                    currentY += headerHeight;

                    // Draw data rows
                    int rowCount = 0;
                    foreach (DataGridViewRow row in dataGridBooks.Rows)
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

                                currentX = margin + 2;
                                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(240, 240, 240)),
                                    currentX, currentY, availableWidth, headerHeight);

                                for (int i = 0; i < visibleColumns.Count; i++)
                                {
                                    gfx.DrawRectangle(new XPen(XColors.Gray, 0.3), currentX, currentY, columnWidths[i], headerHeight);
                                    string headerText = visibleColumns[i].HeaderText;
                                    if (headerText.Length > 12)
                                        headerText = headerText.Substring(0, 10) + "..";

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

                                // Dynamic truncation based on actual column width
                                int maxLength = (int)(columnWidths[i] / 2.5);  // More aggressive
                                if (cellValue.Length > maxLength)
                                    cellValue = cellValue.Substring(0, Math.Max(maxLength - 2, 1)) + "..";

                                gfx.DrawString(cellValue, fontRegular, XBrushes.Black,
                                    new XRect(currentX + 1, currentY + 1, columnWidths[i] - 2, rowHeight),
                                    XStringFormats.CenterLeft);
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
                    gfx.DrawString("CGC Library System - Inventory Books Report", fontSmall, XBrushes.Gray,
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



        // 1. Export Borrowed Books to PDF (FIXED VERSION)
        // Export Borrowed Books to PDF - OPTIMIZED VERSION
        private void ExportBorrowedBooksToPDF()
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "PDF Files|*.pdf",
                    FileName = $"BorrowedBooks_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                    Title = "Export Borrowed Books to PDF"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    PdfDocument pdf = new PdfDocument();
                    PdfPage page = pdf.AddPage();
                    page.Orientation = PdfSharp.PageOrientation.Landscape;
                    page.Width = XUnit.FromMillimeter(297);
                    page.Height = XUnit.FromMillimeter(210);
                    XGraphics gfx = XGraphics.FromPdfPage(page);

                    // SMALLER FONTS for better fit
                    var fontTitle = new XFont("Arial", 14, XFontStyle.Bold);
                    var fontHeader = new XFont("Arial", 7, XFontStyle.Bold);
                    var fontRegular = new XFont("Arial", 6);
                    var fontSmall = new XFont("Arial", 5);

                    double margin = XUnit.FromMillimeter(8);  // Reduced margin
                    double pageWidth = page.Width - (margin * 2);
                    double currentY = margin;

                    // Title
                    gfx.DrawString("CGC LIBRARY SYSTEM", fontTitle, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 18), XStringFormats.TopCenter);
                    currentY += 20;

                    gfx.DrawString("Currently Borrowed Books Report", fontHeader, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 12), XStringFormats.TopCenter);
                    currentY += 14;

                    // Date
                    gfx.DrawString($"Generated: {DateTime.Now:MMMM dd, yyyy HH:mm:ss}", fontSmall, XBrushes.Black,
                        new XRect(margin, currentY, pageWidth, 8), XStringFormats.TopRight);
                    currentY += 10;

                    // Separator line
                    gfx.DrawLine(new XPen(XColors.Gray, 0.5), margin, currentY, page.Width - margin, currentY);
                    currentY += 6;

                    // Get visible columns
                    var visibleColumns = dgvBorrowedBooks.Columns.Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .ToList();

                    if (visibleColumns.Count == 0)
                    {
                        MessageBox.Show("No visible columns to export.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    double availableWidth = pageWidth - 5;
                    double[] columnWidths = new double[visibleColumns.Count];

                    // TIGHTER column width allocation
                    for (int i = 0; i < visibleColumns.Count; i++)
                    {
                        string colName = visibleColumns[i].Name.ToLower();
                        string headerText = visibleColumns[i].HeaderText.ToLower();

                        if (colName.Contains("status") || headerText.Contains("status"))
                            columnWidths[i] = availableWidth * 0.07;  // Reduced from 0.08
                        else if (colName.Contains("date") || headerText.Contains("date"))
                            columnWidths[i] = availableWidth * 0.08;  // Reduced from 0.09
                        else if (colName.Contains("studentname") || colName.Contains("clientname") ||
                                 headerText.Contains("student") || headerText.Contains("name"))
                            columnWidths[i] = availableWidth * 0.10;  // Reduced from 0.12
                        else if (colName.Contains("overdue") || headerText.Contains("overdue") ||
                                 colName.Contains("penalty") || headerText.Contains("penalty") ||
                                 colName.Contains("quantity") || headerText.Contains("quantity"))
                            columnWidths[i] = availableWidth * 0.05;  // Reduced from 0.06
                        else if (colName.Contains("source") || colName.Contains("condition") ||
                                 headerText.Contains("source") || headerText.Contains("condition"))
                            columnWidths[i] = availableWidth * 0.07;  // Reduced from 0.08
                        else if (colName.Contains("booktitle") || colName.Contains("title") ||
                                 headerText.Contains("title"))
                            columnWidths[i] = availableWidth * 0.13;  // Reduced from 0.15
                        else if (colName.Contains("clientid") || headerText.Contains("clientid"))
                            columnWidths[i] = availableWidth * 0.06;  // Reduced from 0.07
                        else if (colName.Contains("isbn") || headerText.Contains("isbn"))
                            columnWidths[i] = availableWidth * 0.09;  // Reduced from 0.10
                        else
                            columnWidths[i] = availableWidth * 0.07;  // Reduced from 0.08
                    }

                    double totalWidth = columnWidths.Sum();
                    for (int i = 0; i < columnWidths.Length; i++)
                    {
                        columnWidths[i] = (columnWidths[i] / totalWidth) * availableWidth;
                    }

                    double rowHeight = 13;  // Reduced from 16
                    double headerHeight = 15;  // Reduced from 18

                    // Draw table headers
                    double currentX = margin + 2;
                    gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(240, 240, 240)),
                        currentX, currentY, availableWidth, headerHeight);

                    for (int i = 0; i < visibleColumns.Count; i++)
                    {
                        gfx.DrawRectangle(new XPen(XColors.Gray, 0.3), currentX, currentY, columnWidths[i], headerHeight);
                        string headerText = visibleColumns[i].HeaderText;

                        // More aggressive truncation
                        if (headerText.Length > 12)
                            headerText = headerText.Substring(0, 10) + "..";

                        gfx.DrawString(headerText, fontHeader, XBrushes.Black,
                            new XRect(currentX + 1, currentY + 2, columnWidths[i] - 2, headerHeight),
                            XStringFormats.TopCenter);
                        currentX += columnWidths[i];
                    }
                    currentY += headerHeight;

                    // Draw data rows
                    int rowCount = 0;
                    foreach (DataGridViewRow row in dgvBorrowedBooks.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            // Check if we need a new page
                            if (currentY + rowHeight > page.Height - margin - 12)
                            {
                                // Add page number
                                gfx.DrawString($"Page {pdf.PageCount}", fontSmall, XBrushes.Gray,
                                    new XRect(margin, page.Height - margin - 6, pageWidth, 8), XStringFormats.TopRight);

                                page = pdf.AddPage();
                                page.Orientation = PdfSharp.PageOrientation.Landscape;
                                page.Width = XUnit.FromMillimeter(297);
                                page.Height = XUnit.FromMillimeter(210);
                                gfx = XGraphics.FromPdfPage(page);
                                currentY = margin;

                                // Redraw headers on new page
                                currentX = margin + 2;
                                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(240, 240, 240)),
                                    currentX, currentY, availableWidth, headerHeight);

                                for (int i = 0; i < visibleColumns.Count; i++)
                                {
                                    gfx.DrawRectangle(new XPen(XColors.Gray, 0.3), currentX, currentY, columnWidths[i], headerHeight);
                                    string headerText = visibleColumns[i].HeaderText;
                                    if (headerText.Length > 12)
                                        headerText = headerText.Substring(0, 10) + "..";

                                    gfx.DrawString(headerText, fontHeader, XBrushes.Black,
                                        new XRect(currentX + 1, currentY + 2, columnWidths[i] - 2, headerHeight),
                                        XStringFormats.TopCenter);
                                    currentX += columnWidths[i];
                                }
                                currentY += headerHeight;
                            }

                            currentX = margin + 2;

                            // Alternate row color
                            if (rowCount % 2 == 1)
                            {
                                gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(250, 250, 250)),
                                    currentX, currentY, availableWidth, rowHeight);
                            }

                            for (int i = 0; i < visibleColumns.Count; i++)
                            {
                                gfx.DrawRectangle(new XPen(XColors.LightGray, 0.3), currentX, currentY, columnWidths[i], rowHeight);
                                string cellValue = row.Cells[visibleColumns[i].Index].Value?.ToString() ?? "";

                                // Dynamic truncation based on actual column width
                                int maxLength = (int)(columnWidths[i] / 2.5);  // More aggressive
                                if (cellValue.Length > maxLength)
                                    cellValue = cellValue.Substring(0, Math.Max(maxLength - 2, 1)) + "..";

                                gfx.DrawString(cellValue, fontRegular, XBrushes.Black,
                                    new XRect(currentX + 1, currentY + 1, columnWidths[i] - 2, rowHeight),
                                    XStringFormats.CenterLeft);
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
                    gfx.DrawString("CGC Library System - Borrowed Books Report", fontSmall, XBrushes.Gray,
                        new XRect(margin, currentY, pageWidth, 8), XStringFormats.TopCenter);
                    gfx.DrawString($"Page {pdf.PageCount}", fontSmall, XBrushes.Gray,
                        new XRect(margin, currentY, pageWidth, 8), XStringFormats.TopRight);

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






        private void ApplyReturnedBookFilters()
        {
            try
            {
                con.Open();

                string query = "SELECT * FROM ReturnedBooks WHERE ReturnDate BETWEEN @start AND @end";

                // Name filter
                if (!string.IsNullOrEmpty(txtStudentName.Text))
                {
                    query += " AND ClientName LIKE @clientName";

                }

                // Client Type filter
                if (cmbClientType.SelectedItem != null && cmbClientType.SelectedItem.ToString() != "All")
                {
                    query += " AND ClientType = @clientType";
                }

                // Overdue filter


                // Source filter
                if (cmbSource.SelectedItem != null && cmbSource.SelectedItem.ToString() != "All")
                {
                    query += " AND Source = @source";
                }

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@start", dtpReturnStart.Value.Date);
                cmd.Parameters.AddWithValue("@end", dtpReturnEnd.Value.Date);

                if (!string.IsNullOrEmpty(txtStudentName.Text))
                    cmd.Parameters.AddWithValue("@clientName", "%" + txtStudentName.Text + "%");

                if (cmbClientType.SelectedItem != null && cmbClientType.SelectedItem.ToString() != "All")
                    cmd.Parameters.AddWithValue("@clientType", cmbClientType.SelectedItem.ToString());

                if (cmbSource.SelectedItem != null && cmbSource.SelectedItem.ToString() != "All")
                    cmd.Parameters.AddWithValue("@source", cmbSource.SelectedItem.ToString());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvReturnedBooks.DataSource = dt;
            }
            finally
            {
                con.Close();
            }
        }



        // 🧩 Load Unique Categories into ComboBox
        private void LoadCategoryCombo()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT Category FROM BooksAcq WHERE Category IS NOT NULL AND Category <> ''";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                cmbCategory.Items.Clear();
                while (reader.Read())
                {
                    cmbCategory.Items.Add(reader["Category"].ToString());
                }
                reader.Close();
            }
        }

        // 🧩 Load Unique Status (BookType) into ComboBox
        private void LoadStatusCombo()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT BookType FROM BooksAcq WHERE BookType IS NOT NULL AND BookType <> ''";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                cmbStatus.Items.Clear();
                while (reader.Read())
                {
                    cmbStatus.Items.Add(reader["BookType"].ToString());
                }
                reader.Close();
            }
        }






        // 📚 Load All Books (default)
        private void LoadAllBooks() // --------------------------------------------------------------------------------------------------------------------
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT BookID, BookTitle, Author, ISBN, Publisher, Source, Quantity, Published, Category, BookType FROM BooksAcq";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridBooks.DataSource = dt;


                if (dataGridBooks.Columns.Contains("BookID"))
                    dataGridBooks.Columns["BookID"].HeaderText = "Book Accession no.";

            }
        }


        // 📚 BOOK INVENTORY (Already in your design)
        private void LoadBookStats()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();


                // ✅ Total Books - Sum quantities instead of counting rows
                string totalBooksQuery = "SELECT ISNULL(SUM(Quantity), 0) FROM BooksAcq";
                SqlCommand cmdTotal = new SqlCommand(totalBooksQuery, conn);
                TotalBooks.Text = cmdTotal.ExecuteScalar().ToString();

                // Available (Quantity > 5 for example)
                string availableQuery = "SELECT COUNT(*) FROM BooksAcq WHERE Quantity > 5";
                SqlCommand cmdAvailable = new SqlCommand(availableQuery, conn);
                Available.Text = cmdAvailable.ExecuteScalar().ToString();

                // Low Stock (Quantity between 1–5)
                string lowStockQuery = "SELECT COUNT(*) FROM IssueBooks WHERE Status IN ('Issued', 'Overdue', 'Report filed by librarian')";
                SqlCommand cmdLow = new SqlCommand(lowStockQuery, conn);
                Lowstack.Text = cmdLow.ExecuteScalar().ToString();

                // Archived (BookType = 'Archived')

                string archivedQuery = "SELECT ISNULL(SUM(Quantity), 0) FROM BooksArchive";
                SqlCommand cmdArchived = new SqlCommand(archivedQuery, conn);
                Archived.Text = cmdArchived.ExecuteScalar().ToString();
            }
        }

        // 🔁 RETURNED BOOKS PANEL
        private void LoadReturnStats()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Total Returned Books
                string totalReturnedQuery = "SELECT COUNT(*) FROM ReturnedBooks";
                SqlCommand cmdReturned = new SqlCommand(totalReturnedQuery, conn);
                lblTotalReturned.Text = cmdReturned.ExecuteScalar().ToString();

                // With Penalties (distinct students)
                string withPenaltiesQuery = "SELECT COUNT(DISTINCT ClientID) FROM IssueBooks WHERE Penalty > 0";
                SqlCommand cmdWithPenalties = new SqlCommand(withPenaltiesQuery, conn);
                lblWithPenalties.Text = cmdWithPenalties.ExecuteScalar().ToString();

                // Total Penalties (sum)
                string totalPenaltyQuery = "SELECT ISNULL(SUM(Penalty), 0) FROM IssueBooks";
                SqlCommand cmdTotalPenalty = new SqlCommand(totalPenaltyQuery, conn);
                decimal totalPenalty = Convert.ToDecimal(cmdTotalPenalty.ExecuteScalar());
                lblTotalPenalties.Text = "₱" + totalPenalty.ToString("N2");
            }
        }



        private void LoadAllBorrowedBooks()
        {
            try
            {
                con.Open();
                string query = "SELECT * FROM IssueBooks";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBorrowedBooks.DataSource = dt;

                // ✅ Hide ReturnID and IssueID columns
                if (dgvBorrowedBooks.Columns.Contains("IssueID"))
                    dgvBorrowedBooks.Columns["IssueID"].Visible = false;


                // ✅ Hide ReturnID and IssueID columns
                if (dgvBorrowedBooks.Columns.Contains("BookID"))
                    dgvBorrowedBooks.Columns["BookID"].Visible = false;


                // ✅ Hide ReturnID and IssueID columns
                if (dgvBorrowedBooks.Columns.Contains("ReturnDate"))
                    dgvBorrowedBooks.Columns["ReturnDate"].Visible = false;








            }
            finally
            {
                con.Close();
            }
        }

        private void LoadAllReturnedBooks()
        {
            try
            {
                con.Open();
                string query = "SELECT * FROM ReturnedBooks";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvReturnedBooks.DataSource = dt;

                // ✅ Hide ReturnID and IssueID columns
                if (dgvReturnedBooks.Columns.Contains("ReturnID"))
                    dgvReturnedBooks.Columns["ReturnID"].Visible = false;

                if (dgvReturnedBooks.Columns.Contains("IssueID"))
                    dgvReturnedBooks.Columns["IssueID"].Visible = false;
            }
            finally
            {
                con.Close();
            }
        }




        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            if (rbAllBorrowed.Checked)
            {
                LoadAllBorrowedBooks();
            }
            else if (rbOverdue.Checked)
            {
                LoadOverdueBooks();
            }
            else if (rbDateRange.Checked)
            {
                LoadBorrowedWithinDateRange();
            }
        }

        private void LoadOverdueBooks()
        {
            try
            {
                con.Open();
                string query = "SELECT * FROM IssueBooks WHERE DueDate < GETDATE()";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBorrowedBooks.DataSource = dt;
            }
            finally
            {
                con.Close();
            }
        }

        private void LoadBorrowedWithinDateRange()
        {
            try
            {
                con.Open();
                string query = "SELECT * FROM IssueBooks WHERE IssueDate BETWEEN @start AND @end";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@start", dtpStart.Value.Date);
                cmd.Parameters.AddWithValue("@end", dtpEnd.Value.Date);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBorrowedBooks.DataSource = dt;
            }
            finally
            {
                con.Close();
            }
        }



        private void Decoy_Click(object sender, EventArgs e)
        {
            ReturnedPANEL.Visible = true;
            BorrowedPANEL.Visible = false;
            InventoryPANEL.Visible = false;
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1(SessionData.CurrentEmployeeID);
            form1.Show();
            this.Hide();
        }

        private void StyleDataGrid(DataGridView dgv)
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

            // ✅ Enable wrapping + auto row height
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // 🧱 Header style
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersHeight = 42;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // 📘 Row style
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.DefaultCellStyle.Padding = new Padding(5, 6, 5, 6);

            // 🪶 Alternating row style
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.Padding = new Padding(5, 6, 5, 6);

            // 🔧 Set a minimum row height (auto expands due to AllCells)
            dgv.RowTemplate.Height = 38;

            // 🧩 Apply theme style if it's Guna2 grid
            if (dgv is Guna.UI2.WinForms.Guna2DataGridView gunaGrid)
            {
                gunaGrid.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(250, 250, 250);
                gunaGrid.ThemeStyle.RowsStyle.BackColor = Color.White;
                gunaGrid.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(240, 240, 240);
                gunaGrid.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                gunaGrid.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
                // ✅ No WrapMode here — handled by DefaultCellStyle above
            }

            dgv.Refresh();
        }






        private void guna2Button1_Click(object sender, EventArgs e) // button for applying filters on returned books
        {
            ApplyReturnedBookFilters();
            try
            {
                con.Open();

                // Base query - filter by date range
                string query = "SELECT * FROM ReturnedBooks WHERE ReturnDate BETWEEN @start AND @end";

                // Student name filter
                if (!string.IsNullOrEmpty(txtStudentName.Text))
                {
                    query += " AND ClientName LIKE @clientName";
                }

                // Client Type filter
                if (cmbClientType.SelectedItem != null && cmbClientType.SelectedItem.ToString() != "All")
                {
                    query += " AND ClientType = @clientType";
                }



                // Source filter
                if (cmbSource.SelectedItem != null && cmbSource.SelectedItem.ToString() != "All")
                {
                    query += " AND Source = @source";
                }

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@start", dtpReturnStart.Value.Date);
                cmd.Parameters.AddWithValue("@end", dtpReturnEnd.Value.Date);

                if (!string.IsNullOrEmpty(txtStudentName.Text))
                    cmd.Parameters.AddWithValue("@clientName", "%" + txtStudentName.Text + "%");

                if (cmbClientType.SelectedItem != null && cmbClientType.SelectedItem.ToString() != "All")
                    cmd.Parameters.AddWithValue("@clientType", cmbClientType.SelectedItem.ToString());

                if (cmbSource.SelectedItem != null && cmbSource.SelectedItem.ToString() != "All")
                    cmd.Parameters.AddWithValue("@source", cmbSource.SelectedItem.ToString());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvReturnedBooks.DataSource = dt;
            }
            finally
            {
                con.Close();
            }
        }




        private void btnReset_Click(object sender, EventArgs e)
        {
            txtStudentName.Clear();

            dtpReturnStart.Value = DateTime.Now;
            dtpReturnEnd.Value = DateTime.Now;
            LoadAllReturnedBooks();
        }

        private void btnSearchName_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query;

                if (string.IsNullOrEmpty(txtStudentName.Text))
                {
                    // If the textbox is empty, show all data
                    query = "SELECT * FROM ReturnedBooks";
                }
                else
                {
                    // Search by both ClientName and ClientID
                    query = "SELECT * FROM ReturnedBooks WHERE ClientName LIKE @searchText OR CAST(ClientID AS NVARCHAR) LIKE @searchText";
                }

                SqlCommand cmd = new SqlCommand(query, con);

                if (!string.IsNullOrEmpty(txtStudentName.Text))
                {
                    cmd.Parameters.AddWithValue("@searchText", "%" + txtStudentName.Text + "%");
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvReturnedBooks.DataSource = dt;

                // Optional: show a message if no results
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No records found for that name or ID.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            finally
            {
                con.Close();
            }
        }

        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {
            btnSearchName_Click(sender, e);
        }


        public void UpdateTotalReturnsLabel()
        {

            SqlConnection con = new SqlConnection(@"  Data Source=(LocalDB)\MSSQLLocalDB;
Initial Catalog=LibraryDB;
Integrated Security=True;
Encrypt=True;
Trust Server Certificate=True;

");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM ReturnedBooks", con);
                int totalarchived = (int)cmd.ExecuteScalar();
                lblTotalReturned.Text = totalarchived.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void InventoryBUTTON_Click(object sender, EventArgs e)
        {
            InventoryPANEL.Visible = true;
            ReturnedPANEL.Visible = false;
            BorrowedPANEL.Visible = false;
        }

        private void guna2CustomGradientPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void InventoryFilter_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT BookID, BookTitle, Author, ISBN, Publisher, Source, Quantity, Published, Category, BookType 
                                 FROM BooksAcq 
                                 WHERE 1=1";

                // Build dynamic filter
                if (!string.IsNullOrWhiteSpace(txtSearchBook.Text))
                    query += " AND BookTitle LIKE @BookTitle";

                if (!string.IsNullOrWhiteSpace(txtAuthor.Text))
                    query += " AND Author LIKE @Author";

                if (cmbCategory.SelectedItem != null && cmbCategory.SelectedItem.ToString() != "")
                    query += " AND Category = @Category";

                if (cmbStatus.SelectedItem != null && cmbStatus.SelectedItem.ToString() != "")
                    query += " AND BookType = @BookType";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Add parameters only if used
                    if (!string.IsNullOrWhiteSpace(txtSearchBook.Text))
                        cmd.Parameters.AddWithValue("@BookTitle", "%" + txtSearchBook.Text + "%");

                    if (!string.IsNullOrWhiteSpace(txtAuthor.Text))
                        cmd.Parameters.AddWithValue("@Author", "%" + txtAuthor.Text + "%");

                    if (cmbCategory.SelectedItem != null && cmbCategory.SelectedItem.ToString() != "")
                        cmd.Parameters.AddWithValue("@Category", cmbCategory.SelectedItem.ToString());

                    if (cmbStatus.SelectedItem != null && cmbStatus.SelectedItem.ToString() != "")
                        cmd.Parameters.AddWithValue("@BookType", cmbStatus.SelectedItem.ToString());

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridBooks.DataSource = dt;
                }
            }
        }

        private void InventoryReset_Click(object sender, EventArgs e)
        {
            txtSearchBook.Clear();
            txtAuthor.Clear();
            cmbCategory.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            LoadAllBooks();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            report_module_4 report_Module_4 = new report_module_4();
            report_Module_4.Show();
            this.Hide();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            report_module_5 r = new report_module_5();
            r.Show();
            this.Hide();
        }

        private void cmbClientType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyReturnedBookFilters();
        }

        private void cmbOverdue_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyReturnedBookFilters();
        }

        private void cmbSource_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyReturnedBookFilters();
        }

        private void arthanButton2_Click(object sender, EventArgs e)
        {
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is Form1)
                {
                    openForm.Show();
                    this.Hide();
                    return;
                }
            }

            // ✅ Use SessionData when creating new Form1
            Form1 form1 = new Form1(SessionData.CurrentEmployeeID);
            form1.Show();
            this.Hide();

        }

        private void dgvReturnedBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnExportInventory_Click(object sender, EventArgs e)
        {
            ExportInventoryBooksToPDF();
        }

        private void btnExportBorrowed_Click(object sender, EventArgs e)
        {
            ExportBorrowedBooksToPDF();
        }

        private void btnExportReturned_Click(object sender, EventArgs e)
        {
            ExportReturnedBooksToPDF();
        }
    }
}
