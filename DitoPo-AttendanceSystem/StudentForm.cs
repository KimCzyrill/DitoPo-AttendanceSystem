using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using MySql.Data.MySqlClient;
using static System.Collections.Specialized.BitVector32;


namespace DitoPo_AttendanceSystem
{
    public partial class StudentForm : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        private int selectedClass = -1;
        public StudentForm()
        {
            InitializeComponent();
            LoadGender();
            LoadClasses();
            LoadStudent();
            ClearField();

        }

        private void LoadStudent()
        {
            try
            {
                DataTable dt = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "SELECT s.student_id, s.idnumber, s.name, s.gender, s.class_id, " +
                        "CONCAT(c.subjectname, ' - ', c.grade, ' ', c.section) AS classname " +
                        "FROM student s " +
                        "LEFT JOIN class c ON c.class_id = s.class_id " +
                        "WHERE 1=1 ";

                    using (MySqlCommand cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;

                        if (!string.IsNullOrWhiteSpace(SearchTB.Text))
                        {
                            query += " AND (s.name LIKE @search OR s.idnumber LIKE @search " +
                                     "OR c.subjectname LIKE @search OR c.grade LIKE @search) ";
                            cmd.Parameters.AddWithValue("@search", "%" + SearchTB.Text.Trim() + "%");
                        }

                        query += " ORDER BY s.student_id DESC";
                        cmd.CommandText = query;

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }

                StudentGridView.DataSource = dt;

                StudentGridView.Columns["student_id"].Visible = false;
                StudentGridView.Columns["class_id"].Visible = false;
                StudentGridView.Columns["idnumber"].HeaderText = "ID Number";
                StudentGridView.Columns["name"].HeaderText = "Name";
                StudentGridView.Columns["gender"].HeaderText = "Gender";
                StudentGridView.Columns["classname"].HeaderText = "Class / Subject";

                StudentGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                StudentGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                StudentGridView.MultiSelect = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students:\n\n" + ex.Message);
            }
            
        }

