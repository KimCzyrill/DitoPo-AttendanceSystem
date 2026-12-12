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

        private void DashBoardBtn_Click(object sender, EventArgs e)
        {
            Palnav.Height = DashBoardBtn.Height;
            Palnav.Top = DashBoardBtn.Top;
            Palnav.Left = DashBoardBtn.Left;
            Palnav.BackColor = Color.FromArgb(46, 51, 73);

            //Dashboard
            TitleLbl.Text = "Dashboard";
            this.PnlFromLoader.Controls.Clear();
            AdminDashboard adminDashboard = new AdminDashboard() { Dock = DockStyle.Fill, TopLevel = false, TopMost = true };
            adminDashboard.FormBorderStyle = FormBorderStyle.None;
            this.PnlFromLoader.Controls.Add(adminDashboard);
            adminDashboard.Show();

        }

        private void ManagementBtn_Click(object sender, EventArgs e)
        {
            Palnav.Height = ManagementBtn.Height;
            Palnav.Top = ManagementBtn.Top;
            Palnav.Left = ManagementBtn.Left;
            Palnav.BackColor = Color.FromArgb(46, 51, 73);

            //Management
            TitleLbl.Text = "Management";
            this.PnlFromLoader.Controls.Clear();
            AdminManagement adminManagement = new AdminManagement() { Dock = DockStyle.Fill, TopLevel = false, TopMost = true };
            adminManagement.FormBorderStyle = FormBorderStyle.None;
            this.PnlFromLoader.Controls.Add(adminManagement);
            adminManagement.Show();
        }

        private void DashBoardBtn_Leave(object sender, EventArgs e)
        {
            DashBoardBtn.BackColor = Color.FromArgb(24, 30, 54);
        }

        private void ManagementBtn_Leave(object sender, EventArgs e)
        {
            ManagementBtn.BackColor = Color.FromArgb(24, 30, 54);
        }
    }
}
