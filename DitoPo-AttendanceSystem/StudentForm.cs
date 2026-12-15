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
        private int selectedStudent = -1;
        public StudentForm()
        {
            InitializeComponent();
            LoadStudent();
            LoadGender();
            ValidateStudentForm();
            ClearField();

        }

        private void LoadStudent()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT student_id, name, idnumber, gender FROM student ORDER BY student_id DESC";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        StudentGridView.DataSource = dt;
                    }
                }

                if (StudentGridView.Columns.Contains("student_id"))
                    StudentGridView.Columns["student_id"].Visible = false;

                if (StudentGridView.Columns.Contains("name"))
                    StudentGridView.Columns["name"].HeaderText = "Name";

                if (StudentGridView.Columns.Contains("idnumber"))
                    StudentGridView.Columns["idnumber"].HeaderText = "idnumber";

                if (StudentGridView.Columns.Contains("gender"))
                    StudentGridView.Columns["gender"].HeaderText = "gender";

                StudentGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                StudentGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                StudentGridView.MultiSelect = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing fields: " + ex.Message);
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

        private bool ValidateStudentForm()
        {
            if (string.IsNullOrWhiteSpace(NameTB.Text))
            {
                MessageBox.Show("Please enter a name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                NameTB.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(IdNumberTB.Text))
            {
                MessageBox.Show("Please enter an ID number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                IdNumberTB.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(GenderCB.Text))
            {
                MessageBox.Show("Please select a gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                GenderCB.Focus();
                return false;
            }


            return true;
        }

        private void ClearField()
        {
            NameTB.Text = "" ;
            IdNumberTB.Text = "";
            GenderCB.SelectedIndex = -1;
        }

        private void AddSTudentBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "INSERT INTO student (name, idnumber, gender) " +
                        "VALUES (@name, @idnumber, @gender)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", NameTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@idnumber", IdNumberTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@gender", GenderCB.Text.Trim());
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
            if (selectedStudent == -1)
            {
                MessageBox.Show(
                "Please select a Class from the table first.",
                "No Employee Selected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );
                return;
            }
            if (!ValidateStudentForm())
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                    "UPDATE class SET " +
                    "name = @name" +
                    "idnumber = @idnumber," +
                    "gender = @gender," +
                    "WHERE student_id = @student_id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", NameTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@idnumber", IdNumberTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@gender", GenderCB.Text.Trim());
                        cmd.Parameters.AddWithValue("@class_id", selectedStudent);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(
                    "Student successfully updated.",
                    "Edit Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                LoadStudent();
                ClearField();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update Student.\n\n" + ex.Message,
                    "Edit Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void DeleteStudentBtn_Click(object sender, EventArgs e)
        {
            if (selectedStudent == -1)
            {
                MessageBox.Show(
                    "Please select a student from the table first.",

                    "No Class Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning

                );
                return;
            }
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (result != DialogResult.Yes)
            {
                return;
            }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                    "DELETE FROM student WHERE student_id = @student_id";
                    using (MySqlCommand cmd =
                    new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@student_id", selectedStudent);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(
                    "Class successfully deleted.",
                    "Delete Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information

                );
                LoadStudent();
                ClearField();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete Class.\n\n" + ex.Message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void StudentGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            // Ignore the empty/new record row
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
            selectedStudent = Convert.ToInt32(row.Cells["student_id"].Value);

            NameTB.Text = row.Cells["name"].Value?.ToString() ?? string.Empty;
            IdNumberTB.Text = row.Cells["idnumber"].Value?.ToString() ?? string.Empty;
            GenderCB.Text = row.Cells["gender"].Value?.ToString() ?? string.Empty;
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
