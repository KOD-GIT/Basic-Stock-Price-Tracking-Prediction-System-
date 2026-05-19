using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;


namespace DBS_UI
{
    public partial class Form1 : Form
    {
        public static class DBHelper
        {
            public static string ConnectionString
            {
                get
                {
                    // BUG FIX #5: Removed hardcoded fallback password.
                    // The connection string MUST be configured in App.config under
                    // the "OracleConnectionString" key before running the application.
                    string configuredValue = ConfigurationManager.AppSettings["OracleConnectionString"];
                    if (string.IsNullOrWhiteSpace(configuredValue))
                    {
                        throw new InvalidOperationException(
                            "OracleConnectionString is not set in App.config. " +
                            "Please set it to: User Id=<user>;Password=<password>;Data Source=//<host>:<port>/<service>");
                    }
                    return configuredValue;
                }
            }

            public static bool TestConnection()
            {
                try
                {
                    using (OracleConnection conn = new OracleConnection(ConnectionString))
                    {
                        conn.Open();
                        return true; // Connection successful
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public Form1()
        {
            InitializeComponent();


            if (DBHelper.TestConnection())
            {
              //  MessageBox.Show("Database Connection Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void emailTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void passwordTextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text;
            string password = passwordTextbox.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(DBHelper.ConnectionString))
                {
                    conn.Open();

                    string query = "SELECT Passwordhash, Role FROM Users WHERE Username = :username";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add("username", OracleDbType.Varchar2).Value = username;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedPassword = reader["Passwordhash"].ToString();
                                string role = reader["Role"].ToString();

                                if (storedPassword == password)
                                {
                                    // BUG FIX #11: Use OrdinalIgnoreCase so "admin", "Admin", "ADMIN" all match.
                                    if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                                    {
                                        MessageBox.Show("Admins should use the Admin Login button!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                    else
                                    {
                                         UserDashboard userDashboard = new UserDashboard(username);
                                           userDashboard.Show();
                                        this.Hide();
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Wrong password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Username not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void adminLoginButton_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text;
            string password = passwordTextbox.Text;


            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter both username and password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (OracleConnection conn = new OracleConnection(DBHelper.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT Passwordhash, Role FROM Users WHERE Username = :username";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add("username", OracleDbType.Varchar2).Value = username;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // If a row is found
                            {
                                string storedPassword = reader["Passwordhash"].ToString();
                                string role = reader["Role"].ToString();

                                if (storedPassword == password)
                                {
                                    // BUG FIX #11: Use OrdinalIgnoreCase so role check is case-insensitive.
                                    if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                                    {
                                           AdminDashboard adminDashboard = new AdminDashboard();
                                           adminDashboard.Show();
                                        this.Hide();
                                    }
                                    else
                                    {
                                        MessageBox.Show("You are not an admin!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Wrong password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Username not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void signupLinkL_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            signupForm signupForm = new signupForm();
            signupForm.Show();
            this.Hide();
        }
    }
}
