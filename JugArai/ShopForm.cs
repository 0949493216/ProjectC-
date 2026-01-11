using System;
using System.Data;
using System.Drawing;
using System.Windows.Controls;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace JugArai
{
    public partial class ShopForm : Form
    {
        private readonly string connectionString = "server=localhost;user=root;password=;database=astralis_reg_db;";

        public ShopForm()
        {
            InitializeComponent();
        }

        private void ShopForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Cursor = Cursors.Hand; // เปลี่ยนเมาส์เป็นรูปมือ
            lblWelcome.Click += new EventHandler(this.OpenProfile_Click);
            // 1. โหลดหมวดหมู่ลง Dropdown ก่อน
            LoadCategories();

            // 2. โหลดสินค้าทั้งหมด
            LoadProducts();
        }

        // --- ฟังก์ชันดึงหมวดหมู่จาก Database อัตโนมัติ ---
        private void LoadCategories()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // ดึงเฉพาะชื่อหมวดหมู่ที่ไม่ซ้ำกัน
                    string query = "SELECT DISTINCT category FROM products WHERE category IS NOT NULL AND category != ''";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmbCategories.Items.Clear();
                    cmbCategories.Items.Add("ทั้งหมด"); // เพิ่มตัวเลือก "ทั้งหมด" ไว้บนสุด

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbCategories.Items.Add(reader["category"].ToString());
                        }
                    }
                }
                // เลือก "ทั้งหมด" เป็นค่าเริ่มต้น
                cmbCategories.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
        }

        // --- ฟังก์ชันโหลดสินค้า (ค้นหาตาม หมวดหมู่ + ชื่อ) ---
        private void LoadProducts()
        {
            flowLayoutPanelProducts.Controls.Clear();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // เริ่มต้น SQL พื้นฐาน
                    string query = "SELECT * FROM products WHERE quantity > 0";

                    // เงื่อนไข 1: ถ้าเลือกหมวดหมู่ (ที่ไม่ใช่ "ทั้งหมด")
                    if (cmbCategories.SelectedItem != null && cmbCategories.SelectedItem.ToString() != "ทั้งหมด")
                    {
                        query += " AND category = @category";
                    }

                    // เงื่อนไข 2: ถ้ามีการพิมพ์ค้นหา
                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        query += " AND name LIKE @search";
                    }

                    // เรียงลำดับล่าสุด
                    query += " ORDER BY id DESC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    // ใส่ค่า Parameter
                    if (cmbCategories.SelectedItem != null && cmbCategories.SelectedItem.ToString() != "ทั้งหมด")
                    {
                        cmd.Parameters.AddWithValue("@category", cmbCategories.SelectedItem.ToString());
                    }

                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");
                    }

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ProductCard card = new ProductCard();
                            card.CardProductId = Convert.ToInt32(reader["id"]);
                            card.CardProductName = reader["name"].ToString();
                            card.CardProductCategory = reader["category"].ToString();
                            card.CardProductPrice = Convert.ToDecimal(reader["price"]);
                            card.CardProductImageName = reader["image_path"].ToString();
                            card.CardProductStock = Convert.ToInt32(reader["quantity"]);
                            card.Margin = new Padding(10);
                            flowLayoutPanelProducts.Controls.Add(card);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        // เมื่อเลือก Dropdown เปลี่ยน -> ให้โหลดสินค้าใหม่
        private void cmbCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        // เมื่อพิมพ์ช่องค้นหา -> ให้โหลดสินค้าใหม่ทันที
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        // ปุ่มตะกร้า
        private void btnCart_Click(object sender, EventArgs e)
        {
            CartForm cartForm = new CartForm();
            this.Hide();
            if (cartForm.ShowDialog() == DialogResult.OK)
            {
                // ถ้ากลับมาจาก Cart (เช่น สั่งซื้อเสร็จแล้ว) ให้รีโหลดสินค้า เผื่อสต็อกลด
                LoadProducts();
            }
            this.Show();
        }

        // ปุ่ม Logout / Back
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void OpenProfile_Click(object sender, EventArgs e)
        {
            // เปิดหน้าโปรไฟล์ของตัวเอง (ไม่ต้องส่ง ID เพราะ default คือตัวเอง)
            UserProfileForm profile = new UserProfileForm();
            if (profile.ShowDialog() == DialogResult.OK)
            {
                // ถ้ามีการแก้ไขชื่อ ให้เปลี่ยนข้อความต้อนรับใหม่
                lblWelcome.Text = "ยินดีต้อนรับคุณ " + CurrentUser.UserName;
            }
        }
    }   

}