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
    public partial class EditEmployee : Form
    {
        public EditEmployee()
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

    }
}
