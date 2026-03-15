using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentScreens
{
    public partial class CheckApplications : Form
    {
        private string recruiterId;
        private readonly string[] validStatuses = { "Submitted", "In Review", "Rejected", "Accepted", "Interview Scheduled" };

        public CheckApplications(string recruiterId)
        {
            InitializeComponent();
            this.recruiterId = recruiterId;

            this.Load += new EventHandler(CheckApplications_Load);
        }

        private void CheckApplications_Load(object sender, EventArgs e)
        {
            try
            {
                SetupDataGridView();

                // load the data
                LoadApplications();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing form: " + ex.Message);
            }
        }

        private void SetupDataGridView()
        {
            dataGridView1.Columns.Clear();

            dataGridView1.AutoGenerateColumns = false;

            dataGridView1.Columns.Add(CreateTextColumn("ApplicationID", "Application ID"));
            dataGridView1.Columns.Add(CreateTextColumn("JobID", "Job ID"));
            dataGridView1.Columns.Add(CreateTextColumn("StudentID", "Student ID"));
            dataGridView1.Columns.Add(CreateTextColumn("GPA", "GPA"));
            dataGridView1.Columns.Add(CreateTextColumn("CurrentSemester", "Current Semester"));
            dataGridView1.Columns.Add(CreateTextColumn("CertificateName", "Certificate"));
            dataGridView1.Columns.Add(CreateTextColumn("IssuingOrganization", "Issuing Organization"));
            dataGridView1.Columns.Add(CreateTextColumn("Department", "Department"));
            dataGridView1.Columns.Add(CreateTextColumn("ApplicationStatus", "Current Status"));

            DataGridViewComboBoxColumn statusCombo = new DataGridViewComboBoxColumn();
            statusCombo.HeaderText = "Update Status";
            statusCombo.Name = "ApplicationStatusCombo";
            statusCombo.Items.AddRange(validStatuses);
            dataGridView1.Columns.Add(statusCombo);
        }

        private DataGridViewTextBoxColumn CreateTextColumn(string name, string header)
        {
            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = name;
            col.HeaderText = header;
            col.DataPropertyName = name; 
            col.ReadOnly = true;
            return col;
        }

        private void LoadApplications()
        {
            string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";
            string query = @"
                SELECT 
                    A.ApplicationID,
                    A.JobID,
                    A.St_userID AS StudentID,
                    S.GPA,
                    S.CurrentSemester,
                    S.CertificateName,
                    S.IssuingOrganization,
                    D.DeptName AS Department,
                    A.ApplicationStatus
                FROM Applications A
                JOIN Student S ON A.St_userID = S.UserID
                JOIN Department D ON S.DepID = D.DeptID
                WHERE A.Re_userID = @Re_userID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@Re_userID", recruiterId);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Set the DataSource
                    dataGridView1.DataSource = dt;

                    // Now manually set the ComboBox values
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow && row.Cells["ApplicationStatus"].Value != null)
                        {
                            string currentStatus = row.Cells["ApplicationStatus"].Value.ToString();

                            // Set the combo box default selection to match current status
                            if (Array.IndexOf(validStatuses, currentStatus) >= 0)
                            {
                                row.Cells["ApplicationStatusCombo"].Value = currentStatus;
                            }
                            else
                            {
                                // If current status not in valid list, default to "Submitted"
                                row.Cells["ApplicationStatusCombo"].Value = "Submitted";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading applications: " + ex.Message + "\n\nStack Trace: " + ex.StackTrace);
            }
        }

        private void buttonApprove_Click(object sender, EventArgs e)
        {
            UpdateApplicationStatus("Accepted");
        }

        private void buttonReject_Click(object sender, EventArgs e)
        {
            UpdateApplicationStatus("Rejected");
        }

        private void UpdateApplicationStatus(string newStatus)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to update.");
                return;
            }

            try
            {
                int applicationID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ApplicationID"].Value);

                string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";
                string query = "UPDATE Applications SET ApplicationStatus = @Status WHERE ApplicationID = @AppID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@AppID", applicationID);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show($"Application has been {newStatus.ToLower()}.");

                    // Reload to show updated data
                    LoadApplications();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating application: " + ex.Message);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // Bulk update button
            string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    int updatedCount = 0;

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;

                        // Make sure we have valid values
                        if (row.Cells["ApplicationID"].Value == null ||
                            row.Cells["ApplicationStatusCombo"].Value == null)
                            continue;

                        int applicationId = Convert.ToInt32(row.Cells["ApplicationID"].Value);
                        string newStatus = row.Cells["ApplicationStatusCombo"].Value.ToString();
                        string currentStatus = row.Cells["ApplicationStatus"].Value.ToString();

                        // Only update if status changed
                        if (newStatus != currentStatus)
                        {
                            string query = "UPDATE Applications SET ApplicationStatus = @status WHERE ApplicationID = @id";

                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@status", newStatus);
                                cmd.Parameters.AddWithValue("@id", applicationId);
                                cmd.ExecuteNonQuery();
                                updatedCount++;
                            }
                        }
                    }

                    if (updatedCount > 0)
                        MessageBox.Show($"{updatedCount} application statuses updated successfully!");
                    else
                        MessageBox.Show("No changes detected to update.");

                    // Reload to show updated data
                    LoadApplications();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating statuses: " + ex.Message + "\n\nStack Trace: " + ex.StackTrace);
            }
        }

        // Keep the other event handlers
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
    }
}