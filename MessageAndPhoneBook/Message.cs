using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MessageAndPhoneBook
{

    public partial class Message : Form
    {
        public static string connection = @"Data Source=DESKTOP-BDIAPBT\SQLEXPRESS  ;Initial Catalog=CloudPhoneBook;Integrated Security=True;TrustServerCertificate=True";
        public string Grid_Name { set; get; }
        public string Grid_Number { set; get; }
        public string DB_Number {  set; get; }
        public string DB_Name { set; get; }
        public Message()
        {

            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                if (textBox1.Text == string.Empty)
                {
                    throw new Exception("Please enter all credentials.");
                }
                using (SqlConnection conn = new SqlConnection(connection))
                {

                    string query0 = "select * from TableOfContacts where savedby = @savedby and  Number = @Number";

                    using (SqlCommand cmd = new SqlCommand(query0, conn))
                    {
                        cmd.Parameters.AddWithValue("@savedby", Grid_Number);
                        cmd.Parameters.AddWithValue("@Number", DB_Number);
                        conn.Open();
                        string query3 = "select Name from TableOfContacts where savedby = @savedby and Number = @Number";

                        SqlCommand cmd2 = new SqlCommand(query3, conn);


                        cmd2.Parameters.AddWithValue("@Number", DB_Number);
                        cmd2.Parameters.AddWithValue("@savedby", Grid_Number);
                        var store = cmd2.ExecuteScalar();

                        using (SqlDataReader read = cmd.ExecuteReader())
                        {
                            if (read.HasRows)
                            {
                                read.Close();

                                string query = "insert into TableOfMessage values(@Name,@Number,@Message,@savedby)";
                                using (SqlCommand cmd1 = new SqlCommand(query, conn))
                                {

                                    cmd1.Parameters.AddWithValue("@Name", "Me");
                                    cmd1.Parameters.AddWithValue("@Number", Grid_Number);
                                    cmd1.Parameters.AddWithValue("@Message", textBox1.Text);
                                    cmd1.Parameters.AddWithValue("@savedby", DB_Number);
                                    //conn.Open();
                                    cmd1.ExecuteNonQuery();
                                    //  conn.Close();
                                }
                                string query1 = "insert into TableOfMessage values(@Name,@Number,@Message,@savedby)";
                                using (SqlCommand cmd1 = new SqlCommand(query1, conn))
                                {

                                    cmd1.Parameters.AddWithValue("@Name", store);
                                    cmd1.Parameters.AddWithValue("@Number", DB_Number);
                                    cmd1.Parameters.AddWithValue("@Message", textBox1.Text);
                                    cmd1.Parameters.AddWithValue("@savedby", Grid_Number);
                                    //conn.Open();
                                    cmd1.ExecuteNonQuery();
                                    //conn.Close();
                                }
                            }
                            else
                            {
                                read.Close();

                                string query = "insert into TableOfMessage values(@Name,@Number,@Message,@savedby)";
                                using (SqlCommand cmd1 = new SqlCommand(query, conn))
                                {
                                    cmd1.Parameters.AddWithValue("@Name", "Me");
                                    cmd1.Parameters.AddWithValue("@Number", Grid_Number);
                                    cmd1.Parameters.AddWithValue("@Message", textBox1.Text);
                                    cmd1.Parameters.AddWithValue("@savedby", DB_Number);
                                    //conn.Open();
                                    cmd1.ExecuteNonQuery();
                                    //conn.Close();
                                }
                                string query1 = "insert into TableOfMessage values('Unknown',@Number,@Message,@savedby)";
                                using (SqlCommand cmd1 = new SqlCommand(query1, conn))
                                {

                                    cmd1.Parameters.AddWithValue("@Number", DB_Number);
                                    cmd1.Parameters.AddWithValue("@Message", textBox1.Text);
                                    cmd1.Parameters.AddWithValue("@savedby", Grid_Number);
                                    //conn.Open();
                                    cmd1.ExecuteNonQuery();
                                    //conn.Close();
                                }
                                string query2 = "insert into TableOfContacts values('Unknown',@Number,@savedby)";
                                using (SqlCommand cmd1 = new SqlCommand(query2, conn))
                                {
                                    //cmd1.Parameters.AddWithValue("@Name", "Unknown*");
                                    cmd1.Parameters.AddWithValue("@Number", DB_Number);
                                    cmd1.Parameters.AddWithValue("@savedby", Grid_Number);

                                    //conn.Open();
                                    cmd1.ExecuteNonQuery();
                                    //conn.Close();
                                }





                            }


                        }
                        conn.Close();
                        textBox1.Text = string.Empty;
                        button2.PerformClick();
                    }
                }

            }

            catch (Exception ex)
            {
               
            }

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Message_Load(object sender, EventArgs e)
        {
            label3.Text = Grid_Name;
            label1.Text = Grid_Number;
            button2.PerformClick();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            using (SqlConnection conn = new SqlConnection(connection))
            {

                string query = "select  s_no,Name , Message,savedby from TableOfMessage where savedby = "+DB_Number+" and number = " + Grid_Number+ " order by s_no";
                
                conn.Open ();
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                   DataTable datatable = new DataTable();
                    adapter.Fill(datatable);
                    dataGridView1.DataSource = datatable;
                    // 


                    /// for hiding column
                    dataGridView1.Columns["s_no"].Visible = false;
                    dataGridView1.Columns["savedby"].Visible = false;
                   


                }
                conn.Close ();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connection))
            {
                string query = "delete from TableOfMessage where s_no = @sno and savedby = @savedby";

                using (SqlCommand cmd = new SqlCommand (query, conn))
                {
                 
                    cmd.Parameters.AddWithValue("@sno",dataGridView1.CurrentRow.Cells[0].Value.ToString());
                    cmd.Parameters.AddWithValue("@savedby", DB_Number);
                    //cmd.Parameters.AddWithValue("@msg", dataGridView1.CurrentRow.Cells[2].Value.ToString());

                    conn.Open();
                    cmd.ExecuteNonQuery ();
                    conn.Close();

                }
                //string query2nd = 
                //using (SqlCommand cmd2 = new SqlCommand (query2nd, conn))
                //{

                //}



            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
