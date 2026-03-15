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
    public partial class StudentManageProfile : Form
    {
        private string userId;
        public StudentManageProfile(string userId)
        {
            InitializeComponent();

            this.userId = userId;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connStr = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

            decimal gpa = decimal.Parse(textBox1.Text);
            int semester = int.Parse(textBox2.Text);
            string cert = textBox4.Text;
            string org = textBox5.Text;
            int depId = Convert.ToInt32(comboBox1.SelectedValue);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Check if student record exists
                string checkQuery = "SELECT COUNT(*) FROM Student WHERE UserID = @UserID";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@UserID", userId);
                    int exists = (int)checkCmd.ExecuteScalar();

                    string query = exists > 0 ?
                        @"UPDATE Student 
                  SET GPA = @GPA, CurrentSemester = @Semester, CertificateName = @Cert, 
                      IssuingOrganization = @Org, DepID = @DepID 
                  WHERE UserID = @UserID" :
                        @"INSERT INTO Student (UserID, GPA, CurrentSemester, CertificateName, IssuingOrganization, DepID) 
                  VALUES (@UserID, @GPA, @Semester, @Cert, @Org, @DepID)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.Parameters.AddWithValue("@GPA", gpa);
                        cmd.Parameters.AddWithValue("@Semester", semester);
                        cmd.Parameters.AddWithValue("@Cert", cert);
                        cmd.Parameters.AddWithValue("@Org", org);
                        cmd.Parameters.AddWithValue("@DepID", depId);

                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Record added/updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }



        private void button2_Click(object sender, EventArgs e)
        {
            StudentDashBoard board = new StudentDashBoard(userId);
            this.Hide();
            board.ShowDialog();
        }

        private void StudentManageProfile_Load(object sender, EventArgs e)
        {
            string connStr = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Load departments
                string deptQuery = "SELECT DeptID, DeptName FROM Department";
                using (SqlCommand cmd = new SqlCommand(deptQuery, conn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox1.DataSource = dt;
                    comboBox1.DisplayMember = "DeptName";
                    comboBox1.ValueMember = "DeptID";
                }


                // Load existing student profile
                string studentQuery = "SELECT GPA, CurrentSemester, CertificateName, IssuingOrganization, DepID FROM Student WHERE UserID = @UserID";
                using (SqlCommand studentCmd = new SqlCommand(studentQuery, conn))
                {
                    studentCmd.Parameters.AddWithValue("@UserID", userId);
                    using (SqlDataReader reader = studentCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            textBox1.Text = reader["GPA"].ToString();
                            textBox2.Text = reader["CurrentSemester"].ToString();
                            textBox4.Text = reader["CertificateName"].ToString();
                            textBox5.Text = reader["IssuingOrganization"].ToString();
                            comboBox1.SelectedValue = Convert.ToInt32(reader["DepID"]);
                        }
                    }
                }

            }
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

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            skill setskill = new skill(userId);
            this.Hide();
            setskill.ShowDialog();
        }
    }
}
