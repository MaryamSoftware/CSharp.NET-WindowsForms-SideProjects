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
    public partial class frmPictureExercise : Form
    {
        public frmPictureExercise()
        {
            InitializeComponent();
        }

        private void frmPictureExercise_Load(object sender, EventArgs e)
        {
            rbGirl.Checked = true;
            UpdateControls();
        }

        void UpdateControls()
        {
            if (rbGirl.Checked)
            {
                lblPictureName.Text = rbGirl.Text;
                pictureBox1.Image = Resources.Girl;
            }
            else if (rbBoy.Checked)
            {
                lblPictureName.Text = rbBoy.Text;
                pictureBox1.Image = Resources.Boy;
            }
            else if (rbBook.Checked)
            {
                lblPictureName.Text = rbBook.Text;
                pictureBox1.Image = Resources.Book;
            }
            else
            {
                lblPictureName.Text = rbPen.Text;
                pictureBox1.Image = Resources.Pen;
            }

        }

        private void rbGirl_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControls();
        }

        private void rbBoy_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControls();
        }

        private void rbBook_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControls();
        }

        private void rbPen_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControls();
        }
    }
}
