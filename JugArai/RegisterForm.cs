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

namespace JugArai
{
    public partial class RegisterForm : Form
    {
        // กำหนด Connection String ไว้ที่นี่เพื่อให้ง่ายต่อการแก้ไข
        private readonly string connectionString = "server=localhost;user=root;password=;database=astralis_reg_db;";
        // **** ถ้า XAMPP ของคุณมีรหัสผ่าน ให้ใส่ในช่อง password=your_password; ****
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void Register_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CreateAccountButton_Click(object sender, EventArgs e)
        {
            // 1. รับค่าจาก TextBox และตัดช่องว่างที่ไม่จำเป็นออก
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string email = txtEmail.Text.Trim();

            // 2. ตรวจสอบข้อมูลเบื้องต้นว่ากรอกครบหรือไม่
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบทุกช่อง", "ข้อมูลไม่ครบถ้วน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // หยุดการทำงาน
            }

            // ----- [ เพิ่มโค้ดส่วนนี้เข้าไป ] -----
            // 3. ตรวจสอบความถูกต้องของรหัสผ่าน
            string passwordError = ValidatePassword(password);
            if (!string.IsNullOrEmpty(passwordError))
            {
                // ถ้ารหัสผ่านไม่ถูกต้องตามเงื่อนไข ให้แสดง MessageBox พร้อมเหตุผล
                MessageBox.Show(passwordError, "รหัสผ่านไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // หยุดการทำงาน ไม่ต้องไปทำขั้นตอนถัดไป
            }
            // ----- [ สิ้นสุดส่วนที่เพิ่ม ] -----

            // 4. ทำการ Hash รหัสผ่านด้วย BCrypt (ลำดับขั้นตอนนี้จะเลื่อนลงมา)
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            // 5. เชื่อมต่อและบันทึกข้อมูลลงฐานข้อมูล (โค้ดส่วนนี้เหมือนเดิม)
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO users (username, password, email) VALUES (@username, @password, @email);";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", hashedPassword);
                    cmd.Parameters.AddWithValue("@email", email);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("ลงทะเบียนสำเร็จ!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("ลงทะเบียนไม่สำเร็จ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (MySqlException myEx)
            {
                if (myEx.Number == 1062)
                {
                    MessageBox.Show("มีชื่อผู้ใช้หรืออีเมลนี้อยู่ในระบบแล้ว", "ข้อมูลซ้ำ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("เกิดข้อผิดพลาดกับฐานข้อมูล: " + myEx.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดที่ไม่คาดคิด: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string ValidatePassword(string password)
        {
            // 1. ตรวจสอบความยาว
            if (password.Length < 8)
            {
                return "รหัสผ่านต้องมีความยาวอย่างน้อย 8 ตัวอักษร";
            }

            // 2. ตรวจสอบว่ามีตัวเลขอย่างน้อย 1 ตัวหรือไม่
            if (!password.Any(char.IsDigit))
            {
                return "รหัสผ่านต้องมีตัวเลขอย่างน้อย 1 ตัว";
            }

            // 3. ตรวจสอบว่ามีตัวอักษร (ภาษาอังกฤษ) อย่างน้อย 1 ตัวหรือไม่
            if (!password.Any(char.IsLetter))
            {
                return "รหัสผ่านต้องมีตัวอักษรอย่างน้อย 1 ตัว";
            }

            // ถ้าผ่านทุกเงื่อนไข ให้คืนค่าว่าง
            return string.Empty;
        }
        private void Username1_Click(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
