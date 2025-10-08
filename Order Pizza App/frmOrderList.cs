using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Order_Pizza_App
{
    public partial class frmOrderList : Form
    {
        public frmOrderList()
        {
            InitializeComponent();
        }
        
        private void frmOrderList_Load(object sender, EventArgs e)
        {
            SetToDefault();
        }

        float Price = 0;

        float GetSelectedSizePrice()
        {
            if(rbSmallSize.Checked)
            {
                return Convert.ToSingle(rbSmallSize.Tag);
            }

            else if(rbMediumSize.Checked)
                return Convert.ToSingle(rbMediumSize.Tag);

            else
                return Convert.ToSingle(rbLargeSize.Tag);
        }
        float GetSelectedCrustPrice()
        {
            if (rbThinCrust.Checked)
                return Convert.ToSingle(rbThinCrust.Tag);

            else
                return Convert.ToSingle(rbThickCrust.Tag);
        }
        float GetSelectedToppingsPrice()
        {
            float price = 0;
            if (chkExtraCheese.Checked)
                price += Convert.ToSingle(chkExtraCheese.Tag);

            if (chkMushrooms.Checked)
                price += Convert.ToSingle(chkMushrooms.Tag);

            if (chkTomatoes.Checked)
                price += Convert.ToSingle(chkTomatoes.Tag);

            if (chkOnion.Checked)
                price += Convert.ToSingle(chkOnion.Tag);

            if (chkOlives.Checked)
                price += Convert.ToSingle(chkOlives.Tag);

            return price;
        }
        float CalculateTotalPrice()
        {
            return (GetSelectedSizePrice() + GetSelectedCrustPrice() + GetSelectedToppingsPrice()) * Convert.ToSingle(numericUpDown1.Value);
        }
        void UpdateTotalPrice()
        {
            lbTotalPrice.Text = "$" + CalculateTotalPrice().ToString();
        }

        private void Enabled_Disabled(Control controls, bool EnabledOrNot)
        {
            foreach (Control control in controls.Controls)
            {
                if (control is RadioButton radio)
                    radio.Enabled = EnabledOrNot;

                else if (control is CheckBox checkBox)
                    checkBox.Enabled = EnabledOrNot;

                else if (control is GroupBox group)
                    group.Enabled = EnabledOrNot;

                else if (control is Button button)
                    button.Enabled = EnabledOrNot;
            }
        }

        private void SetToDefault()
        {
            rbMediumSize.Checked = true;
            rbThinCrust.Checked = true;
            rbEatIn.Checked = true;

            //toppings
            foreach (Control control in gpToppings.Controls)
            {
                if (control is CheckBox checkBox)
                {
                    checkBox.Checked = false;
                }
            }

            btnOrderPizza.Enabled = true;

            UpdateTotalPrice();
        }

        private void AddChosenToppings(Control control)
        {
            if (lbChosenToppings.Text == "No Toppings")
                lbChosenToppings.Text = control.Text;
            else
                lbChosenToppings.Text += "\n" + control.Text;

            Price += Convert.ToSingle(control.Tag);
        }
        private void RemoveChosenToppings(Control control)
        {
            if (lbChosenToppings.Text.Contains(control.Text) && lbChosenToppings.Text.Length == control.Text.Length)
            {
                lbChosenToppings.Text = lbChosenToppings.Text.Replace(control.Text, "No Toppings");
                Price -= Convert.ToSingle(control.Tag);
            }

            else if (lbChosenToppings.Text.Contains(control.Text))
            {
                lbChosenToppings.Text = lbChosenToppings.Text.Replace("\n" + control.Text, "");
                Price -= Convert.ToSingle(control.Tag);
            }

        }

        // Size
        private void rbSmallSize_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSmallSize.Checked == true)
            {
                Price += Convert.ToSingle(rbSmallSize.Tag);
                lbChosenSize.Text = rbSmallSize.Text;
            }
            else
            {
                Price -= Convert.ToSingle(rbSmallSize.Tag);
            }

            lbTotalPrice.Text = "$" + Price.ToString();
        }
 
        private void rbMediumSize_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMediumSize.Checked == true)
            {
                Price += Convert.ToSingle(rbMediumSize.Tag);
                lbChosenSize.Text = rbMediumSize.Text;
            }
            else
            {
                Price -= Convert.ToSingle(rbMediumSize.Tag);
            }

            lbTotalPrice.Text = "$" + Price.ToString();
        }

        private void rbLargeSize_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLargeSize.Checked == true)
            {
                Price += Convert.ToSingle(rbLargeSize.Tag);

                lbChosenSize.Text = rbLargeSize.Text;
            }
            else
            {
                Price -= Convert.ToSingle(rbLargeSize.Tag);
            }

            lbTotalPrice.Text = "$" + Price.ToString();
        }

        // Crust type
        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            if (rbThinCrust.Checked)
            {
                Price += Convert.ToSingle(rbThinCrust.Tag);
                lbChosenCrustType.Text = rbThinCrust.Text;
            }
            else
            {
                Price -= Convert.ToSingle(rbThinCrust.Tag);
            }

                lbTotalPrice.Text = "$" + Price.ToString();
        }

        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            if (rbThickCrust.Checked)
            {
                Price += Convert.ToSingle(rbThickCrust.Tag);
                lbChosenCrustType.Text = rbThickCrust.Text;

            }
            else
            {
                Price -= Convert.ToSingle(rbThickCrust.Tag);
            }    

                lbTotalPrice.Text = "$" + Price.ToString();
        }

        // Toppings
        private void chkExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            if (chkExtraCheese.Checked)
            {
                AddChosenToppings(chkExtraCheese);
            }
            else
            {
                RemoveChosenToppings(chkExtraCheese);
            }
                lbTotalPrice.Text = "$" + Price.ToString();

        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMushrooms.Checked)
            {
                AddChosenToppings(chkMushrooms);
            }
            else
            {
                RemoveChosenToppings(chkMushrooms);
            }

            lbTotalPrice.Text = "$" + Price.ToString();
        }

        private void chkTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            if (chkTomatoes.Checked)
            {
                AddChosenToppings(chkTomatoes);
            }
            else
            {
                RemoveChosenToppings(chkTomatoes);
            }

            lbTotalPrice.Text = "$" + Price.ToString();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            if (chkOnion.Checked)
            {
                AddChosenToppings(chkOnion);
            }
            else
            {
                RemoveChosenToppings(chkOnion);
            }

            lbTotalPrice.Text = "$" + Price.ToString();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            if (chkOlives.Checked)
            {
                AddChosenToppings(chkOlives);
            }
            else
            {
                RemoveChosenToppings(chkOlives);
            }

            lbTotalPrice.Text = "$" + Price.ToString();
        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            if (chkGreenPeppers.Checked)
            {
                AddChosenToppings(chkGreenPeppers);
            }
            else
            {
                RemoveChosenToppings(chkGreenPeppers);
            }

            lbTotalPrice.Text = "$" + Price.ToString();

        }

        // Where to eat
        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            if (rbEatIn.Checked)
                lbChosenWhereToEat.Text = rbEatIn.Tag.ToString();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTakeOut.Checked)
                lbChosenWhereToEat.Text = rbTakeOut.Tag.ToString();
        }
        
        // buttons
        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to finish setting the order?", "Confirm order",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order placed successfully.", "Success",  MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnOrderPizza.Enabled = false;
                Enabled_Disabled(gpSize, false);
                Enabled_Disabled(gpCrustType, false);
                Enabled_Disabled(gpToppings, false);
                Enabled_Disabled(gpWhereToEat, false);
            }

        }

        private void btnResetOrder_Click(object sender, EventArgs e)
        {
            btnOrderPizza.Enabled = true;
            Enabled_Disabled(gpSize, true);
            Enabled_Disabled(gpCrustType, true);
            Enabled_Disabled(gpToppings, true);
            Enabled_Disabled(gpWhereToEat, true);

            SetToDefault();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }
    }
}
