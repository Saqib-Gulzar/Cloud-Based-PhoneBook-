using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MessageAndPhoneBook
{
    public partial class PhoneBook : Form
       
    {
        
        public static string connection = @"Data Source=DESKTOP-BDIAPBT\SQLEXPRESS  ;Initial Catalog=CloudPhoneBook;Integrated Security=True;TrustServerCertificate=True";
        public string username { set; get; }
        public string phoneNumber { set; get; }

        public PhoneBook()
        {
            InitializeComponent();
            
        }
        

        private void PhoneBook_Load(object sender, EventArgs e)
        {

            button2.PerformClick();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            
            using (SqlConnection conn = new SqlConnection(connection))
            {
                string query_Display = "select Name,Number from TableOfContacts where savedby = "+phoneNumber;
                using(SqlDataAdapter adapter = new SqlDataAdapter(query_Display, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add add = new Add();
            add.username = username;
            add.phonenumber=phoneNumber;
            add.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            delete select = new delete();
            select.DB_Number = phoneNumber;
            select.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Edit form = new Edit();
            
            form.select_Name = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            form.select_Number = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            form.DB_Name = username;
            form.DB_Number = phoneNumber;
            
            form.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
           
        }

        private void button6_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
                
                string query = "select Name,Number from TableOfContacts where savedby = "+phoneNumber+" and Name like '%" + textBox4.Text + "%'";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource= dt;
                }
                
            }

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
                string query0 = "select * from login where  PhoneNumber = @PhoneNumber";

                using (SqlCommand cmd = new SqlCommand(query0, conn))
                {
                    //cmd.Parameters.AddWithValue("@Name", dataGridView1.CurrentRow.Cells[0].Value.ToString());
                    cmd.Parameters.AddWithValue("@PhoneNumber", dataGridView1.CurrentRow.Cells[1].Value.ToString());
                    conn.Open();
                    using (SqlDataReader read = cmd.ExecuteReader())
                    {
                        if (read.HasRows)
                        {
                            Message form = new Message();
                            form.Grid_Name = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                            form.Grid_Number = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                            form.DB_Name = username;
                            form.DB_Number = phoneNumber;
                            form.Show();
                        }
                        else
                        {
                            Errorshow errorForm = new Errorshow();
                            errorForm.Show();
                        }
                    }
                    conn.Close();
                }
            }
           
            
        }

        private void button7_Click(object sender, EventArgs e)
        { 
            this.Close();
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow.Cells["Name"].Value.ToString() == "unkown")
            {
                addtocontacts button = new addtocontacts();
                button.M_Name = phoneNumber;
                button.M_Number = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                button.Show();
            }
            else
            {
                MessageBox.Show("Contact Already Saved");
            }
            
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
