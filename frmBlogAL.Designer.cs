namespace TicketingTool
{
    partial class frmBlogAL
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
            this.siticonebtnBlog = new Siticone.UI.WinForms.SiticoneButton();
            this.siticonePanel1 = new Siticone.UI.WinForms.SiticonePanel();
            this.lblUnReadCount = new System.Windows.Forms.Label();
            this.siticonePanel2 = new Siticone.UI.WinForms.SiticonePanel();
            this.grdNotification = new System.Windows.Forms.DataGridView();
            this.btnclear = new Siticone.UI.WinForms.SiticoneButton();
            this.btnMarkAsRead = new Siticone.UI.WinForms.SiticoneButton();
            this.PBNotification = new Siticone.UI.WinForms.SiticonePictureBox();
            this.siticonePanel1.SuspendLayout();
            this.siticonePanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdNotification)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBNotification)).BeginInit();
            this.SuspendLayout();
            // 
            // siticonebtnBlog
            // 
            this.siticonebtnBlog.CheckedState.Parent = this.siticonebtnBlog;
            this.siticonebtnBlog.CustomImages.Parent = this.siticonebtnBlog;
            this.siticonebtnBlog.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.siticonebtnBlog.ForeColor = System.Drawing.Color.White;
            this.siticonebtnBlog.HoveredState.Parent = this.siticonebtnBlog;
            this.siticonebtnBlog.Location = new System.Drawing.Point(714, 19);
            this.siticonebtnBlog.Name = "siticonebtnBlog";
            this.siticonebtnBlog.ShadowDecoration.Parent = this.siticonebtnBlog;
            this.siticonebtnBlog.Size = new System.Drawing.Size(116, 45);
            this.siticonebtnBlog.TabIndex = 1;
            this.siticonebtnBlog.Text = " Blog";
            this.siticonebtnBlog.Click += new System.EventHandler(this.siticonebtnBlog_Click);
            // 
            // siticonePanel1
            // 
            this.siticonePanel1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.siticonePanel1.Controls.Add(this.lblUnReadCount);
            this.siticonePanel1.Controls.Add(this.siticonePanel2);
            this.siticonePanel1.Controls.Add(this.PBNotification);
            this.siticonePanel1.Controls.Add(this.siticonebtnBlog);
            this.siticonePanel1.Location = new System.Drawing.Point(229, 119);
            this.siticonePanel1.Name = "siticonePanel1";
            this.siticonePanel1.ShadowDecoration.Parent = this.siticonePanel1;
            this.siticonePanel1.Size = new System.Drawing.Size(923, 570);
            this.siticonePanel1.TabIndex = 2;
            // 
            // lblUnReadCount
            // 
            this.lblUnReadCount.AutoSize = true;
            this.lblUnReadCount.BackColor = System.Drawing.Color.Red;
            this.lblUnReadCount.Location = new System.Drawing.Point(869, 19);
            this.lblUnReadCount.Name = "lblUnReadCount";
            this.lblUnReadCount.Size = new System.Drawing.Size(41, 16);
            this.lblUnReadCount.TabIndex = 5;
            this.lblUnReadCount.Text = "Count";
            this.lblUnReadCount.Click += new System.EventHandler(this.lblUnReadCount_Click);
            // 
            // siticonePanel2
            // 
            this.siticonePanel2.BorderColor = System.Drawing.Color.Teal;
            this.siticonePanel2.BorderRadius = 2;
            this.siticonePanel2.BorderThickness = 1;
            this.siticonePanel2.Controls.Add(this.grdNotification);
            this.siticonePanel2.Controls.Add(this.btnclear);
            this.siticonePanel2.Controls.Add(this.btnMarkAsRead);
            this.siticonePanel2.CustomBorderColor = System.Drawing.Color.Teal;
            this.siticonePanel2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.siticonePanel2.Location = new System.Drawing.Point(517, 70);
            this.siticonePanel2.Name = "siticonePanel2";
            this.siticonePanel2.ShadowDecoration.Parent = this.siticonePanel2;
            this.siticonePanel2.Size = new System.Drawing.Size(403, 447);
            this.siticonePanel2.TabIndex = 4;
            // 
            // grdNotification
            // 
            this.grdNotification.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdNotification.Location = new System.Drawing.Point(8, 14);
            this.grdNotification.Name = "grdNotification";
            this.grdNotification.RowHeadersWidth = 51;
            this.grdNotification.RowTemplate.Height = 24;
            this.grdNotification.Size = new System.Drawing.Size(385, 339);
            this.grdNotification.TabIndex = 1;
            this.grdNotification.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btnclear
            // 
            this.btnclear.CheckedState.Parent = this.btnclear;
            this.btnclear.CustomImages.Parent = this.btnclear;
            this.btnclear.FillColor = System.Drawing.Color.Empty;
            this.btnclear.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnclear.ForeColor = System.Drawing.Color.Black;
            this.btnclear.HoveredState.Parent = this.btnclear;
            this.btnclear.Location = new System.Drawing.Point(240, 405);
            this.btnclear.Name = "btnclear";
            this.btnclear.ShadowDecoration.Parent = this.btnclear;
            this.btnclear.Size = new System.Drawing.Size(116, 24);
            this.btnclear.TabIndex = 4;
            this.btnclear.Text = "Clear";
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnMarkAsRead
            // 
            this.btnMarkAsRead.CheckedState.Parent = this.btnMarkAsRead;
            this.btnMarkAsRead.CustomImages.Parent = this.btnMarkAsRead;
            this.btnMarkAsRead.FillColor = System.Drawing.Color.WhiteSmoke;
            this.btnMarkAsRead.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMarkAsRead.ForeColor = System.Drawing.Color.Black;
            this.btnMarkAsRead.HoveredState.Parent = this.btnMarkAsRead;
            this.btnMarkAsRead.Location = new System.Drawing.Point(8, 405);
            this.btnMarkAsRead.Name = "btnMarkAsRead";
            this.btnMarkAsRead.ShadowDecoration.Parent = this.btnMarkAsRead;
            this.btnMarkAsRead.Size = new System.Drawing.Size(165, 24);
            this.btnMarkAsRead.TabIndex = 3;
            this.btnMarkAsRead.Text = "Mark As Read";
            this.btnMarkAsRead.Click += new System.EventHandler(this.btnMarkAsRead_Click);
            // 
            // PBNotification
            // 
            this.PBNotification.Image = global::TickVibe.Properties.Resources.notification1;
            this.PBNotification.Location = new System.Drawing.Point(850, 19);
            this.PBNotification.Name = "PBNotification";
            this.PBNotification.ShadowDecoration.Parent = this.PBNotification;
            this.PBNotification.Size = new System.Drawing.Size(40, 30);
            this.PBNotification.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PBNotification.TabIndex = 2;
            this.PBNotification.TabStop = false;
            this.PBNotification.Click += new System.EventHandler(this.siticonePictureBox1_Click);
            this.PBNotification.MouseHover += new System.EventHandler(this.PBNotification_MouseHover);
            // 
            // frmBlogAL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1151, 691);
            this.Controls.Add(this.siticonePanel1);
            this.Name = "frmBlogAL";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.siticonePanel1.ResumeLayout(false);
            this.siticonePanel1.PerformLayout();
            this.siticonePanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdNotification)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBNotification)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Siticone.UI.WinForms.SiticoneButton siticonebtnBlog;
        private Siticone.UI.WinForms.SiticonePanel siticonePanel1;
        private Siticone.UI.WinForms.SiticonePictureBox PBNotification;
        private Siticone.UI.WinForms.SiticonePanel siticonePanel2;
        private System.Windows.Forms.DataGridView grdNotification;
        private Siticone.UI.WinForms.SiticoneButton btnclear;
        private Siticone.UI.WinForms.SiticoneButton btnMarkAsRead;
        private System.Windows.Forms.Label lblUnReadCount;
    }
}

