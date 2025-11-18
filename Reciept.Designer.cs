namespace Library_Final
{
    partial class Reciept
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            txtReceiptNumber = new TextBox();
            txtPurpose = new TextBox();
            txtCashierName = new TextBox();
            txtAmountPaid = new TextBox();
            txtStudentID = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            dtpDatePaid = new DateTimePicker();
            label6 = new Label();
            btnUploadImage = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            dgvReceipts = new DataGridView();
            button1 = new Button();
            label7 = new Label();
            txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            StudentName = new ComboBox();
            label8 = new Label();
            ClientID = new TextBox();
            pbReceiptImage = new PictureBox();
            SearchTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dgvReceipts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbReceiptImage).BeginInit();
            SuspendLayout();
            // 
            // txtReceiptNumber
            // 
            txtReceiptNumber.Location = new Point(181, 146);
            txtReceiptNumber.Name = "txtReceiptNumber";
            txtReceiptNumber.Size = new Size(275, 27);
            txtReceiptNumber.TabIndex = 0;
            // 
            // txtPurpose
            // 
            txtPurpose.Location = new Point(561, 284);
            txtPurpose.Name = "txtPurpose";
            txtPurpose.Size = new Size(275, 27);
            txtPurpose.TabIndex = 1;
            // 
            // txtCashierName
            // 
            txtCashierName.Location = new Point(561, 216);
            txtCashierName.Name = "txtCashierName";
            txtCashierName.Size = new Size(275, 27);
            txtCashierName.TabIndex = 2;
            // 
            // txtAmountPaid
            // 
            txtAmountPaid.Location = new Point(561, 146);
            txtAmountPaid.Name = "txtAmountPaid";
            txtAmountPaid.Size = new Size(275, 27);
            txtAmountPaid.TabIndex = 3;
            // 
            // txtStudentID
            // 
            txtStudentID.Location = new Point(181, 214);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(275, 27);
            txtStudentID.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(181, 123);
            label1.Name = "label1";
            label1.Size = new Size(117, 20);
            label1.TabIndex = 5;
            label1.Text = "Receipt Number";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(561, 261);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 6;
            label2.Text = " Purpose";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(561, 193);
            label3.Name = "label3";
            label3.Size = new Size(105, 20);
            label3.TabIndex = 7;
            label3.Text = "Cashier Name ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(561, 123);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 8;
            label4.Text = "Amount Paid";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(181, 191);
            label5.Name = "label5";
            label5.Size = new Size(79, 20);
            label5.TabIndex = 9;
            label5.Text = "Student ID";
            // 
            // dtpDatePaid
            // 
            dtpDatePaid.Location = new Point(561, 346);
            dtpDatePaid.Name = "dtpDatePaid";
            dtpDatePaid.Size = new Size(275, 27);
            dtpDatePaid.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(561, 323);
            label6.Name = "label6";
            label6.Size = new Size(73, 20);
            label6.TabIndex = 11;
            label6.Text = "Date Paid";
            // 
            // btnUploadImage
            // 
            btnUploadImage.Location = new Point(1092, 404);
            btnUploadImage.Name = "btnUploadImage";
            btnUploadImage.Size = new Size(154, 61);
            btnUploadImage.TabIndex = 13;
            btnUploadImage.Text = "Upload Image";
            btnUploadImage.UseVisualStyleBackColor = true;
            btnUploadImage.Click += btnUploadImage_Click;
            // 
            // btnDelete
            // 
            btnDelete.Enabled = false;
            btnDelete.Location = new Point(529, 416);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(154, 61);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete Button";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(330, 416);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(154, 61);
            btnSave.TabIndex = 15;
            btnSave.Text = "Save Button";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnSearch
            // 
            btnSearch.Enabled = false;
            btnSearch.Location = new Point(529, 416);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(154, 61);
            btnSearch.TabIndex = 16;
            btnSearch.Text = " Search Button";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(529, 416);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(165, 61);
            btnClear.TabIndex = 17;
            btnClear.Text = "Clear Button ";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvReceipts
            // 
            dgvReceipts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReceipts.Location = new Point(5, 550);
            dgvReceipts.Name = "dgvReceipts";
            dgvReceipts.RowHeadersWidth = 51;
            dgvReceipts.Size = new Size(1907, 493);
            dgvReceipts.TabIndex = 18;
            dgvReceipts.CellClick += dgvReceipts_CellClick;
            // 
            // button1
            // 
            button1.Location = new Point(1725, 27);
            button1.Name = "button1";
            button1.Size = new Size(154, 61);
            button1.TabIndex = 19;
            button1.Text = "Back to Report Book";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(181, 251);
            label7.Name = "label7";
            label7.Size = new Size(104, 20);
            label7.TabIndex = 21;
            label7.Text = "Student Name";
            // 
            // txtSearch
            // 
            txtSearch.BorderColor = Color.FromArgb(224, 224, 224);
            txtSearch.BorderRadius = 4;
            txtSearch.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            txtSearch.BorderThickness = 2;
            txtSearch.CustomizableEdges = customizableEdges1;
            txtSearch.DefaultText = "";
            txtSearch.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSearch.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSearch.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSearch.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSearch.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearch.Location = new Point(341, 39);
            txtSearch.Margin = new Padding(3, 5, 3, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Student Name/ClientID";
            txtSearch.SelectedText = "";
            txtSearch.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtSearch.Size = new Size(342, 37);
            txtSearch.TabIndex = 75;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // StudentName
            // 
            StudentName.FormattingEnabled = true;
            StudentName.Location = new Point(181, 273);
            StudentName.Name = "StudentName";
            StudentName.Size = new Size(275, 28);
            StudentName.TabIndex = 76;
            StudentName.SelectedIndexChanged += StudentName_SelectedIndexChanged;
            StudentName.TextChanged += StudentName_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(181, 315);
            label8.Name = "label8";
            label8.Size = new Size(66, 20);
            label8.TabIndex = 78;
            label8.Text = "Client ID";
            // 
            // ClientID
            // 
            ClientID.Location = new Point(181, 338);
            ClientID.Name = "ClientID";
            ClientID.Size = new Size(275, 27);
            ClientID.TabIndex = 77;
            ClientID.TextChanged += ClientID_TextChanged;
            // 
            // pbReceiptImage
            // 
            pbReceiptImage.Location = new Point(1011, 146);
            pbReceiptImage.Name = "pbReceiptImage";
            pbReceiptImage.Size = new Size(366, 205);
            pbReceiptImage.TabIndex = 79;
            pbReceiptImage.TabStop = false;
            // 
            // SearchTimer
            // 
            SearchTimer.Tick += SearchTimer_Tick;
            // 
            // Reciept
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(1924, 1055);
            Controls.Add(pbReceiptImage);
            Controls.Add(label8);
            Controls.Add(ClientID);
            Controls.Add(StudentName);
            Controls.Add(txtSearch);
            Controls.Add(label7);
            Controls.Add(button1);
            Controls.Add(dgvReceipts);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(btnDelete);
            Controls.Add(btnUploadImage);
            Controls.Add(label6);
            Controls.Add(dtpDatePaid);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtStudentID);
            Controls.Add(txtAmountPaid);
            Controls.Add(txtCashierName);
            Controls.Add(txtPurpose);
            Controls.Add(txtReceiptNumber);
            Controls.Add(btnSearch);
            Name = "Reciept";
            Text = "Reciept";
            Load += Reciept_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReceipts).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbReceiptImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtReceiptNumber;
        private TextBox txtPurpose;
        private TextBox txtCashierName;
        private TextBox txtAmountPaid;
        private TextBox txtStudentID;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private DateTimePicker dtpDatePaid;
        private Label label6;
        private Button btnUploadImage;
        private Button btnDelete;
        private Button btnSave;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvReceipts;
        private Button button1;
        private Label label7;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private ComboBox StudentName;
        private Label label8;
        private TextBox ClientID;
        private PictureBox pbReceiptImage;
        private System.Windows.Forms.Timer SearchTimer;
    }
}