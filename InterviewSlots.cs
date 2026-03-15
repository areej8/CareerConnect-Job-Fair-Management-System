using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentScreens
{
    public partial class InterviewSlots : Form
    {
        private string re_userID;
        private int jobID;
        public InterviewSlots(string re_userID, int jobID)
        {
            InitializeComponent();
            this.re_userID = re_userID; 
            this.jobID = jobID;
        }

    

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

            string startTimeInput = textBox1.Text.Trim();
            string slotDateInput = textBox2.Text.Trim();
            string endTimeInput = textBox3.Text.Trim();

            // Validate date and time inputs
            if (!DateTime.TryParse(slotDateInput, out DateTime slotDate) ||
                !TimeSpan.TryParse(startTimeInput, out TimeSpan startTime) ||
                !TimeSpan.TryParse(endTimeInput, out TimeSpan endTime))
            {
                MessageBox.Show("Please enter valid date and time values.");
                return;
            }

            if (endTime <= startTime)
            {
                MessageBox.Show("End time must be after start time.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string insertSlotQuery = @"
                INSERT INTO InterviewSlots (Re_userID, JobID, SlotDate, StartTime, EndTime, IsBooked)
                VALUES (@Re_userID, @JobID, @SlotDate, @StartTime, @EndTime, 0)";

                    SqlCommand cmd = new SqlCommand(insertSlotQuery, conn);
                    cmd.Parameters.AddWithValue("@Re_userID", re_userID);
                    cmd.Parameters.AddWithValue("@JobID", jobID);
                    cmd.Parameters.AddWithValue("@SlotDate", slotDate.Date);
                    cmd.Parameters.AddWithValue("@StartTime", startTime);
                    cmd.Parameters.AddWithValue("@EndTime", endTime);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Interview slot created successfully.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

    }
}
