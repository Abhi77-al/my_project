namespace TicketingTool
{
    partial class frmBlogPageAL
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
            this.lblAttachments = new System.Windows.Forms.Label();
            this.lblSubmitYourRating = new System.Windows.Forms.Label();
            this.lblComment = new System.Windows.Forms.Label();
            this.lblYourRating = new System.Windows.Forms.Label();
            this.btnSubmitRating = new System.Windows.Forms.Button();
            this.txtComment = new Siticone.UI.WinForms.SiticoneTextBox();
            this.siticonePanel1 = new Siticone.UI.WinForms.SiticonePanel();
            this.lblAttachinfo = new System.Windows.Forms.Label();
            this.RatingStarShowAll = new Siticone.UI.WinForms.SiticoneRatingStar();
            this.RatingStareUpdate = new Siticone.UI.WinForms.SiticoneRatingStar();
            this.lblContent = new System.Windows.Forms.Label();
            this.lblCreatedAt = new System.Windows.Forms.Label();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.lblRating = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblBlog = new System.Windows.Forms.Label();
            this.lblUsercode = new System.Windows.Forms.Label();
            this.siticonePanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblAttachments
            // 
            this.lblAttachments.AutoSize = true;
            this.lblAttachments.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAttachments.Location = new System.Drawing.Point(15, 316);
            this.lblAttachments.Name = "lblAttachments";
            this.lblAttachments.Size = new System.Drawing.Size(121, 25);
            this.lblAttachments.TabIndex = 1;
            this.lblAttachments.Text = "Attachments";
            // 
            // lblSubmitYourRating
            // 
            this.lblSubmitYourRating.AutoSize = true;
            this.lblSubmitYourRating.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubmitYourRating.Location = new System.Drawing.Point(16, 373);
            this.lblSubmitYourRating.Name = "lblSubmitYourRating";
            this.lblSubmitYourRating.Size = new System.Drawing.Size(153, 20);
            this.lblSubmitYourRating.TabIndex = 2;
            this.lblSubmitYourRating.Text = "Submit Your Rating";
            // 
            // lblComment
            // 
            this.lblComment.AutoSize = true;
            this.lblComment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComment.Location = new System.Drawing.Point(17, 449);
            this.lblComment.Name = "lblComment";
            this.lblComment.Size = new System.Drawing.Size(147, 18);
            this.lblComment.TabIndex = 3;
            this.lblComment.Text = "Comment ( Optional)";
            this.lblComment.Click += new System.EventHandler(this.lblComment_Click);
            // 
            // lblYourRating
            // 
            this.lblYourRating.AutoSize = true;
            this.lblYourRating.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYourRating.Location = new System.Drawing.Point(17, 400);
            this.lblYourRating.Name = "lblYourRating";
            this.lblYourRating.Size = new System.Drawing.Size(85, 18);
            this.lblYourRating.TabIndex = 4;
            this.lblYourRating.Text = "Your Rating";
            this.lblYourRating.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnSubmitRating
            // 
            this.btnSubmitRating.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnSubmitRating.Location = new System.Drawing.Point(772, 522);
            this.btnSubmitRating.Name = "btnSubmitRating";
            this.btnSubmitRating.Size = new System.Drawing.Size(137, 45);
            this.btnSubmitRating.TabIndex = 6;
            this.btnSubmitRating.Text = "Submit Rating";
            this.btnSubmitRating.UseVisualStyleBackColor = false;
            this.btnSubmitRating.Click += new System.EventHandler(this.btnSubmitRating_Click);
            // 
            // txtComment
            // 
            this.txtComment.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtComment.DefaultText = "";
            this.txtComment.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtComment.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtComment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtComment.DisabledState.Parent = this.txtComment;
            this.txtComment.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtComment.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtComment.FocusedState.Parent = this.txtComment;
            this.txtComment.HoveredState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtComment.HoveredState.Parent = this.txtComment;
            this.txtComment.Location = new System.Drawing.Point(20, 471);
            this.txtComment.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtComment.Name = "txtComment";
            this.txtComment.PasswordChar = '\0';
            this.txtComment.PlaceholderText = "";
            this.txtComment.SelectedText = "";
            this.txtComment.ShadowDecoration.Parent = this.txtComment;
            this.txtComment.Size = new System.Drawing.Size(889, 44);
            this.txtComment.TabIndex = 7;
            // 
            // siticonePanel1
            // 
            this.siticonePanel1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.siticonePanel1.Controls.Add(this.lblUsercode);
            this.siticonePanel1.Controls.Add(this.lblBlog);
            this.siticonePanel1.Controls.Add(this.lblAttachinfo);
            this.siticonePanel1.Controls.Add(this.RatingStarShowAll);
            this.siticonePanel1.Controls.Add(this.RatingStareUpdate);
            this.siticonePanel1.Controls.Add(this.lblContent);
            this.siticonePanel1.Controls.Add(this.lblCreatedAt);
            this.siticonePanel1.Controls.Add(this.lblAuthor);
            this.siticonePanel1.Controls.Add(this.lblRating);
            this.siticonePanel1.Controls.Add(this.lblStatus);
            this.siticonePanel1.Controls.Add(this.lblCategory);
            this.siticonePanel1.Controls.Add(this.lblTitle);
            this.siticonePanel1.Controls.Add(this.lblSubmitYourRating);
            this.siticonePanel1.Controls.Add(this.txtComment);
            this.siticonePanel1.Controls.Add(this.lblAttachments);
            this.siticonePanel1.Controls.Add(this.btnSubmitRating);
            this.siticonePanel1.Controls.Add(this.lblYourRating);
            this.siticonePanel1.Controls.Add(this.lblComment);
            this.siticonePanel1.Location = new System.Drawing.Point(229, 122);
            this.siticonePanel1.Name = "siticonePanel1";
            this.siticonePanel1.ShadowDecoration.Parent = this.siticonePanel1;
            this.siticonePanel1.Size = new System.Drawing.Size(923, 570);
            this.siticonePanel1.TabIndex = 8;
            this.siticonePanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.siticonePanel1_Paint);
            // 
            // lblAttachinfo
            // 
            this.lblAttachinfo.AutoSize = true;
            this.lblAttachinfo.Location = new System.Drawing.Point(166, 348);
            this.lblAttachinfo.Name = "lblAttachinfo";
            this.lblAttachinfo.Size = new System.Drawing.Size(44, 16);
            this.lblAttachinfo.TabIndex = 27;
            this.lblAttachinfo.Text = "Attach";
            // 
            // RatingStarShowAll
            // 
            this.RatingStarShowAll.Location = new System.Drawing.Point(123, 126);
            this.RatingStarShowAll.Name = "RatingStarShowAll";
            this.RatingStarShowAll.RatingColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(0)))));
            this.RatingStarShowAll.Size = new System.Drawing.Size(110, 25);
            this.RatingStarShowAll.TabIndex = 26;
            this.RatingStarShowAll.ValueChanged += new System.EventHandler(this.RatingStarShowAll_ValueChanged);
            // 
            // RatingStareUpdate
            // 
            this.RatingStareUpdate.Location = new System.Drawing.Point(20, 421);
            this.RatingStareUpdate.Name = "RatingStareUpdate";
            this.RatingStareUpdate.RatingColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(0)))));
            this.RatingStareUpdate.Size = new System.Drawing.Size(110, 25);
            this.RatingStareUpdate.TabIndex = 25;
            this.RatingStareUpdate.ValueChanged += new System.EventHandler(this.siticoneRatingStar1_ValueChanged);
            // 
            // lblContent
            // 
            this.lblContent.AutoSize = true;
            this.lblContent.Location = new System.Drawing.Point(17, 182);
            this.lblContent.Name = "lblContent";
            this.lblContent.Size = new System.Drawing.Size(52, 16);
            this.lblContent.TabIndex = 24;
            this.lblContent.Text = "Content";
            // 
            // lblCreatedAt
            // 
            this.lblCreatedAt.AutoSize = true;
            this.lblCreatedAt.Location = new System.Drawing.Point(71, 257);
            this.lblCreatedAt.Name = "lblCreatedAt";
            this.lblCreatedAt.Size = new System.Drawing.Size(67, 16);
            this.lblCreatedAt.TabIndex = 23;
            this.lblCreatedAt.Text = "CreatedAt";
            // 
            // lblAuthor
            // 
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Location = new System.Drawing.Point(17, 257);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(48, 16);
            this.lblAuthor.TabIndex = 22;
            this.lblAuthor.Text = " Author";
            // 
            // lblRating
            // 
            this.lblRating.AutoSize = true;
            this.lblRating.Location = new System.Drawing.Point(17, 126);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(86, 16);
            this.lblRating.TabIndex = 21;
            this.lblRating.Text = "  Total Rating";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(104, 82);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(44, 16);
            this.lblStatus.TabIndex = 20;
            this.lblStatus.Text = "Status";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(17, 82);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(62, 16);
            this.lblCategory.TabIndex = 19;
            this.lblCategory.Text = "Category";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(28, 43);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(33, 16);
            this.lblTitle.TabIndex = 18;
            this.lblTitle.Text = "Title";
            // 
            // lblBlog
            // 
            this.lblBlog.AutoSize = true;
            this.lblBlog.Location = new System.Drawing.Point(439, 277);
            this.lblBlog.Name = "lblBlog";
            this.lblBlog.Size = new System.Drawing.Size(14, 16);
            this.lblBlog.TabIndex = 28;
            this.lblBlog.Text = "_";
            this.lblBlog.Visible = false;
            // 
            // lblUsercode
            // 
            this.lblUsercode.AutoSize = true;
            this.lblUsercode.Location = new System.Drawing.Point(564, 191);
            this.lblUsercode.Name = "lblUsercode";
            this.lblUsercode.Size = new System.Drawing.Size(14, 16);
            this.lblUsercode.TabIndex = 29;
            this.lblUsercode.Text = "_";
            this.lblUsercode.Visible = false;
            // 
            // frmBlogPageAL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1151, 691);
            this.Controls.Add(this.siticonePanel1);
            this.Name = "frmBlogPageAL";
            this.Text = "BlogPage";
            this.Load += new System.EventHandler(this.BlogPage_Load);
            this.siticonePanel1.ResumeLayout(false);
            this.siticonePanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblAttachments;
        private System.Windows.Forms.Label lblSubmitYourRating;
        private System.Windows.Forms.Label lblComment;
        private System.Windows.Forms.Label lblYourRating;
        private System.Windows.Forms.Button btnSubmitRating;
        private Siticone.UI.WinForms.SiticoneTextBox txtComment;
        private Siticone.UI.WinForms.SiticonePanel siticonePanel1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRating;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblCreatedAt;
        private System.Windows.Forms.Label lblContent;
        private Siticone.UI.WinForms.SiticoneRatingStar RatingStareUpdate;
        private Siticone.UI.WinForms.SiticoneRatingStar RatingStarShowAll;
        private System.Windows.Forms.Label lblAttachinfo;
        private System.Windows.Forms.Label lblBlog;
        private System.Windows.Forms.Label lblUsercode;
    }
}