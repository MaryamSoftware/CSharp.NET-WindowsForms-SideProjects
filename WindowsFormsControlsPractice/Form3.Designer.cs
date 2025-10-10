namespace WindowsFormsApp1
{
    partial class Form3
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
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.cmsEditTreeListItem = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addItemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
            this.deleteItemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteItemToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripComboBox1 = new System.Windows.Forms.ToolStripComboBox();
            this.deleteAllItemsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dublicateItemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsCustomText = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.changeFontToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.changeForeColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changeBackColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.cmsEditTreeListItem.SuspendLayout();
            this.cmsCustomText.SuspendLayout();
            this.SuspendLayout();
            // 
            // treeView1
            // 
            this.treeView1.CheckBoxes = true;
            this.treeView1.ContextMenuStrip = this.cmsEditTreeListItem;
            this.treeView1.Location = new System.Drawing.Point(32, 118);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(428, 310);
            this.treeView1.TabIndex = 0;
            // 
            // cmsEditTreeListItem
            // 
            this.cmsEditTreeListItem.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addItemToolStripMenuItem,
            this.deleteItemToolStripMenuItem,
            this.dublicateItemToolStripMenuItem});
            this.cmsEditTreeListItem.Name = "cmsEditTreeListItem";
            this.cmsEditTreeListItem.Size = new System.Drawing.Size(152, 70);
            // 
            // addItemToolStripMenuItem
            // 
            this.addItemToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBox1});
            this.addItemToolStripMenuItem.Name = "addItemToolStripMenuItem";
            this.addItemToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.addItemToolStripMenuItem.Text = "Add Item";
            // 
            // toolStripTextBox1
            // 
            this.toolStripTextBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStripTextBox1.Name = "toolStripTextBox1";
            this.toolStripTextBox1.Size = new System.Drawing.Size(100, 23);
            this.toolStripTextBox1.DoubleClick += new System.EventHandler(this.toolStripTextBox1_DoubleClick);
            // 
            // deleteItemToolStripMenuItem
            // 
            this.deleteItemToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.deleteItemToolStripMenuItem1,
            this.deleteAllItemsToolStripMenuItem});
            this.deleteItemToolStripMenuItem.Name = "deleteItemToolStripMenuItem";
            this.deleteItemToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.deleteItemToolStripMenuItem.Text = "Delete";
            // 
            // deleteItemToolStripMenuItem1
            // 
            this.deleteItemToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripComboBox1});
            this.deleteItemToolStripMenuItem1.Name = "deleteItemToolStripMenuItem1";
            this.deleteItemToolStripMenuItem1.Size = new System.Drawing.Size(156, 22);
            this.deleteItemToolStripMenuItem1.Text = "Delete Item...";
            // 
            // toolStripComboBox1
            // 
            this.toolStripComboBox1.Name = "toolStripComboBox1";
            this.toolStripComboBox1.Size = new System.Drawing.Size(121, 23);
            // 
            // deleteAllItemsToolStripMenuItem
            // 
            this.deleteAllItemsToolStripMenuItem.Name = "deleteAllItemsToolStripMenuItem";
            this.deleteAllItemsToolStripMenuItem.Size = new System.Drawing.Size(156, 22);
            this.deleteAllItemsToolStripMenuItem.Text = "Delete All Items";
            this.deleteAllItemsToolStripMenuItem.Click += new System.EventHandler(this.deleteAllItemsToolStripMenuItem_Click);
            // 
            // dublicateItemToolStripMenuItem
            // 
            this.dublicateItemToolStripMenuItem.Name = "dublicateItemToolStripMenuItem";
            this.dublicateItemToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
            this.dublicateItemToolStripMenuItem.Text = "Duplicate Item";
            this.dublicateItemToolStripMenuItem.Click += new System.EventHandler(this.dublicateItemToolStripMenuItem_Click);
            // 
            // cmsCustomText
            // 
            this.cmsCustomText.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.changeFontToolStripMenuItem,
            this.toolStripMenuItem2,
            this.changeForeColorToolStripMenuItem,
            this.changeBackColorToolStripMenuItem});
            this.cmsCustomText.Name = "cmsCustomText";
            this.cmsCustomText.Size = new System.Drawing.Size(176, 76);
            // 
            // changeFontToolStripMenuItem
            // 
            this.changeFontToolStripMenuItem.Name = "changeFontToolStripMenuItem";
            this.changeFontToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.changeFontToolStripMenuItem.Text = "Change Font";
            this.changeFontToolStripMenuItem.Click += new System.EventHandler(this.changeFontToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(172, 6);
            // 
            // changeForeColorToolStripMenuItem
            // 
            this.changeForeColorToolStripMenuItem.Name = "changeForeColorToolStripMenuItem";
            this.changeForeColorToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.changeForeColorToolStripMenuItem.Text = "Change Fore Color";
            this.changeForeColorToolStripMenuItem.Click += new System.EventHandler(this.changeForeColorToolStripMenuItem_Click);
            // 
            // changeBackColorToolStripMenuItem
            // 
            this.changeBackColorToolStripMenuItem.Name = "changeBackColorToolStripMenuItem";
            this.changeBackColorToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.changeBackColorToolStripMenuItem.Text = "Change Back Color";
            this.changeBackColorToolStripMenuItem.Click += new System.EventHandler(this.changeBackColorToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ContextMenuStrip = this.cmsCustomText;
            this.label1.Location = new System.Drawing.Point(29, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "To Do List";
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(494, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.treeView1);
            this.Name = "Form3";
            this.Text = "Form3";
            this.cmsEditTreeListItem.ResumeLayout(false);
            this.cmsCustomText.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.ContextMenuStrip cmsEditTreeListItem;
        private System.Windows.Forms.ToolStripMenuItem addItemToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteItemToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dublicateItemToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip cmsCustomText;
        private System.Windows.Forms.ToolStripMenuItem changeFontToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changeForeColorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changeBackColorToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.FontDialog fontDialog1;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripTextBox toolStripTextBox1;
        private System.Windows.Forms.ToolStripMenuItem deleteItemToolStripMenuItem1;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBox1;
        private System.Windows.Forms.ToolStripMenuItem deleteAllItemsToolStripMenuItem;
    }
}