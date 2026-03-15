using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentScreens
{
    public partial class RecruitorDashBoard : Form
    {
        private string userid;
        public RecruitorDashBoard(string userid)
        {
            InitializeComponent();
            this.userid = userid;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            JobPosting SetJobPost = new JobPosting(userid);
            this.Hide();
            SetJobPost.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            CompanyManageProfile Setprofile = new CompanyManageProfile(userid);
            this.Hide();
            Setprofile.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            CheckApplications CheckApp = new CheckApplications(userid);
            this.Hide();
            CheckApp.ShowDialog();

        }
    }
}
