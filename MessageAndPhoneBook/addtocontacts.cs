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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace MessageAndPhoneBook
{
    public partial class addtocontacts : Form
    {
        public static string connection = @"Data Source=DESKTOP-BDIAPBT\SQLEXPRESS  ;Initial Catalog=CloudPhoneBook;Integrated Security=True;TrustServerCertificate=True";
        public string M_Name {  get; set; }
        public string M_Number { get; set; }
        public addtocontacts()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {

                string query = "update TableOfContacts set Name = @Nname where  savedby = @savedby and Number = @Number";
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nname", textBox1.Text);
                    cmd.Parameters.AddWithValue("@Number", M_Number);
                    cmd.Parameters.AddWithValue("@savedby", M_Name);
                    //conn.Open();
                    cmd.ExecuteNonQuery();
                    //conn.Close();

                }
                string query2 = "update TAbleofMessage set Name = @Nname where name = 'unknown' and savedby = @savedby and Number = @Number";
                using(SqlCommand cmd = new SqlCommand(query2, conn))
                {
                    cmd.Parameters.AddWithValue("@Nname", textBox1.Text);
                    cmd.Parameters.AddWithValue("@Number", M_Number);
                    cmd.Parameters.AddWithValue("@savedby", M_Name);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
                MessageBox.Show("Contact Added");
                this.Close();




            }
        }
    }
}
