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
    public partial class AdminDasboard : Form
    {
        public AdminDasboard()
        {
            InitializeComponent();
        }

        private void DashBoardBtn_Click(object sender, EventArgs e)
        {
            //Nothing here
        }

        private void LogOutBtn_Click(object sender, EventArgs e)
        {
            LogIn logIn = new LogIn();
            logIn.Show();
            this.Close();
        }

        private void ManagementBtn_Click(object sender, EventArgs e)
        {
            AdminManagement adminManagement = new AdminManagement();
            adminManagement.Show();
            this.Close();
        }

        private void ClassBtn_Click(object sender, EventArgs e)
        {
            ClassForm frm = new ClassForm();
            frm.Show();
            this.Close();
        }

        private void StudentBtn_Click(object sender, EventArgs e)
        {
            StudentForm frm = new StudentForm();
            frm.Show();
            this.Close();
        }
    }
}
