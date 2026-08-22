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
    public partial class bill : Form
    {
        public bill()
        {
            InitializeComponent();
        }

        private void bill_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) ||                                    string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(textBox5.Text) || string.IsNullOrEmpty(textBox6.Text))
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
                    cm = new OleDbCommand("insert into  bill values (" + textBox1.Text + ",'" + textBox2.Text + "','" + textBox3.Text + "','" +                                         textBox4.Text  + "','" + textBox5.Text + "','"+textBox6.Text+"','"+textBox7.Text+"')", con);
                    cm.ExecuteNonQuery();

                    con.Close();
                    MessageBox.Show("data inserted");


                }
                catch (Exception ex)
                {
                    MessageBox.Show("error" + ex);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            printbill n1 = new printbill(textBox1.Text,textBox2.Text,textBox3.Text,textBox4.Text,textBox5.Text,textBox6.Text,textBox7.Text);
           
            n1.Show();
            this.Hide();


        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 f10 = new Form1();
            f10.Show();
            this.Hide();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            
            

        }

        private void textBox7_KeyUp(object sender, KeyEventArgs e)
        {
            
        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
          
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OleDbConnection con;
            OleDbDataAdapter da = new OleDbDataAdapter();
            DataSet ds = new DataSet();
            string constring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\project\project.accdb";
            con = new OleDbConnection(constring);

            try
            {
                con.Open();
                da.SelectCommand = new OleDbCommand("select * from bill where billId ="  + textBox1.Text, con);
                da.Fill(ds);
                DataTable dt = ds.Tables[0];

                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                textBox7.Text = "";

                foreach (DataRow row in dt.Rows)
                {
                   textBox1.Text += row["billId"].ToString() + Environment.NewLine;
                   textBox2.Text += row["customerName"].ToString() + Environment.NewLine;
                   textBox3.Text += row["productName"].ToString() + Environment.NewLine;
                   textBox4.Text += row["brandName"].ToString() + Environment.NewLine;
                   textBox5.Text += row["quentity"].ToString() + Environment.NewLine;
                   textBox6.Text += row["Price"].ToString() + Environment.NewLine;
                   textBox7.Text += row["totalprice"].ToString() + Environment.NewLine;

                }

                con.Close();
              
            }
            catch (Exception ex)
            {
                MessageBox.Show("error" + ex.ToString());
            }

        }

        private void textBox6_KeyUp(object sender, KeyEventArgs e)
        {
            int v1 = int.Parse(textBox5.Text);
            int v2 = int.Parse(textBox6.Text);

            int add = v1 * v2;
            textBox7.Text = add.ToString();
        }
        }
        
    }
    
