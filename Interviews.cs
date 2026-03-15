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
    public partial class Interviews : Form
    {
        private string userid;
        // Corrected connection string format
        private SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-3EN45UN\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;");

        public Interviews(string userid)
        {
            InitializeComponent();
            this.userid = userid;

            // Test the connection on form load
            TestDatabaseConnection();
        }

        private void TestDatabaseConnection()
        {
            try
            {
                con.Open();
                MessageBox.Show("Database connection successful!", "Connection Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
                con.Close();
            }
            catch (SqlException ex)
            {
                string errorMessage = "Database connection failed.\n\n";

                // Provide more specific information based on the error number
                switch (ex.Number)
                {
                    case 53: // Server not found
                        errorMessage += "The server was not found. Please verify the server name.";
                        break;
                    case 4060: // Invalid database
                        errorMessage += "The database 'JobFairManagement' does not exist or you don't have permission to access it.";
                        break;
                    case 18456: // Login failed
                        errorMessage += "Login failed. Please check your authentication settings.";
                        break;
                    case 26: // Error locating server/instance
                        errorMessage += "Error locating SQL Server instance. Make sure SQL Server is running and the instance name is correct.";
                        break;
                    default:
                        errorMessage += ex.Message;
                        break;
                }

                errorMessage += "\n\nConnection string: " + con.ConnectionString;
                MessageBox.Show(errorMessage, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RateInterviews_Load(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void LoadApplications()
        {
           // string studentId = LoginForm.UserID; // assuming this holds the logged-in student ID
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;"))
            {
                con.Open();
                string query = "SELECT ApplicationID, ApplicationStatus, JobID, Re_userID FROM Applications WHERE St_userID = @StudentID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StudentID", userid);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable applications = new DataTable();
                adapter.Fill(applications);

                dataGridView1.DataSource = applications;

                // Ensure SlotSelector column exists
                if (!dataGridView1.Columns.Contains("SlotSelector"))
                {
                    DataGridViewComboBoxColumn slotColumn = new DataGridViewComboBoxColumn
                    {
                        HeaderText = "Select Slot",
                        Name = "SlotSelector"
                    };
                    dataGridView1.Columns.Add(slotColumn);
                }

                // Loop through each application row
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string recruiterId = row.Cells["Re_userID"].Value?.ToString();
                        int jobId = Convert.ToInt32(row.Cells["JobID"].Value);

                        DataTable slots = GetAvailableSlots(recruiterId, jobId);

                        // Debug info
                       // MessageBox.Show($"Recruiter: {recruiterId}, JobID: {jobId}, Slots Found: {slots.Rows.Count}");

                        if (slots.Rows.Count > 0)
                        {
                            DataGridViewComboBoxCell comboCell = new DataGridViewComboBoxCell
                            {
                                DataSource = slots,
                                DisplayMember = "SlotDisplay",
                                ValueMember = "SlotID"
                            };
                            row.Cells["SlotSelector"] = comboCell;
                        }
                        else
                        {
                            // Show placeholder text if no slots found
                            DataGridViewTextBoxCell noSlotCell = new DataGridViewTextBoxCell
                            {
                                Value = "No Slots Available"
                            };
                            row.Cells["SlotSelector"] = noSlotCell;
                        }
                    }
                }
            }
        }



        private DataTable GetAvailableSlots(string recruiterId, int jobId)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;"))
            {
                con.Open();
                string query = @"SELECT SlotID, 
                                CAST(SlotDate AS varchar) + ' ' + 
                                LEFT(CONVERT(varchar, StartTime, 108), 5) + '-' + 
                                LEFT(CONVERT(varchar, EndTime, 108), 5) AS SlotDisplay 
                         FROM InterviewSlots 
                         WHERE Re_userID = @Re_userID AND JobID = @JobID AND IsBooked = 0";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Re_userID", recruiterId);
                cmd.Parameters.AddWithValue("@JobID", jobId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }



        // Rest of the code remains the same...
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "ConfirmBtn")
            {
                int applicationId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ApplicationID"].Value);
                int jobId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["JobID"].Value);
                string recruiterId = dataGridView1.Rows[e.RowIndex].Cells["Re_userID"].Value.ToString();

                DataGridViewComboBoxCell slotCell = (DataGridViewComboBoxCell)dataGridView1.Rows[e.RowIndex].Cells["SlotSelector"];
                if (slotCell.Value == null)
                {
                    MessageBox.Show("Please select a slot first.");
                    return;
                }

                int selectedSlotId = Convert.ToInt32(slotCell.Value);

                try
                {
                    con.Open();

                    SqlCommand getSlotCmd = new SqlCommand("SELECT SlotDate, StartTime FROM InterviewSlots WHERE SlotID = @slotId", con);
                    getSlotCmd.Parameters.AddWithValue("@slotId", selectedSlotId);

                    SqlDataReader reader = getSlotCmd.ExecuteReader();
                    DateTime slotTime = DateTime.MinValue;

                    if (reader.Read())
                    {
                        DateTime date = Convert.ToDateTime(reader["SlotDate"]);
                        TimeSpan startTime = (TimeSpan)reader["StartTime"];
                        slotTime = date.Add(startTime);
                    }
                    reader.Close();

                    // Insert into Interview
                    SqlCommand insertCmd = new SqlCommand(@"
                        INSERT INTO Interview (InterviewStatus, TimeSlot, JobID, St_userID, Re_userID)
                        VALUES ('Scheduled', @timeSlot, @jobID, @studentID, @recruiterID);", con);
                    insertCmd.Parameters.AddWithValue("@timeSlot", slotTime);
                    insertCmd.Parameters.AddWithValue("@jobID", jobId);
                    insertCmd.Parameters.AddWithValue("@studentID", userid);
                    insertCmd.Parameters.AddWithValue("@recruiterID", recruiterId);
                    insertCmd.ExecuteNonQuery();

                    // Mark slot as booked
                    SqlCommand updateCmd = new SqlCommand("UPDATE InterviewSlots SET IsBooked = 1 WHERE SlotID = @slotId", con);
                    updateCmd.Parameters.AddWithValue("@slotId", selectedSlotId);
                    updateCmd.ExecuteNonQuery();

                    MessageBox.Show("Interview Scheduled Successfully!");
                    dataGridView1.Rows.RemoveAt(e.RowIndex); // remove the row after confirming
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error confirming interview: " + ex.Message, "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                var slotCell = row.Cells["SlotSelector"];

                if (slotCell is DataGridViewComboBoxCell comboCell && comboCell.Value != null)
                {
                    try
                    {
                        int applicationId = Convert.ToInt32(row.Cells["ApplicationID"].Value);
                        int jobId = Convert.ToInt32(row.Cells["JobID"].Value);
                        string recruiterId = row.Cells["Re_userID"].Value.ToString();
                        int selectedSlotId = Convert.ToInt32(comboCell.Value);

                        con.Open();

                        // Get slot date and time
                        SqlCommand getSlotCmd = new SqlCommand("SELECT SlotDate, StartTime FROM InterviewSlots WHERE SlotID = @slotId", con);
                        getSlotCmd.Parameters.AddWithValue("@slotId", selectedSlotId);

                        SqlDataReader reader = getSlotCmd.ExecuteReader();
                        DateTime slotTime = DateTime.MinValue;

                        if (reader.Read())
                        {
                            DateTime date = Convert.ToDateTime(reader["SlotDate"]);
                            TimeSpan startTime = (TimeSpan)reader["StartTime"];
                            slotTime = date.Add(startTime);
                        }
                        reader.Close();

                        // Insert into Interview
                        SqlCommand insertCmd = new SqlCommand(@"
                    INSERT INTO Interview (InterviewStatus, TimeSlot, JobID, St_userID, Re_userID)
                    VALUES ('Scheduled', @timeSlot, @jobID, @studentID, @recruiterID);", con);
                        insertCmd.Parameters.AddWithValue("@timeSlot", slotTime);
                        insertCmd.Parameters.AddWithValue("@jobID", jobId);
                        insertCmd.Parameters.AddWithValue("@studentID", userid);
                        insertCmd.Parameters.AddWithValue("@recruiterID", recruiterId);
                        insertCmd.ExecuteNonQuery();

                        // Update slot status
                        SqlCommand updateCmd = new SqlCommand("UPDATE InterviewSlots SET IsBooked = 1 WHERE SlotID = @slotId", con);
                        updateCmd.Parameters.AddWithValue("@slotId", selectedSlotId);
                        updateCmd.ExecuteNonQuery();

                        MessageBox.Show($"Interview scheduled for Application {applicationId}!", "Success");

                        con.Close();
                        // Optionally: remove the row or disable it
                        // dataGridView1.Rows.Remove(row);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error scheduling interview: " + ex.Message);
                        if (con.State == ConnectionState.Open)
                            con.Close();
                    }
                }
            }

            // Optional: Refresh applications if needed
            // LoadApplications();
        }


        // Unused event handlers — safe to keep if linked from designer
        private void label2_Click(object sender, EventArgs e) { }
        private void splitter1_SplitterMoved(object sender, SplitterEventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
    }
}