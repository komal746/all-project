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
    public partial class additem : Form
    {
        public additem()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(textBox5.Text))
            {
                MessageBox.Show("plese fill all data");
            }
            else
            {
            OleDbConnection con;
            OleDbCommand cm;
            string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\project\project.accdb";
            con = new OleDbConnection(constring);
            try
            {
                con.Open();
                cm = new OleDbCommand("insert into  product values(" + textBox1.Text + ",'" + textBox2.Text + "'," + textBox3.Text + "," + textBox4.Text + ",'" + textBox5.Text + "')", con);
                cm.ExecuteNonQuery();

                con.Close();
                MessageBox.Show("data inserted");

                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";

            }
            catch (Exception ex)
            {
                MessageBox.Show("error" + ex);
            }

            }
        }     

        

        private void button4_Click(object sender, EventArgs e)
        {
            homepage h1 = new homepage();
            h1.Show();
            this.Hide();
        }

        private void additem_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Enter number");
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Enter letters");
            }

        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Enter number");
            }

        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Enter number");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) ||                                 string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(textBox5.Text))
            {
                MessageBox.Show("please fiil data  for upadate the data");
            }
            else
            {
            OleDbConnection con;
            OleDbCommand cm;
            string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\project\project.accdb";
            con = new OleDbConnection(constring);
            try
            {
                con.Open();
                cm = new OleDbCommand("update product set name='"+textBox2.Text+"',price='"+textBox3.Text+"', qentity='"+textBox4.Text                                                      +"',brand='"+textBox5.Text+"' where id="+textBox1.Text, con);
                cm.ExecuteNonQuery();
                con.Close();
               MessageBox.Show("updated data");

            }
            catch (Exception ex)
            {
                MessageBox.Show("error" + ex);
            }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("please enter id for delete data");
            }
            else
            {
            OleDbConnection con;
            OleDbCommand cm;
            string constring =@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\project\project.accdb";
            con = new OleDbConnection(constring);
            try
            {
                con.Open();
                cm = new OleDbCommand("delete * from product where id=" + textBox1.Text, con);
                cm.ExecuteNonQuery();

                con.Close();
                MessageBox.Show("delete data");
            }
            catch (Exception ex)
            {
                MessageBox.Show("error" + ex);
            }

          }
  }

        private void button5_Click(object sender, EventArgs e)
        {
            OleDbConnection con;
            OleDbCommand cm;
            OleDbDataReader rd;
            string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\project\project.accdb";
            con = new OleDbConnection(constring);
            try
            {
                con.Open();
                cm = new OleDbCommand("select * from product", con);
                rd = cm.ExecuteReader();

                while (rd.Read())
                {
                    textBox1.Text = rd.GetValue(0).ToString();
                    
                    textBox2.Text = rd.GetValue(1).ToString();
                   
                    textBox3.Text = rd.GetValue(2).ToString();
                  
                    textBox4.Text = rd.GetValue(3).ToString();

                    textBox5.Text = rd.GetValue(4).ToString();
                    
                    MessageBox.Show(" ");

                    
                }
                con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("error" + ex);
            }





        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Enter letters");
            }

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
       
    }
}
