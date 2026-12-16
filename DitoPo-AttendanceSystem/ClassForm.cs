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
            UserLB.Text = AdminNamedisplay.AdminName;
            LoadGrade();
            loadClass();
            LoadTeachers();
            ValidateField();
            ClearFeald();

            ListEmpCB.SelectedIndexChanged += ListEmpCB_SelectedIndexChanged;

        }

        private void loadClass()
        {
            try
            {
                DataTable dt = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "SELECT c.class_id, c.subjectname, c.grade, c.section, c.teacher_id, " +
                        "CONCAT(t.firstname, ' ', t.lastname) AS teacher " +
                        "FROM class c LEFT JOIN teacher t ON c.teacher_id = t.teacher_id " +
                        "WHERE 1=1 ";

                    using (MySqlCommand cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;

                        if (!string.IsNullOrWhiteSpace(SearchTB.Text))
                        {
                            query += " AND (c.subjectname LIKE @search OR c.grade LIKE @search " +
                                     "OR c.section LIKE @search OR t.firstname LIKE @search OR t.lastname LIKE @search) ";
                            cmd.Parameters.AddWithValue("@search", "%" + SearchTB.Text.Trim() + "%");
                        }

                        query += " ORDER BY c.class_id DESC";
                        cmd.CommandText = query;

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }

                ClassGridView.DataSource = dt;

                ClassGridView.Columns["class_id"].Visible = false;
                ClassGridView.Columns["teacher_id"].Visible = false;
                ClassGridView.Columns["subjectname"].HeaderText = "Subject";
                ClassGridView.Columns["grade"].HeaderText = "Grade";
                ClassGridView.Columns["section"].HeaderText = "Section";
                ClassGridView.Columns["teacher"].HeaderText = "Teacher";

                ClassGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                ClassGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                ClassGridView.MultiSelect = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading classes:\n\n" + ex.Message);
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

        private void LoadTeachers()
        {
            try
            {
                DataTable dt = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "SELECT teacher_id, CONCAT(firstname, ' ', lastname) AS fullname " +
                        "FROM teacher ORDER BY lastname, firstname";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        adapter.Fill(dt);
                    }
                }

                ListEmpCB.DataSource = dt;
                ListEmpCB.DisplayMember = "fullname";
                ListEmpCB.ValueMember = "teacher_id";
                ListEmpCB.DropDownStyle = ComboBoxStyle.DropDownList;
                ListEmpCB.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load teachers:\n\n" + ex.Message);
            }
        }

        private void AddClassBtn_Click(object sender, EventArgs e)
        {
            if (!ValidateField()) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "INSERT INTO class (subjectname, grade, section, teacher_id) " +
                        "VALUES (@subjectname, @grade, @section, @teacher_id)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@subjectname", SubjectTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@grade", GracdeCB.Text.Trim());
                        cmd.Parameters.AddWithValue("@section", SectionTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@teacher_id", ListEmpCB.SelectedValue);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Class successfully added.");
                loadClass();
                ClearFeald();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to insert Class.\n\n" + ex.Message);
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
                MessageBox.Show("Please select a Class from the table first.");
                return;
            }
            if (!ValidateField()) return;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "UPDATE class SET " +
                        "subjectname = @subjectname, " +
                        "grade = @grade, " +
                        "section = @section, " +
                        "teacher_id = @teacher_id " +
                        "WHERE class_id = @class_id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@subjectname", SubjectTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@grade", GracdeCB.Text.Trim());
                        cmd.Parameters.AddWithValue("@section", SectionTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@teacher_id", ListEmpCB.SelectedValue);
                        cmd.Parameters.AddWithValue("@class_id", selectedClass);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Class successfully updated.");
                loadClass();
                ClearFeald();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update class.\n\n" + ex.Message);
            }
        }

        private bool ValidateField()
        {
            if (string.IsNullOrWhiteSpace(SubjectTB.Text) ||
                string.IsNullOrWhiteSpace(GracdeCB.Text) ||
                string.IsNullOrWhiteSpace(SectionTB.Text) ||
                ListEmpCB.SelectedValue == null)
            {
                MessageBox.Show("Please fill in all fields and select a teacher.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearFeald()
        {
            SubjectTB.Text = "";
            GracdeCB.Text = "";
            SectionTB.Text = "";
            ListEmpCB.SelectedIndex = -1;
            selectedClass = -1;
        }

        private void ClassGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || ClassGridView.Rows[e.RowIndex].IsNewRow) return;

            DataGridViewRow row = ClassGridView.Rows[e.RowIndex];
            if (row.Cells["class_id"].Value == null || row.Cells["class_id"].Value == DBNull.Value) return;

            selectedClass = Convert.ToInt32(row.Cells["class_id"].Value);
            SubjectTB.Text = row.Cells["subjectname"].Value?.ToString() ?? "";
            GracdeCB.Text = row.Cells["grade"].Value?.ToString() ?? "";
            SectionTB.Text = row.Cells["section"].Value?.ToString() ?? "";

            object tid = row.Cells["teacher_id"].Value;
            if (tid == null || tid == DBNull.Value)
                ListEmpCB.SelectedIndex = -1;
            else
                ListEmpCB.SelectedValue = Convert.ToInt32(tid);

        }

        private void DashBoardBtn_Click(object sender, EventArgs e)
        {
            AdminDasboard adminDasboard = new AdminDasboard();
            adminDasboard.Show();
            this.Hide();
        }

        private void ManagementBtn_Click(object sender, EventArgs e)
        {
            AdminManagement adminManagement = new AdminManagement();
            adminManagement.Show();
            this.Hide();
        }

        private void StudentBtn_Click(object sender, EventArgs e)
        {
            StudentForm studentForm = new StudentForm();
            studentForm.Show();
            this.Hide();
        }

        private void LogOutBtn_Click(object sender, EventArgs e)
        {
            RoleForm logOn = new RoleForm();
            logOn.Show();
            this.Hide();
        }

        private void ListEmpCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadClass();
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            loadClass();
        }
    }
}

