using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using MySql.Data.MySqlClient;

namespace DitoPo_AttendanceSystem
{

    public partial class AdmintrationForm : Form
    {
        string connectionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        public AdmintrationForm()
        {
            InitializeComponent();
       
        }


        private void DashBoardBtn_Click(object sender, EventArgs e)
        {


        }

        private void ManagementBtn_Click(object sender, EventArgs e)
        {
            AdminManagement adminManagement = new AdminManagement();
            adminManagement.Show();
            this.Hide();
        }

        private void DashBoardBtn_Leave(object sender, EventArgs e)
        {
           
        }

        private void ManagementBtn_Leave(object sender, EventArgs e)
        {
          
        }

        private void LogOutBtn_Click(object sender, EventArgs e)
        {
            LogOutBtn.BackColor = Color.FromArgb(128, 255, 0, 0);
            this.Close();
        }
    }
}
