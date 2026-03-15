using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentScreens
{
    public partial class InterviewsPerCompanyForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-6PPJLB2\\SQLEXPRESS;Initial Catalog=JobFairManagement;Integrated Security=True;Encrypt=False;";
        
        public InterviewsPerCompanyForm()
        {
            InitializeComponent();
            LoadInterviewReport();
        }
        private void LoadInterviewReport()
        {
            string query = @"
                SELECT 
                    C.CompanyName,
                    COUNT(*) AS TotalInterviews
                FROM 
                    Interview I
                JOIN 
                    Recruiter R ON I.Re_userID = R.UserID
                JOIN 
                    Company C ON R.CompanyID = C.CompanyID
                WHERE 
                    I.InterviewStatus = 'Completed'
                GROUP BY 
                    C.CompanyName
                ORDER BY 
                    TotalInterviews DESC;
            ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table;
            }
        }
        private void InterviewsPerCompanyForm_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ReportsDashboard reportsDashboard = new ReportsDashboard();
            this.Hide();
            reportsDashboard.ShowDialog();
        }
    }
}
