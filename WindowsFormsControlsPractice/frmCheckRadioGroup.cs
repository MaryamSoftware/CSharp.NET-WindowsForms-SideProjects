using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class frmCheckRadioGroup : Form
    {
        public frmCheckRadioGroup()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(checkBox1.Checked.ToString());
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            button1.Enabled = checkBox1.Checked;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Radio Button1: {radioButton1.Checked.ToString()}\nRadio Button2: {radioButton2.Checked.ToString()}" +
                $"\nRadio Button3: {radioButton3.Checked.ToString()}");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(checkBox1.Checked.ToString());
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Radio Button4: {radioButton4.Checked.ToString()}\n" +
                $"Radio Button5: {radioButton5.Checked.ToString()}", "Confirm");
        }
    }
}
