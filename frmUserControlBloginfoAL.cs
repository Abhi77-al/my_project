using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TicketingTool;

namespace TickVibe
{
    public partial class USBlog : UserControl
    {
        public USBlog()
        {
            InitializeComponent();
        }

        private void USBlog_Load(object sender, EventArgs e)
        {
            lblBlogNameShow.Text = _Title;
            lblCategoryNameShow.Text = _Categore;
            lblStatusBlogShow.Text = _Status;
            RatingStarBlogPage.Value = _Rating;
            lblContentShow.Text = _Content;
            lblAuthorShow.Text = _Author;
            lblCreatedAtShow.Text = _CreatedAt;
            lblImagepath.Text = _imagePath;

        }

        public string _Title;
        public string _Categore;
        public string _Status;
        public int _Rating;
        public string _Content;
        public string _Author;
        public string _CreatedAt;
        public string _imagePath;
        public string _BlogCode;
        public string _CreatedBy;

        public USBlog(USBlog obj)
        {
            _imagePath = obj._imagePath;
            _Title = obj._Title;
            _Categore = obj._Categore;
            _Status = obj._Status;
            _Rating = obj._Rating;
            _Content = obj._Content;
            _Author = obj._Author;
            _CreatedAt = obj._CreatedAt;
        }


        //[Category("Custom Props")]
        //public string Title
        //{
        //    get { return _Title; }
        //    set { _Title = value;  lblBlogNameShow.Text = value; }
        //}
        //[Category("Custom Props")]
        //public string Category
        //{
        //    get { return _Categore; }
        //    set { _Categore = value;lblCategoryNameShow.Text = value; }
        //}
        //[Category("Custom Props")]
        //public string Status
        //{
        //    get { return _Status; }
        //    set { _Status = value;lblStatusBlogShow.Text = value; }
        //}
        //[Category("Custom Props")]
        //public int Rating
        //{
        //    get { return _Rating; }
        //    set { _Rating = value; RatingStarBlogPage.Value = value; }
        //}
        //[Category("Custom Props")]
        //public string Content
        //{
        //    get { return _Content; }
        //    set { _Content = value; lblContentShow.Text = value; }
        //}
        //[Category("Custom Props")]
        //public string Author
        //{
        //    get { return _Author; }
        //    set { _Author = value;lblAuthorShow.Text = value; }
        //}
        //[Category("Custom Props")]
        //public string CreatedAt
        //{
        //    get { return _CreatedAt; } 
        //    set { _CreatedAt = value;lblCreatedAtShow.Text = value; }
        //}

        //public string imagePath
        //{
        //    get { return _imagePath; }

        //    set { _imagePath = value; lblImagepath.Text = value; }
        //}

        private void USBlog_MouseEnter(object sender, EventArgs e)
        {
            this.BackColor = Color.Silver;
        }

        private void USBlog_MouseLeave(object sender, EventArgs e)
        {
            this.BackColor = Color.White;
        }

        private void PBBlogEdit_Click(object sender, EventArgs e)
        {
            frmEditBlogPostAL obj = new frmEditBlogPostAL(_Title, _Categore, _Author, _Content,_imagePath,_BlogCode);
            obj.Show();
        }

        private void siticonePictureBox1_Click(object sender, EventArgs e)
        {
            //this.Delete();
        }

        private void USBlog_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            frmBlogPageAL obj = new frmBlogPageAL(_Title, _Categore, _Status, _Rating, _Author, _CreatedAt, _Content,_imagePath, _BlogCode, _CreatedBy);
            obj.Show();
        }

        private void RatingStarBlogPage_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
