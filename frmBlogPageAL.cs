using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TickVibe;
using TickVibeLib;

namespace TicketingTool
{
    public partial class frmBlogPageAL : Form
    {
        string _title, _category, _status,  _author, _createdAt,_content , _imagePath, _BlogCode, _CreatedBy;
        int _rating;
        int selectedRating = 0;
       
        private void btnSubmitRating_Click(object sender, EventArgs e)
        {
          
            if (RatingStareUpdate.Value == 0)
            {
                MessageBox.Show("Please select rating");
                return;
            }

            clsTeamLeader obj = new clsTeamLeader();

            obj.BlogCode = _BlogCode;
            obj.CreatedBy = _CreatedBy;
            // obj.Rating = RatingStareUpdate.Value;
            obj.Rating = Convert.ToInt32(RatingStareUpdate.Value);
            obj.Review = txtComment.Text;

            obj.InsertRatingAL();

            MessageBox.Show("Rating Submitted Successfully");
        }

        private void RatingStarShowAll_ValueChanged(object sender, EventArgs e)
        {

        }

        private void siticoneRatingStar1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void siticonePanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        public frmBlogPageAL(string title, string category, string status,
                             int rating, string author, string createdAt, string content , string imagepath ,string _blogCode,string _createdBy)
        {
            InitializeComponent();

            _title = title;
            _category = category;
            _status = status;
            _rating = rating;
            _author = author;
            _createdAt = createdAt;
            _content = content;
            _imagePath = imagepath;
            _BlogCode = _blogCode;
            _CreatedBy = _createdBy;
        }

        private void BlogPage_Load(object sender, EventArgs e)
        {
            lblTitle.Text= _title;
            lblCategory.Text = _category;
            lblStatus.Text = _status;
            RatingStarShowAll.Value = _rating;
            lblAuthor.Text = _author;
            lblCreatedAt.Text = _createdAt;
            lblContent.Text = _content;
            lblAttachinfo.Text = _imagePath;
            lblBlog.Text = _BlogCode;
            lblUsercode.Text = _CreatedBy;

           // lblUsercode.Text = _createdAt;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblComment_Click(object sender, EventArgs e)
        {
         
        }
    }
}
