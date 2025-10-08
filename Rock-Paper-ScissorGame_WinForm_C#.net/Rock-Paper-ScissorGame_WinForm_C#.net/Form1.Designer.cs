namespace Rock_Paper_ScissorGame_WinForm_C_.net
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnDone = new System.Windows.Forms.Button();
            this.lblGameTitle = new System.Windows.Forms.Label();
            this.gbSettingGameBox = new System.Windows.Forms.GroupBox();
            this.tbEnterRound = new System.Windows.Forms.TextBox();
            this.cbComputerOption = new System.Windows.Forms.CheckBox();
            this.btnStartGame = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.tbPlayer2_SettingBox = new System.Windows.Forms.TextBox();
            this.tbPlayer1_SettingBox = new System.Windows.Forms.TextBox();
            this.lblPlayer2_SettingGameBox = new System.Windows.Forms.Label();
            this.lblPlayer1_SettingGameBox = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbGameBox = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnRightHand = new System.Windows.Forms.Button();
            this.btnLeftHand = new System.Windows.Forms.Button();
            this.lblPlayer1_GameBox = new System.Windows.Forms.Label();
            this.lblPlayer2_GameBox = new System.Windows.Forms.Label();
            this.gbStatusBox = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.tbFinalWinner = new System.Windows.Forms.TextBox();
            this.tbPlayer2WinningTimes = new System.Windows.Forms.TextBox();
            this.tbPlayer1WinningTimes = new System.Windows.Forms.TextBox();
            this.tbCurrentRound = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblPlayer2_StatusBox = new System.Windows.Forms.Label();
            this.lblPlayer1_StatusBox = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.gbSettingGameBox.SuspendLayout();
            this.gbGameBox.SuspendLayout();
            this.gbStatusBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDone
            // 
            this.btnDone.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDone.Location = new System.Drawing.Point(211, 382);
            this.btnDone.Name = "btnDone";
            this.btnDone.Size = new System.Drawing.Size(175, 60);
            this.btnDone.TabIndex = 0;
            this.btnDone.Text = "Start";
            this.btnDone.UseVisualStyleBackColor = true;
            this.btnDone.Click += new System.EventHandler(this.btnDone_Click);
            // 
            // lblGameTitle
            // 
            this.lblGameTitle.AutoSize = true;
            this.lblGameTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblGameTitle.Font = new System.Drawing.Font("MV Boli", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGameTitle.ForeColor = System.Drawing.Color.White;
            this.lblGameTitle.Location = new System.Drawing.Point(86, 70);
            this.lblGameTitle.Name = "lblGameTitle";
            this.lblGameTitle.Size = new System.Drawing.Size(422, 41);
            this.lblGameTitle.TabIndex = 3;
            this.lblGameTitle.Text = "Rock Paper Scissor Game";
            // 
            // gbSettingGameBox
            // 
            this.gbSettingGameBox.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gbSettingGameBox.Controls.Add(this.tbEnterRound);
            this.gbSettingGameBox.Controls.Add(this.cbComputerOption);
            this.gbSettingGameBox.Controls.Add(this.btnStartGame);
            this.gbSettingGameBox.Controls.Add(this.label5);
            this.gbSettingGameBox.Controls.Add(this.tbPlayer2_SettingBox);
            this.gbSettingGameBox.Controls.Add(this.tbPlayer1_SettingBox);
            this.gbSettingGameBox.Controls.Add(this.lblPlayer2_SettingGameBox);
            this.gbSettingGameBox.Controls.Add(this.lblPlayer1_SettingGameBox);
            this.gbSettingGameBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbSettingGameBox.ForeColor = System.Drawing.Color.White;
            this.gbSettingGameBox.Location = new System.Drawing.Point(12, 30);
            this.gbSettingGameBox.Name = "gbSettingGameBox";
            this.gbSettingGameBox.Size = new System.Drawing.Size(216, 482);
            this.gbSettingGameBox.TabIndex = 4;
            this.gbSettingGameBox.TabStop = false;
            // 
            // tbEnterRound
            // 
            this.tbEnterRound.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbEnterRound.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbEnterRound.Location = new System.Drawing.Point(11, 302);
            this.tbEnterRound.Name = "tbEnterRound";
            this.tbEnterRound.Size = new System.Drawing.Size(101, 36);
            this.tbEnterRound.TabIndex = 16;
            this.tbEnterRound.Text = "3";
            this.tbEnterRound.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbEnterRound.Validating += new System.ComponentModel.CancelEventHandler(this.tbEnterRound_Validating);
            // 
            // cbComputerOption
            // 
            this.cbComputerOption.AutoSize = true;
            this.cbComputerOption.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbComputerOption.ForeColor = System.Drawing.Color.Black;
            this.cbComputerOption.Location = new System.Drawing.Point(11, 209);
            this.cbComputerOption.Name = "cbComputerOption";
            this.cbComputerOption.Size = new System.Drawing.Size(124, 17);
            this.cbComputerOption.TabIndex = 14;
            this.cbComputerOption.Text = "Play with computer";
            this.cbComputerOption.UseVisualStyleBackColor = true;
            this.cbComputerOption.CheckedChanged += new System.EventHandler(this.cbComputerOption_CheckedChanged);
            // 
            // btnStartGame
            // 
            this.btnStartGame.Font = new System.Drawing.Font("Palatino Linotype", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartGame.ForeColor = System.Drawing.Color.Black;
            this.btnStartGame.Location = new System.Drawing.Point(40, 380);
            this.btnStartGame.Name = "btnStartGame";
            this.btnStartGame.Size = new System.Drawing.Size(125, 54);
            this.btnStartGame.TabIndex = 13;
            this.btnStartGame.Text = "Start Game";
            this.btnStartGame.UseVisualStyleBackColor = true;
            this.btnStartGame.Click += new System.EventHandler(this.btnStartGame_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("MV Boli", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label5.Location = new System.Drawing.Point(5, 277);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(203, 22);
            this.label5.TabIndex = 9;
            this.label5.Text = "Enter Round Number:";
            // 
            // tbPlayer2_SettingBox
            // 
            this.tbPlayer2_SettingBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbPlayer2_SettingBox.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPlayer2_SettingBox.Location = new System.Drawing.Point(11, 167);
            this.tbPlayer2_SettingBox.Name = "tbPlayer2_SettingBox";
            this.tbPlayer2_SettingBox.Size = new System.Drawing.Size(182, 36);
            this.tbPlayer2_SettingBox.TabIndex = 2;
            this.tbPlayer2_SettingBox.Text = "Player 2";
            this.tbPlayer2_SettingBox.TextChanged += new System.EventHandler(this.tbPlayer2_SettingBox_TextChanged);
            // 
            // tbPlayer1_SettingBox
            // 
            this.tbPlayer1_SettingBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbPlayer1_SettingBox.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPlayer1_SettingBox.Location = new System.Drawing.Point(11, 63);
            this.tbPlayer1_SettingBox.Name = "tbPlayer1_SettingBox";
            this.tbPlayer1_SettingBox.Size = new System.Drawing.Size(182, 36);
            this.tbPlayer1_SettingBox.TabIndex = 1;
            this.tbPlayer1_SettingBox.Text = "Player 1";
            this.tbPlayer1_SettingBox.TextChanged += new System.EventHandler(this.tbPlayer1_SettingBox_TextChanged);
            // 
            // lblPlayer2_SettingGameBox
            // 
            this.lblPlayer2_SettingGameBox.AutoSize = true;
            this.lblPlayer2_SettingGameBox.BackColor = System.Drawing.Color.Transparent;
            this.lblPlayer2_SettingGameBox.Font = new System.Drawing.Font("MV Boli", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayer2_SettingGameBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblPlayer2_SettingGameBox.Location = new System.Drawing.Point(6, 142);
            this.lblPlayer2_SettingGameBox.Name = "lblPlayer2_SettingGameBox";
            this.lblPlayer2_SettingGameBox.Size = new System.Drawing.Size(168, 22);
            this.lblPlayer2_SettingGameBox.TabIndex = 2;
            this.lblPlayer2_SettingGameBox.Text = "Left Hand Player:";
            // 
            // lblPlayer1_SettingGameBox
            // 
            this.lblPlayer1_SettingGameBox.AutoSize = true;
            this.lblPlayer1_SettingGameBox.BackColor = System.Drawing.Color.Transparent;
            this.lblPlayer1_SettingGameBox.Font = new System.Drawing.Font("MV Boli", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayer1_SettingGameBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblPlayer1_SettingGameBox.Location = new System.Drawing.Point(6, 38);
            this.lblPlayer1_SettingGameBox.Name = "lblPlayer1_SettingGameBox";
            this.lblPlayer1_SettingGameBox.Size = new System.Drawing.Size(177, 22);
            this.lblPlayer1_SettingGameBox.TabIndex = 1;
            this.lblPlayer1_SettingGameBox.Text = "Right Hand Player:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MV Boli", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(274, 253);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 46);
            this.label2.TabIndex = 5;
            this.label2.Text = "Vs";
            // 
            // gbGameBox
            // 
            this.gbGameBox.BackColor = System.Drawing.Color.Transparent;
            this.gbGameBox.Controls.Add(this.button1);
            this.gbGameBox.Controls.Add(this.btnRightHand);
            this.gbGameBox.Controls.Add(this.btnLeftHand);
            this.gbGameBox.Controls.Add(this.lblPlayer1_GameBox);
            this.gbGameBox.Controls.Add(this.lblPlayer2_GameBox);
            this.gbGameBox.Controls.Add(this.label2);
            this.gbGameBox.Controls.Add(this.btnDone);
            this.gbGameBox.Controls.Add(this.lblGameTitle);
            this.gbGameBox.Location = new System.Drawing.Point(257, 30);
            this.gbGameBox.Name = "gbGameBox";
            this.gbGameBox.Size = new System.Drawing.Size(606, 482);
            this.gbGameBox.TabIndex = 6;
            this.gbGameBox.TabStop = false;
            // 
            // button1
            // 
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(6, 453);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(90, 23);
            this.button1.TabIndex = 10;
            this.button1.Text = "How to play?";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // btnRightHand
            // 
            this.btnRightHand.BackColor = System.Drawing.Color.Transparent;
            this.btnRightHand.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRightHand.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnRightHand.FlatAppearance.BorderSize = 2;
            this.btnRightHand.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnRightHand.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnRightHand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRightHand.Font = new System.Drawing.Font("Palatino Linotype", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRightHand.Location = new System.Drawing.Point(385, 207);
            this.btnRightHand.Name = "btnRightHand";
            this.btnRightHand.Size = new System.Drawing.Size(184, 145);
            this.btnRightHand.TabIndex = 9;
            this.btnRightHand.UseVisualStyleBackColor = false;
            this.btnRightHand.Click += new System.EventHandler(this.btnRightHand_Click);
            // 
            // btnLeftHand
            // 
            this.btnLeftHand.BackColor = System.Drawing.Color.Transparent;
            this.btnLeftHand.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLeftHand.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnLeftHand.FlatAppearance.BorderSize = 2;
            this.btnLeftHand.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnLeftHand.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnLeftHand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLeftHand.Font = new System.Drawing.Font("Palatino Linotype", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLeftHand.Location = new System.Drawing.Point(37, 207);
            this.btnLeftHand.Name = "btnLeftHand";
            this.btnLeftHand.Size = new System.Drawing.Size(184, 145);
            this.btnLeftHand.TabIndex = 8;
            this.btnLeftHand.UseVisualStyleBackColor = false;
            this.btnLeftHand.Click += new System.EventHandler(this.btnLeftHand_Click);
            // 
            // lblPlayer1_GameBox
            // 
            this.lblPlayer1_GameBox.AutoSize = true;
            this.lblPlayer1_GameBox.BackColor = System.Drawing.Color.Transparent;
            this.lblPlayer1_GameBox.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayer1_GameBox.ForeColor = System.Drawing.Color.White;
            this.lblPlayer1_GameBox.Location = new System.Drawing.Point(380, 172);
            this.lblPlayer1_GameBox.Name = "lblPlayer1_GameBox";
            this.lblPlayer1_GameBox.Size = new System.Drawing.Size(80, 28);
            this.lblPlayer1_GameBox.TabIndex = 7;
            this.lblPlayer1_GameBox.Text = "Player 1";
            // 
            // lblPlayer2_GameBox
            // 
            this.lblPlayer2_GameBox.AutoSize = true;
            this.lblPlayer2_GameBox.BackColor = System.Drawing.Color.Transparent;
            this.lblPlayer2_GameBox.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayer2_GameBox.ForeColor = System.Drawing.Color.White;
            this.lblPlayer2_GameBox.Location = new System.Drawing.Point(32, 172);
            this.lblPlayer2_GameBox.Name = "lblPlayer2_GameBox";
            this.lblPlayer2_GameBox.Size = new System.Drawing.Size(80, 28);
            this.lblPlayer2_GameBox.TabIndex = 6;
            this.lblPlayer2_GameBox.Text = "Player 2";
            // 
            // gbStatusBox
            // 
            this.gbStatusBox.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gbStatusBox.Controls.Add(this.label12);
            this.gbStatusBox.Controls.Add(this.tbFinalWinner);
            this.gbStatusBox.Controls.Add(this.tbPlayer2WinningTimes);
            this.gbStatusBox.Controls.Add(this.tbPlayer1WinningTimes);
            this.gbStatusBox.Controls.Add(this.tbCurrentRound);
            this.gbStatusBox.Controls.Add(this.label7);
            this.gbStatusBox.Controls.Add(this.label8);
            this.gbStatusBox.Controls.Add(this.lblPlayer2_StatusBox);
            this.gbStatusBox.Controls.Add(this.lblPlayer1_StatusBox);
            this.gbStatusBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbStatusBox.ForeColor = System.Drawing.Color.White;
            this.gbStatusBox.Location = new System.Drawing.Point(890, 30);
            this.gbStatusBox.Name = "gbStatusBox";
            this.gbStatusBox.Size = new System.Drawing.Size(216, 482);
            this.gbStatusBox.TabIndex = 7;
            this.gbStatusBox.TabStop = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("MV Boli", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label12.Location = new System.Drawing.Point(4, 151);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(162, 25);
            this.label12.TabIndex = 15;
            this.label12.Text = "Winning Times:";
            // 
            // tbFinalWinner
            // 
            this.tbFinalWinner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbFinalWinner.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFinalWinner.Location = new System.Drawing.Point(10, 396);
            this.tbFinalWinner.Name = "tbFinalWinner";
            this.tbFinalWinner.ReadOnly = true;
            this.tbFinalWinner.Size = new System.Drawing.Size(182, 36);
            this.tbFinalWinner.TabIndex = 14;
            this.tbFinalWinner.Text = "In Progress";
            this.tbFinalWinner.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbPlayer2WinningTimes
            // 
            this.tbPlayer2WinningTimes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbPlayer2WinningTimes.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPlayer2WinningTimes.Location = new System.Drawing.Point(65, 296);
            this.tbPlayer2WinningTimes.Name = "tbPlayer2WinningTimes";
            this.tbPlayer2WinningTimes.ReadOnly = true;
            this.tbPlayer2WinningTimes.Size = new System.Drawing.Size(101, 36);
            this.tbPlayer2WinningTimes.TabIndex = 13;
            this.tbPlayer2WinningTimes.Text = "0";
            this.tbPlayer2WinningTimes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbPlayer1WinningTimes
            // 
            this.tbPlayer1WinningTimes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbPlayer1WinningTimes.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPlayer1WinningTimes.Location = new System.Drawing.Point(66, 213);
            this.tbPlayer1WinningTimes.Name = "tbPlayer1WinningTimes";
            this.tbPlayer1WinningTimes.ReadOnly = true;
            this.tbPlayer1WinningTimes.Size = new System.Drawing.Size(101, 36);
            this.tbPlayer1WinningTimes.TabIndex = 12;
            this.tbPlayer1WinningTimes.Text = "0";
            this.tbPlayer1WinningTimes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbCurrentRound
            // 
            this.tbCurrentRound.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbCurrentRound.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCurrentRound.Location = new System.Drawing.Point(65, 66);
            this.tbCurrentRound.Name = "tbCurrentRound";
            this.tbCurrentRound.ReadOnly = true;
            this.tbCurrentRound.Size = new System.Drawing.Size(101, 36);
            this.tbCurrentRound.TabIndex = 11;
            this.tbCurrentRound.Text = "0";
            this.tbCurrentRound.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("MV Boli", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label7.Location = new System.Drawing.Point(5, 368);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(144, 25);
            this.label7.TabIndex = 10;
            this.label7.Text = "Final Winner:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("MV Boli", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label8.Location = new System.Drawing.Point(6, 38);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(165, 25);
            this.label8.TabIndex = 9;
            this.label8.Text = "Current Round:";
            // 
            // lblPlayer2_StatusBox
            // 
            this.lblPlayer2_StatusBox.AutoSize = true;
            this.lblPlayer2_StatusBox.BackColor = System.Drawing.Color.Transparent;
            this.lblPlayer2_StatusBox.Font = new System.Drawing.Font("MV Boli", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayer2_StatusBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblPlayer2_StatusBox.Location = new System.Drawing.Point(6, 271);
            this.lblPlayer2_StatusBox.Name = "lblPlayer2_StatusBox";
            this.lblPlayer2_StatusBox.Size = new System.Drawing.Size(84, 22);
            this.lblPlayer2_StatusBox.TabIndex = 7;
            this.lblPlayer2_StatusBox.Text = "Player 2";
            // 
            // lblPlayer1_StatusBox
            // 
            this.lblPlayer1_StatusBox.AutoSize = true;
            this.lblPlayer1_StatusBox.BackColor = System.Drawing.Color.Transparent;
            this.lblPlayer1_StatusBox.Font = new System.Drawing.Font("MV Boli", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlayer1_StatusBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblPlayer1_StatusBox.Location = new System.Drawing.Point(6, 188);
            this.lblPlayer1_StatusBox.Name = "lblPlayer1_StatusBox";
            this.lblPlayer1_StatusBox.Size = new System.Drawing.Size(80, 22);
            this.lblPlayer1_StatusBox.TabIndex = 6;
            this.lblPlayer1_StatusBox.Text = "Player 1";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(1119, 540);
            this.Controls.Add(this.gbStatusBox);
            this.Controls.Add(this.gbGameBox);
            this.Controls.Add(this.gbSettingGameBox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbSettingGameBox.ResumeLayout(false);
            this.gbSettingGameBox.PerformLayout();
            this.gbGameBox.ResumeLayout(false);
            this.gbGameBox.PerformLayout();
            this.gbStatusBox.ResumeLayout(false);
            this.gbStatusBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDone;
        private System.Windows.Forms.Label lblGameTitle;
        private System.Windows.Forms.GroupBox gbSettingGameBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblPlayer1_SettingGameBox;
        private System.Windows.Forms.Label lblPlayer2_SettingGameBox;
        private System.Windows.Forms.TextBox tbPlayer1_SettingBox;
        private System.Windows.Forms.TextBox tbPlayer2_SettingBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox gbGameBox;
        private System.Windows.Forms.GroupBox gbStatusBox;
        private System.Windows.Forms.TextBox tbCurrentRound;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblPlayer2_StatusBox;
        private System.Windows.Forms.Label lblPlayer1_StatusBox;
        private System.Windows.Forms.Button btnStartGame;
        private System.Windows.Forms.Label lblPlayer2_GameBox;
        private System.Windows.Forms.Label lblPlayer1_GameBox;
        private System.Windows.Forms.TextBox tbPlayer1WinningTimes;
        private System.Windows.Forms.TextBox tbPlayer2WinningTimes;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox tbFinalWinner;
        private System.Windows.Forms.Button btnLeftHand;
        private System.Windows.Forms.Button btnRightHand;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox cbComputerOption;
        private System.Windows.Forms.TextBox tbEnterRound;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}

