namespace TickVibe
{
    partial class frmKnowledgeBaseBlogAL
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
            this.txtSB = new Siticone.UI.WinForms.SiticoneTextBox();
            this.cmbbxallcategories = new Siticone.UI.WinForms.SiticoneComboBox();
            this.cmbbxallstatuses = new Siticone.UI.WinForms.SiticoneComboBox();
            this.siticonePanel1 = new Siticone.UI.WinForms.SiticonePanel();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPPublish = new System.Windows.Forms.TabPage();
            this.flpBlog = new System.Windows.Forms.FlowLayoutPanel();
            this.ucBlog1 = new TickVibe.USBlog();
            this.pcbSearchPublish = new Siticone.UI.WinForms.SiticonePictureBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnCreateNewBlog = new Siticone.UI.WinForms.SiticoneButton();
            this.cmbbxallratings = new Siticone.UI.WinForms.SiticoneComboBox();
            this.tabSaveasDraft = new System.Windows.Forms.TabPage();
            this.PanelSaveasDeaft = new Siticone.UI.WinForms.SiticonePanel();
            this.PanelSaveas = new Siticone.UI.WinForms.SiticonePanel();
            this.lblSaveAsDraftBlog = new System.Windows.Forms.Label();
            this.tabPagePublished = new System.Windows.Forms.TabPage();
            this.lblAllPublishedBlog = new System.Windows.Forms.Label();
            this.PanelPulishonly = new Siticone.UI.WinForms.SiticonePanel();
            this.siticonePanel1.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabPPublish.SuspendLayout();
            this.flpBlog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbSearchPublish)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.tabSaveasDraft.SuspendLayout();
            this.PanelSaveasDeaft.SuspendLayout();
            this.tabPagePublished.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtSB
            // 
            this.txtSB.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSB.DefaultText = "";
            this.txtSB.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSB.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSB.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSB.DisabledState.Parent = this.txtSB;
            this.txtSB.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSB.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSB.FocusedState.Parent = this.txtSB;
            this.txtSB.HoveredState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSB.HoveredState.Parent = this.txtSB;
            this.txtSB.Location = new System.Drawing.Point(58, 9);
            this.txtSB.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSB.Name = "txtSB";
            this.txtSB.PasswordChar = '\0';
            this.txtSB.PlaceholderText = "";
            this.txtSB.SelectedText = "";
            this.txtSB.ShadowDecoration.Parent = this.txtSB;
            this.txtSB.Size = new System.Drawing.Size(234, 36);
            this.txtSB.TabIndex = 0;
            this.txtSB.TextChanged += new System.EventHandler(this.txtSB_TextChanged);
            // 
            // cmbbxallcategories
            // 
            this.cmbbxallcategories.BackColor = System.Drawing.Color.Transparent;
            this.cmbbxallcategories.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbbxallcategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbbxallcategories.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbbxallcategories.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbbxallcategories.FormattingEnabled = true;
            this.cmbbxallcategories.HoveredState.Parent = this.cmbbxallcategories;
            this.cmbbxallcategories.ItemHeight = 30;
            this.cmbbxallcategories.ItemsAppearance.Parent = this.cmbbxallcategories;
            this.cmbbxallcategories.Location = new System.Drawing.Point(11, 3);
            this.cmbbxallcategories.Name = "cmbbxallcategories";
            this.cmbbxallcategories.ShadowDecoration.Parent = this.cmbbxallcategories;
            this.cmbbxallcategories.Size = new System.Drawing.Size(199, 36);
            this.cmbbxallcategories.TabIndex = 1;
            // 
            // cmbbxallstatuses
            // 
            this.cmbbxallstatuses.BackColor = System.Drawing.Color.Transparent;
            this.cmbbxallstatuses.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbbxallstatuses.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbbxallstatuses.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbbxallstatuses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbbxallstatuses.FormattingEnabled = true;
            this.cmbbxallstatuses.HoveredState.Parent = this.cmbbxallstatuses;
            this.cmbbxallstatuses.ItemHeight = 30;
            this.cmbbxallstatuses.ItemsAppearance.Parent = this.cmbbxallstatuses;
            this.cmbbxallstatuses.Location = new System.Drawing.Point(216, 3);
            this.cmbbxallstatuses.Name = "cmbbxallstatuses";
            this.cmbbxallstatuses.ShadowDecoration.Parent = this.cmbbxallstatuses;
            this.cmbbxallstatuses.Size = new System.Drawing.Size(228, 36);
            this.cmbbxallstatuses.TabIndex = 2;
            this.cmbbxallstatuses.SelectedIndexChanged += new System.EventHandler(this.cmbbxallstatuses_SelectedIndexChanged);
            // 
            // siticonePanel1
            // 
            this.siticonePanel1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.siticonePanel1.Controls.Add(this.tabControl);
            this.siticonePanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.siticonePanel1.Location = new System.Drawing.Point(0, 0);
            this.siticonePanel1.Name = "siticonePanel1";
            this.siticonePanel1.ShadowDecoration.Parent = this.siticonePanel1;
            this.siticonePanel1.Size = new System.Drawing.Size(1151, 691);
            this.siticonePanel1.TabIndex = 3;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPPublish);
            this.tabControl.Controls.Add(this.tabSaveasDraft);
            this.tabControl.Controls.Add(this.tabPagePublished);
            this.tabControl.Location = new System.Drawing.Point(3, 3);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1148, 688);
            this.tabControl.TabIndex = 5;
            this.tabControl.Tag = "";
            // 
            // tabPPublish
            // 
            this.tabPPublish.Controls.Add(this.flpBlog);
            this.tabPPublish.Controls.Add(this.pcbSearchPublish);
            this.tabPPublish.Controls.Add(this.txtSB);
            this.tabPPublish.Controls.Add(this.tableLayoutPanel1);
            this.tabPPublish.Location = new System.Drawing.Point(4, 25);
            this.tabPPublish.Name = "tabPPublish";
            this.tabPPublish.Padding = new System.Windows.Forms.Padding(3);
            this.tabPPublish.Size = new System.Drawing.Size(1140, 659);
            this.tabPPublish.TabIndex = 0;
            this.tabPPublish.Text = "PublishALL";
            this.tabPPublish.UseVisualStyleBackColor = true;
            this.tabPPublish.Click += new System.EventHandler(this.tabPPublish_Click);
            // 
            // flpBlog
            // 
            this.flpBlog.AutoScroll = true;
            this.flpBlog.BackColor = System.Drawing.Color.White;
            this.flpBlog.Controls.Add(this.ucBlog1);
            this.flpBlog.Location = new System.Drawing.Point(6, 64);
            this.flpBlog.Name = "flpBlog";
            this.flpBlog.Size = new System.Drawing.Size(1131, 592);
            this.flpBlog.TabIndex = 0;
            this.flpBlog.Paint += new System.Windows.Forms.PaintEventHandler(this.flpBlog_Paint);
            // 
            // ucBlog1
            // 
            this.ucBlog1.BackColor = System.Drawing.SystemColors.Control;
            this.ucBlog1.Location = new System.Drawing.Point(3, 3);
            this.ucBlog1.Name = "ucBlog1";
            this.ucBlog1.Size = new System.Drawing.Size(298, 290);
            this.ucBlog1.TabIndex = 1;
            this.ucBlog1.Load += new System.EventHandler(this.ucBlog1_Load);
            // 
            // pcbSearchPublish
            // 
            this.pcbSearchPublish.Image = global::TickVibe.Properties.Resources.search;
            this.pcbSearchPublish.Location = new System.Drawing.Point(67, 17);
            this.pcbSearchPublish.Name = "pcbSearchPublish";
            this.pcbSearchPublish.ShadowDecoration.Parent = this.pcbSearchPublish;
            this.pcbSearchPublish.Size = new System.Drawing.Size(23, 28);
            this.pcbSearchPublish.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbSearchPublish.TabIndex = 0;
            this.pcbSearchPublish.TabStop = false;
            this.pcbSearchPublish.Click += new System.EventHandler(this.pcbSearchPublish_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 5;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 3.76569F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 96.23431F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 248F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 175F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 193F));
            this.tableLayoutPanel1.Controls.Add(this.cmbbxallstatuses, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.cmbbxallcategories, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCreateNewBlog, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.cmbbxallratings, 3, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(307, 6);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(830, 54);
            this.tableLayoutPanel1.TabIndex = 5;
            // 
            // btnCreateNewBlog
            // 
            this.btnCreateNewBlog.CheckedState.Parent = this.btnCreateNewBlog;
            this.btnCreateNewBlog.CustomImages.Parent = this.btnCreateNewBlog;
            this.btnCreateNewBlog.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCreateNewBlog.ForeColor = System.Drawing.Color.White;
            this.btnCreateNewBlog.HoveredState.Parent = this.btnCreateNewBlog;
            this.btnCreateNewBlog.Location = new System.Drawing.Point(639, 3);
            this.btnCreateNewBlog.Name = "btnCreateNewBlog";
            this.btnCreateNewBlog.ShadowDecoration.Parent = this.btnCreateNewBlog;
            this.btnCreateNewBlog.Size = new System.Drawing.Size(154, 45);
            this.btnCreateNewBlog.TabIndex = 4;
            this.btnCreateNewBlog.Text = "Create New Blog";
            this.btnCreateNewBlog.Click += new System.EventHandler(this.btnCreateNewBlog_Click);
            // 
            // cmbbxallratings
            // 
            this.cmbbxallratings.BackColor = System.Drawing.Color.Transparent;
            this.cmbbxallratings.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbbxallratings.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbbxallratings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbbxallratings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbbxallratings.FormattingEnabled = true;
            this.cmbbxallratings.HoveredState.Parent = this.cmbbxallratings;
            this.cmbbxallratings.ItemHeight = 30;
            this.cmbbxallratings.ItemsAppearance.Parent = this.cmbbxallratings;
            this.cmbbxallratings.Location = new System.Drawing.Point(464, 3);
            this.cmbbxallratings.Name = "cmbbxallratings";
            this.cmbbxallratings.ShadowDecoration.Parent = this.cmbbxallratings;
            this.cmbbxallratings.Size = new System.Drawing.Size(154, 36);
            this.cmbbxallratings.TabIndex = 3;
            // 
            // tabSaveasDraft
            // 
            this.tabSaveasDraft.Controls.Add(this.PanelSaveasDeaft);
            this.tabSaveasDraft.Controls.Add(this.lblSaveAsDraftBlog);
            this.tabSaveasDraft.Location = new System.Drawing.Point(4, 25);
            this.tabSaveasDraft.Name = "tabSaveasDraft";
            this.tabSaveasDraft.Padding = new System.Windows.Forms.Padding(3);
            this.tabSaveasDraft.Size = new System.Drawing.Size(1140, 659);
            this.tabSaveasDraft.TabIndex = 1;
            this.tabSaveasDraft.Text = "Save as Draft";
            this.tabSaveasDraft.UseVisualStyleBackColor = true;
            this.tabSaveasDraft.Click += new System.EventHandler(this.tabSaveasDraft_Click);
            // 
            // PanelSaveasDeaft
            // 
            this.PanelSaveasDeaft.BackColor = System.Drawing.Color.White;
            this.PanelSaveasDeaft.Controls.Add(this.PanelSaveas);
            this.PanelSaveasDeaft.Location = new System.Drawing.Point(0, 32);
            this.PanelSaveasDeaft.Name = "PanelSaveasDeaft";
            this.PanelSaveasDeaft.ShadowDecoration.Parent = this.PanelSaveasDeaft;
            this.PanelSaveasDeaft.Size = new System.Drawing.Size(1137, 624);
            this.PanelSaveasDeaft.TabIndex = 3;
            this.PanelSaveasDeaft.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelSaveasDeaft_Paint);
            // 
            // PanelSaveas
            // 
            this.PanelSaveas.BackColor = System.Drawing.SystemColors.Control;
            this.PanelSaveas.Location = new System.Drawing.Point(3, 3);
            this.PanelSaveas.Name = "PanelSaveas";
            this.PanelSaveas.ShadowDecoration.Parent = this.PanelSaveas;
            this.PanelSaveas.Size = new System.Drawing.Size(322, 280);
            this.PanelSaveas.TabIndex = 1;
            // 
            // lblSaveAsDraftBlog
            // 
            this.lblSaveAsDraftBlog.AutoSize = true;
            this.lblSaveAsDraftBlog.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSaveAsDraftBlog.Location = new System.Drawing.Point(6, 9);
            this.lblSaveAsDraftBlog.Name = "lblSaveAsDraftBlog";
            this.lblSaveAsDraftBlog.Size = new System.Drawing.Size(177, 20);
            this.lblSaveAsDraftBlog.TabIndex = 2;
            this.lblSaveAsDraftBlog.Text = " Save As Draft Blog";
            // 
            // tabPagePublished
            // 
            this.tabPagePublished.Controls.Add(this.lblAllPublishedBlog);
            this.tabPagePublished.Controls.Add(this.PanelPulishonly);
            this.tabPagePublished.Location = new System.Drawing.Point(4, 25);
            this.tabPagePublished.Name = "tabPagePublished";
            this.tabPagePublished.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePublished.Size = new System.Drawing.Size(1140, 659);
            this.tabPagePublished.TabIndex = 2;
            this.tabPagePublished.Text = "Published";
            this.tabPagePublished.UseVisualStyleBackColor = true;
            // 
            // lblAllPublishedBlog
            // 
            this.lblAllPublishedBlog.AutoSize = true;
            this.lblAllPublishedBlog.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAllPublishedBlog.Location = new System.Drawing.Point(6, 3);
            this.lblAllPublishedBlog.Name = "lblAllPublishedBlog";
            this.lblAllPublishedBlog.Size = new System.Drawing.Size(163, 20);
            this.lblAllPublishedBlog.TabIndex = 1;
            this.lblAllPublishedBlog.Text = "All Published Blog";
            // 
            // PanelPulishonly
            // 
            this.PanelPulishonly.BackColor = System.Drawing.SystemColors.Control;
            this.PanelPulishonly.Location = new System.Drawing.Point(6, 38);
            this.PanelPulishonly.Name = "PanelPulishonly";
            this.PanelPulishonly.ShadowDecoration.Parent = this.PanelPulishonly;
            this.PanelPulishonly.Size = new System.Drawing.Size(298, 290);
            this.PanelPulishonly.TabIndex = 0;
            // 
            // frmKnowledgeBaseBlogAL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1151, 691);
            this.Controls.Add(this.siticonePanel1);
            this.Name = "frmKnowledgeBaseBlogAL";
            this.Text = "frmKnowledgeBaseBlogAL";
            this.Load += new System.EventHandler(this.frmKnowledgeBaseBlogAL_Load);
            this.siticonePanel1.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabPPublish.ResumeLayout(false);
            this.flpBlog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pcbSearchPublish)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tabSaveasDraft.ResumeLayout(false);
            this.tabSaveasDraft.PerformLayout();
            this.PanelSaveasDeaft.ResumeLayout(false);
            this.tabPagePublished.ResumeLayout(false);
            this.tabPagePublished.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Siticone.UI.WinForms.SiticoneTextBox txtSB;
        private Siticone.UI.WinForms.SiticoneComboBox cmbbxallcategories;
        private Siticone.UI.WinForms.SiticoneComboBox cmbbxallstatuses;
        private Siticone.UI.WinForms.SiticonePanel siticonePanel1;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPPublish;
        private Siticone.UI.WinForms.SiticoneButton btnCreateNewBlog;
        private Siticone.UI.WinForms.SiticoneComboBox cmbbxallratings;
        private System.Windows.Forms.TabPage tabSaveasDraft;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Siticone.UI.WinForms.SiticonePictureBox pcbSearchPublish;
        private System.Windows.Forms.FlowLayoutPanel flpBlog;
        private USBlog ucBlog1;
        private Siticone.UI.WinForms.SiticonePanel PanelSaveas;
        private System.Windows.Forms.TabPage tabPagePublished;
        private Siticone.UI.WinForms.SiticonePanel PanelPulishonly;
        private System.Windows.Forms.Label lblSaveAsDraftBlog;
        private System.Windows.Forms.Label lblAllPublishedBlog;
        private Siticone.UI.WinForms.SiticonePanel PanelSaveasDeaft;
    }
}