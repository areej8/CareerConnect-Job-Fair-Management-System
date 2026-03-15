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
    public partial class CompanyManageProfile : Form
    {
        private string userid;
        public CompanyManageProfile(string userid)
        {
            InitializeComponent();
            this.userid = userid;
            comboBox1.Items.Add("Entry");
            comboBox1.Items.Add("Mid");
            comboBox1.Items.Add("Senior");
            comboBox1.Items.Add("Executive");
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList; // prevents manual typing

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

            string companyName = textBox1.Text.Trim();
            string sector = textBox2.Text.Trim();
            string location = textBox3.Text.Trim();

            if (string.IsNullOrWhiteSpace(companyName) || string.IsNullOrWhiteSpace(sector) || string.IsNullOrWhiteSpace(location))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if company already exists
                    string checkQuery = "SELECT COUNT(*) FROM Company WHERE CompanyName = @CompanyName";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@CompanyName", companyName);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Company already exists.");
                        return;
                    }

                    // Insert new company
                    string insertQuery = "INSERT INTO Company (CompanyName, Sector, CompanyLocation) VALUES (@CompanyName, @Sector, @Location)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@CompanyName", companyName);
                    insertCmd.Parameters.AddWithValue("@Sector", sector);
                    insertCmd.Parameters.AddWithValue("@Location", location);
                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("Company added successfully.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
           RecruitorDashBoard Goto = new RecruitorDashBoard(userid);
            this.Hide();
           Goto.ShowDialog();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";
            string designation = textBox4.Text.Trim();
            string seniority = comboBox1.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(designation) || string.IsNullOrWhiteSpace(seniority))
            {
                MessageBox.Show("Please enter designation and select seniority level.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string getCompanyIdQuery = "SELECT TOP 1 CompanyID FROM Company ORDER BY CompanyID DESC";
                    SqlCommand getCompanyCmd = new SqlCommand(getCompanyIdQuery, conn);
                    object companyIdObj = getCompanyCmd.ExecuteScalar();

                    if (companyIdObj == null)
                    {
                        MessageBox.Show("No company found to assign to recruiter.");
                        return;
                    }

                    int companyId = Convert.ToInt32(companyIdObj);

                    string insertRecruiterQuery = "INSERT INTO Recruiter (UserID, Designation, Seniority_level, CompanyID) VALUES (@UserID, @Designation, @Seniority, @CompanyID)";
                    SqlCommand insertCmd = new SqlCommand(insertRecruiterQuery, conn);
                    insertCmd.Parameters.AddWithValue("@UserID", userid.ToString());
                    insertCmd.Parameters.AddWithValue("@Designation", designation);
                    insertCmd.Parameters.AddWithValue("@Seniority", seniority);
                    insertCmd.Parameters.AddWithValue("@CompanyID", companyId);

                    insertCmd.ExecuteNonQuery();
                    MessageBox.Show("Recruiter profile created successfully.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