       private void LoadGender()
        {
            try
            {
                List<string> genders = new List<string>();
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                    "SELECT DISTINCT gender " +
                    "FROM student " +
                    "WHERE gender IS NOT NULL AND gender <> '' " +
                    "ORDER BY gender";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                genders.Add(reader["gender"].ToString());
                            }
                        }
                    }
                }
                // Add your standard courses
                string[] defaultGender =
                {
                    "Male",
                    "Female",
                };

                foreach (string gender in defaultGender)
                {
                    if (!genders.Contains(gender))
                    {
                        genders.Add(gender);
                    }
                }
                GenderCB.Items.Clear();
                foreach (string gender in genders)
                {
                    GenderCB.Items.Add(gender);
                }

                // Enable autocomplete
                GenderCB.DropDownStyle = ComboBoxStyle.DropDown;
                GenderCB.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                GenderCB.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load grade.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadClasses()
        {
            try
            {
                DataTable dt = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "SELECT class_id, CONCAT(subjectname, ' - ', grade, ' ', section) AS classname " +
                        "FROM class ORDER BY grade, subjectname";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                        adapter.Fill(dt);
                }
                ListClassCB.DataSource = dt;
                ListClassCB.DisplayMember = "classname";
                ListClassCB.ValueMember = "class_id";
                ListClassCB.DropDownStyle = ComboBoxStyle.DropDownList;
                ListClassCB.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load classes:\n\n" + ex.Message);
            }
        }

        private bool ValidateStudentForm()
        {
            if (string.IsNullOrWhiteSpace(NameTB.Text))
            {
                MessageBox.Show("Please enter a name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                NameTB.Focus();
                return false;
            }
            int n;
            if (!int.TryParse(IdNumberTB.Text.Trim(), out n))
            {
                MessageBox.Show("ID number must be a number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                IdNumberTB.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(GenderCB.Text))
            {
                MessageBox.Show("Please select a gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                GenderCB.Focus();
                return false;
            }
            if (ListClassCB.SelectedValue == null)
            {
                MessageBox.Show("Please select a class.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ListClassCB.Focus();
                return false;
            }
            return true;
        }

        private void ClearField()
        {
            NameTB.Text = "";
            IdNumberTB.Text = "";
            GenderCB.SelectedIndex = -1;
            ListClassCB.SelectedIndex = -1;
            selectedClass = -1;
        }

        private void AddSTudentBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "INSERT INTO student (name, idnumber, gender, class_id) " +
                        "VALUES (@name, @idnumber, @gender, @class_id)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", NameTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@idnumber", IdNumberTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@gender", GenderCB.Text.Trim());
                        cmd.Parameters.AddWithValue("@class_id", ListClassCB.SelectedValue);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(
                    "Student successfully added.",
                    "Insert Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                LoadStudent();
                ClearField();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to insert Student.\n\n" + ex.Message,
                    "Insert Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            if (!ValidateStudentForm())
            {
                return;
            }
        }

        private void UpdateStudentBtn_Click(object sender, EventArgs e)
        {
            if (selectedClass == -1)
            {
                MessageBox.Show("Please select a student from the table first.");
                return;
            }
            if (!ValidateStudentForm()) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "UPDATE student SET name = @name, idnumber = @idnumber, " +
                        "gender = @gender, class_id = @class_id " +
                        "WHERE student_id = @student_id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", NameTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@idnumber", int.Parse(IdNumberTB.Text.Trim()));
                        cmd.Parameters.AddWithValue("@gender", GenderCB.Text.Trim());
                        cmd.Parameters.AddWithValue("@class_id", ListClassCB.SelectedValue);
                        cmd.Parameters.AddWithValue("@student_id", selectedClass);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Student successfully updated.");
                LoadStudent();
                ClearField();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update Student.\n\n" + ex.Message);
            }
        }

        private void DeleteStudentBtn_Click(object sender, EventArgs e)
        {
            if (selectedClass == -1)
            {
                MessageBox.Show("Please select a student from the table first.");
                return;
            }
            if (MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(
                        "DELETE FROM student WHERE student_id = @student_id", conn))
                    {
                        cmd.Parameters.AddWithValue("@student_id", selectedClass);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Student successfully deleted.");
                LoadStudent();
                ClearField();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to delete Student.\n\n" + ex.Message);
            }
        }

        private void StudentGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
           
            if (StudentGridView.Rows[e.RowIndex].IsNewRow)
            {
                return;
            }
            DataGridViewRow row = StudentGridView.Rows[e.RowIndex];

            // Get ID safely
            if (row.Cells["student_id"].Value == null || row.Cells["student_id"].Value == DBNull.Value)
            {
                return;
            }
            selectedClass = Convert.ToInt32(row.Cells["student_id"].Value);

            NameTB.Text = row.Cells["name"].Value?.ToString() ?? string.Empty;
            IdNumberTB.Text = row.Cells["idnumber"].Value?.ToString() ?? string.Empty;
            GenderCB.Text = row.Cells["gender"].Value?.ToString() ?? string.Empty;
            ListClassCB.Text = row.Cells["class_id"].Value?.ToString() ?? string.Empty;
        }

        private void ManagementBtn_Click(object sender, EventArgs e)
        {
            AdminManagement adminManagement = new AdminManagement();
            adminManagement.Show();
            this.Close();
        }

        private void DashBoardBtn_Click(object sender, EventArgs e)
        {
            AdminDasboard adminDasboard = new AdminDasboard();
            adminDasboard.Show();
            this.Close();
        }

        private void ClassBtn_Click(object sender, EventArgs e)
        {
            ClassForm classForm = new ClassForm();
            classForm.Show();
            this.Close();
        }

        private void LogOutBtn_Click(object sender, EventArgs e)
        {
            LogIn logIn = new LogIn();
            logIn.Show();
            this.Close();
        }
    }
}
