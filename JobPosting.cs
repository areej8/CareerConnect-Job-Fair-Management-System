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
    
    public partial class JobPosting : Form
    {
        private int jobbID;
        private string re_userID;
        public JobPosting(string re_userid)
        {
            InitializeComponent();
            this.re_userID = re_userid;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            RecruitorDashBoard Goto = new RecruitorDashBoard(re_userID);
            this.Hide();
            Goto.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

            string jobType = textBox2.Text.Trim();
            string jobDescription = richTextBox1.Text.Trim();
            string salaryRange = textBox3.Text.Trim();
            string companyName = textBox4.Text.Trim();
            string skillsInput = textBox5.Text.Trim();
            string postDateInput = textBox6.Text.Trim();
            string expiryDateInput = textBox7.Text.Trim();

            // Validate required fields
            if (string.IsNullOrWhiteSpace(jobType) || string.IsNullOrWhiteSpace(companyName) ||
                string.IsNullOrWhiteSpace(postDateInput) || string.IsNullOrWhiteSpace(expiryDateInput))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            if (!DateTime.TryParse(postDateInput, out DateTime postDate) ||
                !DateTime.TryParse(expiryDateInput, out DateTime expiryDate))
            {
                MessageBox.Show("Please enter valid dates.");
                return;
            }

            if (expiryDate <= DateTime.Now)
            {
                MessageBox.Show("Expiry date must be in the future.");
                return;
            }

            string[] skills = skillsInput.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                         .Select(s => s.Trim()).ToArray();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Step 1: Get CompanyID
                    string getCompanyIDQuery = "SELECT CompanyID FROM Company WHERE CompanyName = @CompanyName";
                    SqlCommand getCompanyCmd = new SqlCommand(getCompanyIDQuery, conn);
                    getCompanyCmd.Parameters.AddWithValue("@CompanyName", companyName);

                    object companyIDObj = getCompanyCmd.ExecuteScalar();

                    if (companyIDObj == null)
                    {
                        MessageBox.Show("Company not found. Please check the company name.");
                        return;
                    }

                    int companyID = Convert.ToInt32(companyIDObj);

                    // Step 2: Insert into JobPost
                    string insertJobPostQuery = @"
                INSERT INTO JobPost (JobType, JobDescription, SalaryRange, PostDate, ExpiryDate, CompanyID) 
                VALUES (@JobType, @JobDescription, @SalaryRange, @PostDate, @ExpiryDate, @CompanyID);
                SELECT SCOPE_IDENTITY();";

                    SqlCommand insertJobPostCmd = new SqlCommand(insertJobPostQuery, conn);
                    insertJobPostCmd.Parameters.AddWithValue("@JobType", jobType);
                    insertJobPostCmd.Parameters.AddWithValue("@JobDescription", jobDescription);
                    insertJobPostCmd.Parameters.AddWithValue("@SalaryRange", salaryRange);
                    insertJobPostCmd.Parameters.AddWithValue("@PostDate", postDate);
                    insertJobPostCmd.Parameters.AddWithValue("@ExpiryDate", expiryDate);
                    insertJobPostCmd.Parameters.AddWithValue("@CompanyID", companyID);

                    int jobID = Convert.ToInt32(insertJobPostCmd.ExecuteScalar());

                    // Step 3: Insert multiple skills
                    foreach (string skill in skills)
                    {
                        if (!string.IsNullOrWhiteSpace(skill))
                        {
                            string insertSkillQuery = "INSERT INTO JobSkill (JobID, ReqSkills) VALUES (@JobID, @Skill)";
                            SqlCommand insertSkillCmd = new SqlCommand(insertSkillQuery, conn);
                            insertSkillCmd.Parameters.AddWithValue("@JobID", jobID);
                            insertSkillCmd.Parameters.AddWithValue("@Skill", skill);
                            insertSkillCmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Job post added successfully!");
                    this.jobbID = jobID;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

      

        private void label9_Click(object sender, EventArgs e)
        {

        }

    
        private void button2_Click(object sender, EventArgs e)
        {

            InterviewSlots Goto = new InterviewSlots(re_userID,jobbID);
            this.Hide();
            Goto.ShowDialog();
        }
    }
}
