using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Simple_To_Do_List
{
    public partial class frmInputDialog : Form
    {
        private string NewText1;
        public frmInputDialog(string messageText, string title, string NewText)
        {
            InitializeComponent();

            this.Text = title;
            label1.Text = messageText;
            textBox1.Text = NewText;
            NewText1 = NewText;
        }

        ~frmInputDialog()
        {
            NewText1 = textBox1.Text;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            NewText1 = textBox1.Text;
            this.Close();
        }

        public string GetNewText()
        {
            return NewText1;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}