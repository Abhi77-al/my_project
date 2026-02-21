using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TicketingTool;
using TickVibeLib;

namespace TickVibe
{
    public partial class frmKnowledgeBaseBlogAL : Form
    {
        public frmKnowledgeBaseBlogAL()
        {
            InitializeComponent();
        }

        private void tabPPublish_Click(object sender, EventArgs e)
        {

        }

        private void frmKnowledgeBaseBlogAL_Load(object sender, EventArgs e)
        {
          
            ShowUSBlog();
             
            clsTeamLeader obj = new clsTeamLeader();
            DataTable dt = obj.ShowCategoriesAL();
            cmbbxallcategories.DisplayMember = "CategoryName";
            cmbbxallcategories.ValueMember = "CategoryId";
            cmbbxallcategories.DataSource = dt;

            

            clsTeamLeader obje = new clsTeamLeader();
            DataTable dta = obje.ShowStatusAL();
            cmbbxallstatuses.DisplayMember = "BlogStatusName";
            cmbbxallstatuses.ValueMember = "StatusId";
            cmbbxallstatuses.DataSource = dta;

            

            clsTeamLeader objs = new clsTeamLeader();
            DataTable dte = objs.ShowRatingAL();
            cmbbxallratings.DisplayMember = "Rating";
            cmbbxallratings.ValueMember = "RatingId";
            cmbbxallratings.DataSource = dte;

        }
       

        private void ShowUSBlog()
        {
           

            flpBlog.Controls.Clear();   

            clsTeamLeader obj = new clsTeamLeader();
            DataTable dt = obj.ShowBlogInfo();

            foreach (DataRow row in dt.Rows)
            {
                USBlog uSBlogS = new USBlog();

                uSBlogS._Title = row["Title"].ToString();
                uSBlogS._Categore = row["CategoryName"].ToString();
                uSBlogS._Status = row["BlogStatusName"].ToString();
                //uSBlogS.Rating = row["Rating"].ToString();
                uSBlogS._Rating = row["Rating"] == DBNull.Value
                 ? 0: Convert.ToInt32(row["Rating"]);
                uSBlogS._Content = row["Content"].ToString();
                uSBlogS._Author = row["AuthorName"].ToString();
                uSBlogS._CreatedAt = Convert.ToDateTime(row["PublishedAt"]).ToString("yyyy-MM-dd");
                uSBlogS._imagePath = row["ImagePath"].ToString();
                uSBlogS._BlogCode = row["BlogCode"].ToString();
                uSBlogS._CreatedBy = row["CreatedBy"].ToString();
                flpBlog.Controls.Add(uSBlogS);

            }
        }

        private void btnCreateNewBlog_Click(object sender, EventArgs e)
        {
            frmCreateBlogPostAL1 obj = new frmCreateBlogPostAL1();
            obj.Show();
        }

        
        private void cmbbxallstatuses_SelectedIndexChanged(object sender, EventArgs e)
        {



        }

        private void txtSB_TextChanged(object sender, EventArgs e)
        {
            //string SearchByBookName = txtSB.Text.Trim();

            //if (dtBlog != null)
            //{
            //    // Row Filter for Book Name
            //    (flpBlog.DataSource as DataTable).DefaultView.RowFilter =
            //      string.Format("BookName LIKE '%{0}%'", SearchByBookName);
            //}
        }

        private void pcbSearchPublish_Click(object sender, EventArgs e)
        {
            pcbSearchPublish.Visible= false;
        }

        private void PBBlogEdit_Click(object sender, EventArgs e)
        {
            
        }

        private void flpBlog_Paint(object sender, PaintEventArgs e)
        {

        }

        private void siticonePanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ucBlog1_Load(object sender, EventArgs e)
        {

        }

        private void tabSaveasDraft_Click(object sender, EventArgs e)
        {

        }

        private void PanelSaveasDeaft_Paint(object sender, PaintEventArgs e)
        {
            
        }
    }
}
