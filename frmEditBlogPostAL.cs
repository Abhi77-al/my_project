using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TickVibe;
using TickVibeLib;

namespace TicketingTool
{
    public partial class frmEditBlogPostAL : Form
    {
        public string BlogCode { get; set; }
        string _title, _category, _author , _content , _imagepath;
        public frmEditBlogPostAL(string title, string category,
                              string author, string content,string Imagepath,string _BlogCode)
        {
            InitializeComponent();
            _title = title;
            _category = category;
            _author = author;
            _content = content;
            _imagepath = Imagepath;
            BlogCode=_BlogCode;
        }

        private void btnUpdateEdit_Click(object sender, EventArgs e)
        {

            string Blogtitle = txtTitleEdit.Text;
            string Content = txtContentEdit.Text;
            string BlogPdfPath = btnSelectFilesEdit.Text;
            int categoryid = Convert.ToInt32(cmbbxCategoryEdit.SelectedValue);
            int authorid = Convert.ToInt32(cmbbxAuthornameEdit.SelectedValue);
            int blogStatusId = 1;
            string blogcode = BlogCode;


           
  
            clsTeamLeader obj = new clsTeamLeader();
            obj.UpdateBlogInformationAL(Blogtitle, categoryid, authorid, Content, BlogPdfPath, blogStatusId, BlogCode);
            MessageBox.Show("Update Blog Successfully!");

        }

        private void frmEditBlogPostAL_Load(object sender, EventArgs e)
        {
            txtTitleEdit.Text = _title;
            txtContentEdit.Text = _content;

           
            // cmbbxbox Authore
            clsTeamLeader objs = new clsTeamLeader();
            DataTable dti = objs.showAuthorAL();
            cmbbxAuthornameEdit.DisplayMember = "AuthorName";
            cmbbxAuthornameEdit.ValueMember = "AuthorId";
            cmbbxAuthornameEdit.DataSource = dti;

           //cmbbxbox Category
            clsTeamLeader obj = new clsTeamLeader();
            DataTable dt = obj.ShowCategoriesAL();
            cmbbxCategoryEdit.DisplayMember = "CategoryName";
            cmbbxCategoryEdit.ValueMember = "CategoryId";
            cmbbxCategoryEdit.DataSource = dt;
            
            //categroy fetch only


            cmbbxAuthornameEdit.SelectedIndex =
            cmbbxAuthornameEdit.FindStringExact(_author);

            cmbbxCategoryEdit.SelectedIndex =
            cmbbxCategoryEdit.FindStringExact(_category);

            btnSelectFilesEdit.Text = _imagepath;


        }

        private void btnCancelEdit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSelectFilesEdit_Click(object sender, EventArgs e)
        {
            
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Title = "Select File";
            openFileDialog1.InitialDirectory = @"C:\\";   // or @"C:\"
            openFileDialog1.Filter = "All files (*.*)|*.*|Text File (*.txt)|*.txt";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.ShowDialog();

            if (openFileDialog1.FileName != "")
            {
                btnSelectFilesEdit.Text = openFileDialog1.FileName;
            }
            else
            {
                btnSelectFilesEdit.Text = "";
            }
        }

        private void pbcPulsAthore_Click(object sender, EventArgs e)
        {
            frmAddAuthorAL obj = new frmAddAuthorAL();
            obj.Show();
        }

        private void btnSaveasDraftEdit_Click(object sender, EventArgs e)
        {
            string Blogtitle = txtTitleEdit.Text;
            string Content = txtContentEdit.Text;
            string BlogPdfPath = btnSelectFilesEdit.Text;
            int categoryid = Convert.ToInt32(cmbbxCategoryEdit.SelectedValue);
            int authorid = Convert.ToInt32(cmbbxAuthornameEdit.SelectedValue);
            int blogStatusId = 1;
            clsTeamLeader obj = new clsTeamLeader();
            obj.CreateBlogAL(Blogtitle, categoryid, authorid, Content, BlogPdfPath, blogStatusId);
            MessageBox.Show("Add Blog Successfully!");
        }

        private void cmbbxAuthornameEdit_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void PBblodedit_Click(object sender, EventArgs e)
        {
            if (txtContentEdit.SelectionFont != null)
            {
                Font currentFont = txtContentEdit.SelectionFont;
                FontStyle newFontStyle;
                if (currentFont.Bold)
                    newFontStyle = currentFont.Style & ~FontStyle.Bold;
                else
                    newFontStyle = currentFont.Style | FontStyle.Bold;

                txtContentEdit.SelectionFont = new Font(
                    currentFont.FontFamily,
                    currentFont.Size,
                    newFontStyle
                );
            }
        }

        private void pbItalicedit_Click(object sender, EventArgs e)
        {
            if (txtContentEdit.SelectionFont != null)
            {
                Font f = txtContentEdit.SelectionFont;
                FontStyle style = f.Italic ? f.Style & ~FontStyle.Italic : f.Style | FontStyle.Italic;
                txtContentEdit.SelectionFont = new Font(f, style);
            }
        }

        private void btnRemoveEdit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Are you sure you want to remove all data?",
            "Confirm",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning );

            if (result == DialogResult.No)
                return;

            txtTitleEdit.Text = string.Empty;

            // Category dropdown clear
            cmbbxCategoryEdit.SelectedIndex = -1;
            cmbbxAuthornameEdit.SelectedIndex = -1;
            
            txtContentEdit.Clear();  

            btnSelectFilesEdit.Text = "SelectFiles";
                       
            btnMakeVisibleToAll.Checked = false;
           
            txtTitleEdit.Focus();
        }
    }
}
