using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;

namespace StudentScreens
{
    public partial class StudentSearchComp : Form
    {
        private string userid;

        public StudentSearchComp(string userId)
        {
            InitializeComponent();
            this.userid = userId;
            LoadJobPosts(); // Load data when form initializes
        }

        private void StudentSearchComp_Load(object sender, EventArgs e)
        {
            LoadJobPosts();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "ApplyColumn") // Column where user clicks
            {
                try
                {
                    int jobId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["JobID"].Value);
                    string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        // Step 1: Check if the user has already applied for the job
                        string checkQuery = "SELECT COUNT(*) FROM Applications WHERE JobID = @JobID AND St_userID = @St_userID";
                        SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                        checkCmd.Parameters.AddWithValue("@JobID", jobId);
                        checkCmd.Parameters.AddWithValue("@St_userID", userid);

                        int exists = (int)checkCmd.ExecuteScalar();

                        if (exists > 0)
                        {
                            MessageBox.Show("You have already applied to this job.");
                            return;
                        }

                        string recruiterQuery = @"
                        SELECT r.UserID
                        FROM JobPost j
                        JOIN Company c ON j.CompanyID = c.CompanyID 
                        JOIN Recruiter r ON c.CompanyID = r.CompanyID
                        WHERE j.JobID = @JobID";

                        SqlCommand recruiterCmd = new SqlCommand(recruiterQuery, conn);
                        recruiterCmd.Parameters.AddWithValue("@JobID", jobId);

                        object result = recruiterCmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("Recruiter not found for this job post.");
                            return;
                        }

                        string reUserId = result.ToString();


                        // Step 3: Insert the application
                        string insertQuery = @"
                        INSERT INTO Applications 
                        (JobID, St_userID, Re_userID, SubmissionDate, ApplicationStatus) 
                        VALUES 
                        (@JobID, @St_userID, @Re_userID, @ApplyDate, @Status)";

                        SqlCommand cmd = new SqlCommand(insertQuery, conn);
                        cmd.Parameters.AddWithValue("@JobID", jobId);
                        cmd.Parameters.AddWithValue("@St_userID", userid);
                        cmd.Parameters.AddWithValue("@Re_userID", reUserId);
                        cmd.Parameters.AddWithValue("@ApplyDate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Status", "Submitted");

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Application submitted successfully!");

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error applying for job: " + ex.Message);
                }
            }
        }

        private void LoadJobPosts()
        {
            string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            j.JobID,
                            j.JobType,
                            j.SalaryRange,
                            j.PostDate,
                            j.ExpiryDate,
                            c.CompanyName
                        FROM JobPost j
                        JOIN Company c ON j.CompanyID = c.CompanyID";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;

                    if (!dataGridView1.Columns.Contains("ApplyColumn"))
                    {
                        DataGridViewButtonColumn applyButton = new DataGridViewButtonColumn();
                        applyButton.HeaderText = "Apply";
                        applyButton.Name = "ApplyColumn";
                        applyButton.Text = "Apply";
                        applyButton.UseColumnTextForButtonValue = true;
                        dataGridView1.Columns.Add(applyButton);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading job posts: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

            string jobType = textBox2.Text.Trim();
            string salaryRange = textBox3.Text.Trim();
            string companyName = textBox4.Text.Trim();
            string skill = textBox1.Text.Trim();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    StringBuilder query = new StringBuilder(@"
                        SELECT 
                            j.JobID,
                            j.JobType,
                            j.SalaryRange,
                            j.PostDate,
                            j.ExpiryDate,
                            c.CompanyName
                        FROM JobPost j
                        JOIN Company c ON j.CompanyID = c.CompanyID
                        LEFT JOIN JobSkill js ON j.JobID = js.JobID
                        WHERE 1=1");

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;

                    if (!string.IsNullOrEmpty(jobType))
                    {
                        query.Append(" AND j.JobType LIKE @JobType");
                        cmd.Parameters.AddWithValue("@JobType", "%" + jobType + "%");
                    }

                    if (!string.IsNullOrEmpty(salaryRange))
                    {
                        query.Append(" AND j.SalaryRange LIKE @SalaryRange");
                        cmd.Parameters.AddWithValue("@SalaryRange", "%" + salaryRange + "%");
                    }

                    if (!string.IsNullOrEmpty(companyName))
                    {
                        query.Append(" AND c.CompanyName LIKE @CompanyName");
                        cmd.Parameters.AddWithValue("@CompanyName", "%" + companyName + "%");
                    }

                    if (!string.IsNullOrEmpty(skill))
                    {
                        query.Append(" AND js.ReqSkills LIKE @Skill");
                        cmd.Parameters.AddWithValue("@Skill", "%" + skill + "%");
                    }

                    cmd.CommandText = query.ToString();

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during search: " + ex.Message);
            }
        }
    
            private void textBox1_TextChanged(object sender, EventArgs e) { }
            private void textBox2_TextChanged(object sender, EventArgs e) { }
            private void textBox3_TextChanged(object sender, EventArgs e) { }
            private void textBox4_TextChanged(object sender, EventArgs e) { }
            private void textBox5_TextChanged(object sender, EventArgs e) { }
            private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
            private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        }
    }