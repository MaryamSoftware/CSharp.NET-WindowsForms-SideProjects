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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private Form form3 = new Form3();
        // to make one instance of the form declare it outside the button
        // to prevent making a new tab each time the button clicked

        private void button1_Click(object sender, EventArgs e)
        {
            form3.MdiParent = this; // this is for MainForm
            form3.Show();
        }

        private void foToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("To make the line separator in the menu items write (subtraction sign \'-\' + Enter) in a separate item");

        }

        private void newClientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("New Client here");
        }

        private void findClientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Find Client here");

        }

        private void deleteClientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Delete Client here");

        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Update Client here");

        }

        private void newFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = new Form3();
            form.MdiParent = this;
            form.Show();
        }
    }
}
