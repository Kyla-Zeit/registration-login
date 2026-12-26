using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace RegistrationLoginApp
{
    public partial class frmLogin : Form
    {
        static string connString = ConfigurationManager.ConnectionStrings["RegistrationLoginApp.Properties.Settings.UserRegistrationConnectionString"].ConnectionString;

        SqlConnection conn = new SqlConnection(connString);
        SqlCommand cmd = new SqlCommand();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '*';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();

            if (username == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Enter all fields");
                return;
            }

            string storedHash = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(connString))
                using (SqlCommand command = new SqlCommand(
                    "SELECT Password FROM tbl_users WHERE Username = @username", connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        storedHash = result.ToString();
                    }
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not reach the database. Check the connection string in App.config and that the UserRegistration database exists (see users.sql).");
                return;
            }

            if (storedHash != null && PasswordHasher.VerifyPassword(txtPassword.Text, storedHash))
            {
                MessageBox.Show("Logging in...");
            }
            else
            {
                MessageBox.Show("Invalid username/password");
                txtUsername.Clear();
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }

        private void lblRegister_Click(object sender, EventArgs e)
        {
            new frmMain().Show();
            this.Hide();
        }
    }
}
