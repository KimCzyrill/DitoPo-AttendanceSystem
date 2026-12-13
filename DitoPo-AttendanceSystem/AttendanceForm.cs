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
        }

        private void ListStudentGrip()
        {
            dgvStudentList.Columns.Clear();

            dgvStudentList.Columns.Add("student_id", "Student ID");
            dgvStudentList.Columns.Add("student_number", "Student Number");
            dgvStudentList.Columns.Add("student_name", "Student Name");

            DataGridViewComboBoxColumn status =
                new DataGridViewComboBoxColumn();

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
            dgvStudentList.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadClasseses()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT class_id, subjectname, grade, section FROM class WHERE teacher_id = @teacher_id";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@teacher_id", EmployId);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    SubjectCb.DataSource = dt;
                    SubjectCb.DisplayMember = "subjectname";
                    SubjectCb.ValueMember = "class_id";
                }
            }
        }


        private void loadStudent(int classId)
        {
            dgvStudentList.Rows.Clear();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT student_id, idnumber, name
                FROM student
                WHERE class_id = @class_id
                ORDER BY name ASC";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        // Ensure class_id is passed as the correct type
                        cmd.Parameters.AddWithValue("@class_id", classId);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int index = dgvStudentList.Rows.Add();

                                dgvStudentList.Rows[index].Cells["student_id"].Value = reader["student_id"];
                                dgvStudentList.Rows[index].Cells["student_number"].Value = reader["idnumber"];
                                dgvStudentList.Rows[index].Cells["student_name"].Value = reader["name"];
                                dgvStudentList.Rows[index].Cells["status"].Value = "Present";
                                dgvStudentList.Rows[index].Cells["remarks"].Value = "";
                            }
                        }
                    }

                    if (dgvStudentList.Rows.Count == 0)
                    {
                        MessageBox.Show(
                            "No students found for this class.\n" +
                            "Please check the student class_id in your database.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading students: " + ex.Message);
                }
            }
        }


        private void SRBtn_Click(object sender, EventArgs e)
        {
            if(SubjectCb.SelectedValue == null)
            {
                MessageBox.Show("Please select a subject.");
                return;
            }

            if(dgvStudentList.Rows.Count == 0)
            {
                MessageBox.Show("No students to save.");
                return;
            }

            dgvStudentList.EndEdit();

            int classId = Convert.ToInt32(SubjectCb.SelectedValue);
            DateTime attendanceDate = dtpTimeIn.Value.Date;
            using (MySqlConnection conn = new MySqlConnection())
            {
                conn.Open();
                MySqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    foreach (DataGridViewRow row in dgvStudentList.Rows)
                    {
                        int studentId = Convert.ToInt32(row.Cells["student_id"].Value);

                        string status = row.Cells["status"].Value?.ToString();

                        string remark = row.Cells["remark"].Value?.ToString() ?? "";

                        if (string.IsNullOrEmpty(status))
                            status = "Absent";


                        object timeIn = DBNull.Value;

                        if (status == "Present" || status == "Late")
                            timeIn = DateTime.Now;

                        string checkQuery = @"
                            SELECT attendance_id
                            FROM attendance
                            WHERE student_id = @student_id
                            AND class_id = @classId
                            AND DATE(attendance_date) = @attendanceDate
                            LIMIT 1";

                        object existingId;

                        using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn, transaction))
                        {
                            checkCmd.Parameters.AddWithValue("@studentId", studentId);

                            checkCmd.Parameters.AddWithValue("@class_id", classId);

                            checkCmd.Parameters.AddWithValue("@attendanceDate", attendanceDate);

                            existingId = checkCmd.ExecuteScalar();
                        }

                        string query;
                        if (existingId != null)
                        {
                            query = @"
                                UPDATE attendance
                                SET time_in = @timeIn,
                                    status = @status,
                                    remark = @remark
                                WHERE attendance_id = @attendanceId";
                        }
                        else
                        {
                            query = @"
                                INSERT INTO attendance
                                (student_id, class_id, attendance_date, time_in, status, remark)
                                VALUES (@studentId, @classId, @attendanceDate, @timeIn, @status, @remark)";
                        }

                        using (MySqlCommand cmd = new MySqlCommand(query, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@studentId", studentId);

                            cmd.Parameters.AddWithValue("@classId", classId);

                            cmd.Parameters.AddWithValue("@attendanceDate", attendanceDate);

                            cmd.Parameters.AddWithValue("@timeIn", timeIn);

                            cmd.Parameters.AddWithValue("@status", status);

                            cmd.Parameters.AddWithValue("@remark", remark);

                            if (existingId != null)
                                cmd.Parameters.AddWithValue("@attendanceId", existingId);
                            

                            cmd.ExecuteNonQuery();
                            MessageBox.Show(
                            "Attendance saved successfully!",
                            "DitoPo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        }

                        transaction.Commit();

                    }
                }catch(Exception ex)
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

            int classId = Convert.ToInt32(SubjectCb.SelectedValue);

            loadStudent(classId);
        }
        private void LoadClassesToGrid()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT class_id, subjectname, grade, section FROM class WHERE teacher_id = @teacher_id";
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@teacher_id", EmployId);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvStudentList.DataSource = dt;
                }
            }
        }
        private void classViewGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int classId = Convert.ToInt32(dgvStudentList.Rows[e.RowIndex].Cells["class_id"].Value);
                loadStudent(classId);
            }
        }
    }
}
