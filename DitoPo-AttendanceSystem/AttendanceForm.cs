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
    public partial class AttendanceForm : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        public AttendanceForm()
        {
            InitializeComponent();
            LoadStudent();
        }

        private void LoadStudent()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT idnumber, name FROM students";
                using(MySqlDataAdapter adapt = new MySqlDataAdapter(query, connection))
                {
                    DataTable dt = new DataTable();
                    adapt.Fill(dt);
                    StudentListdgv.Rows.Clear();

                    foreach (DataRow row in dt.Rows)
                    {
                        int index = StudentListdgv.Rows.Add();
                        StudentListdgv.Rows[index].Cells["student_id"].Value = row["student_id"];
                        StudentListdgv.Rows[index].Cells["student_name"].Value = row["student_name"];
                        StudentListdgv.Rows[index].Cells["status"].Value = "Resent";
                        StudentListdgv.Rows[index].Cells["remark"].Value = "";
                    }
                }
            }



        }
    }
}
