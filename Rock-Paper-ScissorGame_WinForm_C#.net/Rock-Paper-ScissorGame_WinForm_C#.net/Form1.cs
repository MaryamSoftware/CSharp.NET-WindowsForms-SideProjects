using Rock_Paper_ScissorGame_WinForm_C_.net.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rock_Paper_ScissorGame_WinForm_C_.net
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            ResetGame();
        }

        enum enGameStatus { StartRound, Player1Turn, Player2Turn, ComputerTurn, NextRound, EndOfGame };
        enum enGameChoices { Rock, Paper, Scissor };
        enum enGameResult { Draw, Player1Won, Player2Won };

        enGameChoices Player1Choice = enGameChoices.Scissor, Player2Choice = enGameChoices.Scissor;
        enGameStatus CurrentStatus;
        bool ComputerOption = false;
        int round, CurrentRound = 0;
        int Player1WinningTimes = 0, Player2WinningTimes = 0;

        void ResetGame()
        {
            ResetButtons();
            gbGameBox.Enabled = false;
            btnStartGame.Enabled = true;
            tbEnterRound.Enabled = true;
            cbComputerOption.Enabled = true;
            round = 0;
            CurrentRound = 0;
            tbCurrentRound.Text = "0";
            Player1WinningTimes = 0;
            Player2WinningTimes = 0;
            tbPlayer1WinningTimes.Text = "0";
            this.AcceptButton = btnStartGame;
            CurrentStatus = enGameStatus.StartRound;
        }


        void GameResult(enGameResult result, string MessageBoxTitle)
        {
            if(result == enGameResult.Draw)
            {
                btnRightHand.FlatAppearance.BorderColor = Color.Yellow;
                btnLeftHand.FlatAppearance.BorderColor = Color.Yellow;

                lblPlayer1_GameBox.ForeColor = Color.Yellow;
                lblPlayer2_GameBox.ForeColor = Color.Yellow;

                MessageBox.Show("Draw, no one has won!", MessageBoxTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (result == enGameResult.Player1Won)
            {
                btnRightHand.FlatAppearance.BorderColor = Color.Lime;
                lblPlayer1_GameBox.ForeColor = Color.Lime;

                Player1WinningTimes++;
                tbPlayer1WinningTimes.Text = Player1WinningTimes.ToString();

                MessageBox.Show($"{tbPlayer1_SettingBox.Text} has won!", MessageBoxTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                btnLeftHand.FlatAppearance.BorderColor = Color.Lime;
                lblPlayer2_GameBox.ForeColor = Color.Lime;

                Player2WinningTimes++;
                tbPlayer2WinningTimes.Text = Player2WinningTimes.ToString();

                MessageBox.Show($"{tbPlayer2_SettingBox.Text} has won!", MessageBoxTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        void GameStatus()
        {
            if (CurrentStatus == enGameStatus.StartRound)
            {
                ResetButtons();
                tbCurrentRound.Text = Convert.ToString(++CurrentRound);

                CurrentStatus = enGameStatus.Player1Turn;
                GameStatus();
            }

            else if (CurrentStatus == enGameStatus.Player1Turn)
            {
                ResetButtons();
                btnRightHand.Enabled = true;

                btnRightHand.FlatAppearance.BorderColor = Color.Gold;
                lblPlayer1_GameBox.Text += " Turn!";
                lblPlayer1_GameBox.ForeColor = Color.Gold;

                btnDone.Text = "Confirm Choice";

                if (ComputerOption)
                {
                    CurrentStatus = enGameStatus.ComputerTurn;
                }
                else
                    CurrentStatus = enGameStatus.Player2Turn;
            }
            else if (CurrentStatus == enGameStatus.Player2Turn)
            {
                ResetButtons();

                btnLeftHand.Enabled = true;

                btnLeftHand.FlatAppearance.BorderColor = Color.Gold;

                lblPlayer2_GameBox.Text += " Turn!";
                lblPlayer2_GameBox.ForeColor = Color.Gold;

                btnDone.Text = "Confirm Choice";

                CurrentStatus = enGameStatus.NextRound;
            }
            else if (CurrentStatus == enGameStatus.NextRound || CurrentStatus == enGameStatus.ComputerTurn)
            {
                if (CurrentStatus == enGameStatus.ComputerTurn)
                {
                    ComputerChoice();
                    CurrentStatus = enGameStatus.NextRound;
                }

                ResetButtons();

                btnRightHand.BackgroundImage = (Image)Resources.ResourceManager.GetObject($"{Player1Choice}_RightHand");
                btnLeftHand.BackgroundImage = (Image)Resources.ResourceManager.GetObject($"{Player2Choice}_LeftHand");

                CheckWinner();


                if (round == CurrentRound)
                {
                    CurrentStatus = enGameStatus.EndOfGame;
                    FinalWinner();
                    btnDone.Text = "Another Game";

                }
                else
                {
                    btnDone.Text = "Next Round";
                    CurrentStatus = enGameStatus.StartRound;
                }
            }

        }

        void ComputerChoice()
        {
            Random rand = new Random();

            Player2Choice = (enGameChoices)rand.Next(0, 3);

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    btnLeftHand.BackgroundImage = (Image)Resources.ResourceManager.GetObject($"{(enGameChoices)j}_LeftHand");

                    if (i == 2 && j == (int)Player2Choice)
                        return;

                    btnLeftHand.Refresh(); // force UI update
                    Thread.Sleep(200);     // delay to make flipping visible
                }

            }
        }

        void CheckWinner()
        {
            if (Player1Choice == Player2Choice)
            {
                    GameResult(enGameResult.Draw, "Round Result");

            }
            else
            {
                if ((Player1Choice == enGameChoices.Rock && Player2Choice == enGameChoices.Scissor) ||
                    (Player1Choice == enGameChoices.Scissor && Player2Choice == enGameChoices.Paper) ||
                    (Player1Choice == enGameChoices.Paper && Player2Choice == enGameChoices.Rock))
                {
                    GameResult(enGameResult.Player1Won, "Round Result");
                }
                else
                {
                    GameResult(enGameResult.Player2Won, "Round Result");
                }
            }
        }

        void FinalWinner()
        {

            if(Player1WinningTimes == Player2WinningTimes)
            {
                GameResult(enGameResult.Draw, "Game Result");
            }

            else if(Player1WinningTimes > Player2WinningTimes)
            {
                tbFinalWinner.Text = tbPlayer1_SettingBox.Text;

                GameResult(enGameResult.Player1Won, "Game Result");
            }
            else
            {
                tbFinalWinner.Text = tbPlayer2_SettingBox.Text;

                GameResult(enGameResult.Player2Won, "Game Result");
            }

        }

        void ResetButtons()
        {
            btnRightHand.Enabled = true;
            btnLeftHand.Enabled = true;

            btnRightHand.BackgroundImage = null;
            btnLeftHand.BackgroundImage = null;

            btnRightHand.BackColor = Color.Transparent;
            btnRightHand.FlatAppearance.BorderColor = Color.White;

            btnLeftHand.BackColor = Color.Transparent;
            btnLeftHand.FlatAppearance.BorderColor = Color.White;

            lblPlayer1_GameBox.ForeColor = Color.White;
            lblPlayer1_GameBox.Text = tbPlayer1_SettingBox.Text;

            lblPlayer2_GameBox.ForeColor = Color.White;
            lblPlayer2_GameBox.Text = tbPlayer2_SettingBox.Text;

            btnRightHand.Text = "";
            btnLeftHand.Text = "";

            btnRightHand.Enabled = false;
            btnLeftHand.Enabled = false;
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            gbGameBox.Enabled = true;
            tbEnterRound.Enabled = false;
            cbComputerOption.Enabled = false;
            round = Convert.ToInt32(tbEnterRound.Text);
            btnStartGame.Enabled = false;
            CurrentStatus = enGameStatus.StartRound;
            this.AcceptButton = btnDone;
            GameStatus();
        }

        private void tbPlayer1_SettingBox_TextChanged(object sender, EventArgs e)
        {
            lblPlayer1_GameBox.Text = tbPlayer1_SettingBox.Text;
            lblPlayer1_StatusBox.Text = tbPlayer1_SettingBox.Text;
        }

        private void tbPlayer2_SettingBox_TextChanged(object sender, EventArgs e)
        {
            lblPlayer2_StatusBox.Text = tbPlayer2_SettingBox.Text;
            lblPlayer2_GameBox.Text = tbPlayer2_SettingBox.Text;
        }

        private void cbComputerOption_CheckedChanged(object sender, EventArgs e)
        {
            if (cbComputerOption.Checked == true)
            {
                ComputerOption = true;
                tbPlayer2_SettingBox.Text = "Computer";
                tbPlayer2_SettingBox.Enabled = false;
                lblPlayer2_GameBox.Text = tbPlayer2_SettingBox.Text;
                lblPlayer2_StatusBox.Text = tbPlayer2_SettingBox.Text;
            }
            else if (cbComputerOption.Checked == false)
            {
                ComputerOption = false;
                tbPlayer2_SettingBox.Enabled = true;
            }
        }

        private void tbEnterRound_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbEnterRound.Text))
            {
                e.Cancel = true;
                tbEnterRound.Focus();
                errorProvider1.SetError(tbEnterRound, "Please, enter the number of round!");
            }
            else if (tbEnterRound.Text.All(char.IsDigit))   // check if text contains only digits
            {
                e.Cancel = true;
                tbEnterRound.Focus();
                errorProvider1.SetError(tbEnterRound, "Numbers only!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(tbEnterRound, "");

            }
        }

        private void btnRightHand_Click(object sender, EventArgs e)
        {
            Player1Choice = (enGameChoices)((int)(++Player1Choice) % 3);
            btnRightHand.BackgroundImage = (Image)Resources.ResourceManager.GetObject($"{Player1Choice}_RightHand");
        }

        private void btnLeftHand_Click(object sender, EventArgs e)
        {
            Player2Choice = (enGameChoices)((int)(++Player2Choice) % 3);
            btnLeftHand.BackgroundImage = (Image)Resources.ResourceManager.GetObject($"{Player2Choice}_LeftHand");
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            if(CurrentStatus == enGameStatus.EndOfGame)
            {
                ResetGame();
                return;
            }

            //CurrentStatus = (enGameStatus)((int)(CurrentStatus++) % 3);   // no need for this line

            GameStatus();
        }

    }
}
