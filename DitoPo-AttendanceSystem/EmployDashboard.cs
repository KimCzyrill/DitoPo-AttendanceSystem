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
    public partial class EmployDashboard : Form
    {
        public EmployDashboard()
        {
            InitializeComponent();
        }

        private void ClassListBtn_Click(object sender, EventArgs e)
        {
            EmpClassList empClassList = new EmpClassList();
            empClassList.Show();
            this.Hide();
        }

        private void StudentListBtn_Click(object sender, EventArgs e)
        {
            EmpStudentList empStudentList = new EmpStudentList();
            empStudentList.Show();
            this.Hide();
        }

        private void LogOutBtn_Click(object sender, EventArgs e)
        {
            EmpLogin empLogin = new EmpLogin();
            empLogin.Show();
            this.Close();
        }
    }
}
