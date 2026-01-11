// ===== ไฟล์: ProductDetailForm.cs =====

using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace JugArai
{
    public partial class ProductDetailForm : Form
    {
        private readonly string connectionString = "server=localhost;user=root;password=;database=astralis_reg_db;";

        // ตัวแปรสำหรับ "เก็บ" ID สินค้าที่ถูกส่งเข้ามา
        private int selectedProductId;

        // 1. "แก้ไข" Constructor ให้รับ int (ID) เข้ามาได้
        public ProductDetailForm(int productId)
        {
            InitializeComponent();

            // 2. เก็บ ID ที่ได้รับมาไว้ในตัวแปร
            this.selectedProductId = productId;
        }

        // 3. เมื่อฟอร์มโหลด ให้ดึงข้อมูลจากฐานข้อมูล
        private void ProductDetailForm_Load(object sender, EventArgs e)
        {
            LoadProductDetails();
        }

        private void LoadProductDetails()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // 4. ค้นหาสินค้า "เฉพาะ" ID ที่ได้รับมา
                    string query = "SELECT name, category, price, description, image_path FROM products WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", this.selectedProductId);

                    // 5. ใช้ MySqlDataReader เพราะเรารู้ว่าได้ข้อมูลแค่ 1 แถว
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // 6. นำข้อมูลที่ได้ไปใส่ใน Label ต่างๆ
                            lblNameDetail.Text = reader["name"].ToString();
                            lblCategoryDetail.Text = reader["category"].ToString();
                            lblPriceDetail.Text = "฿" + Convert.ToDecimal(reader["price"]).ToString("N2");
                            lblDescriptionDetail.Text = reader["description"].ToString();

                            // 7. โหลดรูปภาพ
                            SetProductImage(reader["image_path"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading product details: " + ex.Message);
            }
        }

        // (โค้ดนี้เหมือนกับใน ProductCard.cs)
        private void SetProductImage(string imageFileName)
        {
            try
            {
                if (string.IsNullOrEmpty(imageFileName)) { picDetail.Image = null; return; }
                string fullPath = Path.Combine(Application.StartupPath, "images", imageFileName);
                if (File.Exists(fullPath))
                {
                    picDetail.Image = Image.FromFile(fullPath);
                }
                else
                {
                    picDetail.Image = null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading image: " + ex.Message);
                picDetail.Image = null;
            }
        }
    }
}