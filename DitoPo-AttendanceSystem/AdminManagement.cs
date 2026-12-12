using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using MySql.Data.MySqlClient;

namespace DitoPo_AttendanceSystem
{
    public partial class AdminManagement : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        private int selectedEmp = -1;
        public AdminManagement()
        {
            InitializeComponent();
            LoadEmployeeData();
            ValidateFields();
            ClearField();
        }

        private void LoadEmployeeData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT teacher_id, firstname, lastname, id_number, password FROM teacher ORDER BY teacher_id DESC";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }

                if (dataGridView1.Columns.Contains("teacher_id"))
                    dataGridView1.Columns["teacher_id"].Visible = false;


                if (dataGridView1.Columns.Contains("firstname"))
                    dataGridView1.Columns["firstname"].HeaderText = "First Name";

                if (dataGridView1.Columns.Contains("lastname"))
                    dataGridView1.Columns["lastname"].HeaderText = "Last Name";

                if (dataGridView1.Columns.Contains("id_number"))
                    dataGridView1.Columns["id_number"].HeaderText = "ID number ";

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                dataGridView1.MultiSelect = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing fields: " + ex.Message);
            }
        }

        private bool ValidateFields()
        {

            if (string.IsNullOrWhiteSpace(FnameTB.Text))
            {
                MessageBox.Show(
                    "Please enter the Employee's name.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                FnameTB.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(LnameTB.Text))
            {
                MessageBox.Show(
                    "Please enter the Employee's last name.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                LnameTB.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(IDnoTB.Text))
            {
                MessageBox.Show(
                    "Please enter the Employee's ID number.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                IDnoTB.Focus();
                return false;
            }

            if(string.IsNullOrEmpty(PwdTB.Text))
            {
                MessageBox.Show(
                    "Please enter the Employee's password.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                PwdTB.Focus();
                return false;
            }



            return true;
        }
        private void ClearField()
        {
            FnameTB.Text = "";
            LnameTB.Text = "";
            IDnoTB.Text = "";
            PwdTB.Text = "";
        }


    }
}
