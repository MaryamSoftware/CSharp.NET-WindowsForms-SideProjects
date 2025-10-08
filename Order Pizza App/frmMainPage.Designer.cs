namespace Order_Pizza_App
{
    partial class frmMainPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainPage));
            this.btnGoToOrderList = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnGoToOrderList
            // 
            this.btnGoToOrderList.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGoToOrderList.BackColor = System.Drawing.Color.DarkGreen;
            this.btnGoToOrderList.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnGoToOrderList.FlatAppearance.BorderSize = 5;
            this.btnGoToOrderList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoToOrderList.Font = new System.Drawing.Font("MV Boli", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGoToOrderList.ForeColor = System.Drawing.Color.White;
            this.btnGoToOrderList.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnGoToOrderList.Location = new System.Drawing.Point(757, 141);
            this.btnGoToOrderList.Name = "btnGoToOrderList";
            this.btnGoToOrderList.Size = new System.Drawing.Size(248, 97);
            this.btnGoToOrderList.TabIndex = 0;
            this.btnGoToOrderList.Text = "Order now";
            this.btnGoToOrderList.UseVisualStyleBackColor = false;
            this.btnGoToOrderList.Click += new System.EventHandler(this.btnGoToOrderList_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Kristen ITC", 60F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Green;
            this.label1.Location = new System.Drawing.Point(169, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(251, 110);
            this.label1.TabIndex = 2;
            this.label1.Text = "Pizza";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Kristen ITC", 60F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(357, 161);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(238, 110);
            this.label2.TabIndex = 3;
            this.label2.Text = "Time";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // frmMainPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1243, 553);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnGoToOrderList);
            this.DoubleBuffered = true;
            this.Name = "frmMainPage";
            this.Text = "Pizza Time";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGoToOrderList;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}