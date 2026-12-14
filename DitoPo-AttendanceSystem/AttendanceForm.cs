using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using MySqlX.XDevAPI.Relational;

namespace DitoPo_AttendanceSystem
{
    public partial class AttendanceForm : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        private int EmployId;
        public AttendanceForm(int loginEmploy)
        {
            InitializeComponent();
            EmployId = loginEmploy;

            ListStudentGrip();
            LoadClassesToGrid();
            LoadClassesesToGrid();

            dgvStudentList.CellClick -= classViewGrid_CellClick;
            dgvStudentList.CellClick += classViewGrid_CellClick;
        }

        private void LoadClassesesToGrid()
        {

        }
        
        private void ListStudentGrip()
        {
            dgvStudentList.Columns.Clear();

            dgvStudentList.Columns.Add("student_id", "Student ID");
            dgvStudentList.Columns.Add("student_number", "Student Number");
            dgvStudentList.Columns.Add("student_name", "Student Name");

            DataGridViewComboBoxColumn status = new DataGridViewComboBoxColumn();
            status.Name = "status";
            status.HeaderText = "Attendance Status";
            status.Items.Add("Present");
            status.Items.Add("Absent");
            status.Items.Add("Late");
            dgvStudentList.Columns.Add(status);

            dgvStudentList.Columns.Add("remarks", "Remarks");

            dgvStudentList.Columns["student_id"].Visible = false;
            dgvStudentList.Columns["student_number"].ReadOnly = true;
            dgvStudentList.Columns["student_name"].ReadOnly = true;

            dgvStudentList.AllowUserToAddRows = false;
            dgvStudentList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void loadStudent(int classId)
        {
            dgvStudentList.Rows.Clear();

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    // students are linked to classes through class_student
                    string query = @"
                        SELECT s.student_id, s.idnumber, s.name
                        FROM student s
                        INNER JOIN class_student cs ON cs.student_id = s.student_id
                        WHERE cs.class_id = @class_id
                        ORDER BY s.name ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@class_id", classId);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int index = dgvStudentList.Rows.Add();
                                DataGridViewRow row = dgvStudentList.Rows[index];
                                row.Cells["student_id"].Value = reader["student_id"];
                                row.Cells["student_number"].Value = reader["idnumber"];
                                row.Cells["student_name"].Value = reader["name"];
                                row.Cells["status"].Value = "Present";
                                row.Cells["remarks"].Value = "";
                            }
                        }
                    }
                }

                if (dgvStudentList.Rows.Count == 0)
                {
                    MessageBox.Show("No students are enrolled in this class yet.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message);
            }
        }

        private void SRBtn_Click(object sender, EventArgs e)
        {
            if (SubjectCb.SelectedValue == null)
            {
                MessageBox.Show("Please select a subject.");
                return;
            }

            if (dgvStudentList.Rows.Count == 0)
            {
                MessageBox.Show("No students to save.");
                return;
            }

            dgvStudentList.EndEdit();

            int classId = Convert.ToInt32(SubjectCb.SelectedValue);
            DateTime attendanceDate = dtpTimeIn.Value.Date;

            using (MySqlConnection conn = new MySqlConnection(connectionString))   // was missing the connection string
            {
                conn.Open();
                MySqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    foreach (DataGridViewRow row in dgvStudentList.Rows)
                    {
                        int studentId = Convert.ToInt32(row.Cells["student_id"].Value);
                        string status = row.Cells["status"].Value?.ToString();
                        string remark = row.Cells["remarks"].Value?.ToString() ?? "";   // column is "remarks"

                        if (string.IsNullOrEmpty(status))
                            status = "Absent";

                        object timeIn = DBNull.Value;
                        if (status == "Present" || status == "Late")
                            timeIn = DateTime.Now;

                        // 1) does a record already exist for this student/class/date?
                        object existingId;
                        string checkQuery = @"
                            SELECT attendance_id
                            FROM attendance
                            WHERE student_id = @studentId
                              AND class_id = @classId
                              AND DATE(attendance_date) = @attendanceDate
                            LIMIT 1";

                        using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn, transaction))
                        {
                            checkCmd.Parameters.AddWithValue("@studentId", studentId);
                            checkCmd.Parameters.AddWithValue("@classId", classId);
                            checkCmd.Parameters.AddWithValue("@attendanceDate", attendanceDate);
                            existingId = checkCmd.ExecuteScalar();
                        }

                        // 2) update or insert
                        string query;
                        if (existingId != null)
                        {
                            query = @"
                                UPDATE attendance
                                SET time_in = @timeIn,
                                    status  = @status,
                                    remark  = @remark
                                WHERE attendance_id = @attendanceId";
                        }
                        else
                        {
                            query = @"
                                INSERT INTO attendance
                                    (student_id, class_id, attendance_date, time_in, status, remark)
                                VALUES
                                    (@studentId, @classId, @attendanceDate, @timeIn, @status, @remark)";
                        }

                        using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@timeIn", timeIn);
                            cmd.Parameters.AddWithValue("@status", status);
                            cmd.Parameters.AddWithValue("@remark", remark);

                            if (existingId != null)
                            {
                                cmd.Parameters.AddWithValue("@attendanceId", existingId);
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@studentId", studentId);
                                cmd.Parameters.AddWithValue("@classId", classId);
                                cmd.Parameters.AddWithValue("@attendanceDate", attendanceDate);
                            }

                            cmd.ExecuteNonQuery();
                        }
                    }

                    // commit ONCE, after every student is processed (was inside the loop)
                    transaction.Commit();

                    MessageBox.Show(
                        "Attendance saved successfully!",
                        "DitoPo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error saving attendance: " + ex.Message);
                }
            }
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            if (SubjectCb.SelectedValue == null)
            {
                MessageBox.Show("Please select a subject.");
                return;
            }
            loadStudent(Convert.ToInt32(SubjectCb.SelectedValue));
        }
        private void LoadClassesToGrid()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT class_id, subjectname, grade, section
                                     FROM class
                                     WHERE teacher_id = @teacher_id";
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@teacher_id", EmployId);
                        DataTable dt = new DataTable();
                        new MySqlDataAdapter(cmd).Fill(dt);

                        dgvStudentList.DataSource = dt;   // <-- classViewGrid, NOT dgvStudentList
                    }
                }

                if (dgvStudentList.Columns.Contains("class_id"))
                    dgvStudentList.Columns["class_id"].Visible = false;
                if (dgvStudentList.Columns.Contains("subjectname"))
                    dgvStudentList.Columns["subjectname"].HeaderText = "Subject";
                if (dgvStudentList.Columns.Contains("grade"))
                    dgvStudentList.Columns["grade"].HeaderText = "Grade";
                if (dgvStudentList.Columns.Contains("section"))
                    dgvStudentList.Columns["section"].HeaderText = "Section";

                dgvStudentList.ReadOnly = true;
                dgvStudentList.AllowUserToAddRows = false;
                dgvStudentList.MultiSelect = false;
                dgvStudentList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvStudentList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading classes: " + ex.Message);
            }
        }

        private void classViewGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            object value = dgvStudentList.Rows[e.RowIndex].Cells["class_id"].Value;
            if (value == null || value == DBNull.Value) return;

            int classId = Convert.ToInt32(value);

            SubjectCb.SelectedValue = classId;   // keep the combo in sync (Save uses it)
            loadStudent(classId);
        }
    }
}
