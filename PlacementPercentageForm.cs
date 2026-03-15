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
    public partial class PlacementPercentageForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-6PPJLB2\\SQLEXPRESS;Initial Catalog=JobFairManagement;Integrated Security=True;Encrypt=False;";

        public PlacementPercentageForm()
        {
            InitializeComponent();
            LoadPlacementReport();
        }
        private void LoadPlacementReport()
        {
            string query = @"
                SELECT 
                    COUNT(DISTINCT CASE WHEN A.ApplicationStatus = 'Accepted' THEN A.St_userID END) AS StudentsHired,
                    COUNT(DISTINCT A.St_userID) AS StudentsParticipated,
                    CAST(COUNT(DISTINCT CASE WHEN A.ApplicationStatus = 'Accepted' THEN A.St_userID END) AS FLOAT) / 
                    NULLIF(COUNT(DISTINCT A.St_userID), 0) * 100 AS PlacementPercentage
                FROM 
                    Applications A;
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
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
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
