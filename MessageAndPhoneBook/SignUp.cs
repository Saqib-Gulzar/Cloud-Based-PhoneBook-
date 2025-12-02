using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MessageAndPhoneBook
{
    public partial class SignUp : Form
    {
        public static string connection = @"Data Source=DESKTOP-BDIAPBT\SQLEXPRESS  ;Initial Catalog=CloudPhoneBook;Integrated Security=True;TrustServerCertificate=True";
        public SignUp()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == string.Empty || textBox2.Text == string.Empty||textBox3.Text == string.Empty)

            {
                label4.Text = "Please Enter All Credentials";

            }
            else
            {
                using (SqlConnection conn = new SqlConnection(connection))
                {


                    
                    string query = "Insert into Login values(@Username,@Password,@PhoneNumber)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", textBox1.Text);
                        cmd.Parameters.AddWithValue("@Password", textBox2.Text);
                        cmd.Parameters.AddWithValue("@PhoneNumber",textBox3.Text);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                    }
                    //string user = "TableOf" + textBox3.Text;
                    //string query2 = "CREATE TABLE " + user + " (Name VARCHAR(MAX), Number VARCHAR(12))";
                    //using (SqlCommand cmd_Table = new SqlCommand(query2, conn))
                    //{

                    //    conn.Open();
                    //    cmd_Table.ExecuteNonQuery();
                    //    conn.Close();
                    //}
                    MessageBox.Show("Username Created Successfully");

                    this.Close();

                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SignUp_Load(object sender, EventArgs e)
        {

        }
    }
}