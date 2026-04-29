using System;
using System.Drawing;
using System.Windows.Forms;
using OkulBilgiSistemi.Data.Dtos;
using OkulBilgiSistemi.Data.Services;

namespace OkulBilgiSistemi.WinForms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RefreshLists();
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            RefreshLists();
            SetStatus("Listeler yenilendi.", true);
        }

        private void AddFacultyButton_Click(object sender, EventArgs e)
        {
            using (var service = new OkulService())
            {
                var result = service.AddFaculty(new FacultyInput
                {
                    Name = facultyNameTextBox.Text,
                    DeanName = deanTextBox.Text,
                    Phone = facultyPhoneTextBox.Text,
                    Email = emailTextBox.Text,
                    EstablishedYear = (int)establishedYearNumeric.Value
                });

                SetStatus(result.Message, result.Success);

                if (result.Success)
                {
                    facultyNameTextBox.Clear();
                    deanTextBox.Clear();
                    facultyPhoneTextBox.Clear();
                    emailTextBox.Clear();
                    establishedYearNumeric.Value = DateTime.Now.Year;
                    RefreshLists();
                }
            }
        }

        private void AddDepartmentButton_Click(object sender, EventArgs e)
        {
            if (facultyComboBox.SelectedValue == null)
            {
                SetStatus("Bölüm eklemek için fakülte seçiniz.", false);
                return;
            }

            using (var service = new OkulService())
            {
                var result = service.AddDepartment(new DepartmentInput
                {
                    Name = departmentNameTextBox.Text,
                    FacultyId = Convert.ToInt32(facultyComboBox.SelectedValue),
                    Quota = (int)quotaNumeric.Value,
                    Phone = departmentPhoneTextBox.Text
                });

                SetStatus(result.Message, result.Success);

                if (result.Success)
                {
                    departmentNameTextBox.Clear();
                    departmentPhoneTextBox.Clear();
                    quotaNumeric.Value = 40;
                    RefreshLists();
                }
            }
        }

        private void RefreshLists()
        {
            using (var service = new OkulService())
            {
                var faculties = service.GetFaculties();
                facultyGrid.DataSource = faculties;
                facultyComboBox.DataSource = faculties;
                facultyComboBox.DisplayMember = "Name";
                facultyComboBox.ValueMember = "FacultyId";
                departmentGrid.DataSource = service.GetDepartments();
            }

            ConfigureFacultyGrid();
            ConfigureDepartmentGrid();
        }

        private void ConfigureFacultyGrid()
        {
            SetColumn(facultyGrid, "FacultyId", "No", 55);
            SetColumn(facultyGrid, "Name", "Fakülte", 220);
            SetColumn(facultyGrid, "DeanName", "Dekan", 170);
            SetColumn(facultyGrid, "Phone", "Telefon", 120);
            SetColumn(facultyGrid, "Email", "E-posta", 180);
            SetColumn(facultyGrid, "EstablishedYear", "Kuruluş", 80);
            SetColumn(facultyGrid, "DepartmentCount", "Bölüm", 70);
        }

        private void ConfigureDepartmentGrid()
        {
            SetColumn(departmentGrid, "DepartmentId", "No", 55);
            SetColumn(departmentGrid, "Name", "Bölüm", 220);
            SetColumn(departmentGrid, "FacultyId", "Fakülte No", 80);
            SetColumn(departmentGrid, "FacultyName", "Fakülte", 220);
            SetColumn(departmentGrid, "Quota", "Kontenjan", 90);
            SetColumn(departmentGrid, "Phone", "Telefon", 130);
            SetColumn(departmentGrid, "StudentCount", "Öğrenci", 80);
        }

        private void SetColumn(DataGridView grid, string name, string header, int width)
        {
            if (!grid.Columns.Contains(name))
            {
                return;
            }

            var column = grid.Columns[name];

            if (column == null)
            {
                return;
            }

            column.HeaderText = header;
            column.FillWeight = width;
        }

        private void SetStatus(string message, bool success)
        {
            statusLabel.Text = message;
            statusLabel.ForeColor = success ? Color.FromArgb(0, 110, 70) : Color.FromArgb(180, 30, 30);
        }
    }
}
