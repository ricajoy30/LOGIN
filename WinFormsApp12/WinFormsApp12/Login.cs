using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp12
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //get username and password from the textbox, remove extra spaces
            string Username = txtUsername.Text.Trim();
            string Password = txtPassword.Text.Trim();
            //check if username or password is empty
            if (Username == "" || Password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return; // stop the login process/program
            }
            //call db connection string
            DBConnect db = new DBConnect();
            try
            {
                db.Open(); // open database connection
                // sql query to count matching username and password
                string query = "select count(*) FROM users WHERE Username=@Username and Password=@Password";

                // create mysql command
                MySql.Data.MySqlClient.MySqlCommand cmd= 
                new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //add parameters to prevent sql injection
                cmd.Parameters.AddWithValue("@Username", Username);
                cmd.Parameters.AddWithValue("@Password", Password);
                //execute query and get results
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count == 1) 
                {
                    // if 1 record found, login successful
                    MessageBox.Show("Login Successful!");
                    // open dashboard
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else 
                {
                    // no match found
                    MessageBox.Show("invalid username or password");
                }
            }
            catch (Exception ex)
            {
                // show error message if something goes wrong
                MessageBox.Show(ex.Message);
            }
            finally
            { 
              db.Close(); // close database connection
            }
        }

    }
}
