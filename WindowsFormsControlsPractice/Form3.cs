using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        string text;
        int TreeSize = 0;

        private void changeFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
                label1.Font = fontDialog1.Font;
        }

        private void changeForeColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
                label1.ForeColor = colorDialog1.Color;
        }

        private void changeBackColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
                label1.BackColor = colorDialog1.Color;
        }

        private void toolStripTextBox1_DoubleClick(object sender, EventArgs e)
        {
            treeView1.Nodes.Add(toolStripTextBox1.Text);

            toolStripComboBox1.Items.Add(treeView1.Nodes.Count);
        }

        private void deleteAllItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            treeView1.Nodes.Clear();
            toolStripComboBox1.Items.Clear();
        }

        private void dublicateItemToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
