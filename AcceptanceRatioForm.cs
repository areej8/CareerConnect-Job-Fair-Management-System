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
    public partial class AcceptanceRatioForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-6PPJLB2\\SQLEXPRESS;Initial Catalog=JobFairManagement;Integrated Security=True;Encrypt=False;";
       
        public AcceptanceRatioForm()
        {
            InitializeComponent();
            LoadAcceptanceRatios();
        }
        private void LoadAcceptanceRatios()
        {
            string query = @"
                SELECT 
                    C.CompanyName,
                    COUNT(A.ApplicationID) AS TotalApplications,
                    SUM(CASE WHEN A.ApplicationStatus = 'Accepted' THEN 1 ELSE 0 END) AS AcceptedOffers,
                    CAST(SUM(CASE WHEN A.ApplicationStatus = 'Accepted' THEN 1 ELSE 0 END) AS FLOAT) / 
                    NULLIF(COUNT(A.ApplicationID), 0) AS AcceptanceRatio
                FROM 
                    Applications A
                JOIN 
                    JobPost JP ON A.JobID = JP.JobID
                JOIN 
                    Company C ON JP.CompanyID = C.CompanyID
                GROUP BY 
                    C.CompanyName
                ORDER BY 
                    AcceptanceRatio DESC;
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
        private void AcceptanceRatioForm_Load(object sender, EventArgs e)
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
