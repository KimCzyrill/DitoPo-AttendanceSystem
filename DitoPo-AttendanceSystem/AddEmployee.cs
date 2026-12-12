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
    public partial class AddEmployee : Form
    {
        string ConnectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";

        public AddEmployee()
        {
            InitializeComponent();
            ValidateFields();
            ClearFields();

        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(FirstNameTB.Text))
            {
                FirstNameTB.Text = "Please enter a First name.";
                FirstNameTB.ForeColor = Color.Red;
                FirstNameTB.Focus();
                return false;

            }

            if (string.IsNullOrWhiteSpace(LastNameTB.Text))
            {
                LastNameTB.Text = "Please enter a First name.";
                LastNameTB.ForeColor = Color.Red;
                LastNameTB.Focus();
                return false;

            }

            if (string.IsNullOrWhiteSpace(IdTB.Text))
            {
                IdTB.Text = "Please enter a Last name.";
                IdTB.ForeColor = Color.Red;
                IdTB.Focus();
                return false;

            }



            if (string.IsNullOrWhiteSpace(PwdTB.Text))
            {
                PwdTB.Text = "Please enter a password.";
                PwdTB.ForeColor = Color.Red;
                PwdTB.Focus();
                return false;

            }


            return true;
        }
        private void ClearFields()
        {
            FirstNameTB.Text = "";
            LastNameTB.Text = "";
            IdTB.Text = "";
            PwdTB.Text = "";
        }

        private void AddEmploy_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(ConnectionString))
                {
                    connection.Open();

                    string query = "INSERT INTO teacher (firstname, lastname, id_number, password) " +
                        "VALUES (@firstname, @lastname, @id_number, @password)";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@firstname", FirstNameTB.Text);
                        command.Parameters.AddWithValue("@lastname", LastNameTB.Text);
                        command.Parameters.AddWithValue("@id_number", IdTB.Text);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Registration successful!");
                            ClearFields();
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

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            AdmintrationForm admintrationForm = new AdmintrationForm();
            admintrationForm.Show();
            this.Close();
        }
    }
}
