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
    public partial class AcceptanceRatioForm : Form
    {
        private string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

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

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.DataSource == null || dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No data available to download!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (.csv)|.csv";
            sfd.FileName = "AcceptanceRatioReport.csv";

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
