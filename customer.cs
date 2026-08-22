using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;

namespace project
{
    public partial class customer : Form
    {
        public customer()
        {
            InitializeComponent();
        }

        private void customer_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            homepage h3 = new homepage();
            h3.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            OleDbConnection con;
            OleDbDataAdapter da = new OleDbDataAdapter();
            DataSet ds = new DataSet();
            string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\project\project.accdb";
            con = new OleDbConnection(constring);

            try
            {
                con.Open();
                da.SelectCommand = new OleDbCommand("select * from customer", con);
                da.Fill(ds);

                con.Close();

               
                dataGridView1.DataSource = ds.Tables[0];
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("error" + ex.ToString());
            }
        
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) ||                                 string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(textBox5.Text) || string.IsNullOrEmpty(textBox6.Text))
            {
                MessageBox.Show("please fill all data then insert a data");
            }
            else
            {
            OleDbConnection con;
            OleDbDataAdapter da = new OleDbDataAdapter();
            string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\project\project.accdb";
            con = new OleDbConnection(constring);

            try
            {
                con.Open();
                da.InsertCommand = new OleDbCommand("insert into customer values(" + textBox1.Text + ",'" + textBox2.Text + "','" + textBox3.Text +                                                        "'," + textBox4.Text + ",'"+textBox5.Text+"','"+textBox6.Text+"')", con);
                
                da.InsertCommand.ExecuteNonQuery();
                MessageBox.Show("insert data");

                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("error" + ex.ToString());
            }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OleDbConnection con;
            OleDbDataAdapter da = new OleDbDataAdapter();
            string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\project\project.accdb";
            con = new OleDbConnection(constring);

            try
            {
                con.Open();

                da.UpdateCommand = new OleDbCommand("update customer set customerName='" + textBox2.Text + "',productName= '" + textBox3.Text +                                                     "',totalPrice='" + textBox4.Text + "',discription='" + textBox5.Text + "',brandName='"+textBox6.Text                                                    +"' where customerId =" + textBox1.Text, con);

                da.UpdateCommand.ExecuteNonQuery();
               
                MessageBox.Show("update data");
                con.Close();

               
            }
            catch (Exception ex)
            {
                MessageBox.Show("error" + ex.ToString());
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("please enter only numbers");
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("please enter only characters");
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("please enter only characters");
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("please enter only numbers");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("please enter id for delete data");
            }
            else
            {
            OleDbConnection con;
            OleDbDataAdapter da = new OleDbDataAdapter();
            string constring =@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\project\project.accdb";
            con = new OleDbConnection(constring);

            try
            {
                con.Open();
                da.DeleteCommand = new OleDbCommand("delete * from customer where customerId= " + textBox1.Text, con);
                da.DeleteCommand.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("delete data");
            }
            catch (Exception ex)
            {
                MessageBox.Show("error" + ex.ToString());
            } 
        }

         
        }

        private void button5_Click(object sender, EventArgs e)
        {
            homepage h3 = new homepage();
            h3.Show();
            this.Hide();
        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("please enter only characters");
            }

        }

        private void button6_Click(object sender, EventArgs e)
        {
             OleDbConnection con;
            OleDbDataAdapter da = new OleDbDataAdapter();
            DataSet ds = new DataSet();
            string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\project\project.accdb";
            con = new OleDbConnection(constring);

            try
            {
                con.Open();
                da.SelectCommand = new OleDbCommand("select * from customer where customerId="  + textBox1.Text, con);
                da.Fill(ds);
                DataTable dt = ds.Tables[0];

                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";

                foreach (DataRow row in dt.Rows)
                {
                   textBox1.Text += row["customerId"].ToString() + Environment.NewLine;
                   textBox2.Text += row["customerName"].ToString() + Environment.NewLine;
                   textBox3.Text += row["productName"].ToString() + Environment.NewLine;
                   textBox4.Text += row["totalPrice"].ToString() + Environment.NewLine;
                   textBox5.Text += row["discription"].ToString() + Environment.NewLine;
                   textBox6.Text += row["brandName"].ToString() + Environment.NewLine;

                }
                con.Close();
              
            }
            catch (Exception ex)
            {
                MessageBox.Show("error" + ex.ToString());
            }

        }
        
    }
}
