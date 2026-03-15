using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;

namespace StudentScreens
{
    public partial class JobFairEvent : Form
    {
        private string userId;
        string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

        public JobFairEvent(string userId)
        {
            InitializeComponent();
            this.userId = userId;
            LoadJobFairEvents(); 
        }

        private void JobFairEvents_Load(object sender, EventArgs e)
        {
            LoadJobFairEvents();
        }

        private void LoadJobFairEvents()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT EventID, Venue, EventDate, EventSpace, Staff, AdminID FROM JobFairEvent";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                //MessageBox.Show("Rows loaded: " + table.Rows.Count); // Debug statement

                    if (table.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = table;

                        // Add Apply button column if not already added
                        if (!dataGridView1.Columns.Contains("ApplyColumn"))
                        {
                            DataGridViewButtonColumn applyButton = new DataGridViewButtonColumn();
                            applyButton.HeaderText = "Apply";
                            applyButton.Name = "ApplyColumn";
                            applyButton.Text = "Apply";
                            applyButton.UseColumnTextForButtonValue = true;
                            dataGridView1.Columns.Add(applyButton);

                //            MessageBox.Show("Apply button column added."); // Debug statement
                        }
                    }
                    else
                    {
                        MessageBox.Show("No data found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "ApplyColumn")
            {
                try
                {
                    int eventId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["EventID"].Value);
                    MessageBox.Show($"Applied to Job Fair Event ID: {eventId}"); // Confirmation popup
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error applying to event: " + ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            StudentDashBoard studentDaskBoard = new StudentDashBoard(userId);
            this.Hide();
            studentDaskBoard.ShowDialog();
        }
    }
}
