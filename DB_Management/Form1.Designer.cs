namespace DB_Management
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtName;
        private TextBox txtAge;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtDepartment;
        private TextBox txtGrade;
        private TextBox txtSearch;
        private NumericUpDown nudMinAge;
        private NumericUpDown nudMaxAge;
        private ComboBox cmbPageSize;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnSearch;
        private Button btnClearFilters;
        private Button btnClearForm;
        private Button btnPrevious;
        private Button btnNext;
        private Button btnExport;
        private Button btnSettings;
        private DataGridView dataGridViewStudents;
        private Label lblStatus;
        private Label lblRecordCount;
        private Label lblPageInfo;
        private Label lblSelectedId;
        private Label lblUserInfo;
        private ProgressBar progressBar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Label lblTitle = new();
            GroupBox groupStudent = new();
            Label lblName = new();
            Label lblAge = new();
            Label lblEmail = new();
            Label lblPhone = new();
            Label lblDepartment = new();
            Label lblGrade = new();
            GroupBox groupFilters = new();
            Label lblSearch = new();
            Label lblMinAge = new();
            Label lblMaxAge = new();
            Label lblPageSize = new();
            GroupBox groupGrid = new();
            progressBar = new ProgressBar();
            lblUserInfo = new Label();
            lblSelectedId = new Label();
            lblPageInfo = new Label();
            lblRecordCount = new Label();
            lblStatus = new Label();
            btnSettings = new Button();
            btnExport = new Button();
            btnNext = new Button();
            btnPrevious = new Button();
            dataGridViewStudents = new DataGridView();
            txtName = new TextBox();
            txtAge = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtDepartment = new TextBox();
            txtGrade = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnClearForm = new Button();
            txtSearch = new TextBox();
            nudMinAge = new NumericUpDown();
            nudMaxAge = new NumericUpDown();
            cmbPageSize = new ComboBox();
            btnSearch = new Button();
            btnClearFilters = new Button();
            groupStudent.SuspendLayout();
            groupFilters.SuspendLayout();
            groupGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxAge).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(236, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student Manager";
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoSize = true;
            lblUserInfo.Location = new Point(22, 60);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(84, 20);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Signed in as";
            // 
            // btnSettings
            // 
            btnSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSettings.Location = new Point(1063, 23);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(95, 32);
            btnSettings.TabIndex = 6;
            btnSettings.Text = "Settings";
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // groupStudent
            // 
            groupStudent.Controls.Add(lblName);
            groupStudent.Controls.Add(lblAge);
            groupStudent.Controls.Add(lblEmail);
            groupStudent.Controls.Add(lblPhone);
            groupStudent.Controls.Add(lblDepartment);
            groupStudent.Controls.Add(lblGrade);
            groupStudent.Controls.Add(txtName);
            groupStudent.Controls.Add(txtAge);
            groupStudent.Controls.Add(txtEmail);
            groupStudent.Controls.Add(txtPhone);
            groupStudent.Controls.Add(txtDepartment);
            groupStudent.Controls.Add(txtGrade);
            groupStudent.Controls.Add(btnAdd);
            groupStudent.Controls.Add(btnUpdate);
            groupStudent.Controls.Add(btnDelete);
            groupStudent.Controls.Add(btnRefresh);
            groupStudent.Controls.Add(btnClearForm);
            groupStudent.Controls.Add(lblSelectedId);
            groupStudent.Location = new Point(20, 95);
            groupStudent.Name = "groupStudent";
            groupStudent.Size = new Size(470, 290);
            groupStudent.TabIndex = 2;
            groupStudent.TabStop = false;
            groupStudent.Text = "Student Details";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 37);
            lblName.Text = "Student Name";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(20, 75);
            lblAge.Text = "Age";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 113);
            lblEmail.Text = "Email";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(20, 151);
            lblPhone.Text = "Phone";
            // 
            // lblDepartment
            // 
            lblDepartment.AutoSize = true;
            lblDepartment.Location = new Point(20, 189);
            lblDepartment.Text = "Department";
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.Location = new Point(20, 227);
            lblGrade.Text = "Grade";
            // 
            // txtName
            // 
            txtName.Location = new Point(140, 34);
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 27);
            txtName.TabIndex = 6;
            txtName.TextChanged += InputControlChanged;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(140, 72);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(120, 27);
            txtAge.TabIndex = 7;
            txtAge.TextChanged += InputControlChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(140, 110);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(300, 27);
            txtEmail.TabIndex = 8;
            txtEmail.TextChanged += InputControlChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(140, 148);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(300, 27);
            txtPhone.TabIndex = 9;
            txtPhone.TextChanged += InputControlChanged;
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new Point(140, 186);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(300, 27);
            txtDepartment.TabIndex = 10;
            txtDepartment.TextChanged += InputControlChanged;
            // 
            // txtGrade
            // 
            txtGrade.Location = new Point(140, 224);
            txtGrade.Name = "txtGrade";
            txtGrade.Size = new Size(120, 27);
            txtGrade.TabIndex = 11;
            txtGrade.TextChanged += InputControlChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(20, 255);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(85, 29);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(111, 255);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(85, 29);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(202, 255);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(85, 29);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(293, 255);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(70, 29);
            btnRefresh.TabIndex = 15;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClearForm
            // 
            btnClearForm.Location = new Point(369, 255);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(71, 29);
            btnClearForm.TabIndex = 16;
            btnClearForm.Text = "Clear";
            btnClearForm.UseVisualStyleBackColor = true;
            btnClearForm.Click += btnClearForm_Click;
            // 
            // lblSelectedId
            // 
            lblSelectedId.AutoSize = true;
            lblSelectedId.Location = new Point(278, 227);
            lblSelectedId.Name = "lblSelectedId";
            lblSelectedId.Size = new Size(123, 20);
            lblSelectedId.TabIndex = 17;
            lblSelectedId.Text = "Selected ID: None";
            // 
            // groupFilters
            // 
            groupFilters.Controls.Add(lblSearch);
            groupFilters.Controls.Add(lblMinAge);
            groupFilters.Controls.Add(lblMaxAge);
            groupFilters.Controls.Add(lblPageSize);
            groupFilters.Controls.Add(txtSearch);
            groupFilters.Controls.Add(nudMinAge);
            groupFilters.Controls.Add(nudMaxAge);
            groupFilters.Controls.Add(cmbPageSize);
            groupFilters.Controls.Add(btnSearch);
            groupFilters.Controls.Add(btnClearFilters);
            groupFilters.Location = new Point(505, 95);
            groupFilters.Name = "groupFilters";
            groupFilters.Size = new Size(653, 110);
            groupFilters.TabIndex = 3;
            groupFilters.TabStop = false;
            groupFilters.Text = "Search and Filters";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(18, 32);
            lblSearch.Text = "Search by details";
            // 
            // lblMinAge
            // 
            lblMinAge.AutoSize = true;
            lblMinAge.Location = new Point(314, 32);
            lblMinAge.Text = "Min Age";
            // 
            // lblMaxAge
            // 
            lblMaxAge.AutoSize = true;
            lblMaxAge.Location = new Point(416, 32);
            lblMaxAge.Text = "Max Age";
            // 
            // lblPageSize
            // 
            lblPageSize.AutoSize = true;
            lblPageSize.Location = new Point(518, 32);
            lblPageSize.Text = "Page Size";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(18, 56);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(275, 27);
            txtSearch.TabIndex = 4;
            // 
            // nudMinAge
            // 
            nudMinAge.Location = new Point(314, 56);
            nudMinAge.Name = "nudMinAge";
            nudMinAge.Size = new Size(83, 27);
            nudMinAge.TabIndex = 5;
            // 
            // nudMaxAge
            // 
            nudMaxAge.Location = new Point(416, 56);
            nudMaxAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            nudMaxAge.Name = "nudMaxAge";
            nudMaxAge.Size = new Size(83, 27);
            nudMaxAge.TabIndex = 6;
            nudMaxAge.Value = new decimal(new int[] { 120, 0, 0, 0 });
            // 
            // cmbPageSize
            // 
            cmbPageSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPageSize.FormattingEnabled = true;
            cmbPageSize.Items.AddRange(new object[] { "10", "25", "50" });
            cmbPageSize.Location = new Point(518, 55);
            cmbPageSize.Name = "cmbPageSize";
            cmbPageSize.Size = new Size(82, 28);
            cmbPageSize.TabIndex = 7;
            cmbPageSize.SelectedIndex = 0;
            cmbPageSize.SelectedIndexChanged += cmbPageSize_SelectedIndexChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(606, 28);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(41, 25);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "Go";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClearFilters
            // 
            btnClearFilters.Location = new Point(606, 58);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Size = new Size(41, 25);
            btnClearFilters.TabIndex = 9;
            btnClearFilters.Text = "All";
            btnClearFilters.UseVisualStyleBackColor = true;
            btnClearFilters.Click += btnClearFilters_Click;
            // 
            // groupGrid
            // 
            groupGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupGrid.Controls.Add(progressBar);
            groupGrid.Controls.Add(btnExport);
            groupGrid.Controls.Add(btnNext);
            groupGrid.Controls.Add(btnPrevious);
            groupGrid.Controls.Add(lblPageInfo);
            groupGrid.Controls.Add(lblRecordCount);
            groupGrid.Controls.Add(dataGridViewStudents);
            groupGrid.Location = new Point(505, 215);
            groupGrid.Name = "groupGrid";
            groupGrid.Size = new Size(653, 435);
            groupGrid.TabIndex = 4;
            groupGrid.TabStop = false;
            groupGrid.Text = "Students";
            // 
            // progressBar
            // 
            progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            progressBar.Location = new Point(439, 26);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(118, 18);
            progressBar.TabIndex = 6;
            progressBar.Visible = false;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.Location = new Point(563, 22);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(75, 29);
            btnExport.TabIndex = 5;
            btnExport.Text = "Export";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // btnNext
            // 
            btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnNext.Location = new Point(563, 398);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(75, 29);
            btnNext.TabIndex = 4;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnPrevious.Location = new Point(482, 398);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(75, 29);
            btnPrevious.TabIndex = 3;
            btnPrevious.Text = "Previous";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // lblPageInfo
            // 
            lblPageInfo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPageInfo.AutoSize = true;
            lblPageInfo.Location = new Point(18, 403);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(75, 20);
            lblPageInfo.TabIndex = 2;
            lblPageInfo.Text = "Page 1 of 1";
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.Location = new Point(18, 27);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(73, 20);
            lblRecordCount.TabIndex = 1;
            lblRecordCount.Text = "Records: 0";
            // 
            // dataGridViewStudents
            // 
            dataGridViewStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStudents.Location = new Point(18, 57);
            dataGridViewStudents.Name = "dataGridViewStudents";
            dataGridViewStudents.RowHeadersWidth = 51;
            dataGridViewStudents.Size = new Size(620, 332);
            dataGridViewStudents.TabIndex = 0;
            dataGridViewStudents.SelectionChanged += dataGridViewStudents_SelectionChanged;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.BorderStyle = BorderStyle.FixedSingle;
            lblStatus.Location = new Point(20, 663);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(1138, 28);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Ready.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 706);
            Controls.Add(lblStatus);
            Controls.Add(btnSettings);
            Controls.Add(groupGrid);
            Controls.Add(groupFilters);
            Controls.Add(groupStudent);
            Controls.Add(lblUserInfo);
            Controls.Add(lblTitle);
            MinimumSize = new Size(1100, 720);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Manager";
            Load += Form1_Load;
            groupStudent.ResumeLayout(false);
            groupStudent.PerformLayout();
            groupFilters.ResumeLayout(false);
            groupFilters.PerformLayout();
            groupGrid.ResumeLayout(false);
            groupGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxAge).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
