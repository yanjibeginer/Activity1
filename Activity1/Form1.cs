using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Activity1
{
    public partial class Form1 : Form
    {
        User adminUser = new Administrator("AdminName", "Gian123", "password123");
        public Form1()
        {
            InitializeComponent();
        }
   

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Assuming you have TextBoxes named txtUsername and txtPassword
            string inputId = txtUsername.Text;
            string inputPass = txtPassword.Text;

            // Using the verifyLogin method from your class logic
            if (adminUser.verifyLogin(inputId, inputPass))
            {
                MessageBox.Show("Login Successful!");
            }
            else
            {
                MessageBox.Show("Invalid ID or Password.");
            }
        }
    }
}