using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BCrypt.Net; // [สำคัญ] ต้องมี using นี้

namespace JugArai
{
    public partial class Form_ForgotPassword : Form
    {
        // ตรวจสอบ Connection String ให้ตรงกับเครื่องของคุณ
        private readonly string connectionString = "server=localhost;user=root;password=;database=astralis_reg_db;";

        public Form_ForgotPassword()
        {
            InitializeComponent();
            SetupCustomUI();
        }

        private void SetupCustomUI()
        {
            this.Text = "รีเซ็ตรหัสผ่าน - JugArai";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string newPass = txtNewPassword.Text.Trim();
            string confirmPass = txtConfirmPassword.Text.Trim();

            // 1. ตรวจสอบข้อมูลว่าง
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(newPass))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบถ้วน", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. ตรวจสอบว่ารหัสผ่านใหม่ตรงกันไหม
            if (newPass != confirmPass)
            {
                MessageBox.Show("รหัสผ่านใหม่และการยืนยันไม่ตรงกัน", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 3. เช็คว่า Username และ Email ตรงกันหรือไม่
                    string checkSql = "SELECT COUNT(*) FROM users WHERE username = @user AND email = @email";

                    using (MySqlCommand checkCmd = new MySqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@user", username);
                        checkCmd.Parameters.AddWithValue("@email", email);

                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (exists > 0)
                        {
                            // 4. ถ้าข้อมูลถูกต้อง ให้ Update รหัสผ่านใหม่
                            string updateSql = "UPDATE users SET password = @pass WHERE username = @user";
                            using (MySqlCommand updateCmd = new MySqlCommand(updateSql, conn))
                            {
                                // --- [ส่วนที่แก้ไข] เข้ารหัสรหัสผ่านก่อนบันทึก ---
                                string passwordHash = BCrypt.Net.BCrypt.HashPassword(newPass);

                                updateCmd.Parameters.AddWithValue("@pass", passwordHash); // ส่งค่าที่ Hash แล้วไปเก็บ
                                updateCmd.Parameters.AddWithValue("@user", username);

                                updateCmd.ExecuteNonQuery();

                                MessageBox.Show("เปลี่ยนรหัสผ่านสำเร็จแล้ว!\nกรุณาใช้รหัสผ่านใหม่ในการเข้าสู่ระบบ", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Close();
                            }
                        }
                        else
                        {
                            MessageBox.Show("ข้อมูลไม่ถูกต้อง! ไม่พบชื่อผู้ใช้หรืออีเมลนี้ในระบบ", "ไม่สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาด: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}