// Main Form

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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnShowForm1_Click(object sender, EventArgs e)
        {
            Form frm = new Form1();
            frm.Show();
        }

        private void btnShowForm1AsDialog_Click(object sender, EventArgs e)
        {
            Form frm = new Form1();
            frm.ShowDialog();
        }

        private void btnShowMessageBoxForm_Click(object sender, EventArgs e)
        {
            Form form = new frmMessageBox();
            form.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form form = new frmCheckRadioGroup();
            form.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form frm = new frmPicture();
            frm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form frm = new frmPictureExercise();
            frm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form form = new frmDrawing();
            form.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form form = new frmComboBox();
            form.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form form = new frmMaskedTextBox();
            form.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form form = new frmComboBoxExercise();
            form.Show();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form form = new frmLinkLabel();
            form.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form form = new frmCheckedListBox();
            form.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form form = new frmDateTimePicker();
            form.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Form form = new frmMonthCalendar();
            form.Show();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Form form = new frmTimer();
            form.Show();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Form form = new frmNotifyIcon();
            form.Show();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Form form = new frmTreeView_ImageList();
            form.Show();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Form form = new frmProgressBar();
            form.Show();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Form form = new frmListView();
            form.Show();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Form form = new frmTrackBar();
            form.Show();
        }

        private void btnForeColor_Click(object sender, EventArgs e)
        {
            if(colorDialog1.ShowDialog() == DialogResult.OK)
            {
                lblFontColorDialog.ForeColor = colorDialog1.Color;
                //tbFontColorDialog.ForeColor = colorDialog1.Color;
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnBackColor_Click(object sender, EventArgs e)
        {
            if(colorDialog1.ShowDialog() == DialogResult.OK)
            {
                lblFontColorDialog.BackColor = colorDialog1.Color;
            }
        }

        private void btnFormColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                this.BackColor = colorDialog1.Color;
            }
        }

        private void btnFont_Click(object sender, EventArgs e)
        {
            fontDialog1.ShowApply = true;
            fontDialog1.ShowColor = true;   
            fontDialog1.ShowEffects = true; // underline - strike out

            
            fontDialog1.Font = lblFontColorDialog.Font;  // when the dialog shows the font already in use of the label will be marked in the dialog

            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                lblFontColorDialog.Font = fontDialog1.Font;
                lblFontColorDialog.ForeColor = fontDialog1.Color;
            }
        }

        private void fontDialog1_Apply(object sender, EventArgs e)
        {
            lblFontColorDialog.Font = fontDialog1.Font;
            lblFontColorDialog.ForeColor = fontDialog1.Color;
        }
    }
}
