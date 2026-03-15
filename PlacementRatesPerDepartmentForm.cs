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
    public partial class PlacementRatesPerDepartmentForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-6PPJLB2\\SQLEXPRESS;Initial Catalog=JobFairManagement;Integrated Security=True;Encrypt=False;";

        public PlacementRatesPerDepartmentForm()
        {
            InitializeComponent();
            LoadPlacementRates();
        }
        private void LoadPlacementRates()
        {
            string query = @"
                SELECT 
                    D.DeptName,
                    COUNT(DISTINCT CASE WHEN A.ApplicationStatus = 'Accepted' THEN S.UserID END) AS StudentsPlaced,
                    COUNT(DISTINCT S.UserID) AS StudentsParticipated,
                    CAST(COUNT(DISTINCT CASE WHEN A.ApplicationStatus = 'Accepted' THEN S.UserID END) AS FLOAT) /
                    NULLIF(COUNT(DISTINCT S.UserID), 0) * 100 AS PlacementRate
                FROM 
                    Department D
                JOIN 
                    Student S ON D.DeptID = S.DepID
                LEFT JOIN 
                    Applications A ON A.St_userID = S.UserID
                GROUP BY 
                    D.DeptName
                ORDER BY 
                    PlacementRate DESC;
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
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void PlacementRatesPerDepartmentForm_Load(object sender, EventArgs e)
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
