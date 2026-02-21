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
    public partial class frmNotificationAL : Form
    {
        public frmNotificationAL()
        {
            InitializeComponent();
        }

        private void frmNotificationAL_Load(object sender, EventArgs e)
        {
            clsTeamLeader obj = new clsTeamLeader();
            //lblShowNotification.Text = obj.GetLatestNotificationMessage();

           
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
