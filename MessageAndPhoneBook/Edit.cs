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
    public partial class Edit : Form
    {
        public static string connection = @"Data Source=DESKTOP-BDIAPBT\SQLEXPRESS  ;Initial Catalog=CloudPhoneBook;Integrated Security=True;TrustServerCertificate=True";
        
        public string select_Name { set; get; }
        public string select_Number { set; get; }
        public string DB_Name {  set; get; }
        public string DB_Number {  set; get; }
        public Edit()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
                  
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
               
                string query = "update TableOfContacts set Name = @newName , Number = @newNumber where savedby = @savedby and Number = @oldNumber";

                using (SqlCommand  cmd = new SqlCommand(query,conn))
                {
                    cmd.Parameters.AddWithValue("@newName", textBox1.Text);
                    cmd.Parameters.AddWithValue("@newNumber",textBox2.Text);
                    cmd.Parameters.AddWithValue("@savedby", DB_Number);
                    cmd.Parameters.AddWithValue("@oldNumber", select_Number);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                    



                }
                string query2 = "update TableOfMessage set Name = @Nname where savedby = @savedby and  Number = @Number";
                using (SqlCommand cmd = new SqlCommand(query2, conn))
                {
                    cmd.Parameters.AddWithValue("@Nname", textBox1.Text );
                    cmd.Parameters.AddWithValue("@savedby", DB_Number);
                    cmd.Parameters.AddWithValue("@Number", select_Number);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                MessageBox.Show("Contact Edited");
                this.Close();
               
               



            }
        }

        private void Edit_Load(object sender, EventArgs e)
        {
            textBox1.Text = select_Name;
            textBox2.Text = select_Number; 
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
