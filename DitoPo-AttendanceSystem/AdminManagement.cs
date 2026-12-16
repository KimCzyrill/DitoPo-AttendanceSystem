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
            UserLB.Text = AdminNamedisplay.AdminName;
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
                        EmpGridView.DataSource = dt;
                    }
                }

                if (EmpGridView.Columns.Contains("teacher_id"))
                    EmpGridView.Columns["teacher_id"].Visible = false;


                if (EmpGridView.Columns.Contains("firstname"))
                    EmpGridView.Columns["firstname"].HeaderText = "First Name";

                if (EmpGridView.Columns.Contains("lastname"))
                    EmpGridView.Columns["lastname"].HeaderText = "Last Name";

                if (EmpGridView.Columns.Contains("id_number"))
                    EmpGridView.Columns["id_number"].HeaderText = "ID number ";

                EmpGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                EmpGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                EmpGridView.MultiSelect = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing fields: " + ex.Message);
            }
        }

        private void InsertBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                        "INSERT INTO teacher (firstname, lastname, id_number, password) " +
                        "VALUES (@firstname, @lastname, @id_number, @password)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@firstname", FnameTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@lastname", LnameTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@id_number", IDnoTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@password", PwdTB.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(
                    "Employee successfully added.",
                    "Insert Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                LoadEmployeeData();
                ClearField();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to insert Employee.\n\n" + ex.Message,
                    "Insert Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            if (!ValidateFields())
            {
                return;
            }
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (selectedEmp == -1)
            {
                MessageBox.Show(
                "Please select a employee from the table first.",
                "No Employee Selected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );
                return;
            }
            if (!ValidateFields())
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                    "UPDATE teacher SET " +
                    "firstname = @firstname," +
                    "lastname = @lastname," +
                    "id_number = @id_number, " +
                    "password = @password " +
                    "WHERE teacher_id = @teacher_id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@firstname", FnameTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@lastname", LnameTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@id_number", IDnoTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@password", PwdTB.Text.Trim());
                        cmd.Parameters.AddWithValue("@teacher_id", selectedEmp);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(
                    "Employee successfully updated.",
                    "Edit Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                LoadEmployeeData();
                ClearField();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update employee.\n\n" + ex.Message,
                    "Edit Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

         
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (selectedEmp == -1)
            {
                MessageBox.Show(
                    "Please select a student from the table first.",

                    "No Student Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning

                );
                return;
            }
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (result != DialogResult.Yes)
            {
                return;
            }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                    "DELETE FROM teacher WHERE teacher_id = @teacher_id";
                    using (MySqlCommand cmd =
                    new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@teacher_id", selectedEmp);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(
                    "Employee successfully deleted.",
                    "Delete Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information

                );
                LoadEmployeeData();
                ClearField();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete Employee.\n\n" + ex.Message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void EmpGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            // Ignore the empty/new record row
            if (EmpGridView.Rows[e.RowIndex].IsNewRow)
            {
                return;
            }
            DataGridViewRow row = EmpGridView.Rows[e.RowIndex];

            // Get ID safely
            if (row.Cells["teacher_id"].Value == null || row.Cells["teacher_id"].Value == DBNull.Value)
            {
                return;
            }
            selectedEmp = Convert.ToInt32(row.Cells["teacher_id"].Value);
            // Get Name
            FnameTB.Text = row.Cells["firstname"].Value?.ToString() ?? "";

            // Get Name
            LnameTB.Text = row.Cells["lastname"].Value?.ToString() ?? "";

            // Get ID number
            IDnoTB.Text = row.Cells["id_number"].Value?.ToString() ?? "";

            // Get Password 
            PwdTB.Text = row.Cells["password"].Value?.ToString() ?? "";
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            ClearField();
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

            if (string.IsNullOrEmpty(PwdTB.Text))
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

        private void LogOutBtn_Click(object sender, EventArgs e)
        {
            RoleForm logOn = new RoleForm();
            logOn.Show();
            this.Hide();
        }

        private void DashBoardBtn_Click(object sender, EventArgs e)
        {
            AdminDasboard dashboard = new AdminDasboard();
            dashboard.Show();
            this.Hide();
        }

        private void ClassBtn_Click(object sender, EventArgs e)
        {
            ClassForm classForm = new ClassForm();
            classForm.Show();
            this.Hide();
        }

        private void Studentbtn_Click(object sender, EventArgs e)
        {
            StudentForm studentForm = new StudentForm();
            studentForm.Show();
            this.Hide();
        }
    }
}
