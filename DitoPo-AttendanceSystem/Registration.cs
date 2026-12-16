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
    public partial class Registration : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        public Registration()
        {
            InitializeComponent();
            ValidateFields();
            clearField();
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(UserNtxtb.Text))
            {
                ValidateLB.Text = "Please enter a username.";
                ValidateLB.ForeColor = Color.Red;
                UserNtxtb.Focus();
                return false;

            }

            if (string.IsNullOrWhiteSpace(EmailTxtb.Text))
            {
                ValidateLB.Text = "Please enter a username.";
                ValidateLB.ForeColor = Color.Red;
                UserNtxtb.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(PWTxtb.Text))
            {
                PWTxtb.Text = "Please enter a password.";
                PWTxtb.ForeColor = Color.Red;
                PWTxtb.Focus();
                return false;

            }

            if (CPwdtextb.Text != PWTxtb.Text)
            {
                ValidateLB.Text = "Passwords do not match.";
                ValidateLB.ForeColor = Color.Red;
                CPwdtextb.Focus();
                return false;
            }

            return true;
        }

        private void clearField()
        {
            UserNtxtb.Text = "";
            EmailTxtb.Text = "";
            PWTxtb.Text = "";
            CPwdtextb.Text = "";
        }

        private void Registration_Load(object sender, EventArgs e)
        {
            //Nothing here
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (!ValidateFields())
            {
                return;
            }

            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "INSERT INTO admin (username, email, password) VALUES (@username, @email, @password)";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", UserNtxtb.Text);
                        command.Parameters.AddWithValue("@email", EmailTxtb.Text);
                        command.Parameters.AddWithValue("@password", PWTxtb.Text);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Registration successful!");
                            clearField();
                        }
                        else
                        {
                            MessageBox.Show("Registration failed. Please try again.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "Unable to insert student.\n\n" + ex.Message,
                "Insert Error",
                 MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            LogIn logInForm = new LogIn();
            logInForm.Show();
            this.Hide();
        }

        private void checkBoxShowPas_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxShowPas.Checked)
            {
                PWTxtb.UseSystemPasswordChar = true;
                CPwdtextb.UseSystemPasswordChar = true;
            }
            else
            {
                PWTxtb.UseSystemPasswordChar = false;
                CPwdtextb.UseSystemPasswordChar = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LogIn logInForm = new LogIn();
            logInForm.Show();
            this.Hide();
        }
    }
}
