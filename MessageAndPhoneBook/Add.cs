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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MessageAndPhoneBook
{
    public partial class Add : Form
    {
        public static string connection = @"Data Source=DESKTOP-BDIAPBT\SQLEXPRESS  ;Initial Catalog=CloudPhoneBook;Integrated Security=True;TrustServerCertificate=True";
        public string username {  get; set; }
        public string phonenumber { set; get; }
        public Add()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == string.Empty || textBox2.Text == string.Empty)
            {
                label4.Text = "Please Enter All Credentials";
            }
            else
            {
                using (SqlConnection conn = new SqlConnection(connection))
                {

                    string query_Add = "insert into TableOfContacts values (@Name,@Number,@savedby)";
                    using (SqlCommand cmd = new SqlCommand(query_Add, conn))
                    {
                        label4.Text = string.Empty;
                        cmd.Parameters.AddWithValue("@Name", textBox1.Text);
                        cmd.Parameters.AddWithValue("@Number", textBox2.Text);
                        cmd.Parameters.AddWithValue("@savedby", phonenumber);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                    
                   // string query4 = "select  Name,Number from TableOfContacts where savedby = "+phonenumber;
                   
                    this.Close();

                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
