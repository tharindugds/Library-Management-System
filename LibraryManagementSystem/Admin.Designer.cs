namespace LibraryManagementSystem
{
    partial class Admin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.booksToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripAddNewBook = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripUpdateBooks = new System.Windows.Forms.ToolStripMenuItem();
            this.studentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripAddNewMember = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripUpdateMemberInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.tooStripIssueBook = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripBookReturn = new System.Windows.Forms.ToolStripMenuItem();
            this.completeBookDetailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.Font = new System.Drawing.Font("Yu Gothic UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.booksToolStripMenuItem,
            this.studentToolStripMenuItem,
            this.tooStripIssueBook,
            this.toolStripBookReturn,
            this.completeBookDetailToolStripMenuItem,
            this.logOutToolStripMenuItem});
            this.menuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow;
            this.menuStrip1.Location = new System.Drawing.Point(9, 92);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(279, 476);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // booksToolStripMenuItem
            // 
            this.booksToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(103)))), ((int)(((byte)(178)))));
            this.booksToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripAddNewBook,
            this.toolStripUpdateBooks});
            this.booksToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.booksToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("booksToolStripMenuItem.Image")));
            this.booksToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.booksToolStripMenuItem.Margin = new System.Windows.Forms.Padding(20, 0, 0, 10);
            this.booksToolStripMenuItem.Name = "booksToolStripMenuItem";
            this.booksToolStripMenuItem.Size = new System.Drawing.Size(253, 54);
            this.booksToolStripMenuItem.Text = "Books";
            // 
            // toolStripAddNewBook
            // 
            this.toolStripAddNewBook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(103)))), ((int)(((byte)(178)))));
            this.toolStripAddNewBook.ForeColor = System.Drawing.Color.White;
            this.toolStripAddNewBook.Image = ((System.Drawing.Image)(resources.GetObject("toolStripAddNewBook.Image")));
            this.toolStripAddNewBook.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripAddNewBook.Name = "toolStripAddNewBook";
            this.toolStripAddNewBook.Size = new System.Drawing.Size(224, 56);
            this.toolStripAddNewBook.Text = "Add New Book";
            this.toolStripAddNewBook.Click += new System.EventHandler(this.toolStripAddNewBook_Click);
            // 
            // toolStripUpdateBooks
            // 
            this.toolStripUpdateBooks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(103)))), ((int)(((byte)(178)))));
            this.toolStripUpdateBooks.ForeColor = System.Drawing.Color.White;
            this.toolStripUpdateBooks.Image = ((System.Drawing.Image)(resources.GetObject("toolStripUpdateBooks.Image")));
            this.toolStripUpdateBooks.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripUpdateBooks.Name = "toolStripUpdateBooks";
            this.toolStripUpdateBooks.Size = new System.Drawing.Size(224, 56);
            this.toolStripUpdateBooks.Text = "Update Book";
            this.toolStripUpdateBooks.Click += new System.EventHandler(this.toolStripUpdateBooks_Click);
            // 
            // studentToolStripMenuItem
            // 
            this.studentToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(103)))), ((int)(((byte)(178)))));
            this.studentToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripAddNewMember,
            this.toolStripUpdateMemberInfo});
            this.studentToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.studentToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("studentToolStripMenuItem.Image")));
            this.studentToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.studentToolStripMenuItem.Margin = new System.Windows.Forms.Padding(20, 0, 0, 10);
            this.studentToolStripMenuItem.Name = "studentToolStripMenuItem";
            this.studentToolStripMenuItem.Size = new System.Drawing.Size(253, 54);
            this.studentToolStripMenuItem.Text = "Member";
            // 
            // toolStripAddNewMember
            // 
            this.toolStripAddNewMember.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(103)))), ((int)(((byte)(178)))));
            this.toolStripAddNewMember.ForeColor = System.Drawing.Color.White;
            this.toolStripAddNewMember.Image = ((System.Drawing.Image)(resources.GetObject("toolStripAddNewMember.Image")));
            this.toolStripAddNewMember.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripAddNewMember.Name = "toolStripAddNewMember";
            this.toolStripAddNewMember.Size = new System.Drawing.Size(265, 56);
            this.toolStripAddNewMember.Text = "Add New Member";
            this.toolStripAddNewMember.Click += new System.EventHandler(this.toolStripAddNewMember_Click);
            // 
            // toolStripUpdateMemberInfo
            // 
            this.toolStripUpdateMemberInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(103)))), ((int)(((byte)(178)))));
            this.toolStripUpdateMemberInfo.ForeColor = System.Drawing.Color.White;
            this.toolStripUpdateMemberInfo.Image = ((System.Drawing.Image)(resources.GetObject("toolStripUpdateMemberInfo.Image")));
            this.toolStripUpdateMemberInfo.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripUpdateMemberInfo.Name = "toolStripUpdateMemberInfo";
            this.toolStripUpdateMemberInfo.Size = new System.Drawing.Size(265, 56);
            this.toolStripUpdateMemberInfo.Text = "Update Member Info";
            this.toolStripUpdateMemberInfo.Click += new System.EventHandler(this.toolStripUpdateMemberInfo_Click);
            // 
            // tooStripIssueBook
            // 
            this.tooStripIssueBook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(103)))), ((int)(((byte)(178)))));
            this.tooStripIssueBook.ForeColor = System.Drawing.Color.White;
            this.tooStripIssueBook.Image = ((System.Drawing.Image)(resources.GetObject("tooStripIssueBook.Image")));
            this.tooStripIssueBook.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tooStripIssueBook.Margin = new System.Windows.Forms.Padding(20, 0, 0, 10);
            this.tooStripIssueBook.Name = "tooStripIssueBook";
            this.tooStripIssueBook.Size = new System.Drawing.Size(253, 54);
            this.tooStripIssueBook.Text = "Issue Books";
            this.tooStripIssueBook.Click += new System.EventHandler(this.tooStripIssueBook_Click);
            // 
            // toolStripBookReturn
            // 
            this.toolStripBookReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(103)))), ((int)(((byte)(178)))));
            this.toolStripBookReturn.ForeColor = System.Drawing.Color.White;
            this.toolStripBookReturn.Image = ((System.Drawing.Image)(resources.GetObject("toolStripBookReturn.Image")));
            this.toolStripBookReturn.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripBookReturn.Margin = new System.Windows.Forms.Padding(20, 0, 0, 10);
            this.toolStripBookReturn.Name = "toolStripBookReturn";
            this.toolStripBookReturn.Size = new System.Drawing.Size(253, 54);
            this.toolStripBookReturn.Text = "Return Books";
            this.toolStripBookReturn.Click += new System.EventHandler(this.toolStripBookReturn_Click);
            // 
            // completeBookDetailToolStripMenuItem
            // 
            this.completeBookDetailToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(103)))), ((int)(((byte)(178)))));
            this.completeBookDetailToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.completeBookDetailToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("completeBookDetailToolStripMenuItem.Image")));
            this.completeBookDetailToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.completeBookDetailToolStripMenuItem.Margin = new System.Windows.Forms.Padding(20, 0, 0, 10);
            this.completeBookDetailToolStripMenuItem.Name = "completeBookDetailToolStripMenuItem";
            this.completeBookDetailToolStripMenuItem.Size = new System.Drawing.Size(253, 54);
            this.completeBookDetailToolStripMenuItem.Text = "Book Detail";
            this.completeBookDetailToolStripMenuItem.Click += new System.EventHandler(this.completeBookDetailToolStripMenuItem_Click);
            // 
            // logOutToolStripMenuItem
            // 
            this.logOutToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(103)))), ((int)(((byte)(178)))));
            this.logOutToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.logOutToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("logOutToolStripMenuItem.Image")));
            this.logOutToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.logOutToolStripMenuItem.Margin = new System.Windows.Forms.Padding(20, 0, 0, 10);
            this.logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            this.logOutToolStripMenuItem.Size = new System.Drawing.Size(253, 54);
            this.logOutToolStripMenuItem.Text = "Log Out";
            this.logOutToolStripMenuItem.Click += new System.EventHandler(this.logOutToolStripMenuItem_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(911, 71);
            this.panel1.TabIndex = 23;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 16.2F);
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(336, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(296, 32);
            this.label2.TabIndex = 0;
            this.label2.Text = "Admin Control Panel";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(316, 125);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(550, 422);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 25;
            this.pictureBox2.TabStop = false;
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(912, 587);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Admin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem booksToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripAddNewBook;
        private System.Windows.Forms.ToolStripMenuItem toolStripUpdateBooks;
        private System.Windows.Forms.ToolStripMenuItem tooStripIssueBook;
        private System.Windows.Forms.ToolStripMenuItem toolStripBookReturn;
        private System.Windows.Forms.ToolStripMenuItem completeBookDetailToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logOutToolStripMenuItem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStripMenuItem studentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripAddNewMember;
        private System.Windows.Forms.ToolStripMenuItem toolStripUpdateMemberInfo;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}