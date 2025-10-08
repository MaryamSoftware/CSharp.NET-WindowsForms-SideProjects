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
    public partial class frmDateTimePicker : Form
    {
        public frmDateTimePicker()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            label2.Text = dateTimePicker1.Text;

            label5.Text = dateTimePicker2.Text + Environment.NewLine;
            /*
                \n  for consoles
                Environment.NewLine for forms
            */
            label5.Text += dateTimePicker1.Value.ToString("dd-MM-yy") + Environment.NewLine;
            label5.Text += dateTimePicker1.Value.ToString("dd-MM-yyyy") + Environment.NewLine;
            label5.Text += dateTimePicker1.Value.ToString("dd/MM/yyyy") + Environment.NewLine;
            label5.Text += dateTimePicker1.Value.ToString("ddd-MMM-yyyy") + Environment.NewLine;
            label5.Text += dateTimePicker1.Value.ToString("dddd-MMMM-yyyy") + Environment.NewLine;
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            label4.Text = dateTimePicker2.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            label2.Text = dateTimePicker1.Text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Long;
            label2.Text = dateTimePicker1.Text;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string message = "Short time: " + dateTimePicker1.Value.ToShortTimeString() + Environment.NewLine +
               "Long time: " + dateTimePicker1.Value.ToLongTimeString() + Environment.NewLine +
               "Short date: " + dateTimePicker1.Value.ToShortDateString() + Environment.NewLine +
               "Long date: " + dateTimePicker1.Value.ToLongDateString() + Environment.NewLine +
               "Local time: " + dateTimePicker1.Value.ToLocalTime() + Environment.NewLine +
               "Universal time: " + dateTimePicker1.Value.ToUniversalTime() + Environment.NewLine;

            MessageBox.Show(message);
        }
    }
}
