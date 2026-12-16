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
    public partial class EmpLogin : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        public EmpLogin()
        {
            InitializeComponent();
            ClearField();
        }

        private void ClearField()
        {
            IDuserTB.Text = "";
            Pwdxtb.Text = "";
        }

        private void EmployLogIn_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM teacher WHERE id_number = @id_number AND password = @password";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_number", IDuserTB.Text);
                        cmd.Parameters.AddWithValue("@password", Pwdxtb.Text);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int loggedInTeacher = Convert.ToInt32(reader["teacher_id"]);
                                this.Hide();
                                EmployDashboard employee = new EmployDashboard(loggedInTeacher);
                                employee.Show();
                        
                            }
                            else
                            {
                                ValidateLB.Text = "Invalid username or password.";
                                ValidateLB.ForeColor = Color.Red;
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "Error.\n\n" + ex.Message,
                "Insert Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
            ClearField();
        }

        private void checkBoxShowPas_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxShowPas.Checked)
                Pwdxtb.UseSystemPasswordChar = true;
            else
                Pwdxtb.UseSystemPasswordChar = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RoleForm roleForm = new RoleForm();
            roleForm.Show();
            this.Hide();
        }
    }
}
