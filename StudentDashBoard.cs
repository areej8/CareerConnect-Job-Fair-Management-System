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
    public partial class StudentDashBoard : Form
    {
        private string userId;
        public StudentDashBoard(string userId)
        {
            InitializeComponent();
            this.userId = userId;
        }

        private void StudentDaskBoard_Load(object sender, EventArgs e)
        {

        }

        private void StudentDaskBoard_Paint(object sender, PaintEventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StudentSearchComp searchCompany = new StudentSearchComp(userId);
            this.Hide();
            searchCompany.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentManageProfile Setprofile = new StudentManageProfile(userId);
            this.Hide();
            Setprofile.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            JobFairEvent jobFairEvents = new JobFairEvent(userId);
            this.Hide();
            jobFairEvents.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Interviews intt = new Interviews(userId);
            this.Hide();
            intt.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            rateinterview intt = new rateinterview(userId);
            this.Hide();
            intt.ShowDialog();
        }
    }
}
