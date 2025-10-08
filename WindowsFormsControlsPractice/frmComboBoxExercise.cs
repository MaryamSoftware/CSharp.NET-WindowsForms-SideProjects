using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Properties;

namespace WindowsFormsApp1
{
    public partial class frmComboBoxExercise : Form
    {
        public frmComboBoxExercise()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label1.Text = comboBox1.Text;
            pictureBox1.Image = (Image)Resources.ResourceManager.GetObject(comboBox1.Text);

            //if (comboBox1.Text == "Girl")
            //    pictureBox1.Image = Resources.Girl;

            //else if (comboBox1.Text == "Boy")
            //    pictureBox1.Image = Resources.Boy;

            //else if (comboBox1.Text == "Book")
            //    pictureBox1.Image = Resources.Book;

            //else if (comboBox1.Text == "Pen")
            //    pictureBox1.Image = Resources.Pen;
        }

        private void frmComboBoxExercise_Load(object sender, EventArgs e)
        {
            
        }
    }
}
