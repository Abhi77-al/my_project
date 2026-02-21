using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TickVibeLib;

namespace TickVibe
{
    public partial class frmCreateBlogPostAL1 : Form
    {
        public frmCreateBlogPostAL1()
        {
            InitializeComponent();
        }

        private void frmCreateBlogPostAL1_Load(object sender, EventArgs e)
        {
            
            clsTeamLeader obj = new clsTeamLeader();
            DataTable dt = obj.ShowCategoriesAL();
            cmbbxCategory.DisplayMember = "CategoryName";
            cmbbxCategory.ValueMember = "CategoryId";
            cmbbxCategory.DataSource = dt;

            clsTeamLeader objs = new clsTeamLeader();
            DataTable dti = objs.showAuthorAL();
            cmbbxAuthorname.DisplayMember = "AuthorName";
            cmbbxAuthorname.ValueMember = "AuthorId";
            cmbbxAuthorname.DataSource = dti;
        }

        private void siticoneButton3_Click(object sender, EventArgs e)
        {
            string Blogtitle = txtTitleName.Text;
            string Content = richTxtContent.Text;
            string BlogPdfPath = btnSelectFiles.Text;
            int categoryid = Convert.ToInt32(cmbbxCategory.SelectedValue);
            int authorid = Convert.ToInt32(cmbbxAuthorname.SelectedValue);
            int blogStatusId = 1;
            clsTeamLeader obj = new clsTeamLeader();
            obj.CreateBlogAL(Blogtitle, categoryid, authorid, Content, BlogPdfPath, blogStatusId);
            MessageBox.Show("Add Blog Successfully!");
        }

        private void pbcPuls_Click(object sender, EventArgs e)
        {
            frmAddAuthorAL obj = new frmAddAuthorAL();
            obj.Show();
        }

        private void btnSelectFiles_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Title = "Select File";
            openFileDialog1.InitialDirectory = @"C:\\";   
            openFileDialog1.Filter = "All files (*.*)|*.*|Text File (*.txt)|*.txt";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.ShowDialog();

            if (openFileDialog1.FileName != "")
            {
                btnSelectFiles.Text = openFileDialog1.FileName;
            }
            else
            {
                btnSelectFiles.Text = "";
            }

        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            frmKnowledgeBaseBlogAL objw = new frmKnowledgeBaseBlogAL();

            objw.Show();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPublish_Click(object sender, EventArgs e)
        {
            string Blogtitle = txtTitleName.Text;
            string Content = richTxtContent.Text;
            string BlogPdfPath = btnSelectFiles.Text;
            int categoryid = Convert.ToInt32(cmbbxCategory.SelectedValue);
            int authorid = Convert.ToInt32(cmbbxAuthorname.SelectedValue);
            int blogStatusId = 2;
            clsTeamLeader obj = new clsTeamLeader();
            obj.CreateBlogAL(Blogtitle, categoryid, authorid, Content, BlogPdfPath, blogStatusId);
            MessageBox.Show("Add Blog Successfully!");
        }

        private void siticonePictureBox1_Click(object sender, EventArgs e)
        {
            if (richTxtContent.SelectionFont != null)
            {
                Font currentFont = richTxtContent.SelectionFont;
                FontStyle newFontStyle;
                if (currentFont.Bold)
                    newFontStyle = currentFont.Style & ~FontStyle.Bold;
                else
                    newFontStyle = currentFont.Style | FontStyle.Bold;

                richTxtContent.SelectionFont = new Font(
                    currentFont.FontFamily,
                    currentFont.Size,
                    newFontStyle
                );
            }
        }

        private void siticonePictureBox2_Click(object sender, EventArgs e)
        {
            if (richTxtContent.SelectionFont != null)
            {
                Font f = richTxtContent.SelectionFont;
                FontStyle style = f.Italic ? f.Style & ~FontStyle.Italic : f.Style | FontStyle.Italic;
                richTxtContent.SelectionFont = new Font(f, style);
            }
        }

        private void PbAddlink_Click(object sender, EventArgs e)
        {
            
        }
    }
}
