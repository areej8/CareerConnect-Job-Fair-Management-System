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
    public partial class skill : Form
    {
        private string userID;
        private string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

        public skill(string userID)
        {
            InitializeComponent();
            this.button1.Click += new System.EventHandler(this.Submit_Click);

            this.userID = userID;

            // Load form
            LoadSkills();
        }

        private void LoadSkills()
        {
            try
            {
                // Clear existing items
                checkedListBox1.Items.Clear();

                // Get all distinct skills from JobSkill table
                List<string> allSkills = GetAllSkills();

                // Get user's existing skills
                List<string> userSkills = GetUserSkills();

                // Add skills to checkedListBox
                foreach (string skill in allSkills)
                {
                    // Add the skill to the list
                    checkedListBox1.Items.Add(skill, userSkills.Contains(skill));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading skills: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string> GetAllSkills()
        {
            List<string> skills = new List<string>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT DISTINCT ReqSkills FROM JobSkill ORDER BY ReqSkills";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    skills.Add(reader["ReqSkills"].ToString());
                }

                reader.Close();
            }

            return skills;
        }

        private List<string> GetUserSkills()
        {
            List<string> skills = new List<string>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT Skills FROM Skill WHERE UserID = @UserID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserID", userID);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    skills.Add(reader["Skills"].ToString());
                }

                reader.Close();
            }

            return skills;
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            try
            {
                // Delete existing skills for this user
                DeleteUserSkills();

                // Add each checked skill
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    for (int i = 0; i < checkedListBox1.Items.Count; i++)
                    {
                        if (checkedListBox1.GetItemChecked(i))
                        {
                            string skill = checkedListBox1.Items[i].ToString();

                            string insertQuery = "INSERT INTO Skill (UserID, Skills) VALUES (@UserID, @Skill)";
                            SqlCommand insertCommand = new SqlCommand(insertQuery, connection);
                            insertCommand.Parameters.AddWithValue("@UserID", userID);
                            insertCommand.Parameters.AddWithValue("@Skill", skill);
                            insertCommand.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Skills updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving skills: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteUserSkills()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Skill WHERE UserID = @UserID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserID", userID);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // This can remain empty or you can add custom logic if needed
        }

        // Make sure to add this to your InitializeComponent method or in the Designer
        // This is how you would connect the submit button click event
        //private void InitializeSubmitButton()
        //{
        //    this.Submit.Click += new System.EventHandler(this.Submit_Click);
        //}
    }
}