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
    public partial class ManageEvent : Form
    {
        string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;"; // Replace with actual
        int adminId;

        public ManageEvent(int adminId)
        {
            InitializeComponent();
            this.adminId = adminId;
            LoadBoothCoordinators();
            LoadBoothSizeOptions();
        }

        // Load booth size options into comboBox2
        private void LoadBoothSizeOptions()
        {
            comboBox2.Items.Add("Small");
            comboBox2.Items.Add("Medium");
            comboBox2.Items.Add("Large");
            comboBox2.SelectedIndex = 0; // Optional default
        }


        // Load Booth Coordinators into ComboBox
        private void LoadBoothCoordinators()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT CoordinatorID, CoordinatorName FROM BoothCoordinator";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "CoordinatorName";
                comboBox1.ValueMember = "CoordinatorID";
            }
        }

        // Submit Event
        private void button2_Click(object sender, EventArgs e)
        {
            string venue = textBox5.Text;
            string eventDate = textBox2.Text;
            string eventSpace = textBox3.Text;
            int staff;

            if (!int.TryParse(textBox4.Text, out staff) || staff <= 0)
            {
                MessageBox.Show("Enter a valid staff number (> 0)");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO JobFairEvent (Venue, EventDate, EventSpace, Staff, AdminID) " +
                               "VALUES (@Venue, @EventDate, @EventSpace, @Staff, @AdminID)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Venue", venue);
                    cmd.Parameters.AddWithValue("@EventDate", eventDate);
                    cmd.Parameters.AddWithValue("@EventSpace", eventSpace);
                    cmd.Parameters.AddWithValue("@Staff", staff);
                    cmd.Parameters.AddWithValue("@AdminID", adminId); // From constructor

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Event submitted successfully.");
                }
            }
        }

        // Submit Booth (linked to latest Event and selected Coordinator)
        private void button1_Click(object sender, EventArgs e)
        {
            string boothLocation = textBox1.Text;

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Please select a Booth Size.");
                return;
            }

            string boothSize = comboBox2.SelectedItem.ToString();


            // Validate size
            if (boothSize != "Small" && boothSize != "Medium" && boothSize != "Large")
            {
                MessageBox.Show("Booth Size must be Small, Medium, or Large");
                return;
            }

            int latestEventID = GetLatestEventID();
            if (latestEventID == -1)
            {
                MessageBox.Show("No event found to assign the booth.");
                return;
            }

            int coordinatorId = Convert.ToInt32(comboBox1.SelectedValue);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Booth (BoothLocation, BoothSize, EventID, CoordinatorID) " +
                               "VALUES (@BoothLocation, @BoothSize, @EventID, @CoordinatorID)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@BoothLocation", boothLocation);
                    cmd.Parameters.AddWithValue("@BoothSize", boothSize); // use string value
                    cmd.Parameters.AddWithValue("@EventID", latestEventID);
                    cmd.Parameters.AddWithValue("@CoordinatorID", coordinatorId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Booth submitted successfully.");
                }
            }
        }


        private int GetLatestEventID()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT TOP 1 EventID FROM JobFairEvent ORDER BY EventID DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                object result = cmd.ExecuteScalar();
                con.Close();
                return result != null ? Convert.ToInt32(result) : -1;
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Admin Goto = new Admin();
            this.Hide();
            Goto.ShowDialog();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
