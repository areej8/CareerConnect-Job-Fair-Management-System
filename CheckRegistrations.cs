using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentScreens
{

    public partial class CheckRegistrations : Form
    {
        private int currentAdminId;

        // Connection string with your actual database info
        private string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

        public CheckRegistrations(int adminId)
        {
            InitializeComponent();
            currentAdminId = adminId;
            // Configure DataGridView properties for better display
            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            // Improve the appearance and behavior of the DataGridView
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            // Make the DataGridView larger to show more data
            dataGridView1.Location = new System.Drawing.Point(100, 70);
            dataGridView1.Size = new System.Drawing.Size(500, 250);
        }

        private void CheckRegistrations_Load(object sender, EventArgs e)
        {
            LoadPendingApprovals();
        }

        private void LoadPendingApprovals()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT UserName, Email FROM Users WHERE is_approve = 0";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // Check if any records were returned
                    if (dataTable.Rows.Count > 0)
                    {
                        MessageBox.Show($"Found {dataTable.Rows.Count} records to approve", "Success",
                                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dataGridView1.DataSource = dataTable;

                        // Add approve button column if not already present
                        if (!dataGridView1.Columns.Contains("ApproveButton"))
                        {
                            DataGridViewButtonColumn approveButton = new DataGridViewButtonColumn();
                            approveButton.Name = "ApproveButton";
                            approveButton.HeaderText = "Approve";
                            approveButton.Text = "Approve";
                            approveButton.UseColumnTextForButtonValue = true;
                            dataGridView1.Columns.Add(approveButton);
                        }
                    }
                    else
                    {
                        MessageBox.Show("No pending approvals found", "Information",
                                       MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if the clicked cell is the approve button
            if (e.ColumnIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "ApproveButton" && e.RowIndex >= 0)
            {
                // Get user info from the selected row
                string username = dataGridView1.Rows[e.RowIndex].Cells["UserName"].Value.ToString();

                // Ask for confirmation
                DialogResult result = MessageBox.Show($"Are you sure you want to approve user '{username}'?",
                                                    "Confirm Approval",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Update the user's approval status in the database
                    ApproveUser(username);
                }
            }
        }

        private void ApproveUser(string username)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "UPDATE Users SET is_approve = 1, AdminId = @AdminId WHERE UserName = @UserName";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", username);
                        command.Parameters.AddWithValue("@AdminId", currentAdminId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"User '{username}' has been approved successfully by Admin ID {currentAdminId}!",
                                          "Approval Successful",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Information);
                            LoadPendingApprovals();
                        }
                        else
                        {
                            MessageBox.Show($"Failed to approve user '{username}'.",
                                          "Approval Failed",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error approving user: " + ex.Message,
                                   "Database Error",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Error);
                }
            }
        }

    }
}