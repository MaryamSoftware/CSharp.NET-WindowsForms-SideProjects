namespace WindowsFormsApp1
{
    partial class frmTreeView_ImageList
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Python");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("C++", 3, 3);
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("Java", 2, 2);
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("Programming languages", 0, 0, new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3});
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("Visual Studio", 4, 4);
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("Development Environment", 4, 4, new System.Windows.Forms.TreeNode[] {
            treeNode5});
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("Git", 1, 1);
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("GitHub", 5, 5);
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("Tools", 1, 1, new System.Windows.Forms.TreeNode[] {
            treeNode7,
            treeNode8});
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTreeView_ImageList));
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // treeView1
            // 
            this.treeView1.CheckBoxes = true;
            this.treeView1.ImageIndex = 0;
            this.treeView1.ImageList = this.imageList1;
            this.treeView1.Location = new System.Drawing.Point(29, 12);
            this.treeView1.Name = "treeView1";
            treeNode1.Name = "Node3";
            treeNode1.Text = "Python";
            treeNode2.ImageIndex = 3;
            treeNode2.Name = "Node4";
            treeNode2.SelectedImageIndex = 3;
            treeNode2.Text = "C++";
            treeNode3.ImageIndex = 2;
            treeNode3.Name = "Node5";
            treeNode3.SelectedImageIndex = 2;
            treeNode3.Text = "Java";
            treeNode4.ImageIndex = 0;
            treeNode4.Name = "Node0";
            treeNode4.SelectedImageIndex = 0;
            treeNode4.Text = "Programming languages";
            treeNode5.ImageIndex = 4;
            treeNode5.Name = "Node6";
            treeNode5.SelectedImageIndex = 4;
            treeNode5.Text = "Visual Studio";
            treeNode6.ImageIndex = 4;
            treeNode6.Name = "Node1";
            treeNode6.SelectedImageIndex = 4;
            treeNode6.Text = "Development Environment";
            treeNode7.ImageIndex = 1;
            treeNode7.Name = "Node7";
            treeNode7.SelectedImageIndex = 1;
            treeNode7.Text = "Git";
            treeNode8.ImageIndex = 5;
            treeNode8.Name = "Node8";
            treeNode8.SelectedImageIndex = 5;
            treeNode8.Text = "GitHub";
            treeNode9.ImageIndex = 1;
            treeNode9.Name = "Node2";
            treeNode9.SelectedImageIndex = 1;
            treeNode9.Text = "Tools";
            this.treeView1.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode4,
            treeNode6,
            treeNode9});
            this.treeView1.SelectedImageIndex = 0;
            this.treeView1.Size = new System.Drawing.Size(269, 426);
            this.treeView1.TabIndex = 0;
            this.treeView1.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterCheck);
            this.treeView1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.treeView1_MouseDoubleClick);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "python.jpg");
            this.imageList1.Images.SetKeyName(1, "10 Must-Read Books to Master Git & GitHub_ Learn Version Control Like a Pro.jpg");
            this.imageList1.Images.SetKeyName(2, "java.jpg");
            this.imageList1.Images.SetKeyName(3, "cpp.jpg");
            this.imageList1.Images.SetKeyName(4, "Microsoft Visual Studio Logo PNG Vector (SVG) Free Download.jpg");
            this.imageList1.Images.SetKeyName(5, "Github.jpg");
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(472, 278);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(138, 56);
            this.button1.TabIndex = 1;
            this.button1.Text = "Add childs";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmTreeView_ImageList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.treeView1);
            this.Name = "frmTreeView_ImageList";
            this.Text = "frmTreeView_ImageList";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button button1;
    }
}