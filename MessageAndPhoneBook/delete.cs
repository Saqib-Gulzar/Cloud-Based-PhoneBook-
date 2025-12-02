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
    public partial class delete : Form
    {
        public static string connection = @"Data Source=DESKTOP-BDIAPBT\SQLEXPRESS  ;Initial Catalog=CloudPhoneBook;Integrated Security=True;TrustServerCertificate=True";
        public string DB_Number {  get; set; }
        public delete()
        {
            InitializeComponent();
        }

        private void delete_Load(object sender, EventArgs e)
        {
          // button2.Hide();
            
            using (SqlConnection conn = new SqlConnection(connection))
            {
                
                string query = "select s_no,Name,Number from TableOfContacts where savedby = "+DB_Number  ;
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                    dataGridView1.Columns["s_no"].Visible = false;
                    

                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
              
                string query = "delete from TableOfContacts where s_no = @s_no";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@s_no", dataGridView1.CurrentRow.Cells["s_no"].Value.ToString());
                    conn.Open();
                   cmd.ExecuteNonQuery();
                    conn.Close();
                    
                }
                string query2 = "delete from TableOfMessage where Number = @Number and savedby = @savedby" ;
                using (SqlCommand cmd = new SqlCommand(query2, conn))
                {
                    cmd.Parameters.AddWithValue("@number", dataGridView1.CurrentRow.Cells["Number"].Value.ToString());
                    cmd.Parameters.AddWithValue("@savedby", DB_Number );
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                }
                string query3 = "delete from TableOfMessage where Number = @Number and savedby = @savedby";
                using (SqlCommand cmd = new SqlCommand(query3, conn))
                {
                    cmd.Parameters.AddWithValue("@Number", DB_Number);
                    cmd.Parameters.AddWithValue("@savedby", dataGridView1.CurrentRow.Cells["Number"].Value.ToString());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                }
                MessageBox.Show("Contact Deleted");
                button2.PerformClick();

              
                
            }






        }

        private void button2_Click(object sender, EventArgs e)
        {
            string DB_Grid = "TableOf" + DB_Number;
            using (SqlConnection conn = new SqlConnection(connection))
            {

                string query = "select s_no,Name,Number from TableOfContacts where savedby = " + DB_Number;
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                    dataGridView1.Columns["s_no"].Visible = false;


                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
               
                string query = "select Name,Number from TableOfContacts where savedby = "+DB_Number+" and Name like '%" + textBox4.Text + "%'";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
