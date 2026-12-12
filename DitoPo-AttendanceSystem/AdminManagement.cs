using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DitoPo_AttendanceSystem
{
    public partial class AdminManagement : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        public AdminManagement()
        {
            InitializeComponent();
            LoadEmployee();
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 25, 25));
        }

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]

        private static extern IntPtr CreateRoundRectRgn(
           int nLeftRect,
           int nTopRect,
           int nRightRect,
           int nBottomRect,
           int nWidthEllipse,
           int nHeightEllipse
       );

        private void LoadEmployee()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query =
                    "SELECT teacher_id, firstname, lastname, id_number " +
                    "FROM teacher " +
                    "ORDER BY teacher_id DESC";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        TeacherGridView.DataSource = table;
                    }
                }

                if (TeacherGridView.Columns.Contains("id"))
                    TeacherGridView.Columns["id"].Visible = false;
                
                // Change column headers
                TeacherGridView.Columns["id_number"].HeaderText = "ID Number";
                TeacherGridView.Columns["firstname"].HeaderText = "First Name";
                TeacherGridView.Columns["lastname"].HeaderText = "Last Name";

                // Add Edit and Delete buttons to the DataGridView
                DataGridViewButtonColumn editButtonColumn = new DataGridViewButtonColumn();
                editButtonColumn.Name = "Edit";
                editButtonColumn.HeaderText = "Edit";
                editButtonColumn.Text = "Edit";
                editButtonColumn.UseColumnTextForButtonValue = true;
                TeacherGridView.Columns.Add(editButtonColumn);

                DataGridViewButtonColumn delButtonColumn = new DataGridViewButtonColumn();
                delButtonColumn.Name = "Delete";
                delButtonColumn.HeaderText = "Delete";
                delButtonColumn.Text = "Delete";
                delButtonColumn.UseColumnTextForButtonValue = true;
                TeacherGridView.Columns.Add(delButtonColumn);

                TeacherGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
                TeacherGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

                TeacherGridView.MultiSelect = false;

            }

            catch (Exception e)
            {
                MessageBox.Show(
                "Unable to load teacher records.\n\n" + e.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
        );
            }
        }
        private void AddBtn_Click(object sender, EventArgs e)
        {
            AddEmployee addEmployee = new AddEmployee();
            addEmployee.ShowDialog();
            this.Hide();
        }

        private void TeacherGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) 
                return;

            if (TeacherGridView.Rows[e.RowIndex].IsNewRow) 
                return;

            //Edit Button
            if (TeacherGridView.Columns[e.ColumnIndex].Name == "Edit")
            {
                EditEmployee editEmployee = new EditEmployee();
                editEmployee.ShowDialog();
                this.Hide();
            }

            //Edit Button
            if (TeacherGridView.Columns[e.ColumnIndex].Name == "Delete")
            {
                DelEmployee delEmployee = new DelEmployee();
                delEmployee.ShowDialog();
                this.Hide();
            }


        }
    }
}
