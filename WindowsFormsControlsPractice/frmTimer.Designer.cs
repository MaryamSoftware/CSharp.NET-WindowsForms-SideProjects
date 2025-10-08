namespace WindowsFormsApp1
{
    partial class frmTimer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTimer));
            this.Clock = new System.Windows.Forms.Timer(this.components);
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.StopWatch = new System.Windows.Forms.Timer(this.components);
            this.gbClock = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lbClock = new System.Windows.Forms.Label();
            this.gbTimer = new System.Windows.Forms.GroupBox();
            this.cbSeconds = new System.Windows.Forms.ComboBox();
            this.cbMinutes = new System.Windows.Forms.ComboBox();
            this.Timer_PauseButton = new System.Windows.Forms.Button();
            this.Timer_StopButton = new System.Windows.Forms.Button();
            this.Timer_StartButton = new System.Windows.Forms.Button();
            this.cbHours = new System.Windows.Forms.ComboBox();
            this.lbTimer = new System.Windows.Forms.Label();
            this.gbStopWatch = new System.Windows.Forms.GroupBox();
            this.StopWatch_PauseButton = new System.Windows.Forms.Button();
            this.StopWatch_StopButton = new System.Windows.Forms.Button();
            this.StopWatch_StartButton = new System.Windows.Forms.Button();
            this.lbStopWatch = new System.Windows.Forms.Label();
            this.gbClock.SuspendLayout();
            this.gbTimer.SuspendLayout();
            this.gbStopWatch.SuspendLayout();
            this.SuspendLayout();
            // 
            // Clock
            // 
            this.Clock.Enabled = true;
            this.Clock.Interval = 1000;
            this.Clock.Tick += new System.EventHandler(this.Clock_Tick);
            // 
            // timer
            // 
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // StopWatch
            // 
            this.StopWatch.Interval = 1000;
            this.StopWatch.Tick += new System.EventHandler(this.StopWatch_Tick);
            // 
            // gbClock
            // 
            this.gbClock.BackColor = System.Drawing.Color.Transparent;
            this.gbClock.Controls.Add(this.label2);
            this.gbClock.Controls.Add(this.lbClock);
            this.gbClock.Font = new System.Drawing.Font("Lucida Calligraphy", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbClock.ForeColor = System.Drawing.Color.White;
            this.gbClock.Location = new System.Drawing.Point(28, 12);
            this.gbClock.Name = "gbClock";
            this.gbClock.Size = new System.Drawing.Size(745, 208);
            this.gbClock.TabIndex = 0;
            this.gbClock.TabStop = false;
            this.gbClock.Text = "Clock";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Consolas", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(540, 101);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(25, 28);
            this.label2.TabIndex = 1;
            this.label2.Text = "M";
            // 
            // lbClock
            // 
            this.lbClock.AutoSize = true;
            this.lbClock.Font = new System.Drawing.Font("Courier New", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbClock.Location = new System.Drawing.Point(209, 69);
            this.lbClock.Name = "lbClock";
            this.lbClock.Size = new System.Drawing.Size(334, 69);
            this.lbClock.TabIndex = 0;
            this.lbClock.Text = "00:00:00";
            // 
            // gbTimer
            // 
            this.gbTimer.BackColor = System.Drawing.Color.Transparent;
            this.gbTimer.Controls.Add(this.cbSeconds);
            this.gbTimer.Controls.Add(this.cbMinutes);
            this.gbTimer.Controls.Add(this.Timer_PauseButton);
            this.gbTimer.Controls.Add(this.Timer_StopButton);
            this.gbTimer.Controls.Add(this.Timer_StartButton);
            this.gbTimer.Controls.Add(this.cbHours);
            this.gbTimer.Controls.Add(this.lbTimer);
            this.gbTimer.Font = new System.Drawing.Font("Lucida Calligraphy", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbTimer.ForeColor = System.Drawing.Color.White;
            this.gbTimer.Location = new System.Drawing.Point(28, 226);
            this.gbTimer.Name = "gbTimer";
            this.gbTimer.Size = new System.Drawing.Size(361, 201);
            this.gbTimer.TabIndex = 3;
            this.gbTimer.TabStop = false;
            this.gbTimer.Text = "Timer";
            // 
            // cbSeconds
            // 
            this.cbSeconds.DropDownHeight = 100;
            this.cbSeconds.DropDownWidth = 50;
            this.cbSeconds.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSeconds.FormattingEnabled = true;
            this.cbSeconds.IntegralHeight = false;
            this.cbSeconds.ItemHeight = 20;
            this.cbSeconds.Location = new System.Drawing.Point(221, 95);
            this.cbSeconds.MaxDropDownItems = 3;
            this.cbSeconds.Name = "cbSeconds";
            this.cbSeconds.Size = new System.Drawing.Size(50, 28);
            this.cbSeconds.TabIndex = 11;
            this.cbSeconds.SelectedIndexChanged += new System.EventHandler(this.cbTimer_SelectedIndexChanged);
            // 
            // cbMinutes
            // 
            this.cbMinutes.DropDownHeight = 100;
            this.cbMinutes.DropDownWidth = 50;
            this.cbMinutes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMinutes.FormattingEnabled = true;
            this.cbMinutes.IntegralHeight = false;
            this.cbMinutes.ItemHeight = 20;
            this.cbMinutes.Location = new System.Drawing.Point(154, 95);
            this.cbMinutes.MaxDropDownItems = 3;
            this.cbMinutes.Name = "cbMinutes";
            this.cbMinutes.Size = new System.Drawing.Size(50, 28);
            this.cbMinutes.TabIndex = 10;
            this.cbMinutes.SelectedIndexChanged += new System.EventHandler(this.cbTimer_SelectedIndexChanged);
            // 
            // Timer_PauseButton
            // 
            this.Timer_PauseButton.BackColor = System.Drawing.Color.White;
            this.Timer_PauseButton.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.pause;
            this.Timer_PauseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Timer_PauseButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Timer_PauseButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(122)))), ((int)(((byte)(247)))));
            this.Timer_PauseButton.FlatAppearance.BorderSize = 6;
            this.Timer_PauseButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.Timer_PauseButton.Location = new System.Drawing.Point(221, 149);
            this.Timer_PauseButton.Name = "Timer_PauseButton";
            this.Timer_PauseButton.Size = new System.Drawing.Size(40, 34);
            this.Timer_PauseButton.TabIndex = 9;
            this.Timer_PauseButton.UseVisualStyleBackColor = false;
            this.Timer_PauseButton.Click += new System.EventHandler(this.Timer_PauseButton_Click);
            // 
            // Timer_StopButton
            // 
            this.Timer_StopButton.BackColor = System.Drawing.Color.White;
            this.Timer_StopButton.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.stop_button;
            this.Timer_StopButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Timer_StopButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Timer_StopButton.FlatAppearance.BorderSize = 0;
            this.Timer_StopButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.Timer_StopButton.Location = new System.Drawing.Point(97, 149);
            this.Timer_StopButton.Name = "Timer_StopButton";
            this.Timer_StopButton.Size = new System.Drawing.Size(40, 34);
            this.Timer_StopButton.TabIndex = 8;
            this.Timer_StopButton.UseVisualStyleBackColor = false;
            this.Timer_StopButton.Click += new System.EventHandler(this.Timer_StopButton_Click);
            // 
            // Timer_StartButton
            // 
            this.Timer_StartButton.BackColor = System.Drawing.Color.White;
            this.Timer_StartButton.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.play;
            this.Timer_StartButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Timer_StartButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Timer_StartButton.FlatAppearance.BorderSize = 0;
            this.Timer_StartButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.Timer_StartButton.Location = new System.Drawing.Point(159, 149);
            this.Timer_StartButton.Name = "Timer_StartButton";
            this.Timer_StartButton.Size = new System.Drawing.Size(40, 34);
            this.Timer_StartButton.TabIndex = 7;
            this.Timer_StartButton.UseVisualStyleBackColor = false;
            this.Timer_StartButton.Click += new System.EventHandler(this.Timer_StartButton_Click);
            // 
            // cbHours
            // 
            this.cbHours.DropDownHeight = 100;
            this.cbHours.DropDownWidth = 50;
            this.cbHours.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbHours.FormattingEnabled = true;
            this.cbHours.IntegralHeight = false;
            this.cbHours.ItemHeight = 20;
            this.cbHours.Location = new System.Drawing.Point(87, 95);
            this.cbHours.MaxDropDownItems = 3;
            this.cbHours.Name = "cbHours";
            this.cbHours.Size = new System.Drawing.Size(50, 28);
            this.cbHours.TabIndex = 3;
            this.cbHours.SelectedIndexChanged += new System.EventHandler(this.cbTimer_SelectedIndexChanged);
            // 
            // lbTimer
            // 
            this.lbTimer.AutoSize = true;
            this.lbTimer.Font = new System.Drawing.Font("Courier New", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTimer.Location = new System.Drawing.Point(78, 32);
            this.lbTimer.Name = "lbTimer";
            this.lbTimer.Size = new System.Drawing.Size(210, 42);
            this.lbTimer.TabIndex = 2;
            this.lbTimer.Text = "00:00:00";
            // 
            // gbStopWatch
            // 
            this.gbStopWatch.BackColor = System.Drawing.Color.Transparent;
            this.gbStopWatch.Controls.Add(this.StopWatch_PauseButton);
            this.gbStopWatch.Controls.Add(this.StopWatch_StopButton);
            this.gbStopWatch.Controls.Add(this.StopWatch_StartButton);
            this.gbStopWatch.Controls.Add(this.lbStopWatch);
            this.gbStopWatch.Font = new System.Drawing.Font("Lucida Calligraphy", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbStopWatch.ForeColor = System.Drawing.Color.White;
            this.gbStopWatch.Location = new System.Drawing.Point(412, 226);
            this.gbStopWatch.Name = "gbStopWatch";
            this.gbStopWatch.Size = new System.Drawing.Size(361, 201);
            this.gbStopWatch.TabIndex = 4;
            this.gbStopWatch.TabStop = false;
            this.gbStopWatch.Text = "StopWatch";
            // 
            // StopWatch_PauseButton
            // 
            this.StopWatch_PauseButton.BackColor = System.Drawing.Color.White;
            this.StopWatch_PauseButton.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.pause;
            this.StopWatch_PauseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.StopWatch_PauseButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StopWatch_PauseButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(122)))), ((int)(((byte)(247)))));
            this.StopWatch_PauseButton.FlatAppearance.BorderSize = 6;
            this.StopWatch_PauseButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.StopWatch_PauseButton.Location = new System.Drawing.Point(222, 118);
            this.StopWatch_PauseButton.Name = "StopWatch_PauseButton";
            this.StopWatch_PauseButton.Size = new System.Drawing.Size(51, 44);
            this.StopWatch_PauseButton.TabIndex = 6;
            this.StopWatch_PauseButton.UseVisualStyleBackColor = false;
            this.StopWatch_PauseButton.Click += new System.EventHandler(this.StopWatch_PauseButton_Click);
            // 
            // StopWatch_StopButton
            // 
            this.StopWatch_StopButton.BackColor = System.Drawing.Color.White;
            this.StopWatch_StopButton.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.stop_button;
            this.StopWatch_StopButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.StopWatch_StopButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StopWatch_StopButton.FlatAppearance.BorderSize = 6;
            this.StopWatch_StopButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.StopWatch_StopButton.Location = new System.Drawing.Point(98, 118);
            this.StopWatch_StopButton.Name = "StopWatch_StopButton";
            this.StopWatch_StopButton.Size = new System.Drawing.Size(51, 44);
            this.StopWatch_StopButton.TabIndex = 5;
            this.StopWatch_StopButton.UseVisualStyleBackColor = false;
            this.StopWatch_StopButton.Click += new System.EventHandler(this.StopWatch_StopButton_Click);
            // 
            // StopWatch_StartButton
            // 
            this.StopWatch_StartButton.BackColor = System.Drawing.Color.White;
            this.StopWatch_StartButton.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.play;
            this.StopWatch_StartButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.StopWatch_StartButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.StopWatch_StartButton.FlatAppearance.BorderSize = 6;
            this.StopWatch_StartButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.StopWatch_StartButton.Location = new System.Drawing.Point(160, 118);
            this.StopWatch_StartButton.Name = "StopWatch_StartButton";
            this.StopWatch_StartButton.Size = new System.Drawing.Size(51, 44);
            this.StopWatch_StartButton.TabIndex = 4;
            this.StopWatch_StartButton.UseVisualStyleBackColor = false;
            this.StopWatch_StartButton.Click += new System.EventHandler(this.StopWatch_StartButton_Click);
            // 
            // lbStopWatch
            // 
            this.lbStopWatch.AutoSize = true;
            this.lbStopWatch.Font = new System.Drawing.Font("Courier New", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStopWatch.Location = new System.Drawing.Point(60, 52);
            this.lbStopWatch.Name = "lbStopWatch";
            this.lbStopWatch.Size = new System.Drawing.Size(254, 50);
            this.lbStopWatch.TabIndex = 3;
            this.lbStopWatch.Text = "00:00:00";
            // 
            // frmTimer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(28)))), ((int)(((byte)(32)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbStopWatch);
            this.Controls.Add(this.gbTimer);
            this.Controls.Add(this.gbClock);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmTimer";
            this.Text = "Clock";
            this.Load += new System.EventHandler(this.frmTimer_Load);
            this.gbClock.ResumeLayout(false);
            this.gbClock.PerformLayout();
            this.gbTimer.ResumeLayout(false);
            this.gbTimer.PerformLayout();
            this.gbStopWatch.ResumeLayout(false);
            this.gbStopWatch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer Clock;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.Timer StopWatch;
        private System.Windows.Forms.GroupBox gbClock;
        private System.Windows.Forms.GroupBox gbTimer;
        private System.Windows.Forms.GroupBox gbStopWatch;
        private System.Windows.Forms.Label lbClock;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbTimer;
        private System.Windows.Forms.Label lbStopWatch;
        private System.Windows.Forms.Button StopWatch_StartButton;
        private System.Windows.Forms.Button StopWatch_PauseButton;
        private System.Windows.Forms.Button StopWatch_StopButton;
        private System.Windows.Forms.Button Timer_PauseButton;
        private System.Windows.Forms.Button Timer_StopButton;
        private System.Windows.Forms.Button Timer_StartButton;
        private System.Windows.Forms.ComboBox cbHours;
        private System.Windows.Forms.ComboBox cbSeconds;
        private System.Windows.Forms.ComboBox cbMinutes;
    }
}