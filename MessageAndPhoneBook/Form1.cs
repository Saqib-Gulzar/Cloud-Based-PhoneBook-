using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MessageAndPhoneBook
{

    public partial class Form1 : Form
    {
        public static string connection = @"Data Source=DESKTOP-BDIAPBT\SQLEXPRESS  ;Initial Catalog=CloudPhoneBook;Integrated Security=True;TrustServerCertificate=True";
        public Form1()
        {

            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == string.Empty || textBox2.Text == string.Empty|| textBox3.Text == string.Empty)
            {
                
                label4.Text = "Please Enter All Credentials";
            }
            else
            {
                using (SqlConnection conn = new SqlConnection(connection))
                {
                    string query = "select * from Login where Username = @Username and Password = @Password and PhoneNumber= @PhoneNumber";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", textBox1.Text);
                        cmd.Parameters.AddWithValue("@Password", textBox2.Text);
                        cmd.Parameters.AddWithValue("@PhoneNumber", textBox3.Text);
                        conn.Open();
                        using (SqlDataReader read = cmd.ExecuteReader())
                        {
                            if (read.HasRows)
                            {

                                label4.Text = string.Empty;
                                PhoneBook phone = new PhoneBook();
                                phone.username = textBox1.Text;
                                phone.phoneNumber = textBox3.Text;
                                phone.Show();
                                
                                

                            }
                            else
                            {
                                label4.Text = "Incorrect Username or Password";
                            }
                        }
                        conn.Close();
                    }
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           
            
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SignUp signup = new SignUp();
            signup.Show();
        }
    }
}
