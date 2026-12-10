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
    public partial class AddTeacher : Form
    {
        string connecntionString = "Server=127.0.0.1; Database=DitoPo_db; Uid=root; Pwd=;";
        public AddTeacher()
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
                IdTB.Text = "Please enter a First name.";
                IdTB.ForeColor = Color.Red;
                IdTB.Focus();
                return false;

            }
            return true;
        }
        private void ClearFields()
        {
            FirstNameTB.Text = "";
            LastNameTB.Text = "";
            IdTB.Text = "";
            EmailTB.Text = "";
            PwdTB.Text = "";
            CPwdTB.Text = "";
        }
        private void SaveBtn_Click(object sender, EventArgs e)
        {

        }
    }
}
