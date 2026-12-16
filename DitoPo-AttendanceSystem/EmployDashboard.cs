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
    public partial class EmployDashboard : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        private int teacherId;
        private bool loadingGrid = false;
        public EmployDashboard(int teacherId)
        {
            InitializeComponent();
            this.teacherId = teacherId;

            LoadNameTeacher();
            SetupGrid();
            LoadClasses();
            UpdateCount();

            ListAttendanceCB.SelectedIndexChanged += (s, e) => LoadAttendance();
            Attendancedtp.ValueChanged += (s, e) => LoadAttendance();
            AttendanceListView.CurrentCellDirtyStateChanged += AttendanceListView_CurrentCellDirtyStateChanged;
            AttendanceListView.CellValueChanged += AttendanceListView_CellValueChanged;
        }

        private void LoadNameTeacher()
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

        private void SetupGrid()
        {
            AttendanceListView.Columns.Clear();

            AttendanceListView.ReadOnly = false;                              
            AttendanceListView.EditMode = DataGridViewEditMode.EditOnEnter;   
            AttendanceListView.AllowUserToAddRows = false;
            AttendanceListView.AllowUserToDeleteRows = false;
            AttendanceListView.RowHeadersVisible = false;
            AttendanceListView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AttendanceListView.SelectionMode = DataGridViewSelectionMode.CellSelect;

            AttendanceListView.Columns.Add("student_id", "student_id");
            AttendanceListView.Columns["student_id"].Visible = false;
            AttendanceListView.Columns.Add("name", "Student Name");
            AttendanceListView.Columns.Add("idnumber", "ID Number");
            AttendanceListView.Columns["name"].ReadOnly = true;
            AttendanceListView.Columns["idnumber"].ReadOnly = true;

            foreach (string col in new[] { "present", "late", "absent" })
            {
                DataGridViewCheckBoxColumn c = new DataGridViewCheckBoxColumn();
                c.Name = col;
                c.HeaderText = char.ToUpper(col[0]) + col.Substring(1);
                c.ReadOnly = false;
                c.ThreeState = false;
                AttendanceListView.Columns.Add(c);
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
                        "FROM class WHERE teacher_id = @teacher_id ORDER BY grade, subjectname";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@teacher_id", teacherId);
                        adapter.Fill(dt);
                    }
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

        private void UpdateCount()
        {
            int present = 0, late = 0, absent = 0;
            foreach (DataGridViewRow row in AttendanceListView.Rows)
            {
                if (Convert.ToBoolean(row.Cells["present"].Value)) present++;
                else if (Convert.ToBoolean(row.Cells["late"].Value)) late++;
                else if (Convert.ToBoolean(row.Cells["absent"].Value)) absent++;
            }
            TotalStudentLB.Text = AttendanceListView.Rows.Count.ToString();
            PresentLB.Text = present.ToString();
            LateLB.Text = late.ToString();
            AbsentLB.Text = absent.ToString();
        }

        private void LoadAttendance()
        {
            AttendanceListView.Rows.Clear();

            int classId;
            if (ListAttendanceCB.SelectedValue == null ||
                !int.TryParse(ListAttendanceCB.SelectedValue.ToString(), out classId))
            {
                UpdateCount();
                return;
            }

            try
            {
                loadingGrid = true;
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "SELECT s.student_id, s.name, s.idnumber, a.status " +
                        "FROM student s " +
                        "INNER JOIN class c ON c.class_id = s.class_id " +
                        "LEFT JOIN attendance a ON a.student_id = s.student_id " +
                        "AND a.class_id = s.class_id AND a.attendance_date = @date " +
                        "WHERE s.class_id = @class_id AND c.teacher_id = @teacher_id " +
                        "ORDER BY s.name";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@date", Attendancedtp.Value.Date);
                        cmd.Parameters.AddWithValue("@class_id", classId);
                        cmd.Parameters.AddWithValue("@teacher_id", teacherId);
                        using (MySqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                string status = r.IsDBNull(3) ? "" : r.GetString(3);
                                AttendanceListView.Rows.Add(
                                    r.GetInt32(0), r.GetString(1), r.GetValue(2).ToString(),
                                    status == "Present", status == "Late", status == "Absent");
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
            UpdateCount();
        }

        private void ClassListBtn_Click(object sender, EventArgs e)
        {
            EmpClassList empClassList = new EmpClassList(teacherId);
            empClassList.Show();
            this.Hide();
        }

        private void StudentListBtn_Click(object sender, EventArgs e)
        {
            EmpStudentList empStudentList = new EmpStudentList(this.teacherId);
            empStudentList.Show();
            this.Hide();
        }

        private void LogOutBtn_Click(object sender, EventArgs e)
        {
            EmpLogin empLogin = new EmpLogin();
            empLogin.Show();
            this.Close();
        }

        private void AttendanceListView_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (AttendanceListView.IsCurrentCellDirty)
                AttendanceListView.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void AttendanceListView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (loadingGrid || e.RowIndex < 0) return;

            string changed = AttendanceListView.Columns[e.ColumnIndex].Name;
            if (changed != "present" && changed != "late" && changed != "absent") return;

            DataGridViewRow row = AttendanceListView.Rows[e.RowIndex];
            if (Convert.ToBoolean(row.Cells[changed].Value))
            {
                loadingGrid = true;
                foreach (string col in new[] { "present", "late", "absent" })
                    if (col != changed) row.Cells[col].Value = false;
                loadingGrid = false;
            }
            UpdateCount();
        }

        private void AddClassBtn_Click(object sender, EventArgs e)
        {
            if (ListAttendanceCB.SelectedValue == null)
            {
                MessageBox.Show("Please select a class first.", "Save Attendance",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (AttendanceListView.Rows.Count == 0)
            {
                MessageBox.Show("This class has no students.", "Save Attendance",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int classId = Convert.ToInt32(ListAttendanceCB.SelectedValue);
            int saved = 0, skipped = 0;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (MySqlTransaction tx = conn.BeginTransaction())
                    {
                        foreach (DataGridViewRow row in AttendanceListView.Rows)
                        {
                            string status =
                                Convert.ToBoolean(row.Cells["present"].Value) ? "Present" :
                                Convert.ToBoolean(row.Cells["late"].Value) ? "Late" :
                                Convert.ToBoolean(row.Cells["absent"].Value) ? "Absent" : null;

                            if (status == null) { skipped++; continue; }

                            int studentId = Convert.ToInt32(row.Cells["student_id"].Value);

                            // update the record for this date if it exists, otherwise insert it
                            int rows;
                            using (MySqlCommand cmd = new MySqlCommand(
                                "UPDATE attendance SET status = @status, " +
                                "time_In = IF(@status = 'Absent', NULL, NOW()) " +
                                "WHERE student_id = @student_id AND class_id = @class_id " +
                                "AND attendance_date = @date", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@status", status);
                                cmd.Parameters.AddWithValue("@student_id", studentId);
                                cmd.Parameters.AddWithValue("@class_id", classId);
                                cmd.Parameters.AddWithValue("@date", Attendancedtp.Value.Date);
                                rows = cmd.ExecuteNonQuery();
                            }

                            if (rows == 0)
                            {
                                using (MySqlCommand cmd = new MySqlCommand(
                                    "INSERT INTO attendance (student_id, class_id, attendance_date, time_In, status) " +
                                    "VALUES (@student_id, @class_id, @date, IF(@status = 'Absent', NULL, NOW()), @status)",
                                    conn, tx))
                                {
                                    cmd.Parameters.AddWithValue("@status", status);
                                    cmd.Parameters.AddWithValue("@student_id", studentId);
                                    cmd.Parameters.AddWithValue("@class_id", classId);
                                    cmd.Parameters.AddWithValue("@date", Attendancedtp.Value.Date);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            saved++;
                        }
                        tx.Commit();
                    }
                }

                string msg = "Attendance saved for " + saved + " student(s).";
                if (skipped > 0) msg += "\n" + skipped + " student(s) had no status marked and were not saved.";
                MessageBox.Show(msg, "Save Attendance", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to save attendance:\n\n" + ex.Message);
            }
        }

        private void reporBtn_Click(object sender, EventArgs e)
        {
            EmpReport empReport = new EmpReport(teacherId);
            empReport.Show();
            this.Hide();
        }
    }
}
