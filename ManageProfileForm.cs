using LibraryCGC;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Library_Final
{
    public partial class ManageProfileForm : Form
    {
        private readonly string connectionString =
            "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=LibraryDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;";

        private int currentEmployeeID; // Store logged-in user's ID
        public event Action<string> SemesterChanged;
        private Form1 form1;

        public ManageProfileForm(int employeeId, Form1 existingForm1 = null)
        {
            InitializeComponent();
            currentEmployeeID = employeeId;
            form1 = existingForm1; // Store the reference
        }

        private void ManageProfileForm_Load(object sender, EventArgs e)
        {
            LoadEmployeeData();

            comboBox1.Items.Add("1st Semester");
            comboBox1.Items.Add("2nd Semester");

            // Load the saved semester value
            comboBox1.SelectedItem = SessionData.CurrentSemester;

            if (form1 != null && !form1.IsDisposed)
            {
                form1.UpdateLabel(comboBox1.SelectedItem?.ToString());
            }


        }

        // 💾 BACKUP DATABASE METHOD
        private void BackupDatabase()
        {
            try
            {
                using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
                {
                    folderDialog.Description = "Select folder to save backup";

                    if (folderDialog.ShowDialog() == DialogResult.OK)
                    {
                        string backupFolder = folderDialog.SelectedPath;
                        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                        string backupFileName = $"LibraryDB_Backup_{timestamp}.bak";
                        string backupPath = Path.Combine(backupFolder, backupFileName);

                        string backupQuery = $@"
                    BACKUP DATABASE [LibraryDB] 
                    TO DISK = '{backupPath}' 
                    WITH FORMAT, 
                    MEDIANAME = 'LibraryDBBackup',
                    NAME = 'Full Backup of LibraryDB';";

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        using (SqlCommand cmd = new SqlCommand(backupQuery, conn))
                        {
                            conn.Open();

                            // Show progress message
                            Cursor = Cursors.WaitCursor;

                            cmd.ExecuteNonQuery();

                            Cursor = Cursors.Default;

                            MessageBox.Show(
                                $"Database backup completed successfully!\n\nBackup saved to:\n{backupPath}",
                                "Backup Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            // Log the backup activity
                            LogActivity("Database Backup", $"Backup created: {backupFileName}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show(
                    $"Error creating backup:\n\n{ex.Message}",
                    "Backup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // 🔄 RESTORE DATABASE METHOD
        // 🔄 RESTORE DATABASE METHOD - FIXED VERSION
        private void RestoreDatabase()
        {
            try
            {
                // Confirmation dialog
                DialogResult result = MessageBox.Show(
                    "WARNING: Restoring the database will replace ALL current data with the backup data.\n\n" +
                    "The application will close after restore. You'll need to restart it.\n\n" +
                    "Are you sure you want to continue?",
                    "Confirm Restore",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result != DialogResult.Yes)
                    return;

                using (OpenFileDialog openDialog = new OpenFileDialog())
                {
                    openDialog.Filter = "Backup Files (*.bak)|*.bak|All Files (*.*)|*.*";
                    openDialog.Title = "Select Backup File to Restore";

                    if (openDialog.ShowDialog() == DialogResult.OK)
                    {
                        string backupPath = openDialog.FileName;

                        // IMPORTANT: Connect to MASTER database, not LibraryDB
                        string masterConnectionString =
                            "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;";

                        Cursor = Cursors.WaitCursor;

                        using (SqlConnection conn = new SqlConnection(masterConnectionString))
                        {
                            conn.Open();

                            try
                            {
                                // Step 1: Close all connections to LibraryDB
                                string killConnectionsQuery = @"
                            ALTER DATABASE [LibraryDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;";

                                using (SqlCommand cmd = new SqlCommand(killConnectionsQuery, conn))
                                {
                                    cmd.ExecuteNonQuery();
                                }

                                // Step 2: Restore database
                                string restoreQuery = $@"
                            RESTORE DATABASE [LibraryDB] 
                            FROM DISK = '{backupPath}' 
                            WITH REPLACE;";

                                using (SqlCommand cmd = new SqlCommand(restoreQuery, conn))
                                {
                                    cmd.CommandTimeout = 300; // 5 minutes timeout
                                    cmd.ExecuteNonQuery();
                                }

                                // Step 3: Set back to multi user
                                string setMultiUserQuery = @"
                            ALTER DATABASE [LibraryDB] SET MULTI_USER;";

                                using (SqlCommand cmd = new SqlCommand(setMultiUserQuery, conn))
                                {
                                    cmd.ExecuteNonQuery();
                                }

                                Cursor = Cursors.Default;

                                MessageBox.Show(
                                    "Database restored successfully!\n\nThe application will now close. Please restart it.",
                                    "Restore Success",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information
                                );

                                // Log the restore activity (optional)
                                try
                                {
                                    LogActivity("Database Restore", $"Database restored from: {Path.GetFileName(backupPath)}");
                                }
                                catch { }

                                // Close the entire application
                                Application.Exit();
                            }
                            catch (Exception ex)
                            {
                                // Make sure database is set back to multi-user even if restore fails
                                try
                                {
                                    string setMultiUserQuery = @"
                                ALTER DATABASE [LibraryDB] SET MULTI_USER;";

                                    using (SqlCommand cmd = new SqlCommand(setMultiUserQuery, conn))
                                    {
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                                catch { }

                                throw;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show(
                    $"Error restoring database:\n\n{ex.Message}",
                    "Restore Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // 📝 LOG ACTIVITY METHOD (Optional - logs backup/restore actions)
        private void LogActivity(string action, string details)
        {
            try
            {
                string logQuery = @"
            INSERT INTO ActivityLogs (EmployeeID, Action, Details, Timestamp)
            VALUES (@EmployeeID, @Action, @Details, GETDATE())";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(logQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeID", currentEmployeeID);
                    cmd.Parameters.AddWithValue("@Action", action);
                    cmd.Parameters.AddWithValue("@Details", details);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // If ActivityLogs table doesn't exist, silently fail
                // You can remove this method if you don't have an ActivityLogs table
            }
        }


        // 🧾 Load employee data into form fields
        private void LoadEmployeeData()
        {
            string query = "SELECT * FROM Employees WHERE EmployeeID = @EmployeeID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@EmployeeID", currentEmployeeID);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtFirstName.Text = reader["FirstName"].ToString();
                        txtLastName.Text = reader["LastName"].ToString();
                        txtDepartment.Text = reader["Department"].ToString();
                        txtPosition.Text = reader["Position"].ToString();
                        txtPhoneNumber.Text = reader["PhoneNumber"].ToString();
                        txtEmail.Text = reader["EmailAddress"].ToString();
                        txtUsername.Text = reader["Username"].ToString();

                        // Don't load password for security reasons
                        txtPassword.Text = "";
                        if (picProfile.Image != null && currentImageBytes == null)
                        {
                            using (MemoryStream ms = new MemoryStream())
                            {
                                picProfile.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                currentImageBytes = ms.ToArray();
                            }
                        }

                    }
                }
            }
        }
        // Add a field to store image bytes
        private byte[] currentImageBytes = null;

        // 🖼️ Change profile picture
        private void btnChangeImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Dispose of previous image safely
                    if (picProfile.Image != null)
                    {
                        picProfile.Image.Dispose();
                        picProfile.Image = null;
                    }

                    // Read file into byte array first (avoids file lock)
                    currentImageBytes = File.ReadAllBytes(ofd.FileName);

                    // Create image from byte array for display
                    using (MemoryStream ms = new MemoryStream(currentImageBytes))
                    {
                        picProfile.Image = new Bitmap(ms);
                        picProfile.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                }
            }
        }

        // 💾 Save updated profile data
        // 💾 Save updated profile data
        private void btnSaveChanges_Click(object sender, EventArgs e)
        {

            // Check if email is empty
            string email = txtEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Email cannot be empty.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus();
                return;
            }

            string email2 = txtFirstName.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("First Name cannot be empty.", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFirstName.Focus();
                return;
            }

            string email3 = txtLastName.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Last Name cannot be empty.", "   ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLastName.Focus();
                return;
            }

            string email4 = txtPosition.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Position cannot be empty.", "   ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPosition.Focus();
                return;
            }

            string email6 = txtPhoneNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Phone Number cannot be empty.", "   ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPhoneNumber.Focus();
                return;
            }

            string phone = txtPhoneNumber.Text.Trim();

            // Numbers-only check
            if (!phone.All(char.IsDigit))
            {
                MessageBox.Show("Phone number must contain digits only.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhoneNumber.Focus();
                return;
            }

            // Length check (11 digits)
            if (phone.Length != 11)
            {
                MessageBox.Show("Phone number must be exactly 11 digits.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhoneNumber.Focus();
                return;
            }





            // Separate if for invalid email
            if (!string.IsNullOrWhiteSpace(email) &&
                !email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase) &&
                !email.EndsWith(".citiglobalcollege.edu.ph", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Email must end with @gmail.com or .citiglobalcollege.edu.ph", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }






            // Check if email is already used by another employee
            string checkEmailQuery = "SELECT COUNT(*) FROM Employees WHERE EmailAddress = @EmailAddress AND EmployeeID != @EmployeeID";
            using (SqlConnection connCheck = new SqlConnection(connectionString))
            using (SqlCommand cmdCheck = new SqlCommand(checkEmailQuery, connCheck))
            {
                cmdCheck.Parameters.AddWithValue("@EmailAddress", txtEmail.Text.Trim());
                cmdCheck.Parameters.AddWithValue("@EmployeeID", currentEmployeeID);

                connCheck.Open();
                int count = (int)cmdCheck.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("This email address is already in use by another employee. Please use a different email.",
                        "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Text = "";
                    return;
                }
            }

            try
            {
                // Validate password if user is trying to change it
                bool isChangingPassword = !string.IsNullOrWhiteSpace(txtPassword.Text);

                if (isChangingPassword)
                {
                    if (txtPassword.Text != txtConfirmPassword.Text)
                    {
                        MessageBox.Show("Passwords do not match!", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Build dynamic query based on whether password is being changed
                string query;
                if (isChangingPassword)
                {
                    query = @"
                        UPDATE Employees
                        SET FirstName = @FirstName,
                            LastName = @LastName,
                            Department = @Department,
                            Position = @Position,
                            PhoneNumber = @PhoneNumber,
                            EmailAddress = @EmailAddress,
                            Username = @Username,
                            Password = @Password,
                            ProfileImage = @ProfileImage,
                            LastUpdated = GETDATE()
                        WHERE EmployeeID = @EmployeeID";
                }
                else
                {
                    query = @"
                        UPDATE Employees
                        SET FirstName = @FirstName,
                            LastName = @LastName,
                            Department = @Department,
                            Position = @Position,
                            PhoneNumber = @PhoneNumber,
                            EmailAddress = @EmailAddress,
                            Username = @Username,
                            ProfileImage = @ProfileImage,
                            LastUpdated = GETDATE()
                        WHERE EmployeeID = @EmployeeID";
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeID", currentEmployeeID);
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Department", string.IsNullOrWhiteSpace(txtDepartment.Text) ? (object)DBNull.Value : txtDepartment.Text.Trim());
                    cmd.Parameters.AddWithValue("@Position", string.IsNullOrWhiteSpace(txtPosition.Text) ? (object)DBNull.Value : txtPosition.Text.Trim());
                    cmd.Parameters.AddWithValue("@PhoneNumber", string.IsNullOrWhiteSpace(txtPhoneNumber.Text) ? (object)DBNull.Value : txtPhoneNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@EmailAddress", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());

                    // Only add password parameter if changing password
                    if (isChangingPassword)
                    {
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());
                    }

                    if (currentImageBytes != null && currentImageBytes.Length > 0)
                    {
                        cmd.Parameters.Add("@ProfileImage", SqlDbType.VarBinary, -1).Value = currentImageBytes;
                    }
                    else
                    {
                        cmd.Parameters.Add("@ProfileImage", SqlDbType.VarBinary, -1).Value = DBNull.Value;
                    }


                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Profile updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear password fields after successful update
                    txtPassword.Text = "";
                    txtConfirmPassword.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating profile: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🧠 Convert PictureBox image to byte array
        private byte[] ImageToByteArray(Image image)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        // 🔒 Hash password (if you want to implement this later)
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        // 🔙 Back button handler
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

            // If not open, create it
            Form1 form1 = new Form1(SessionData.CurrentEmployeeID);
            form1.Show();
            this.Hide();
        }

        private void semester_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Save the selected semester
            SessionData.CurrentSemester = comboBox1.SelectedItem?.ToString();

            // Update Form1 label when ComboBox value changes
            if (form1 != null && !form1.IsDisposed)
            {
                form1.UpdateLabel(comboBox1.SelectedItem?.ToString());
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            BackupDatabase();
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            RestoreDatabase();
        }
    }
}
