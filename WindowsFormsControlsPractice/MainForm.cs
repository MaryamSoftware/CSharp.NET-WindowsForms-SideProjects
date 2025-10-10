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
            form.MdiParent = this;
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
            form.MdiParent = this;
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

        // tabs

        private void btnForeColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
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
            if (colorDialog1.ShowDialog() == DialogResult.OK)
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

        private void button23_Click(object sender, EventArgs e)
        {
            // btn Save Dialog

            saveFileDialog1.InitialDirectory = @"C:\";
            saveFileDialog1.Title = "YOU Save here!!";
            saveFileDialog1.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            saveFileDialog1.DefaultExt = "txt";
            saveFileDialog1.FilterIndex = 2; // index of default extension
            // index start of 1

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show(saveFileDialog1.FileName);  // FileName returns the file full path
            }
        }

        private void btnOpenFileDialog_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Open just one file";
            openFileDialog1.DefaultExt = "txt";
            openFileDialog1.InitialDirectory = @"C:\";
            openFileDialog1.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog1.FilterIndex = 2;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
                MessageBox.Show(openFileDialog1.FileName);
        }

        private void btnOpenFileDialog_MultiSelect_Click(object sender, EventArgs e)
        {
            openFileDialog1.Multiselect = true;
            openFileDialog1.Title = "Open multi files";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
                foreach (string file in openFileDialog1.FileNames)
                    MessageBox.Show(file);
        }


        private void btnFolderBrowerDialog_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.ShowNewFolderButton = true; // the ability to make new folders

            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                MessageBox.Show(folderBrowserDialog1.SelectedPath);
        }

        private Form form = new Form2();
        // to make one instance of the form declare it outside the button
        // to prevent making a new tab each time the button clicked

        private void button24_Click(object sender, EventArgs e)
        {
            form.Show();
        }
    }
}
