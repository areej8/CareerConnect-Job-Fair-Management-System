using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentScreens
{
    public partial class boothvisit : Form
    {
        private int coordinatorId;

        public boothvisit(int coordId)
        {
            InitializeComponent();
            coordinatorId = coordId;
        }

        private void boothvisit_Load(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;"))
            {
                con.Open();

                // Load Booths assigned to this Coordinator
                SqlCommand cmd1 = new SqlCommand("SELECT BoothID FROM Booth WHERE CoordinatorID = @id", con);
                cmd1.Parameters.AddWithValue("@id", coordinatorId);
                SqlDataReader rdr1 = cmd1.ExecuteReader();
                while (rdr1.Read())
                {
                    comboBox1.Items.Add(rdr1["BoothID"].ToString());
                }
                rdr1.Close();

                // Load Student IDs
                SqlCommand cmd2 = new SqlCommand("SELECT UserID FROM Student", con);
                SqlDataReader rdr2 = cmd2.ExecuteReader();
                while (rdr2.Read())
                {
                    comboBox2.Items.Add(rdr2["UserID"].ToString());
                }
                rdr2.Close();

                // Load Current Traffic
                LoadTrafficGrid(con);
            }
        }

        private void LoadTrafficGrid(SqlConnection con)
        {
            string query = @"SELECT c.CheckinID, c.BoothID, c.UserID, c.CheckInTime, b.CheckOutTime
                             FROM Checkin c
                             LEFT JOIN BoothVisit b ON c.BoothID = b.BoothID AND c.UserID = b.UserID
                             WHERE c.CoordinatorID = @id AND b.CheckOutTime IS NULL";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", coordinatorId);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                comboBox1.SelectedItem = row.Cells["BoothID"].Value.ToString();
                comboBox2.SelectedItem = row.Cells["UserID"].Value.ToString();
                textBox2.Text = row.Cells["CheckInTime"].Value.ToString();
                textBox1.Text = row.Cells["CheckOutTime"].Value == DBNull.Value ? "" : row.Cells["CheckOutTime"].Value.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Please select both BoothID and StudentID.");
                return;
            }

            int boothId = Convert.ToInt32(comboBox1.SelectedItem.ToString());
            string userId = comboBox2.SelectedItem.ToString();
            DateTime now = DateTime.Now;

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;"))
            {
                con.Open();

                // 1. Insert into Checkin Table
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Checkin (BoothID, UserID, CoordinatorID, CheckInTime, verified) 
                      VALUES (@BoothID, @UserID, @CoordinatorID, GETDATE(), 1)", con);
                cmd.Parameters.AddWithValue("@BoothID", boothId);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@CoordinatorID", coordinatorId);
                cmd.ExecuteNonQuery();

                // 2. Insert into BoothVisit table
                SqlCommand visitCmd = new SqlCommand(
                    @"INSERT INTO BoothVisit (BoothID, UserID, CheckOutTime)
                      VALUES (@BoothID, @UserID, NULL)", con);
                visitCmd.Parameters.AddWithValue("@BoothID", boothId);
                visitCmd.Parameters.AddWithValue("@UserID", userId);
                visitCmd.ExecuteNonQuery();

                MessageBox.Show("Visit recorded successfully.");

                // Refresh the current traffic grid
                LoadTrafficGrid(con);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Please select both BoothID and StudentID.");
                return;
            }
            
            int boothId = Convert.ToInt32(comboBox1.SelectedItem.ToString());
            string userId = comboBox2.SelectedItem.ToString();
            DateTime now = DateTime.Now;

            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;"))
            {
                con.Open();

                // Update BoothVisit table with CheckOutTime
                SqlCommand cmd = new SqlCommand(
                    @"UPDATE BoothVisit 
                      SET CheckOutTime = @Now 
                      WHERE BoothID = @BoothID AND UserID = @UserID AND CheckOutTime IS NULL", con);
                cmd.Parameters.AddWithValue("@Now", now);
                cmd.Parameters.AddWithValue("@BoothID", boothId);
                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Checkout time recorded successfully.");

                // Refresh the current traffic grid
                LoadTrafficGrid(con);
            }
        }


private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
      
        private void textBox2_TextChanged_1(object sender, EventArgs e) { }
    }
}
