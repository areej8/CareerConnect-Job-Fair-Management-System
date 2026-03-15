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
    public partial class ResourceUsageMetricsForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

        public ResourceUsageMetricsForm()
        {
            InitializeComponent();
            LoadResourceUsageMetrics();
        }
        private void LoadResourceUsageMetrics()
        {
            string query = @"
                SELECT 
                    BC.CoordinatorID,
                    BC.CoordinatorName,
                    COUNT(B.BoothID) AS TotalBoothsHandled,
                    SUM(CASE B.BoothSize
                            WHEN 'Small' THEN 1
                            WHEN 'Medium' THEN 2
                            WHEN 'Large' THEN 3
                            ELSE 0
                        END) AS TotalBoothSpaceUnits,
                    COUNT(B.BoothID) * 2 AS ApproxCoordinatorHours
                FROM 
                    Booth B
                JOIN 
                    BoothCoordinator BC ON B.CoordinatorID = BC.CoordinatorID
                GROUP BY 
                    BC.CoordinatorID, BC.CoordinatorName
                ORDER BY 
                    TotalBoothSpaceUnits DESC;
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
                MessageBox.Show("Error loading resource usage metrics: " + ex.Message);
            }
        }
        private void ResourceUsageMetricsForm_Load(object sender, EventArgs e)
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
            sfd.FileName = "ResourceUsageMetricsReport.csv";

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
    }
}
