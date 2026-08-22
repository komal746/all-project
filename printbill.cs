using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace project
{
    public partial class printbill : Form
    {
        public printbill(string s1, string s2,string s3,string s4, string s5,string s6,string s7)
        {
            InitializeComponent();

            label2.Text = s1;
            label11.Text = s2;
            label3.Text = s3;
            label5.Text = s4;
            label6.Text = s5;
            label7.Text = s6;
            label8.Text = s7;
            
        }

        private void printbill_Load(object sender, EventArgs e)
        {
            label13.Text = DateTime.Now.ToString();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }
    }
}
