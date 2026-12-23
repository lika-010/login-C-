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

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void text1_TextChanged(object sender, EventArgs e)
        {
           
        }
        public void GetData()
        {
            string conString = "server=localhost;uid=root;pwd=lika@168@168;database=sakila";
            MySqlConnection con = new MySqlConnection(conString);
            con.Open();
            string query = "Select*From actor ";
            MySqlCommand cmd = new MySqlCommand(query, con);
            MySqlDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;
        }

        private void data1_Click(object sender, EventArgs e)
        {
            GetData();
        }
    }
}
