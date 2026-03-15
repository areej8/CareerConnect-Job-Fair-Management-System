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
    public partial class PeakCheckInHoursForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-6PPJLB2\\SQLEXPRESS;Initial Catalog=JobFairManagement;Integrated Security=True;Encrypt=False;";

        public PeakCheckInHoursForm()
        {
            InitializeComponent();
            LoadPeakParticipationStats();
        }
        private void LoadPeakParticipationStats()
        {
            string query = @"
        WITH HourlyCheckins AS (
            SELECT 
                DATEPART(HOUR, CheckInTime) AS CheckInHour,
                COUNT(*) AS TotalCheckIns
            FROM 
                Checkin
            GROUP BY 
                DATEPART(HOUR, CheckInTime)
        )
        SELECT 
            CheckInHour,
            TotalCheckIns
        FROM 
            HourlyCheckins
        WHERE 
            TotalCheckIns = (
                SELECT MAX(TotalCheckIns) FROM HourlyCheckins
            );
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

        private void PeakCheckInHoursForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ReportsDashboard reportsDashboard = new ReportsDashboard();
            this.Hide();
            reportsDashboard.Show();
        }
    }
}
