using System;
using System.Drawing;
using System.Windows.Forms;

namespace OkulBilgiSistemi.WinForms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabControl;
        private TabPage facultyTabPage;
        private TabPage departmentTabPage;
        private TableLayoutPanel facultyLayout;
        private TableLayoutPanel departmentLayout;
        private GroupBox facultyGroupBox;
        private GroupBox departmentGroupBox;
        private TableLayoutPanel facultyFormLayout;
        private TableLayoutPanel departmentFormLayout;
        private Label facultyNameLabel;
        private Label deanLabel;
        private Label facultyPhoneLabel;
        private Label emailLabel;
        private Label establishedYearLabel;
        private Label departmentNameLabel;
        private Label departmentFacultyLabel;
        private Label quotaLabel;
        private Label departmentPhoneLabel;
        private TextBox facultyNameTextBox;
        private TextBox deanTextBox;
        private TextBox facultyPhoneTextBox;
        private TextBox emailTextBox;
        private TextBox departmentNameTextBox;
        private TextBox departmentPhoneTextBox;
        private NumericUpDown establishedYearNumeric;
        private NumericUpDown quotaNumeric;
        private ComboBox facultyComboBox;
        private Button addFacultyButton;
        private Button addDepartmentButton;
        private Button refreshButton;
        private DataGridView facultyGrid;
        private DataGridView departmentGrid;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tabControl = new TabControl();
            facultyTabPage = new TabPage();
            departmentTabPage = new TabPage();
            facultyLayout = new TableLayoutPanel();
            departmentLayout = new TableLayoutPanel();
            facultyGroupBox = new GroupBox();
            departmentGroupBox = new GroupBox();
            facultyFormLayout = new TableLayoutPanel();
            departmentFormLayout = new TableLayoutPanel();
            facultyNameLabel = new Label();
            deanLabel = new Label();
            facultyPhoneLabel = new Label();
            emailLabel = new Label();
            establishedYearLabel = new Label();
            departmentNameLabel = new Label();
            departmentFacultyLabel = new Label();
            quotaLabel = new Label();
            departmentPhoneLabel = new Label();
            facultyNameTextBox = new TextBox();
            deanTextBox = new TextBox();
            facultyPhoneTextBox = new TextBox();
            emailTextBox = new TextBox();
            departmentNameTextBox = new TextBox();
            departmentPhoneTextBox = new TextBox();
            establishedYearNumeric = new NumericUpDown();
            quotaNumeric = new NumericUpDown();
            facultyComboBox = new ComboBox();
            addFacultyButton = new Button();
            addDepartmentButton = new Button();
            refreshButton = new Button();
            facultyGrid = new DataGridView();
            departmentGrid = new DataGridView();
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            tabControl.SuspendLayout();
            facultyTabPage.SuspendLayout();
            departmentTabPage.SuspendLayout();
            facultyLayout.SuspendLayout();
            departmentLayout.SuspendLayout();
            facultyGroupBox.SuspendLayout();
            departmentGroupBox.SuspendLayout();
            facultyFormLayout.SuspendLayout();
            departmentFormLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)establishedYearNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)quotaNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)facultyGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)departmentGrid).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();
            tabControl.Controls.Add(facultyTabPage);
            tabControl.Controls.Add(departmentTabPage);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 10F);
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1040, 641);
            facultyTabPage.Controls.Add(facultyLayout);
            facultyTabPage.Location = new Point(4, 26);
            facultyTabPage.Name = "facultyTabPage";
            facultyTabPage.Padding = new Padding(12);
            facultyTabPage.Size = new Size(1032, 611);
            facultyTabPage.Text = "Fakülteler";
            facultyTabPage.UseVisualStyleBackColor = true;
            departmentTabPage.Controls.Add(departmentLayout);
            departmentTabPage.Location = new Point(4, 26);
            departmentTabPage.Name = "departmentTabPage";
            departmentTabPage.Padding = new Padding(12);
            departmentTabPage.Size = new Size(1032, 611);
            departmentTabPage.Text = "Bölümler";
            departmentTabPage.UseVisualStyleBackColor = true;
            facultyLayout.ColumnCount = 1;
            facultyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            facultyLayout.Controls.Add(facultyGroupBox, 0, 0);
            facultyLayout.Controls.Add(facultyGrid, 0, 1);
            facultyLayout.Dock = DockStyle.Fill;
            facultyLayout.RowCount = 2;
            facultyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 145F));
            facultyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            departmentLayout.ColumnCount = 1;
            departmentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            departmentLayout.Controls.Add(departmentGroupBox, 0, 0);
            departmentLayout.Controls.Add(departmentGrid, 0, 1);
            departmentLayout.Dock = DockStyle.Fill;
            departmentLayout.RowCount = 2;
            departmentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 145F));
            departmentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            facultyGroupBox.Controls.Add(facultyFormLayout);
            facultyGroupBox.Dock = DockStyle.Fill;
            facultyGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            facultyGroupBox.Text = "Fakülte Bilgileri";
            departmentGroupBox.Controls.Add(departmentFormLayout);
            departmentGroupBox.Dock = DockStyle.Fill;
            departmentGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            departmentGroupBox.Text = "Bölüm Bilgileri";
            facultyFormLayout.ColumnCount = 6;
            facultyFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            facultyFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            facultyFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            facultyFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            facultyFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            facultyFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            facultyFormLayout.Controls.Add(facultyNameLabel, 0, 0);
            facultyFormLayout.Controls.Add(facultyNameTextBox, 1, 0);
            facultyFormLayout.Controls.Add(deanLabel, 2, 0);
            facultyFormLayout.Controls.Add(deanTextBox, 3, 0);
            facultyFormLayout.Controls.Add(establishedYearLabel, 4, 0);
            facultyFormLayout.Controls.Add(establishedYearNumeric, 5, 0);
            facultyFormLayout.Controls.Add(facultyPhoneLabel, 0, 1);
            facultyFormLayout.Controls.Add(facultyPhoneTextBox, 1, 1);
            facultyFormLayout.Controls.Add(emailLabel, 2, 1);
            facultyFormLayout.Controls.Add(emailTextBox, 3, 1);
            facultyFormLayout.Controls.Add(addFacultyButton, 5, 1);
            facultyFormLayout.Dock = DockStyle.Fill;
            facultyFormLayout.Font = new Font("Segoe UI", 10F);
            facultyFormLayout.Padding = new Padding(12, 20, 12, 12);
            facultyFormLayout.RowCount = 2;
            facultyFormLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            facultyFormLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            departmentFormLayout.ColumnCount = 6;
            departmentFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            departmentFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            departmentFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            departmentFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            departmentFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            departmentFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            departmentFormLayout.Controls.Add(departmentNameLabel, 0, 0);
            departmentFormLayout.Controls.Add(departmentNameTextBox, 1, 0);
            departmentFormLayout.Controls.Add(departmentFacultyLabel, 2, 0);
            departmentFormLayout.Controls.Add(facultyComboBox, 3, 0);
            departmentFormLayout.Controls.Add(quotaLabel, 4, 0);
            departmentFormLayout.Controls.Add(quotaNumeric, 5, 0);
            departmentFormLayout.Controls.Add(departmentPhoneLabel, 0, 1);
            departmentFormLayout.Controls.Add(departmentPhoneTextBox, 1, 1);
            departmentFormLayout.Controls.Add(refreshButton, 3, 1);
            departmentFormLayout.Controls.Add(addDepartmentButton, 5, 1);
            departmentFormLayout.Dock = DockStyle.Fill;
            departmentFormLayout.Font = new Font("Segoe UI", 10F);
            departmentFormLayout.Padding = new Padding(12, 20, 12, 12);
            departmentFormLayout.RowCount = 2;
            departmentFormLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            departmentFormLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            facultyNameLabel.Text = "Fakülte Adı";
            deanLabel.Text = "Dekan";
            facultyPhoneLabel.Text = "Telefon";
            emailLabel.Text = "E-posta";
            establishedYearLabel.Text = "Kuruluş";
            departmentNameLabel.Text = "Bölüm Adı";
            departmentFacultyLabel.Text = "Fakülte";
            quotaLabel.Text = "Kontenjan";
            departmentPhoneLabel.Text = "Telefon";
            ConfigureLabel(facultyNameLabel);
            ConfigureLabel(deanLabel);
            ConfigureLabel(facultyPhoneLabel);
            ConfigureLabel(emailLabel);
            ConfigureLabel(establishedYearLabel);
            ConfigureLabel(departmentNameLabel);
            ConfigureLabel(departmentFacultyLabel);
            ConfigureLabel(quotaLabel);
            ConfigureLabel(departmentPhoneLabel);
            ConfigureTextBox(facultyNameTextBox);
            ConfigureTextBox(deanTextBox);
            ConfigureTextBox(facultyPhoneTextBox);
            ConfigureTextBox(emailTextBox);
            ConfigureTextBox(departmentNameTextBox);
            ConfigureTextBox(departmentPhoneTextBox);
            establishedYearNumeric.Dock = DockStyle.Fill;
            establishedYearNumeric.Maximum = DateTime.Now.Year + 1;
            establishedYearNumeric.Minimum = 1950;
            establishedYearNumeric.Value = DateTime.Now.Year;
            quotaNumeric.Dock = DockStyle.Fill;
            quotaNumeric.Maximum = 500;
            quotaNumeric.Minimum = 0;
            quotaNumeric.Value = 40;
            facultyComboBox.Dock = DockStyle.Fill;
            facultyComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            addFacultyButton.Dock = DockStyle.Fill;
            addFacultyButton.Text = "Fakülte Ekle";
            addFacultyButton.UseVisualStyleBackColor = true;
            addFacultyButton.Click += AddFacultyButton_Click;
            addDepartmentButton.Dock = DockStyle.Fill;
            addDepartmentButton.Text = "Bölüm Ekle";
            addDepartmentButton.UseVisualStyleBackColor = true;
            addDepartmentButton.Click += AddDepartmentButton_Click;
            refreshButton.Dock = DockStyle.Fill;
            refreshButton.Text = "Yenile";
            refreshButton.UseVisualStyleBackColor = true;
            refreshButton.Click += RefreshButton_Click;
            ConfigureGrid(facultyGrid);
            ConfigureGrid(departmentGrid);
            statusStrip.Items.Add(statusLabel);
            statusStrip.Location = new Point(0, 641);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1040, 24);
            statusLabel.Text = "Hazır";
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 665);
            Controls.Add(tabControl);
            Controls.Add(statusStrip);
            MinimumSize = new Size(900, 560);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Okul Bilgi Sistemi - Fakülte ve Bölüm Yönetimi";
            tabControl.ResumeLayout(false);
            facultyTabPage.ResumeLayout(false);
            departmentTabPage.ResumeLayout(false);
            facultyLayout.ResumeLayout(false);
            departmentLayout.ResumeLayout(false);
            facultyGroupBox.ResumeLayout(false);
            departmentGroupBox.ResumeLayout(false);
            facultyFormLayout.ResumeLayout(false);
            facultyFormLayout.PerformLayout();
            departmentFormLayout.ResumeLayout(false);
            departmentFormLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)establishedYearNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)quotaNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)facultyGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)departmentGrid).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private void ConfigureLabel(Label label)
        {
            label.AutoSize = true;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private void ConfigureTextBox(TextBox textBox)
        {
            textBox.Dock = DockStyle.Fill;
            textBox.Margin = new Padding(3, 3, 10, 3);
        }

        private void ConfigureGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.Fixed3D;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Dock = DockStyle.Fill;
            grid.Margin = new Padding(0, 12, 0, 0);
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
    }
}
