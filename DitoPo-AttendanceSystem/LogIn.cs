using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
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
    public partial class LogIn : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        public LogIn()
        {
            InitializeComponent();
            ClearField();
        }

        private void ClearField()
        {
            UserNTxtb.Clear();
            PWTxtb.Clear();
        }
        private void LogIn_Load(object sender, EventArgs e)
        {
            //Nothing here
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM admin WHERE username = @username AND password = @password";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", UserNTxtb.Text);
                        cmd.Parameters.AddWithValue("@password", PWTxtb.Text);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                reader.Read();                                        
                                AdminNamedisplay.AdminName = reader["username"].ToString();
                                
                                AdminDasboard admin = new AdminDasboard();
                                admin.Show();
                                this.Hide();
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

        private void label4_Click(object sender, EventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();
            this.Hide();
        }

        private void checkBoxShowPas_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxShowPas.Checked)
                PWTxtb.UseSystemPasswordChar = true;
            else
                PWTxtb.UseSystemPasswordChar = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RoleForm roleForm = new RoleForm();
            roleForm.Show();
            this.Hide();
        }
    }
}
