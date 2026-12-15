using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DitoPo_AttendanceSystem
{
    public partial class ClassForm : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        private int selectedClass = -1;
        public ClassForm()
        {
            InitializeComponent();
            LoadGrade();
            loadClass();
            ValidateField();
            ClearFeald();
        }

        private void loadClass()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT class_id, subjectname, grade, section FROM class ORDER BY class_id DESC";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        ClassGridView.DataSource = dt;
                    }
                }

                if (ClassGridView.Columns.Contains("subjectname"))
                    ClassGridView.Columns["subjectname"].HeaderText = "Subject";

                if (ClassGridView.Columns.Contains("class_id"))
                    ClassGridView.Columns["class_id"].Visible = false;


                if (ClassGridView.Columns.Contains("grade"))
                    ClassGridView.Columns["grade"].HeaderText = "Grade";

                if (ClassGridView.Columns.Contains("section"))
                    ClassGridView.Columns["section"].HeaderText = "Section";


                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                btn.HeaderText = "Action";
                btn.Text = "Click to Me!";
                btn.Name = "btn";
                btn.UseColumnTextForButtonValue = true;
                ClassGridView.Columns.Add(btn);


                ClassGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                ClassGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                ClassGridView.MultiSelect = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing fields: " + ex.Message);
            }
        }

        private void LoadGrade()
        {
            try
            {
                List<string> grades = new List<string>();
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                    "SELECT DISTINCT grade " +
                    "FROM class " +
                    "WHERE grade IS NOT NULL AND grade <> '' " +
                    "ORDER BY grade";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                grades.Add(reader["grade"].ToString());
                            }
                        }
                    }
                }
                // Add your standard courses
                string[] defaultGrade =
                {
                    "Grade - 7",
                    "Grade - 8",
                    "Grade - 9",
                    "Grade - 10",
                    "Grade - 11",
                    "Grade - 12"
                };

                foreach (string grade in defaultGrade)
                {
                    if (!grades.Contains(grade))
                    {
                        grades.Add(grade);
                    }
                }
                GracdeCB.Items.Clear();
                foreach (string grade in grades)
                {
                    GracdeCB.Items.Add(grade);
                }

                // Enable autocomplete
                GracdeCB.DropDownStyle = ComboBoxStyle.DropDown;
                GracdeCB.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                GracdeCB.AutoCompleteSource = AutoCompleteSource.ListItems;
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

        private void AddClassBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "INSERT INTO class (subjectname, grade, section) " +
                        "VALUES (@subjectname, @grade, @section)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@subjectname", SubjectTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@grade", GracdeCB.Text.Trim());
                        cmd.Parameters.AddWithValue("@section", SectionTB.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(
                    "Class successfully added.",
                    "Insert Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                loadClass();
                ClearFeald();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to insert Class.\n\n" + ex.Message,
                    "Insert Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            if (!ValidateField())
            {
                return;
            }
        }

        private void UpdateClassBtn_Click(object sender, EventArgs e)
        {
            if (selectedClass == -1)
            {
                MessageBox.Show(
                "Please select a Class from the table first.",
                "No Employee Selected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );
                return;
            }
            if (!ValidateField())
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
                    "subjectname = @subjectname"+
                    "grade = @grade," +
                    "section = @section," +
                    "WHERE class_id = @class_id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@subjectname", GracdeCB.Text.Trim());
                        cmd.Parameters.AddWithValue("@grade", GracdeCB.Text.Trim());
                        cmd.Parameters.AddWithValue("@section", SectionTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@class_id", selectedClass);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(
                    "Class successfully updated.",
                    "Edit Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                LoadGrade();
                ClearFeald();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update class.\n\n" + ex.Message,
                    "Edit Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void DeleteClassBtn_Click(object sender, EventArgs e)
        {
            if (selectedClass == -1)
            {
                MessageBox.Show(
                    "Please select a Class from the table first.",

                    "No Class Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning

                );
                return;
            }
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this class?",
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
                    "DELETE FROM class WHERE class_id = @class_id";
                    using (MySqlCommand cmd =
                    new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@class_id", selectedClass);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(
                    "Class successfully deleted.",
                    "Delete Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information

                );
                loadClass();
                ClearFeald();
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

        private bool ValidateField()
        {
            if (string.IsNullOrWhiteSpace(SubjectTB.Text) || string.IsNullOrWhiteSpace(GracdeCB.Text) || string.IsNullOrWhiteSpace(SectionTB.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearFeald()
        {
            SubjectTB.Text = "";
            GracdeCB.Text = "";
            SectionTB.Text = "";
        }

        private void ClassGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            // Ignore the empty/new record row
            if (ClassGridView.Rows[e.RowIndex].IsNewRow)
            {
                return;
            }
            DataGridViewRow row = ClassGridView.Rows[e.RowIndex];

            // Get ID safely
            if (row.Cells["class_id"].Value == null || row.Cells["class_id"].Value == DBNull.Value)
            {
                return;
            }
            selectedClass = Convert.ToInt32(row.Cells["class_id"].Value);
    
            GracdeCB.Text = row.Cells["grade"].Value?.ToString() ?? "";

     
            SectionTB.Text = row.Cells["section"].Value?.ToString() ?? "";

            AttendanceForm attendanceForm = new AttendanceForm(selectedClass);
            attendanceForm.Show();

        }

        private void DashBoardBtn_Click(object sender, EventArgs e)
        {
            AdminDasboard adminDasboard = new AdminDasboard();
            adminDasboard.Show();
            this.Close();
        }

        private void ManagementBtn_Click(object sender, EventArgs e)
        {
            AdminManagement adminManagement = new AdminManagement();
            adminManagement.Show();
            this.Close();
        }

        private void StudentBtn_Click(object sender, EventArgs e)
        {
            StudentForm studentForm = new StudentForm();
            studentForm.Show();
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
