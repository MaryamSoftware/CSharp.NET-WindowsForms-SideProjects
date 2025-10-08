using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Text = textBox1.Text;

        }

        private void Mouse_Enter(object sender, EventArgs e)
        {
            textBox2.Text = textBox1.Text;

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox2.Text = textBox1.Text;
            label1.Text = textBox1.Text;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Enabled = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Visible = false;
            button1.Visible = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Visible = true;
            button1.Visible = true;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // dark mode
            textBox1.BackColor = Color.Black;
            textBox1.ForeColor = Color.White;

            button1.BackColor = Color.Black;
            button1.ForeColor = Color.White;

            label1.ForeColor = Color.White;

            this.BackColor = Color.Black;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            // light mode
            textBox1.BackColor = Color.White;
            textBox1.ForeColor = Color.Black;

            button1.BackColor = Color.White;
            button1.ForeColor = Color.Black;

            label1.ForeColor = Color.Black;

            this.BackColor = Color.White;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // change form/tap/window title
            this.Text = textBox1.Text;
            label1.Text = textBox1.Text;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
