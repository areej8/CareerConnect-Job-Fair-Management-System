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
    public partial class Admin : Form
    {
        private int adminId;
        public Admin()
        {
            InitializeComponent();
        }
        public Admin(int AdminID)
        {
            InitializeComponent();
            this.adminId = AdminID;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ReportsDashboard reports = new ReportsDashboard();
            this.Hide();
            reports.ShowDialog();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            CheckRegistrations Goto = new CheckRegistrations(adminId);
            this.Hide();
            Goto.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ManageEvent Goto = new ManageEvent(adminId);
            this.Hide();
            Goto.ShowDialog();
        }
    }
}
