using System.Globalization;
using System.Net.Mail;
using System.Text;
using DB_Management.Models;
using DB_Management.Services;

namespace DB_Management
{
    public partial class Form1 : Form
    {
        private readonly AppSettings _settings;
        private readonly AppUser _currentUser;
        private readonly BindingSource _bindingSource = new();
        private StudentRepository _repository;
        private int _currentPage = 1;
        private int _totalPages = 1;
        private bool _isLoading;

        public Form1(AppSettings settings, StudentRepository repository, AppUser currentUser)
        {
            _settings = settings;
            _repository = repository;
            _currentUser = currentUser;
            InitializeComponent();
            ConfigureGrid();
            ApplyRolePermissions();
            UpdateActionState();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await RefreshDataAsync(resetToFirstPage: true);
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryBuildStudentFromInputs(out Student? student, requireSelection: false))
            {
                return;
            }

            Student studentToAdd = student!;

            await RunDatabaseActionAsync(
                async () =>
                {
                    int newId = await _repository.AddStudentAsync(studentToAdd);
                    ClearEditor();
                    await RefreshDataAsync(resetToFirstPage: true);
                    lblStatus.Text = $"Student #{newId} was added successfully.";
                },
                "The student could not be added.");
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!TryBuildStudentFromInputs(out Student? student, requireSelection: true))
            {
                return;
            }

            Student studentToUpdate = student!;

            await RunDatabaseActionAsync(
                async () =>
                {
                    await _repository.UpdateStudentAsync(studentToUpdate);
                    await RefreshDataAsync();
                    lblStatus.Text = $"Student #{studentToUpdate.Id} was updated successfully.";
                },
                "The student could not be updated.");
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            Student? selected = GetSelectedStudent();
            if (selected is null)
            {
                MessageBox.Show(
                    "Select a student row before deleting.",
                    "Delete Student",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Delete '{selected.Name}' permanently?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            await RunDatabaseActionAsync(
                async () =>
                {
                    await _repository.DeleteStudentAsync(selected.Id);
                    ClearEditor();
                    await RefreshDataAsync();
                    lblStatus.Text = $"Student #{selected.Id} was deleted successfully.";
                },
                "The student could not be deleted.");
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await RefreshDataAsync();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await RefreshDataAsync(resetToFirstPage: true);
        }

        private async void btnClearFilters_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            nudMinAge.Value = nudMinAge.Minimum;
            nudMaxAge.Value = nudMaxAge.Maximum;
            cmbPageSize.SelectedIndex = 0;
            await RefreshDataAsync(resetToFirstPage: true);
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            ClearEditor();
        }

