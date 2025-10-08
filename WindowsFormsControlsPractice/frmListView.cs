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
    public partial class frmListView : Form
    {
        public frmListView()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbID.Text) || string.IsNullOrEmpty(tbName.Text))
                return;

            ListViewItem item = new ListViewItem(tbID.Text.Trim());

            if (rbFemale.Checked)
                item.ImageIndex = 0;
            else
                item.ImageIndex = 1;

            item.SubItems.Add(tbName.Text.Trim());
            item.SubItems.Add(trackBar1.Value.ToString());
            listView1.Items.Add(item);

            tbName.Clear();
            tbID.Clear();
            tbID.Focus(); 
            // Focus() :
            // making the specified control becomes the active input element.
            // Moves the keyboard input focus to that control.

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listView1.Items.Count > 0)
                listView1.Items.Remove(listView1.SelectedItems[0]); // remove the first selected item

            //SelectedItems returns a collection of the selected items
            // to delete all selected items use a loop with index
        }

        private void btnFillRandom_Click(object sender, EventArgs e)
        {
            for(int i = 1; i <= 10; i++)
            {
                ListViewItem item = new ListViewItem(i.ToString());
                item.ImageIndex = 0;
                item.SubItems.Add($"Person {i}");
                item.SubItems.Add("18");
                listView1.Items.Add(item);
            }
        }

        private void rbLargeIcons_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.LargeIcon;
        }

        private void rbMediumIcons_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.SmallIcon;

        }

        private void rbSmallIcons_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.SmallIcon;

        }

        private void rbTile_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Tile;

        }

        private void rbDetails_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.Details;

        }

        private void rbList_CheckedChanged(object sender, EventArgs e)
        {
            listView1.View = View.List;

        }

        private void tbID_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbID.Text))
            {
                e.Cancel = true;  // doesn't leave text box util writing something
                tbID.Focus();
                errorProvider1.SetError(tbID, "ID should have a value!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbID, "");
            }

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
