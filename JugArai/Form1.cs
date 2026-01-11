using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BCrypt.Net;
using Microsoft.VisualBasic;

namespace JugArai
{
    public partial class Login : Form
    {
        private readonly string connectionString = "server=localhost;user=root;password=;database=astralis_reg_db;";

        public Login()
        {
            InitializeComponent();
        }

        // เมธอดเปล่าๆ
        private void Form1_Load(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void UsernameText_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }

        // --- [ส่วนที่เพิ่มใหม่: ลิงก์ลืมรหัสผ่าน] ---
        private void lblForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form_ForgotPassword frm = new Form_ForgotPassword();
            frm.ShowDialog();
        }

        // --- [เมธอดหลัก Login] ---
        private void LoginButton_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("กรุณากรอกชื่อผู้ใช้และรหัสผ่าน", "ข้อมูลไม่ครบถ้วน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT id, password, role, profile_image FROM users WHERE username = @username;";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string hashedPasswordFromDb = reader.GetString("password");
                            int userIdFromDb = reader.GetInt32("id");

                            if (BCrypt.Net.BCrypt.Verify(password, hashedPasswordFromDb))
                            {
                                // --- Login สำเร็จ ---
                                CurrentUser.UserId = userIdFromDb;
                                CurrentUser.UserName = username;
                                CurrentUser.Role = reader["role"].ToString();

                                if (reader["profile_image"] != DBNull.Value)
                                    CurrentUser.ProfileImage = reader["profile_image"].ToString();
                                else
                                    CurrentUser.ProfileImage = null;

                                LogLoginAttempt(username, "สำเร็จ");
                                MessageBox.Show("เข้าสู่ระบบสำเร็จ!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                this.Hide();
                                ShopForm shopForm = new ShopForm();
                                DialogResult dialogResult = shopForm.ShowDialog();

                                if (dialogResult == DialogResult.Cancel)
                                {
                                    CurrentUser.UserId = 0;
                                    CurrentUser.UserName = null;
                                    CurrentUser.ProfileImage = null;
                                    this.Show();
                                }
                                else
                                {
                                    this.Close();
                                }
                            }
                            else
                            {
                                LogLoginAttempt(username, "ล้มเหลว");
                                MessageBox.Show("ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            LogLoginAttempt(username, "ล้มเหลว");
                            MessageBox.Show("ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการเชื่อมต่อฐานข้อมูล: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LogLoginAttempt(string username, string status)
        {
            try
            {
                using (MySqlConnection connLog = new MySqlConnection(connectionString))
                {
                    connLog.Open();
                    string queryLog = "INSERT INTO login_history (username_attempt, status) VALUES (@username, @status);";
                    MySqlCommand cmdLog = new MySqlCommand(queryLog, connLog);
                    cmdLog.Parameters.AddWithValue("@username", username);
                    cmdLog.Parameters.AddWithValue("@status", status);
                    cmdLog.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to log login attempt: " + ex.Message);
            }
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            RegisterForm registerForm = new RegisterForm();
            DialogResult result = registerForm.ShowDialog();
            if (result == DialogResult.Cancel || result == DialogResult.OK)
            {
                this.Show();
            }
            else
            {
                this.Close();
            }
        }

        private void AdminButton_Click(object sender, EventArgs e)
        {
            AdminPasswordForm passwordForm = new AdminPasswordForm();
            if (passwordForm.ShowDialog() == DialogResult.OK)
            {
                if (passwordForm.Password == "1234")
                {
                    this.Hide();
                    AdminForm adminForm = new AdminForm();
                    DialogResult result = adminForm.ShowDialog();

                    if (result == DialogResult.Cancel)
                    {
                        this.Show();
                    }
                    else
                    {
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("รหัสผ่านไม่ถูกต้อง", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}