        private async void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_currentPage <= 1)
            {
                return;
            }

            _currentPage--;
            await RefreshDataAsync();
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            if (_currentPage >= _totalPages)
            {
                return;
            }

            _currentPage++;
            await RefreshDataAsync();
        }

        private void dataGridViewStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoading)
            {
                return;
            }

            PopulateEditorFromSelection();
            UpdateActionState();
        }

        private async void cmbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!IsHandleCreated)
            {
                return;
            }

            await RefreshDataAsync(resetToFirstPage: true);
        }

        private void InputControlChanged(object? sender, EventArgs e)
        {
            UpdateActionState();
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            if (_bindingSource.Count == 0)
            {
                MessageBox.Show(
                    "There is no data to export on the current page.",
                    "Export Students",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog dialog = new()
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"students-page-{_currentPage}.csv"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                IReadOnlyList<Student> students = _bindingSource.List.Cast<Student>().ToList();
                await File.WriteAllTextAsync(dialog.FileName, BuildCsv(students), Encoding.UTF8);
                lblStatus.Text = $"Exported {students.Count} students to CSV.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"The export failed.\n\n{ex.Message}",
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnSettings_Click(object sender, EventArgs e)
        {
            using SettingsForm settingsForm = new(_settings, allowCancel: true, allowUserManagement: _currentUser.CanManageUsers);
            if (settingsForm.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            AppSettings updatedSettings = settingsForm.UpdatedSettings;
            _settings.Database = updatedSettings.Database;
            _settings.Users = updatedSettings.Users;
            AppSettingsLoader.Save(_settings);
            _repository = new StudentRepository(_settings.Database);

            lblStatus.Text = "Database settings were updated.";
            await RefreshDataAsync(resetToFirstPage: true);
        }

        private async Task RefreshDataAsync(bool resetToFirstPage = false)
        {
            if (resetToFirstPage)
            {
                _currentPage = 1;
            }

            _isLoading = true;
            ToggleLoadingState(true);

            try
            {
                int pageSize = int.Parse(cmbPageSize.SelectedItem?.ToString() ?? "10", CultureInfo.InvariantCulture);
                int? minAge = nudMinAge.Value <= nudMinAge.Minimum ? null : (int)nudMinAge.Value;
                int? maxAge = nudMaxAge.Value >= nudMaxAge.Maximum ? null : (int)nudMaxAge.Value;

                if (minAge.HasValue && maxAge.HasValue && minAge > maxAge)
                {
                    MessageBox.Show(
                        "Minimum age cannot be greater than maximum age.",
                        "Invalid Filters",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                PagedResult<Student> result = await _repository.GetStudentsAsync(
                    txtSearch.Text,
                    minAge,
                    maxAge,
                    _currentPage,
                    pageSize);

                _totalPages = Math.Max(1, (int)Math.Ceiling(result.TotalCount / (double)pageSize));
                if (_currentPage > _totalPages)
                {
                    _currentPage = _totalPages;
                    result = await _repository.GetStudentsAsync(txtSearch.Text, minAge, maxAge, _currentPage, pageSize);
                }

                _bindingSource.DataSource = result.Items.ToList();
                dataGridViewStudents.DataSource = _bindingSource;

                lblRecordCount.Text = $"Records: {result.TotalCount}";
                lblPageInfo.Text = $"Page {_currentPage} of {_totalPages}";
                lblStatus.Text = result.TotalCount == 0
                    ? "No students matched the current filters."
                    : "Student data loaded successfully.";

                PopulateEditorFromSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"The student data could not be loaded.\n\n{ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                lblStatus.Text = "Unable to load student data.";
            }
            finally
            {
                ToggleLoadingState(false);
                _isLoading = false;
                UpdateActionState();
            }
        }

        private async Task RunDatabaseActionAsync(Func<Task> action, string failureMessage)
        {
            ToggleLoadingState(true);

            try
            {
                await action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"{failureMessage}\n\n{ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                lblStatus.Text = failureMessage;
            }
            finally
            {
                ToggleLoadingState(false);
                UpdateActionState();
            }
        }

        private bool TryBuildStudentFromInputs(out Student? student, bool requireSelection)
        {
            student = null;

            if (!_currentUser.CanManageStudents)
            {
                MessageBox.Show(
                    "Your account is read-only. Sign in as an admin to change student data.",
                    "Permission Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtName.Focus();
                return false;
            }

            if (!int.TryParse(txtAge.Text.Trim(), out int age) || age < 1 || age > 120)
            {
                MessageBox.Show("Age must be a number between 1 and 120.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAge.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                try
                {
                    _ = new MailAddress(txtEmail.Text.Trim());
                }
                catch (FormatException)
                {
                    MessageBox.Show("Email format is invalid.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtEmail.Focus();
                    return false;
                }
            }

            Student? selected = GetSelectedStudent();
            if (requireSelection && selected is null)
            {
                MessageBox.Show("Select a student before updating.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            student = new Student
            {
                Id = selected?.Id ?? 0,
                Name = txtName.Text.Trim(),
                Age = age,
                Email = txtEmail.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Department = txtDepartment.Text.Trim(),
                Grade = txtGrade.Text.Trim()
            };

            return true;
        }

        private void ClearEditor()
        {
            txtName.Clear();
            txtAge.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtDepartment.Clear();
            txtGrade.Clear();
            dataGridViewStudents.ClearSelection();
            lblSelectedId.Text = "Selected ID: None";
            UpdateActionState();
        }

        private void PopulateEditorFromSelection()
        {
            Student? selected = GetSelectedStudent();
            if (selected is null)
            {
                lblSelectedId.Text = "Selected ID: None";
                return;
            }

            txtName.Text = selected.Name;
            txtAge.Text = selected.Age.ToString(CultureInfo.InvariantCulture);
            txtEmail.Text = selected.Email;
            txtPhone.Text = selected.Phone;
            txtDepartment.Text = selected.Department;
            txtGrade.Text = selected.Grade;
            lblSelectedId.Text = $"Selected ID: {selected.Id}";
        }

        private Student? GetSelectedStudent()
        {
            return dataGridViewStudents.CurrentRow?.DataBoundItem as Student;
        }

        private void ConfigureGrid()
        {
            dataGridViewStudents.AutoGenerateColumns = false;
            dataGridViewStudents.DataSource = _bindingSource;
            dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStudents.MultiSelect = false;
            dataGridViewStudents.ReadOnly = true;
            dataGridViewStudents.AllowUserToAddRows = false;
            dataGridViewStudents.AllowUserToDeleteRows = false;
            dataGridViewStudents.AllowUserToOrderColumns = true;
            dataGridViewStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewStudents.Columns.Clear();
            dataGridViewStudents.Columns.Add(CreateTextColumn("Id", "ID", 60, 50));
            dataGridViewStudents.Columns.Add(CreateTextColumn("Name", "Student Name", 120));
            dataGridViewStudents.Columns.Add(CreateTextColumn("Age", "Age", 60, 60));
            dataGridViewStudents.Columns.Add(CreateTextColumn("Email", "Email", 150));
            dataGridViewStudents.Columns.Add(CreateTextColumn("Phone", "Phone", 110));
            dataGridViewStudents.Columns.Add(CreateTextColumn("Department", "Department", 110));
            dataGridViewStudents.Columns.Add(CreateTextColumn("Grade", "Grade", 80, 70));
            dataGridViewStudents.Columns.Add(CreateTextColumn("CreatedAt", "Created", 140));
            dataGridViewStudents.Columns.Add(CreateTextColumn("UpdatedAt", "Updated", 140));
        }

        private static DataGridViewTextBoxColumn CreateTextColumn(string propertyName, string headerText, int minimumWidth, float fillWeight = 100)
        {
            return new DataGridViewTextBoxColumn
            {
                DataPropertyName = propertyName,
                HeaderText = headerText,
                MinimumWidth = minimumWidth,
                FillWeight = fillWeight,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
        }

        private void ApplyRolePermissions()
        {
            lblUserInfo.Text = $"Signed in as {_currentUser.Username} ({_currentUser.Role})";

            bool canManage = _currentUser.CanManageStudents;
            txtName.ReadOnly = !canManage;
            txtAge.ReadOnly = !canManage;
            txtEmail.ReadOnly = !canManage;
            txtPhone.ReadOnly = !canManage;
            txtDepartment.ReadOnly = !canManage;
            txtGrade.ReadOnly = !canManage;
            btnAdd.Enabled = canManage;
            btnUpdate.Enabled = canManage;
            btnDelete.Enabled = canManage;
            btnClearForm.Enabled = canManage;
        }

        private void UpdateActionState()
        {
            bool hasSelection = GetSelectedStudent() is not null;
            bool canManage = _currentUser.CanManageStudents;

            btnUpdate.Enabled = canManage && hasSelection && !_isLoading;
            btnDelete.Enabled = canManage && hasSelection && !_isLoading;
            btnAdd.Enabled = canManage && !_isLoading;
            btnClearForm.Enabled = canManage && !_isLoading;
            btnRefresh.Enabled = !_isLoading;
            btnSearch.Enabled = !_isLoading;
            btnClearFilters.Enabled = !_isLoading;
            btnExport.Enabled = !_isLoading;
            btnSettings.Enabled = !_isLoading;
            btnPrevious.Enabled = !_isLoading && _currentPage > 1;
            btnNext.Enabled = !_isLoading && _currentPage < _totalPages;
        }

        private void ToggleLoadingState(bool isLoading)
        {
            _isLoading = isLoading;
            UseWaitCursor = isLoading;
            progressBar.Visible = isLoading;
            progressBar.Style = ProgressBarStyle.Marquee;
        }

        private static string BuildCsv(IEnumerable<Student> students)
        {
            StringBuilder builder = new();
            builder.AppendLine("Id,Name,Age,Email,Phone,Department,Grade,CreatedAt,UpdatedAt");

            foreach (Student student in students)
            {
                builder.AppendLine(string.Join(",",
                    EscapeCsv(student.Id.ToString(CultureInfo.InvariantCulture)),
                    EscapeCsv(student.Name),
                    EscapeCsv(student.Age.ToString(CultureInfo.InvariantCulture)),
                    EscapeCsv(student.Email),
                    EscapeCsv(student.Phone),
                    EscapeCsv(student.Department),
                    EscapeCsv(student.Grade),
                    EscapeCsv(student.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)),
                    EscapeCsv(student.UpdatedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture))));
            }

            return builder.ToString();
        }

        private static string EscapeCsv(string value)
        {
            string escaped = value.Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }
    }
}
