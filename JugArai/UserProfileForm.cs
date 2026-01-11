using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BCrypt.Net; // ต้องมีบรรทัดนี้เพื่อเข้ารหัส

namespace JugArai
{
    public partial class UserProfileForm : Form
    {
        private readonly string connectionString = "server=localhost;user=root;password=;database=astralis_reg_db;";
        private string _selectedImagePath = null;
        private int _targetUserId;

        public UserProfileForm(int userId = 0)
        {
            InitializeComponent();
            this._targetUserId = (userId == 0) ? CurrentUser.UserId : userId;
        }

        private void UserProfileForm_Load(object sender, EventArgs e)
        {
            LoadUserData();
            LoadOrderHistory();
        }

        private void LoadUserData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT username, profile_image FROM users WHERE id = @uid";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@uid", this._targetUserId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtUsername.Text = reader["username"].ToString();
                            string imgName = reader["profile_image"].ToString();

                            if (!string.IsNullOrEmpty(imgName))
                            {
                                string fullPath = Path.Combine(Application.StartupPath, "ProfileImages", imgName);
                                if (File.Exists(fullPath)) picProfile.Image = Image.FromFile(fullPath);
                                else picProfile.Image = null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void LoadOrderHistory()
        {
            try
            {
                dgvHistory.DataSource = null;
                dgvHistory.Columns.Clear();
                dgvHistory.Rows.Clear();

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT id AS 'Order ID', order_date AS 'วันที่', total_amount AS 'ยอดรวม', status AS 'สถานะ' " +
                                 "FROM orders WHERE user_id = @uid ORDER BY id DESC";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@uid", this._targetUserId);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvHistory.DataSource = dt;

                    dgvHistory.AllowUserToAddRows = false;
                    dgvHistory.ReadOnly = true;
                    dgvHistory.RowHeadersVisible = false;
                    dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    if (dgvHistory.Columns.Contains("ยอดรวม"))
                    {
                        dgvHistory.Columns["ยอดรวม"].DefaultCellStyle.Format = "N2";
                        dgvHistory.Columns["ยอดรวม"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnChangeImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.png;*.jpeg";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                using (var temp = Image.FromFile(ofd.FileName))
                {
                    picProfile.Image = new Bitmap(temp);
                }
                _selectedImagePath = ofd.FileName;
            }
        }

        // --- [ปุ่มบันทึก: อัปเดตทั้ง ชื่อ, รูป และ รหัสผ่าน] ---
        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. ตรวจสอบเรื่องรหัสผ่านก่อน (ถ้ามีการกรอก)
            string newHashedPassword = null;

            if (!string.IsNullOrEmpty(txtNewPass.Text))
            {
                // เช็คว่ากรอกครบไหม
                if (string.IsNullOrEmpty(txtOldPass.Text) || string.IsNullOrEmpty(txtConfirmPass.Text))
                {
                    MessageBox.Show("หากต้องการเปลี่ยนรหัสผ่าน กรุณากรอกให้ครบทุกช่อง", "แจ้งเตือน");
                    return;
                }

                // เช็ครหัสผ่านใหม่กับยืนยัน
                if (txtNewPass.Text != txtConfirmPass.Text)
                {
                    MessageBox.Show("รหัสผ่านใหม่ไม่ตรงกัน", "แจ้งเตือน");
                    return;
                }

                // เช็ครหัสผ่านเดิมว่าถูกไหม (ต้องดึงจาก DB มาเทียบ)
                if (!VerifyCurrentPassword(txtOldPass.Text))
                {
                    MessageBox.Show("รหัสผ่านเดิมไม่ถูกต้อง", "ผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ถ้ารหัสถูก -> แฮชรหัสใหม่เตรียมไว้
                newHashedPassword = BCrypt.Net.BCrypt.HashPassword(txtNewPass.Text);
            }

            // 2. บันทึกข้อมูลลง Database
            try
            {
                string newImageName = null;
                if (_selectedImagePath != null)
                {
                    string folderPath = Path.Combine(Application.StartupPath, "ProfileImages");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
                    string ext = Path.GetExtension(_selectedImagePath);
                    newImageName = $"user_{this._targetUserId}_{DateTime.Now.Ticks}{ext}";
                    File.Copy(_selectedImagePath, Path.Combine(folderPath, newImageName), true);
                }

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // สร้าง SQL แบบ Dynamic (ถ้าแก้รหัสก็เพิ่มเงื่อนไขเข้าไป)
                    string sql = "UPDATE users SET username = @name" +
                                 (newImageName != null ? ", profile_image = @img" : "") +
                                 (newHashedPassword != null ? ", password = @pwd" : "") + // <--- เพิ่มบรรทัดนี้
                                 " WHERE id = @uid";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@uid", this._targetUserId);

                    if (newImageName != null) cmd.Parameters.AddWithValue("@img", newImageName);
                    if (newHashedPassword != null) cmd.Parameters.AddWithValue("@pwd", newHashedPassword);

                    cmd.ExecuteNonQuery();
                }

                // อัปเดต CurrentUser
                if (this._targetUserId == CurrentUser.UserId)
                {
                    CurrentUser.UserName = txtUsername.Text.Trim();
                    if (newImageName != null) CurrentUser.ProfileImage = newImageName;
                }

                MessageBox.Show("บันทึกข้อมูลเรียบร้อย!", "สำเร็จ");

                // เคลียร์ช่องรหัสผ่านหลังบันทึกเสร็จ
                txtOldPass.Clear();
                txtNewPass.Clear();
                txtConfirmPass.Clear();

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Saving: " + ex.Message);
            }
        }

        // ฟังก์ชันช่วยเช็ครหัสผ่านเดิม
        private bool VerifyCurrentPassword(string inputPassword)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT password FROM users WHERE id = @uid";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", this._targetUserId);

                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    string dbHash = result.ToString();
                    // ใช้ BCrypt ตรวจสอบ
                    return BCrypt.Net.BCrypt.Verify(inputPassword, dbHash);
                }
            }
            return false;
        }

        private void btnClose_Click(object sender, EventArgs e) { this.Close(); }
    }
}