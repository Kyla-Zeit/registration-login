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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RegistrationLoginApp
{
    public partial class frmMain : Form
    {
        static string connString = ConfigurationManager.ConnectionStrings["RegistrationLoginApp.Properties.Settings.UserRegistrationConnectionString"].ConnectionString;

        SqlConnection conn = new SqlConnection(connString);
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter dataAdapter = new SqlDataAdapter();

        public frmMain()
        {
            InitializeComponent();
        }

        private void lblLogin_Click(object sender, EventArgs e)
        {
            new frmLogin().Show();
            this.Hide();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();

            if (username == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Enter all fields");
                txtPassword.Clear();
                txtConfirmPassword.Clear();
                txtUsername.Focus();
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                txtPassword.Text = "";
                txtConfirmPassword.Text = "";
                MessageBox.Show("Passwords do not match");
                txtPassword.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connString))
                using (SqlCommand command = new SqlCommand(
                    "INSERT INTO tbl_users (Username, Password) VALUES (@username, @password)", connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", PasswordHasher.HashPassword(txtPassword.Text));
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Your account has been created");
                txtPassword.Clear();
                txtConfirmPassword.Clear();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("That username is already taken");
                txtUsername.Focus();
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not reach the database. Check the connection string in App.config and that the UserRegistration database exists (see users.sql).");
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '*';
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            txtConfirmPassword.PasswordChar = '*';
        }
    }
}
