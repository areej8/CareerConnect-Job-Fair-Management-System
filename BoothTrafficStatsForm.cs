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
    public partial class BoothTrafficStatsForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-6PPJLB2\\SQLEXPRESS;Initial Catalog=JobFairManagement;Integrated Security=True;Encrypt=False;";

        public BoothTrafficStatsForm()
        {
            InitializeComponent();
            LoadBoothTrafficStats();
        }
        private void LoadBoothTrafficStats()
        {
            string query = @"
                SELECT 
                    B.BoothID,
                    B.BoothLocation,
                    COUNT(BV.VisitID) AS TotalVisits
                FROM 
                    Booth B
                LEFT JOIN 
                    BoothVisit BV ON B.BoothID = BV.BoothID
                GROUP BY 
                    B.BoothID, B.BoothLocation
                ORDER BY 
                    TotalVisits DESC;
            ";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void BoothTrafficStatsForm_Load(object sender, EventArgs e)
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
