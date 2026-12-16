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
using MySql.Data.MySqlClient;

namespace DitoPo_AttendanceSystem
{
    public partial class EmpReport : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        private int teacherId;
        private string mode = "summary";      
        private int selectedStudentId = -1;
        private bool settingDate = false;
        public EmpReport(int teacherId)
        {
            InitializeComponent();

            this.teacherId = teacherId;

            LoadTeacherName();
            LoadMyClasses();

          
            ClassListCB.SelectedIndexChanged += (s, e) => ShowSummary();
            Reportdtp.ValueChanged += (s, e) => { if (!settingDate) ShowDay(); };
            ListStudentdgv.CellClick += ListStudentdgv_CellContentClick;
            BackBtn.Click += (s, e) => ShowSummary();
            this.teacherId = teacherId;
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
                        "SELECT class_id, CONCAT(subjectname, ' - ', grade, ' ', section) AS classname " +
                        "FROM class WHERE teacher_id = @teacher_id ORDER BY grade, subjectname";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@teacher_id", teacherId);
                        adapter.Fill(dt);
                    }
                }
                ClassListCB.DataSource = dt;
                ClassListCB.DisplayMember = "classname";
                ClassListCB.ValueMember = "class_id";
                ClassListCB.DropDownStyle = ComboBoxStyle.DropDownList;
                ClassListCB.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load classes:\n\n" + ex.Message);
            }
        }

        private bool TryGetClassId(out int classId)
        {
            classId = 0;
            return ClassListCB.SelectedValue != null &&
                   int.TryParse(ClassListCB.SelectedValue.ToString(), out classId);
        }
        private DataTable RunQuery(string query, Action<MySqlCommand> addParams)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    addParams(cmd);
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        adapter.Fill(dt);
                }
            }
            return dt;
        }

        private void SetupGrid(DataTable dt)
        {
            ListStudentdgv.DataSource = dt;
            ListStudentdgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ListStudentdgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ListStudentdgv.MultiSelect = false;
            ListStudentdgv.ReadOnly = true;
            ListStudentdgv.AllowUserToAddRows = false;
            ListStudentdgv.RowHeadersVisible = false;
            if (ListStudentdgv.Columns.Contains("student_id"))
                ListStudentdgv.Columns["student_id"].Visible = false;
        }

        private void ShowSummary()
        {
            mode = "summary";
            BackBtn.Visible = false;

            int classId;
            if (!TryGetClassId(out classId)) { ListStudentdgv.DataSource = null; return; }

            try
            {
                string query =
                    "SELECT s.student_id, s.name, " +
                    "COALESCE(SUM(a.status = 'Present'), 0) AS present_count, " +
                    "COALESCE(SUM(a.status = 'Late'), 0) AS late_count, " +
                    "COALESCE(SUM(a.status = 'Absent'), 0) AS absent_count, " +
                    "(SELECT a2.remark FROM attendance a2 " +
                    " WHERE a2.student_id = s.student_id AND a2.class_id = s.class_id " +
                    " AND a2.remark IS NOT NULL AND a2.remark <> '' " +
                    " ORDER BY a2.attendance_date DESC LIMIT 1) AS remark " +
                    "FROM student s " +
                    "INNER JOIN class c ON c.class_id = s.class_id " +
                    "LEFT JOIN attendance a ON a.student_id = s.student_id AND a.class_id = s.class_id " +
                    "WHERE s.class_id = @class_id AND c.teacher_id = @teacher_id " +
                    "GROUP BY s.student_id, s.name, s.class_id ORDER BY s.name";

                DataTable dt = RunQuery(query, cmd =>
                {
                    cmd.Parameters.AddWithValue("@class_id", classId);
                    cmd.Parameters.AddWithValue("@teacher_id", teacherId);
                });

                SetupGrid(dt);
                ListStudentdgv.Columns["name"].HeaderText = "Student Name";
                ListStudentdgv.Columns["present_count"].HeaderText = "Present";
                ListStudentdgv.Columns["late_count"].HeaderText = "Late";
                ListStudentdgv.Columns["absent_count"].HeaderText = "Absent";
                ListStudentdgv.Columns["remark"].HeaderText = "Remark";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report:\n\n" + ex.Message);
            }
        }

        private void ShowStudent()
        {
            mode = "student";
            BackBtn.Visible = true;

            int classId;
            if (!TryGetClassId(out classId)) return;

            try
            {
                string query =
                    "SELECT a.attendance_date, a.status, a.time_In, a.remark " +
                    "FROM attendance a INNER JOIN class c ON c.class_id = a.class_id " +
                    "WHERE a.student_id = @student_id AND a.class_id = @class_id " +
                    "AND c.teacher_id = @teacher_id ORDER BY a.attendance_date DESC";

                DataTable dt = RunQuery(query, cmd =>
                {
                    cmd.Parameters.AddWithValue("@student_id", selectedStudentId);
                    cmd.Parameters.AddWithValue("@class_id", classId);
                    cmd.Parameters.AddWithValue("@teacher_id", teacherId);
                });

                SetupGrid(dt);
                ListStudentdgv.Columns["attendance_date"].HeaderText = "Date";
                ListStudentdgv.Columns["attendance_date"].DefaultCellStyle.Format = "MMMM dd, yyyy";
                ListStudentdgv.Columns["status"].HeaderText = "Status";
                ListStudentdgv.Columns["time_In"].HeaderText = "Time In";
                ListStudentdgv.Columns["time_In"].DefaultCellStyle.Format = "hh:mm tt";
                ListStudentdgv.Columns["remark"].HeaderText = "Remark";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading student days:\n\n" + ex.Message);
            }
        }

        private void ShowDay()
        {
            mode = "day";
            BackBtn.Visible = true;

            int classId;
            if (!TryGetClassId(out classId)) return;

            try
            {
                string query =
                    "SELECT s.student_id, s.name, " +
                    "COALESCE(a.status, 'No record') AS status, a.time_In, a.remark " +
                    "FROM student s " +
                    "INNER JOIN class c ON c.class_id = s.class_id " +
                    "LEFT JOIN attendance a ON a.student_id = s.student_id " +
                    "AND a.class_id = s.class_id AND a.attendance_date = @date " +
                    "WHERE s.class_id = @class_id AND c.teacher_id = @teacher_id ORDER BY s.name";

                DataTable dt = RunQuery(query, cmd =>
                {
                    cmd.Parameters.AddWithValue("@date", Reportdtp.Value.Date);
                    cmd.Parameters.AddWithValue("@class_id", classId);
                    cmd.Parameters.AddWithValue("@teacher_id", teacherId);
                });

                SetupGrid(dt);
                ListStudentdgv.Columns["name"].HeaderText = "Student Name";
                ListStudentdgv.Columns["status"].HeaderText = "Status";
                ListStudentdgv.Columns["time_In"].HeaderText = "Time In";
                ListStudentdgv.Columns["time_In"].DefaultCellStyle.Format = "hh:mm tt";
                ListStudentdgv.Columns["remark"].HeaderText = "Remark";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading day:\n\n" + ex.Message);
            }
        }

        private void ListStudentdgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = ListStudentdgv.Rows[e.RowIndex];

            if (mode == "student")
            {
                // go to the clicked day
                if (row.Cells["attendance_date"].Value == null ||
                    row.Cells["attendance_date"].Value == DBNull.Value) return;

                settingDate = true;
                Reportdtp.Value = Convert.ToDateTime(row.Cells["attendance_date"].Value);
                settingDate = false;
                ShowDay();
            }
            else
            {
                // summary or day view: open that student's days
                if (row.Cells["student_id"].Value == null ||
                    row.Cells["student_id"].Value == DBNull.Value) return;

                selectedStudentId = Convert.ToInt32(row.Cells["student_id"].Value);
                ShowStudent();
            }
        }

        private void DashBoardBtn_Click(object sender, EventArgs e)
        {
            EmployDashboard dashboard = new EmployDashboard(teacherId);
            dashboard.Show();
            this.Hide();
        }

        private void ClassListBtn_Click(object sender, EventArgs e)
        {
            EmpClassList empClassList = new EmpClassList(teacherId);
            empClassList.Show();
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
            RoleForm logOn = new RoleForm();
            logOn.Show();
            this.Hide();
        }
    }
}
