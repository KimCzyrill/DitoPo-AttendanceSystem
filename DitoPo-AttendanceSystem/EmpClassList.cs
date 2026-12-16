using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace DitoPo_AttendanceSystem
{
    public partial class EmpClassList : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        private int teacherId;
        public EmpClassList(int id)
        {
            InitializeComponent();
            this.teacherId = id;

            LoadTeacherName();
            LoadMyClasses();
        }

        private void LoadTeacherName()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(
                        "SELECT CONCAT(firstname, ' ', lastname) FROM teacher WHERE teacher_id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", teacherId);
                        object name = cmd.ExecuteScalar();
                        if (name != null) UserLB.Text = name.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load teacher:\n\n" + ex.Message);
            }
        }

        private void LoadMyClasses()
        {
            try
            {
                DataTable dt = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "SELECT c.class_id, c.subjectname, c.grade, c.section, " +
                        "COUNT(s.student_id) AS total_students " +
                        "FROM class c LEFT JOIN student s ON s.class_id = c.class_id " +
                        "WHERE c.teacher_id = @teacher_id ";

                    using (MySqlCommand cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.Parameters.AddWithValue("@teacher_id", teacherId);

                        if (!string.IsNullOrWhiteSpace(SearchTB.Text))
                        {
                            query += " AND (c.subjectname LIKE @search OR c.grade LIKE @search OR c.section LIKE @search) ";
                            cmd.Parameters.AddWithValue("@search", "%" + SearchTB.Text.Trim() + "%");
                        }

                        query += " GROUP BY c.class_id, c.subjectname, c.grade, c.section ORDER BY c.grade, c.subjectname";
                        cmd.CommandText = query;

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }

                ClassListdgv.DataSource = dt;

                ClassListdgv.Columns["class_id"].Visible = false;
                ClassListdgv.Columns["subjectname"].HeaderText = "Subject";
                ClassListdgv.Columns["grade"].HeaderText = "Grade";
                ClassListdgv.Columns["section"].HeaderText = "Section";
                ClassListdgv.Columns["total_students"].HeaderText = "Students";

                ClassListdgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                ClassListdgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                ClassListdgv.MultiSelect = false;
                ClassListdgv.ReadOnly = true;
                ClassListdgv.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading classes:\n\n" + ex.Message);
            }
        }

        private void DashBoardBtn_Click(object sender, EventArgs e)
        {
            EmployDashboard employDashboard = new EmployDashboard(teacherId);
            employDashboard.Show();
            this.Hide();
        }

        private void StudentListBtn_Click(object sender, EventArgs e)
        {
            EmpStudentList empStudentList = new EmpStudentList(teacherId);
            empStudentList.Show();
            this.Hide();
        }

        private void LogOutBtn_Click(object sender, EventArgs e)
        {
            EmpLogin empLogin = new EmpLogin();
            empLogin.Show();
            this.Hide();
        }

        private void reporBtn_Click(object sender, EventArgs e)
        {
            EmpReport empReport = new EmpReport(teacherId);
            empReport.Show();
            this.Hide();
        }
    }
}
