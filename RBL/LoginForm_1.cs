using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RBL
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "admin" && password == "admin123")
            {
                MessageBox.Show("Welcome Admin");

                AdminForm admin = new AdminForm();
                admin.Show();
                this.Hide();
            }
            else if (username == "employee" && password == "emp123")
            {
                MessageBox.Show("Welcome Employee");

                EmployeeForm employee = new EmployeeForm();
                employee.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Credentials", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}

