using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentScreens
{
    public partial class AverageSalaryForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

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

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.DataSource == null || dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No data available to download!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (.csv)|.csv";
            sfd.FileName = "AverageSalaryReport.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        // Write headers
                        for (int i = 0; i < dataGridView1.Columns.Count; i++)
                        {
                            sw.Write(dataGridView1.Columns[i].HeaderText);
                            if (i < dataGridView1.Columns.Count - 1)
                                sw.Write(",");
                        }
                        sw.WriteLine();

                        // Write rows
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                                {
                                    sw.Write(row.Cells[i].Value?.ToString());
                                    if (i < dataGridView1.Columns.Count - 1)
                                        sw.Write(",");
                                }
                                sw.WriteLine();
                            }
                        }
                    }

                    MessageBox.Show("Report downloaded successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving file: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
