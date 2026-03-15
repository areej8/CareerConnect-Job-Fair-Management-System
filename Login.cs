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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace StudentScreens
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Email and Password are mandatory.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string connectionString = "Data Source=DESKTOP-3EN45UN\\SQLEXPRESS01;Initial Catalog=JobFairManagement;Integrated Security=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Check Admin
                    string adminQuery = "SELECT AdminID FROM Admin WHERE Email = @Email AND AdminPassword = @Password";
                    using (SqlCommand adminCmd = new SqlCommand(adminQuery, conn))
                    {
                        adminCmd.Parameters.AddWithValue("@Email", email);
                        adminCmd.Parameters.AddWithValue("@Password", password);

                        object adminResult = adminCmd.ExecuteScalar();

                        if (adminResult != null)
                        {
                            int adminId = Convert.ToInt32(adminResult);
                            MessageBox.Show("Admin Login Successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Hide();
                            Admin ad = new Admin(adminId);
                            ad.ShowDialog();
                            this.Show();
                            return;
                        }
                    }

                    // Check Users (Student/Recruiter)
                    string userQuery = "SELECT UserId, UserRole, is_approve FROM Users WHERE Email = @Email AND UserPassword = @Password";
                    using (SqlCommand userCmd = new SqlCommand(userQuery, conn))
                    {
                        userCmd.Parameters.AddWithValue("@Email", email);
                        userCmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = userCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string userId = reader["UserId"].ToString();
                                string role = reader["UserRole"].ToString();
                                bool isApproved = Convert.ToBoolean(reader["is_approve"]);

                                if (!isApproved)
                                {
                                    MessageBox.Show("Your account is pending admin approval.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }

                                MessageBox.Show("Login Successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Hide();

                                if (role == "Student")
                                {
                                    StudentDashBoard sd = new StudentDashBoard(userId);
                                    sd.ShowDialog();
                                }
                                else if (role == "Recruiter")
                                {
                                    RecruitorDashBoard rd = new RecruitorDashBoard(userId);
                                    rd.ShowDialog();
                                }

                                this.Show();
                                return;
                            }
                        }
                    }

                    // ---> Check BoothCoordinator
                    string coordQuery = "SELECT CoordinatorID FROM BoothCoordinator WHERE Email = @Email AND CoordinatorPassword = @Password";
                    using (SqlCommand coordCmd = new SqlCommand(coordQuery, conn))
                    {
                        coordCmd.Parameters.AddWithValue("@Email", email);
                        coordCmd.Parameters.AddWithValue("@Password", password);

                        object coordResult = coordCmd.ExecuteScalar();
                        if (coordResult != null)
                        {
                            int coordId = Convert.ToInt32(coordResult);
                            MessageBox.Show("Coordinator Login Successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Hide();

                            // Assuming you have a BoothVisit form that accepts CoordinatorID
                            boothvisit bv = new boothvisit(coordId);
                            bv.ShowDialog();
                            this.Show();
                            return;
                        }
                    }

                    // If nothing matched
                    MessageBox.Show("Invalid Email or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }




        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SignUp signUp = new SignUp();
            this.Hide();
            DialogResult dialogResult = signUp.ShowDialog();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
