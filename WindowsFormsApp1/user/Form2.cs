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

namespace WindowsFormsApp1.user
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Login_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // ⭐ Call login check instead of just loading all data
            if (CheckLogin(username, password))
            {
                MessageBox.Show("Login successful!");
                GetData(); // Optional: show all users after login
            }
            else
            {
                MessageBox.Show("Invalid username or password");
            }
        }


        // ⭐ New method to check login
        private bool CheckLogin(string username, string password)
        {
            string conString = "server=localhost;uid=root;pwd=lika@168@168;database=testdb";
            using (MySqlConnection con = new MySqlConnection(conString))
            {
                con.Open();
                string query = "SELECT * FROM user WHERE username=@username AND password=@password";
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        return reader.HasRows; // true if found, false if not
                    }
                }
            }
        }

        // Load all users into DataGridView
        public void GetData()
        {
            string conString = "server=localhost;uid=root;pwd=lika@168@168;database=testdb";
            using (MySqlConnection con = new MySqlConnection(conString))
            {
                con.Open();
                string query = "SELECT * FROM user";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataReader reader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                dataGridView1.DataSource = dt;
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
        // Add new account to database
        private bool Add(string username, string email, string password)
        {
            string conString = "server=localhost;uid=root;pwd=lika@168@168;database=testdb";
            using (MySqlConnection con = new MySqlConnection(conString))
            {
                try
                {
                    con.Open();
                    string query = "INSERT INTO user (username, email, password, create_time) VALUES (@username, @email, @password, NOW())";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@password", password);

                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                    return false;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string email = txtEmail.Text;
            string password = txtPassword.Text;

            if (Add(username, email, password))
            {
                MessageBox.Show("Account created successfully!");
                GetData(); // refresh grid
            }
            else
            {
                MessageBox.Show("Error creating account. Username may already exist.");
            }
        }

    
}
}
