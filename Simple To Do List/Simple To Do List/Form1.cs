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
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 0;
            progressBar1.Value = 0;
            label1.Text = "0%";
            label2.Text = "0 / 0";
            
        }


        private void SetProgressBar(bool isChecked = true)
        {
            int value = progressBar1.Value, maximum = tvToDoList.Nodes.Count;
            progressBar1.Maximum = maximum;

            if (isChecked)
                value++;
            else
                value--;

            if (value < maximum && value >= 0)
            {
                progressBar1.Value = value;
                label1.Text = (((float) value/ maximum) * 100) + "%";
            }

            label2.Text = $"{value} / {maximum}";
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            string NewText = "";
            Form form = new frmInputDialog("Enter new task:", "Add New Task", NewText);
            form.Show();

            tvToDoList.Nodes.Add(NewText);
            SetProgressBar();

        }

        private void tvToDoList_AfterSelect(object sender, TreeViewEventArgs e)
        {
            tvToDoList.SelectedNode.ContextMenuStrip = contextMenuStrip1;
        }

        private void tvToDoList_AfterCheck(object sender, TreeViewEventArgs e)
        {
            SetProgressBar(e.Node.Checked);
            
        }

        private void btnDeleteAll_Click(object sender, EventArgs e)
        {
            tvToDoList.Nodes.Clear();
            progressBar1.Value = 0;

            SetProgressBar();
        }

        private void btnAddTask_MouseHover(object sender, EventArgs e)
        {
            toolTip1.ToolTipTitle = "Add Task";
            toolTip1.Active = true;
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                tvToDoList.SelectedNode.Remove();
                SetProgressBar(false);
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = new frmInputDialog("Edit this task:", "Edit Item", tvToDoList.SelectedNode.Text);
            form.Show();

        }

        private void doubleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tvToDoList.SelectedNode.Clone();
        }

        private void addASubTaskToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string NewText = "";
            Form form = new frmInputDialog("Enter new sub task:", "Add SubTask", NewText);
            form.Show();


            tvToDoList.SelectedNode.Nodes.Add(NewText);
        }
    }
}
