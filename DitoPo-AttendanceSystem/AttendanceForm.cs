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
        private int selectedClassId = -1;

        public AttendanceForm(int loginEmploy)
        {
            InitializeComponent();

            EmployId = loginEmploy;
            SetupStudentGrid();
            LoadClasses();
        }
        
        private void SetupStudentGrid()
        {
            dgvStudentList.DataSource = null;
            dgvStudentList.Columns.Clear();
            dgvStudentList.Columns.Add("student_id", "Student ID");
            dgvStudentList.Columns.Add("idnumber", "Student Number");
            dgvStudentList.Columns.Add("name", "Student Name");
            var status = new DataGridViewComboBoxColumn { Name = "status", HeaderText = "Attendance Status" };
            status.Items.AddRange("Present", "Absent", "Late");
            dgvStudentList.Columns.Add(status);
            dgvStudentList.Columns.Add("remarks", "Remarks");
            dgvStudentList.Columns["student_id"].Visible = false;
            dgvStudentList.Columns["idnumber"].ReadOnly = true;
            dgvStudentList.Columns["name"].ReadOnly = true;
            dgvStudentList.AllowUserToAddRows = false;
            dgvStudentList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadClasses()
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand("SELECT class_id, CONCAT(subjectname, ' - ', grade, ' / ', section) AS class_display FROM class ORDER BY subjectname", conn))
                {
                    var dt = new DataTable();
                    using (var adapter = new MySqlDataAdapter(cmd)) adapter.Fill(dt);
                    SubjectCb.DataSource = dt;
                    SubjectCb.DisplayMember = "class_display";
                    SubjectCb.ValueMember = "class_id";
                    SubjectCb.SelectedIndex = -1;
                }
            }
            catch (Exception ex) { 
                MessageBox.Show("Error loading classes: " + ex.Message); 
            }
        }

        private void LoadStudents(int classId)
        {
            dgvStudentList.Rows.Clear();
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = new MySqlCommand(@"SELECT s.student_id, s.idnumber, s.name
                    FROM student s INNER JOIN class_student cs ON cs.student_id=s.student_id
                    WHERE cs.class_id=@class ORDER BY s.name", conn))
                {
                    cmd.Parameters.AddWithValue("@class", classId);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int index = dgvStudentList.Rows.Add();
                            var row = dgvStudentList.Rows[index];
                            row.Cells["student_id"].Value = reader["student_id"];
                            row.Cells["idnumber"].Value = reader["idnumber"];
                            row.Cells["name"].Value = reader["name"];
                            row.Cells["status"].Value = "Present";
                            row.Cells["remarks"].Value = "";
                        }
                    }
                }
                if (dgvStudentList.Rows.Count == 0) MessageBox.Show("No students are enrolled in this class.");
            }
            catch (Exception ex) 
            { 
                MessageBox.Show("Error loading students: " + ex.Message); 
            }
        }


        private void SRBtn_Click(object sender, EventArgs e)
        {
            if (selectedClassId < 0) { MessageBox.Show("Select a class and load its students first."); return; }
            if (dgvStudentList.Rows.Count == 0) { MessageBox.Show("There are no students to save."); return; }
            dgvStudentList.EndEdit();
            DateTime date = dtpTimeIn.Value.Date;
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            foreach (DataGridViewRow row in dgvStudentList.Rows)
                            {
                                int studentId = Convert.ToInt32(row.Cells["student_id"].Value);
                                string status = Convert.ToString(row.Cells["status"].Value);
                                if (string.IsNullOrWhiteSpace(status)) status = "Absent";
                                string remark = Convert.ToString(row.Cells["remarks"].Value) ?? "";
                                object timeIn = (status == "Present" || status == "Late") ? (object)DateTime.Now : DBNull.Value;

                                const string sql = @"INSERT INTO attendance (student_id,class_id,attendance_date,time_in,status,remark)
                                    VALUES (@student,@class,@date,@time,@status,@remark)
                                    ON DUPLICATE KEY UPDATE time_in=VALUES(time_in), status=VALUES(status), remark=VALUES(remark)";
                                using (var cmd = new MySqlCommand(sql, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@student", studentId);
                                    cmd.Parameters.AddWithValue("@class", selectedClassId);
                                    cmd.Parameters.AddWithValue("@date", date);
                                    cmd.Parameters.AddWithValue("@time", timeIn);
                                    cmd.Parameters.AddWithValue("@status", status);
                                    cmd.Parameters.AddWithValue("@remark", remark);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            transaction.Commit();
                        }
                        catch { transaction.Rollback(); throw; }
                    }
                }
                MessageBox.Show("Attendance saved successfully.", "DitoPo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { 
                MessageBox.Show("Error saving attendance: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }
        }
  
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            //Nothing here
        }

        private void classViewGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           //Nothing here
        }
    }
}
