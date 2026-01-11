using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace JugArai
{
    public partial class Page_Profile : UserControl
    {
        // --- 1. ตั้งค่า Database ---
        private readonly string connectionString = "server=localhost;user=root;password=;database=astralis_reg_db;";

        // ID ของคนที่ล็อกอิน (ในอนาคตต้องรับค่ามาจากหน้า Login)
        public static int CurrentUserId = 1;

        // ตัวแปรสำหรับหน้าจอ (UI)
        private PictureBox picProfile;
        private TextBox txtUsername, txtFullName, txtPassword;
        private Button btnSave, btnBrowse, btnChangePass;
        private DataGridView dgvHistory;
        private Label lblRole;

        public Page_Profile()
        {
            // เรียกฟังก์ชันของระบบ (ห้ามลบ)
            InitializeComponent();

            // เรียกฟังก์ชันสร้างหน้าตาที่เราเขียนเอง
            SetupUI();
        }

        private void Page_Profile_Load(object sender, EventArgs e)
        {
            LoadUserData();
            LoadLoginHistory();
        }

        // --- โหลดข้อมูลผู้ใช้ ---
        private void LoadUserData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // เช็กว่าในตาราง users มีคอลัมน์: username, password, name, role, user_image จริงไหม
                    string sql = "SELECT username, password, name, role, user_image FROM users WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", CurrentUserId);

                    using (MySqlDataReader rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read())
                        {
                            txtUsername.Text = rdr["username"].ToString();
                            txtPassword.Text = "********"; // ซ่อนรหัส
                            txtFullName.Text = rdr["name"].ToString();
                            lblRole.Text = "ตำแหน่ง: " + rdr["role"].ToString();

                            // โหลดรูปภาพ
                            if (rdr["user_image"] != DBNull.Value)
                            {
                                byte[] imgBytes = (byte[])rdr["user_image"];
                                using (MemoryStream ms = new MemoryStream(imgBytes))
                                {
                                    picProfile.Image = Image.FromStream(ms);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception) { /* ข้าม Error กรณีไม่มีรูป */ }
        }

        // --- โหลดประวัติ ---
        private void LoadLoginHistory()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // ต้องมีตาราง login_history (user_id, login_time, ip_address)
                    string sql = "SELECT login_time AS 'วัน-เวลา', ip_address AS 'IP Address' FROM login_history WHERE user_id = @id ORDER BY login_time DESC LIMIT 20";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@id", CurrentUserId);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvHistory.DataSource = dt;
                    dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch { /* กัน Error กรณีไม่มีตารางประวัติ */ }
        }

        // --- ปุ่มบันทึกข้อมูล ---
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    byte[] imgBytes = null;
                    if (picProfile.Image != null)
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            picProfile.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                            imgBytes = ms.ToArray();
                        }
                    }

                    string sql = "UPDATE users SET name = @name, user_image = @img WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@img", imgBytes);
                    cmd.Parameters.AddWithValue("@id", CurrentUserId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("บันทึกข้อมูลเรียบร้อย!", "Success");
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        // --- ปุ่มเลือกรูป ---
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picProfile.Image = Image.FromFile(ofd.FileName);
            }
        }

        // --- ปุ่มเปลี่ยนรหัสผ่าน ---
        private void btnChangePass_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '●')
            {
                // ปลดล็อกให้พิมพ์
                txtPassword.PasswordChar = '\0';
                txtPassword.Text = "";
                txtPassword.ReadOnly = false;
                btnChangePass.Text = "ยืนยันเปลี่ยนรหัส";
                MessageBox.Show("กรุณาพิมพ์รหัสผ่านใหม่ แล้วกดปุ่มเดิมเพื่อบันทึก");
            }
            else
            {
                // บันทึก
                if (string.IsNullOrWhiteSpace(txtPassword.Text)) return;

                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string sql = "UPDATE users SET password = @pass WHERE id = @id";
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                        cmd.Parameters.AddWithValue("@id", CurrentUserId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("เปลี่ยนรหัสผ่านสำเร็จ!");
                        txtPassword.PasswordChar = '●';
                        txtPassword.ReadOnly = true;
                        btnChangePass.Text = "เปลี่ยนรหัสผ่าน";
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        // =================================================
        // ส่วนสร้างหน้าตา UI (ห้ามเปลี่ยนชื่อฟังก์ชันนี้)
        // =================================================
        private void SetupUI()
        {
            this.Size = new Size(1000, 800);
            this.BackColor = Color.WhiteSmoke;
            this.Load += new EventHandler(Page_Profile_Load);

            // Card Profile (ซ้าย)
            Panel cardProfile = new Panel { Location = new Point(50, 50), Size = new Size(350, 600), BackColor = Color.White };

            picProfile = new PictureBox { Location = new Point(75, 30), Size = new Size(200, 200), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };
            btnBrowse = new Button { Text = "เลือกรูป...", Location = new Point(125, 240), Size = new Size(100, 30), BackColor = Color.DodgerBlue, ForeColor = Color.White };
            btnBrowse.Click += new EventHandler(btnBrowse_Click);

            Label lblNameTitle = new Label { Text = "ชื่อ-นามสกุล:", Location = new Point(30, 300), AutoSize = true, ForeColor = Color.Gray };
            txtFullName = new TextBox { Location = new Point(30, 325), Size = new Size(290, 30), Font = new Font("Segoe UI", 12) };

            Label lblUserTitle = new Label { Text = "ชื่อผู้ใช้ (Username):", Location = new Point(30, 370), AutoSize = true, ForeColor = Color.Gray };
            txtUsername = new TextBox { Location = new Point(30, 395), Size = new Size(290, 30), Font = new Font("Segoe UI", 12), ReadOnly = true };

            lblRole = new Label { Text = "ตำแหน่ง: Admin", Location = new Point(30, 440), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.DarkOrange };

            btnSave = new Button { Text = "บันทึกข้อมูล", Location = new Point(30, 500), Size = new Size(290, 45), BackColor = Color.SeaGreen, ForeColor = Color.White, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            btnSave.Click += new EventHandler(btnSave_Click);

            cardProfile.Controls.AddRange(new Control[] { picProfile, btnBrowse, lblNameTitle, txtFullName, lblUserTitle, txtUsername, lblRole, btnSave });

            // Card History (ขวา)
            Panel cardHistory = new Panel { Location = new Point(430, 50), Size = new Size(520, 600), BackColor = Color.White };

            Label lblPassTitle = new Label { Text = "จัดการรหัสผ่าน", Location = new Point(30, 30), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
            txtPassword = new TextBox { Location = new Point(30, 70), Size = new Size(300, 30), Font = new Font("Segoe UI", 12), PasswordChar = '●', ReadOnly = true };
            btnChangePass = new Button { Text = "เปลี่ยนรหัสผ่าน", Location = new Point(350, 68), Size = new Size(140, 34), BackColor = Color.Orange, ForeColor = Color.White };
            btnChangePass.Click += new EventHandler(btnChangePass_Click);

            Label lblHistTitle = new Label { Text = "ประวัติการเข้าใช้งานล่าสุด", Location = new Point(30, 140), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
            dgvHistory = new DataGridView { Location = new Point(30, 180), Size = new Size(460, 380), ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false };

            cardHistory.Controls.AddRange(new Control[] { lblPassTitle, txtPassword, btnChangePass, lblHistTitle, dgvHistory });

            this.Controls.Add(cardProfile);
            this.Controls.Add(cardHistory);
        }
    }
}