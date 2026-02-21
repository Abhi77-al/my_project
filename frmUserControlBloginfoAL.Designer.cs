namespace TickVibe
{
    partial class USBlog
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblBlogNameShow = new System.Windows.Forms.Label();
            this.lblCategoryNameShow = new System.Windows.Forms.Label();
            this.lblStatusBlogShow = new System.Windows.Forms.Label();
            this.lblContentShow = new System.Windows.Forms.Label();
            this.lblAuthorShow = new System.Windows.Forms.Label();
            this.lblCreatedAtShow = new System.Windows.Forms.Label();
            this.lblRatingShow = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.PBDelete = new Siticone.UI.WinForms.SiticonePictureBox();
            this.PBBlogEdit = new Siticone.UI.WinForms.SiticonePictureBox();
            this.RatingStarBlogPage = new Siticone.UI.WinForms.SiticoneRatingStar();
            this.lblImagepath = new System.Windows.Forms.Label();
            this.lbluser = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.PBDelete)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBBlogEdit)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBlogNameShow
            // 
            this.lblBlogNameShow.AutoSize = true;
            this.lblBlogNameShow.Location = new System.Drawing.Point(20, 12);
            this.lblBlogNameShow.Name = "lblBlogNameShow";
            this.lblBlogNameShow.Size = new System.Drawing.Size(75, 16);
            this.lblBlogNameShow.TabIndex = 0;
            this.lblBlogNameShow.Text = "Blog Name";
            // 
            // lblCategoryNameShow
            // 
            this.lblCategoryNameShow.AutoSize = true;
            this.lblCategoryNameShow.Location = new System.Drawing.Point(20, 66);
            this.lblCategoryNameShow.Name = "lblCategoryNameShow";
            this.lblCategoryNameShow.Size = new System.Drawing.Size(62, 16);
            this.lblCategoryNameShow.TabIndex = 1;
            this.lblCategoryNameShow.Text = "Category";
            // 
            // lblStatusBlogShow
            // 
            this.lblStatusBlogShow.AutoSize = true;
            this.lblStatusBlogShow.Location = new System.Drawing.Point(170, 65);
            this.lblStatusBlogShow.Name = "lblStatusBlogShow";
            this.lblStatusBlogShow.Size = new System.Drawing.Size(75, 16);
            this.lblStatusBlogShow.TabIndex = 2;
            this.lblStatusBlogShow.Text = "Status Blog";
            // 
            // lblContentShow
            // 
            this.lblContentShow.AutoSize = true;
            this.lblContentShow.Location = new System.Drawing.Point(17, 142);
            this.lblContentShow.Name = "lblContentShow";
            this.lblContentShow.Size = new System.Drawing.Size(52, 16);
            this.lblContentShow.TabIndex = 3;
            this.lblContentShow.Text = "Content";
            // 
            // lblAuthorShow
            // 
            this.lblAuthorShow.AutoSize = true;
            this.lblAuthorShow.Location = new System.Drawing.Point(20, 258);
            this.lblAuthorShow.Name = "lblAuthorShow";
            this.lblAuthorShow.Size = new System.Drawing.Size(45, 16);
            this.lblAuthorShow.TabIndex = 4;
            this.lblAuthorShow.Text = "Author";
            // 
            // lblCreatedAtShow
            // 
            this.lblCreatedAtShow.AutoSize = true;
            this.lblCreatedAtShow.Location = new System.Drawing.Point(85, 258);
            this.lblCreatedAtShow.Name = "lblCreatedAtShow";
            this.lblCreatedAtShow.Size = new System.Drawing.Size(67, 16);
            this.lblCreatedAtShow.TabIndex = 5;
            this.lblCreatedAtShow.Text = "CreatedAt";
            // 
            // lblRatingShow
            // 
            this.lblRatingShow.AutoSize = true;
            this.lblRatingShow.Location = new System.Drawing.Point(20, 102);
            this.lblRatingShow.Name = "lblRatingShow";
            this.lblRatingShow.Size = new System.Drawing.Size(46, 16);
            this.lblRatingShow.TabIndex = 6;
            this.lblRatingShow.Text = "Rating";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.Location = new System.Drawing.Point(3, 327);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(349, 2);
            this.panel1.TabIndex = 7;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Silver;
            this.panel2.Location = new System.Drawing.Point(352, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1, 325);
            this.panel2.TabIndex = 8;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Silver;
            this.panel3.Location = new System.Drawing.Point(0, 11);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1, 318);
            this.panel3.TabIndex = 9;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Silver;
            this.panel4.Location = new System.Drawing.Point(4, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(349, 2);
            this.panel4.TabIndex = 10;
            // 
            // PBDelete
            // 
            this.PBDelete.Image = global::TickVibe.Properties.Resources.trash;
            this.PBDelete.Location = new System.Drawing.Point(192, 290);
            this.PBDelete.Name = "PBDelete";
            this.PBDelete.ShadowDecoration.Parent = this.PBDelete;
            this.PBDelete.Size = new System.Drawing.Size(32, 34);
            this.PBDelete.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PBDelete.TabIndex = 12;
            this.PBDelete.TabStop = false;
            this.PBDelete.Click += new System.EventHandler(this.siticonePictureBox1_Click);
            // 
            // PBBlogEdit
            // 
            this.PBBlogEdit.Image = global::TickVibe.Properties.Resources.edit;
            this.PBBlogEdit.Location = new System.Drawing.Point(88, 290);
            this.PBBlogEdit.Name = "PBBlogEdit";
            this.PBBlogEdit.ShadowDecoration.Parent = this.PBBlogEdit;
            this.PBBlogEdit.Size = new System.Drawing.Size(31, 31);
            this.PBBlogEdit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PBBlogEdit.TabIndex = 11;
            this.PBBlogEdit.TabStop = false;
            this.PBBlogEdit.Click += new System.EventHandler(this.PBBlogEdit_Click);
            // 
            // RatingStarBlogPage
            // 
            this.RatingStarBlogPage.Location = new System.Drawing.Point(72, 102);
            this.RatingStarBlogPage.Name = "RatingStarBlogPage";
            this.RatingStarBlogPage.RatingColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(0)))));
            this.RatingStarBlogPage.Size = new System.Drawing.Size(107, 24);
            this.RatingStarBlogPage.TabIndex = 26;
            this.RatingStarBlogPage.ValueChanged += new System.EventHandler(this.RatingStarBlogPage_ValueChanged);
            // 
            // lblImagepath
            // 
            this.lblImagepath.AutoSize = true;
            this.lblImagepath.Location = new System.Drawing.Point(285, 235);
            this.lblImagepath.Name = "lblImagepath";
            this.lblImagepath.Size = new System.Drawing.Size(44, 16);
            this.lblImagepath.TabIndex = 27;
            this.lblImagepath.Text = "lable1";
            this.lblImagepath.Visible = false;
            // 
            // lbluser
            // 
            this.lbluser.AutoSize = true;
            this.lbluser.Location = new System.Drawing.Point(285, 201);
            this.lbluser.Name = "lbluser";
            this.lbluser.Size = new System.Drawing.Size(33, 16);
            this.lbluser.TabIndex = 28;
            this.lbluser.Text = "user";
            this.lbluser.Visible = false;
            // 
            // USBlog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lbluser);
            this.Controls.Add(this.lblImagepath);
            this.Controls.Add(this.RatingStarBlogPage);
            this.Controls.Add(this.PBDelete);
            this.Controls.Add(this.PBBlogEdit);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblRatingShow);
            this.Controls.Add(this.lblCreatedAtShow);
            this.Controls.Add(this.lblAuthorShow);
            this.Controls.Add(this.lblContentShow);
            this.Controls.Add(this.lblStatusBlogShow);
            this.Controls.Add(this.lblCategoryNameShow);
            this.Controls.Add(this.lblBlogNameShow);
            this.Name = "USBlog";
            this.Size = new System.Drawing.Size(353, 332);
            this.Load += new System.EventHandler(this.USBlog_Load);
            this.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.USBlog_MouseDoubleClick);
            this.MouseEnter += new System.EventHandler(this.USBlog_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.USBlog_MouseLeave);
            ((System.ComponentModel.ISupportInitialize)(this.PBDelete)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBBlogEdit)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBlogNameShow;
        private System.Windows.Forms.Label lblCategoryNameShow;
        private System.Windows.Forms.Label lblStatusBlogShow;
        private System.Windows.Forms.Label lblContentShow;
        private System.Windows.Forms.Label lblAuthorShow;
        private System.Windows.Forms.Label lblCreatedAtShow;
        private System.Windows.Forms.Label lblRatingShow;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private Siticone.UI.WinForms.SiticonePictureBox PBBlogEdit;
        private Siticone.UI.WinForms.SiticonePictureBox PBDelete;
        private Siticone.UI.WinForms.SiticoneRatingStar RatingStarBlogPage;
        private System.Windows.Forms.Label lblImagepath;
        private System.Windows.Forms.Label lbluser;
    }
}
