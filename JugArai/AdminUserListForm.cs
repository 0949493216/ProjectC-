using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace JugArai
{
    public partial class AdminUserListForm : Form
    {
        private readonly string connectionString = "server=localhost;user=root;password=;database=astralis_reg_db;";

        public AdminUserListForm() { InitializeComponent(); }

        private void AdminUserListForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter("SELECT id, username, role FROM users", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // สร้าง DataGridView ให้แสดงปุ่ม "แก้ไข"
                dgvUsers.DataSource = dt;

                if (!dgvUsers.Columns.Contains("btnEdit"))
                {
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                    btn.Name = "btnEdit";
                    btn.HeaderText = "จัดการ";
                    btn.Text = "ดู/แก้ไข";
                    btn.UseColumnTextForButtonValue = true;
                    dgvUsers.Columns.Add(btn);
                }
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsers.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                int userId = Convert.ToInt32(dgvUsers.Rows[e.RowIndex].Cells["id"].Value);

                // เปิดหน้า Profile แต่ส่ง ID ของคนนั้นเข้าไป (เพื่อให้แอดมินแก้คนอื่นได้)
                UserProfileForm profile = new UserProfileForm(userId);
                profile.ShowDialog();

                LoadUsers(); // โหลดใหม่เผื่อมีการแก้ชื่อ
            }
        }
    }
}