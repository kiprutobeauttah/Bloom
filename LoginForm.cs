using System;
using System.Drawing;
using System.Windows.Forms;

namespace Bloom
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Login Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Simple validation (replace with actual authentication logic)
            if (username == "admin" && password == "admin")
            {
                MessageBox.Show("Login successful!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Open calendar form and hide login form
                CalendarForm calendarForm = new CalendarForm();
                calendarForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
