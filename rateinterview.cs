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
using System.Windows.Markup;

namespace StudentScreens
{
    public partial class rateinterview : Form
    {
        private string userid;
        private string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog = JobFairManagement; Integrated Security = True";

        public rateinterview(string userid)
        {
            InitializeComponent();
            this.userid = userid;
        }

        private void rateinterview_Load(object sender, EventArgs e)
        {
            LoadInterviews();
        }

        private void LoadInterviews()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT i.InterviewID, i.TimeSlot, i.InterviewStatus, i.JobID, i.Re_userID
            FROM Interview i
            WHERE i.St_userID = @UserID";  // <-- filter for current student

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@UserID", userid);

                DataTable table = new DataTable();
                adapter.Fill(table);

                dataGridView1.Columns.Clear();
                dataGridView1.DataSource = table;

                // Add Rating ComboBox column
                DataGridViewComboBoxColumn ratingColumn = new DataGridViewComboBoxColumn
                {
                    HeaderText = "Rating (1–5)",
                    Name = "Rating",
                    DataSource = new int[] { 1, 2, 3, 4, 5 },
                    ValueType = typeof(int)
                };
                dataGridView1.Columns.Add(ratingColumn);

                // Add Comments column
                DataGridViewTextBoxColumn commentsColumn = new DataGridViewTextBoxColumn
                {
                    HeaderText = "Comments",
                    Name = "Comments"
                };
                dataGridView1.Columns.Add(commentsColumn);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow || row.Cells["Rating"].Value == null)
                        continue;

                    int interviewId = Convert.ToInt32(row.Cells["InterviewID"].Value);
                    int rating = Convert.ToInt32(row.Cells["Rating"].Value);
                    string comments = row.Cells["Comments"].Value?.ToString() ?? "";

                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM InterviewReview WHERE InterviewID = @InterviewID", conn);
                    checkCmd.Parameters.AddWithValue("@InterviewID", interviewId);
                    int count = (int)checkCmd.ExecuteScalar();

                    SqlCommand cmd;
                    if (count > 0)
                    {
                        // Update existing review
                        cmd = new SqlCommand("UPDATE InterviewReview SET Ratings = @Ratings, Comments = @Comments WHERE InterviewID = @InterviewID", conn);
                    }
                    else
                    {
                        // Insert new review (ReviewID is identity)
                        cmd = new SqlCommand("INSERT INTO InterviewReview (Ratings, Comments, InterviewID) VALUES (@Ratings, @Comments, @InterviewID)", conn);
                    }

                    cmd.Parameters.AddWithValue("@Ratings", rating);
                    cmd.Parameters.AddWithValue("@Comments", comments);
                    cmd.Parameters.AddWithValue("@InterviewID", interviewId);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Ratings and comments submitted successfully.");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
