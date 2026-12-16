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
    public partial class EmpStudentList : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        private int teacherId;
        public EmpStudentList(int teacherId)
        {
            InitializeComponent();
            this.teacherId = teacherId;

            LoadNameTeacher();
            LoadClasses();
            LoadStudents();

            ListClassCB.SelectedIndexChanged += (s, e) => LoadStudents();   
        }

        private void LoadNameTeacher()
        {
            try
            {
                using(MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(
                        "SELECT CONCAT(first_name, ' ', last_name) AS full_name FROM teachers WHERE teacher_id = @teacherId", conn))
                    {
                        cmd.Parameters.AddWithValue("@teacherId", teacherId);
                        object name = cmd.ExecuteScalar();
                        if (name != null)
                        {
                            UserLB.Text = name.ToString();
                        }
                        else
                        {
                            UserLB.Text = "Teacher not found";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading teacher name: " + ex.Message);
            }
        }

        private void LoadClasses()
        {
            try
            {
                DataTable dt = new DataTable();
                using(MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                       "SELECT class_id, CONCAT(subjectname, ' - ', grade, ' ', section) AS classname " +
                       "FROM class WHERE teacher_id = @teacher_id ORDER BY grade, subjectname";
                    using(MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@teacher_id", teacherId);
                        adapter.Fill(dt);
                    }
                }

                DataRow all = dt.NewRow();
                all["class_id"] = 0;
                all["classname"] = "All my classes";
                dt.Rows.InsertAt(all, 0);

                ListClassCB.DataSource = dt;
                ListClassCB.DisplayMember = "classname";
                ListClassCB.ValueMember = "class_id";
                ListClassCB.DropDownStyle = ComboBoxStyle.DropDownList;
                ListClassCB.SelectedIndex = 0;
            }
            catch(Exception ex)
            {
                MessageBox.Show("Unable to load classes:\n\n" + ex.Message);
            }
        }

        private void LoadStudents()
        {
            try
            {
                DataTable dt = new DataTable();
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "SELECT s.student_id, s.idnumber, s.name, s.gender, " +
                        "CONCAT(c.subjectname, ' - ', c.grade, ' ', c.section) AS classname " +
                        "FROM student s INNER JOIN class c ON c.class_id = s.class_id " +
                        "WHERE c.teacher_id = @teacher_id ";

                    using (MySqlCommand cmd = new MySqlCommand())
                    {
                        cmd.Connection = conn;
                        cmd.Parameters.AddWithValue("@teacher_id", teacherId);

                        int classId;
                        if (ListClassCB.SelectedValue != null &&
                            int.TryParse(ListClassCB.SelectedValue.ToString(), out classId) && classId > 0)
                        {
                            query += " AND c.class_id = @class_id ";
                            cmd.Parameters.AddWithValue("@class_id", classId);
                        }

                        if (!string.IsNullOrWhiteSpace(SearchTB.Text))
                        {
                            query += " AND (s.name LIKE @search OR s.idnumber LIKE @search) ";
                            cmd.Parameters.AddWithValue("@search", "%" + SearchTB.Text.Trim() + "%");
                        }

                        query += " ORDER BY s.name";
                        cmd.CommandText = query;

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                            adapter.Fill(dt);
                    }
                }

                ListStudentdgv.DataSource = dt;

                ListStudentdgv.Columns["student_id"].Visible = false;
                ListStudentdgv.Columns["idnumber"].HeaderText = "ID Number";
                ListStudentdgv.Columns["name"].HeaderText = "Name";
                ListStudentdgv.Columns["gender"].HeaderText = "Gender";
                ListStudentdgv.Columns["classname"].HeaderText = "Class / Subject";

                ListStudentdgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                ListStudentdgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                ListStudentdgv.MultiSelect = false;
                ListStudentdgv.ReadOnly = true;
                ListStudentdgv.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students:\n\n" + ex.Message);
            }
        }

        private void ClassListBtn_Click(object sender, EventArgs e)
        {
            EmpClassList empClassList = new EmpClassList(teacherId);
            empClassList.Show();
            this.Hide();
        }

        private void DashBoardBtn_Click(object sender, EventArgs e)
        {
            EmployDashboard employDashboard = new EmployDashboard(teacherId);
            employDashboard.Show();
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
