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
    public partial class AdminDasboard : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        private bool loadingGrid = false;
        public AdminDasboard()
        {
            InitializeComponent();
            UserLB.Text = AdminNamedisplay.AdminName;
            LoadCounts();
            SetupAttendanceGrid();
            LoadClassCombo();

            // hook events after loading so they don't fire early
            ListAttendanceCB.SelectedIndexChanged += (s, e) => LoadAttendance();
            Attendancedtp.ValueChanged += (s, e) => LoadAttendance();
            AttendanceListView.CurrentCellDirtyStateChanged += AttendanceListView_CurrentCellDirtyStateChanged;
            AttendanceListView.CellValueChanged += AttendanceListView_CellValueChanged;
        }

        private void LoadCounts()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    CountTeacherLB.Text = new MySqlCommand("SELECT COUNT(*) FROM teacher", conn).ExecuteScalar().ToString();
                    CountStudentLB.Text = new MySqlCommand("SELECT COUNT(*) FROM student", conn).ExecuteScalar().ToString();
                    CountClassTB.Text = new MySqlCommand("SELECT COUNT(*) FROM class", conn).ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load counts:\n\n" + ex.Message);
            }
        }

        private void LoadClassCombo()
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
                ListAttendanceCB.DataSource = dt;
                ListAttendanceCB.DisplayMember = "classname";
                ListAttendanceCB.ValueMember = "class_id";
                ListAttendanceCB.DropDownStyle = ComboBoxStyle.DropDownList;
                ListAttendanceCB.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load classes:\n\n" + ex.Message);
            }
        }

        private void SetupAttendanceGrid()
        {
            AttendanceListView.AllowUserToAddRows = false;
            AttendanceListView.RowHeadersVisible = false;
            AttendanceListView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AttendanceListView.Columns.Clear();

            AttendanceListView.Columns.Add("student_id", "student_id");
            AttendanceListView.Columns["student_id"].Visible = false;

            AttendanceListView.Columns.Add("name", "Student Name");
            AttendanceListView.Columns.Add("idnumber", "ID Number");

            DataGridViewCheckBoxColumn present = new DataGridViewCheckBoxColumn();
            present.Name = "present";
            present.HeaderText = "Present";
            AttendanceListView.Columns.Add(present);

            AttendanceListView.Columns["name"].ReadOnly = true;
            AttendanceListView.Columns["idnumber"].ReadOnly = true;
        }

        private void LoadAttendance()
        {
            AttendanceListView.Rows.Clear();

            int classId;
            if (ListAttendanceCB.SelectedValue == null ||
                !int.TryParse(ListAttendanceCB.SelectedValue.ToString(), out classId))
                return;

            try
            {
                loadingGrid = true;
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "SELECT s.student_id, s.name, s.idnumber, a.status " +
                        "FROM student s " +
                        "LEFT JOIN attendance a ON a.student_id = s.student_id " +
                        "AND a.class_id = s.class_id AND a.attendance_date = @date " +
                        "WHERE s.class_id = @class_id ORDER BY s.name";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@date", Attendancedtp.Value.Date);
                        cmd.Parameters.AddWithValue("@class_id", classId);
                        using (MySqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                bool isPresent = !r.IsDBNull(3) && r.GetString(3) == "Present";
                                AttendanceListView.Rows.Add(r.GetInt32(0), r.GetString(1), r.GetValue(2).ToString(), isPresent);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendance:\n\n" + ex.Message);
            }
            finally
            {
                loadingGrid = false;
            }
        }





        private void DashBoardBtn_Click(object sender, EventArgs e)
        {
            //Nothing here
        }

        private void LogOutBtn_Click(object sender, EventArgs e)
        {
            RoleForm logOn = new RoleForm();
            logOn.Show();
            this.Hide();
        }

        private void ManagementBtn_Click(object sender, EventArgs e)
        {
            AdminManagement adminManagement = new AdminManagement();
            adminManagement.Show();
            this.Hide();
        }

        private void ClassBtn_Click(object sender, EventArgs e)
        {
            ClassForm frm = new ClassForm();
            frm.Show();
            this.Hide();
        }

        private void StudentBtn_Click(object sender, EventArgs e)
        {
            StudentForm frm = new StudentForm();
            frm.Show();
            this.Hide();
        }

        private void AttendanceListView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //Nothing here
        }

        private void AttendanceListView_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (AttendanceListView.IsCurrentCellDirty)
                AttendanceListView.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void AttendanceListView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (loadingGrid || e.RowIndex < 0 ||
            AttendanceListView.Columns[e.ColumnIndex].Name != "present") return;

            DataGridViewRow row = AttendanceListView.Rows[e.RowIndex];
            int studentId = Convert.ToInt32(row.Cells["student_id"].Value);
            bool isPresent = Convert.ToBoolean(row.Cells["present"].Value);
            int classId = Convert.ToInt32(ListAttendanceCB.SelectedValue);
            string status = isPresent ? "Present" : "Absent";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // update the record if it exists for this date, otherwise insert it
                    string update =
                        "UPDATE attendance SET status = @status, " +
                        "time_In = IF(@status = 'Present', NOW(), NULL) " +
                        "WHERE student_id = @student_id AND class_id = @class_id AND attendance_date = @date";
                    int rows;
                    using (MySqlCommand cmd = new MySqlCommand(update, conn))
                    {
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@student_id", studentId);
                        cmd.Parameters.AddWithValue("@class_id", classId);
                        cmd.Parameters.AddWithValue("@date", Attendancedtp.Value.Date);
                        rows = cmd.ExecuteNonQuery();
                    }

                    if (rows == 0)
                    {
                        string insert =
                            "INSERT INTO attendance (student_id, class_id, attendance_date, time_In, status) " +
                            "VALUES (@student_id, @class_id, @date, IF(@status = 'Present', NOW(), NULL), @status)";
                        using (MySqlCommand cmd = new MySqlCommand(insert, conn))
                        {
                            cmd.Parameters.AddWithValue("@status", status);
                            cmd.Parameters.AddWithValue("@student_id", studentId);
                            cmd.Parameters.AddWithValue("@class_id", classId);
                            cmd.Parameters.AddWithValue("@date", Attendancedtp.Value.Date);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save attendance:\n\n" + ex.Message);
            }
        }
    }
}
