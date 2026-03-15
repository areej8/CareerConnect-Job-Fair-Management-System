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
    public partial class AverageSalaryForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-6PPJLB2\\SQLEXPRESS;Initial Catalog=JobFairManagement;Integrated Security=True;Encrypt=False;";

        public AverageSalaryForm()
        {
            InitializeComponent();
            LoadAverageSalaryReport();
        }
        private void LoadAverageSalaryReport()
        {
            string query = @"
        SELECT 
            D.DeptName,
            AVG(
                (
                    TRY_CAST(
                        LTRIM(RTRIM(
                            REPLACE(LEFT(SUBSTRING(JP.SalaryRange, 1, CHARINDEX('PKR', JP.SalaryRange)-1), CHARINDEX('-', JP.SalaryRange) - 1), ',', '')
                        )) AS FLOAT
                    ) +
                    TRY_CAST(
                        LTRIM(RTRIM(
                            REPLACE(
                                SUBSTRING(
                                    SUBSTRING(JP.SalaryRange, 1, CHARINDEX('PKR', JP.SalaryRange)-1),
                                    CHARINDEX('-', JP.SalaryRange) + 1,
                                    LEN(JP.SalaryRange)
                                ), ',', ''
                            )
                        )) AS FLOAT
                    )
                ) / 2
            ) AS AverageSalary
        FROM 
            Applications A
        JOIN 
            Student S ON A.St_userID = S.UserID
        JOIN 
            Department D ON S.DepID = D.DeptID
        JOIN 
            JobPost JP ON A.JobID = JP.JobID
        WHERE 
            A.ApplicationStatus = 'Accepted'
            AND JP.SalaryRange LIKE '%-%PKR'
        GROUP BY 
            D.DeptName
        ORDER BY 
            AverageSalary DESC;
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


        private void AverageSalaryForm_Load(object sender, EventArgs e)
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
