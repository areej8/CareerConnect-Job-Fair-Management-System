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
    public partial class ReportsDashboard : Form
    {
        public ReportsDashboard()
        {
            InitializeComponent();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            PlacementRatesPerDepartment placementRatesPerDepartment = new PlacementRatesPerDepartment();
            this.Hide();
            placementRatesPerDepartment.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ReprtForm1 frm = new ReprtForm1();
            this.Hide();
            frm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GPADistributionReportForm frm = new GPADistributionReportForm();
            this.Hide();
            frm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            TopSkillsForm frm = new TopSkillsForm();
            this.Hide();
            frm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            InterviewsPerCompanyForm frm = new InterviewsPerCompanyForm();
            this.Hide();
            frm.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AcceptanceRatioForm frm = new AcceptanceRatioForm();
            this.Hide();
            frm.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            RecruiterRatingsForm frm = new RecruiterRatingsForm();
            this.Hide();
            frm.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            PlacementPercentageForm frm = new PlacementPercentageForm();
            this.Hide();
            frm.ShowDialog();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            AverageSalaryForm frm = new AverageSalaryForm();
            this.Hide();
            frm.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            BoothTrafficStatsForm frm = new BoothTrafficStatsForm();
            this.Hide();
            frm.ShowDialog();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            PeakCheckInHoursForm frm = new PeakCheckInHoursForm();
            this.Hide();
            frm.ShowDialog();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            ResourceUsageMetricsForm frm = new ResourceUsageMetricsForm();
            this.Hide();
            frm.ShowDialog();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Admin admin = new Admin();
            this.Hide();
            admin.ShowDialog();
        }
    }
}
