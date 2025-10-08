using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tic_Tac_Toe_Game
{
    public partial class frmGame : Form
    {

        //bool DarkMode = false;

        private string Player1;
        private string Player2;

        private int Player1Choices = 0, Player2Choices = 0, PlayCount = 0;
        
        enum Choices { Button1 = 1, Button2 = 2, Button3 = 4, Button4 = 8,
            Button5 = 16, Button6 = 32, Button7 = 64, Button8 = 128, Button9 = 256 };

        int[] arrWinner = { 7, 56, 448, 73, 146, 292, 273, 84 };

        int[] arrWinner2 =
        {
            // Rows
            (int)Choices.Button1 + (int)Choices.Button2 + (int)Choices.Button3, // 7
            (int)Choices.Button4 + (int)Choices.Button5 + (int)Choices.Button6, // 56
            (int)Choices.Button7 + (int)Choices.Button8 + (int)Choices.Button9, // 448
            
            // Colomns
            (int)Choices.Button1 + (int)Choices.Button4 + (int)Choices.Button7, // 73
            (int)Choices.Button2 + (int)Choices.Button5 + (int)Choices.Button8, // 146
            (int)Choices.Button3 + (int)Choices.Button6 + (int)Choices.Button9, // 292

            // Diagonal
            (int)Choices.Button1 + (int)Choices.Button5 + (int)Choices.Button9, // 273
            (int)Choices.Button3 + (int)Choices.Button5 + (int)Choices.Button7, // 84
        };

        public void SetPlayer1(string player1) { Player1 = player1; }

        public void SetPlayer2(string player2) { Player2 = player2; }


        public frmGame(string player1, string player2)
        {
            InitializeComponent();
            Player1 = player1;
            Player2 = player2;
        }

        private void frmGame_Load(object sender, EventArgs e)
        {
            lblTurn.Text = Player1;
        }

        int Choice(Control control)
        {
            if (control.Text == "X" || control.Text == "O")
            {
                MessageBox.Show("Wrong Choice", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }

            int tag = Convert.ToInt32(control.Tag);

            if (lblTurn.Text == Player1)
            {
                control.Text = "X";
                Player1Choices += tag;
                lblTurn.Text = Player2;
            }
            else
            {
                control.Text = "O";
                Player2Choices += tag;
                lblTurn.Text = Player1;
            }

            PlayCount++;

            return PlayCount >= 9? 1 : 0;
        }

        void WinnerAlert(int winner)
        {
            foreach (Control control in groupBox1.Controls)
            {
                int tag = Convert.ToInt32(control.Tag);

                if ((winner & tag) == tag)
                {
                    control.BackColor = Color.Green;
                }
            }
        }

        void DrawAlert()
        {
            foreach(Control control in groupBox1.Controls)
            {
                control.BackColor = Color.Red;
            }
        }

        void Winner(int Flag)
        {
            if (Flag == -1)
                return;

            else if (Flag == 1)
            {
                lblTurn.Text = "Game Over";
                lblWinner.Text = "Draw";
                groupBox1.Enabled = false;
                DrawAlert();
                Console.Write("\a");
                return;
            }

            short i = 0;
            while(arrWinner.Length != i)
            {
                
                if((arrWinner[i] & Player1Choices) == arrWinner[i]) 
                {
                    lblTurn.Text = "Game Over";
                    lblWinner.Text = Player1;
                    groupBox1.Enabled = false;
                    Console.Write("\a");
                    WinnerAlert(arrWinner[i]);
                }
                else if((arrWinner[i] & Player2Choices) == arrWinner[i])
                {
                    lblTurn.Text = "Game Over";
                    lblWinner.Text = Player2;
                    groupBox1.Enabled = false;
                    Console.Write("\a");
                    WinnerAlert(arrWinner[i]);
                }
                i++;
            }
        }

        private void button_Click(object sender, EventArgs e)
        {
            Winner(Choice(sender as Control));
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            groupBox1.Enabled = true;

            Player1Choices = 0; Player2Choices = 0; PlayCount = 0;

            lblTurn.Text = Player1;
            lblWinner.Text = "In Progress";

            foreach (Control control in groupBox1.Controls)
            {
                control.Text = "?";
                control.BackColor = Color.Transparent;
            }
        }

        private void frmGame_MouseMove(object sender, MouseEventArgs e)
        {
            //this.Text = e.Location.ToString();
        }


        void PaintBoard(PaintEventArgs e)
        {
            //Color Black = Color.FromArgb(255, 0, 0, 0);

            if (groupBox1.Created == true)
            {
                Pen pen = new Pen(Color.WhiteSmoke, 2);

                pen.StartCap = System.Drawing.Drawing2D.LineCap.Flat;
                pen.EndCap = System.Drawing.Drawing2D.LineCap.Flat;

                // draw vertical lines
                e.Graphics.DrawLine(pen, 505, 62, 505, 370);  // left
                e.Graphics.DrawLine(pen, 615, 62, 615, 370);  // right

                // draw horizontal lines
                e.Graphics.DrawLine(pen, 400, 160, 717, 160);  // up
                e.Graphics.DrawLine(pen, 400, 270, 717, 270);  // down
            }

        }

        private void frmGame_Paint(object sender, PaintEventArgs e)
        {
            PaintBoard(e);
        }

        private void groupBox1_Paint(object sender, PaintEventArgs e)
        {
            PaintBoard(e);
        }

    }
}
