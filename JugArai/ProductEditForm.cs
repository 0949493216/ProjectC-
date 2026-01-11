using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO; // <-- (สำคัญมาก!) เพิ่มบรรทัดนี้สำหรับจัดการไฟล์
using System.Drawing; // (สำหรับแสดงรูป)

namespace JugArai
{
    public partial class ProductEditForm : Form
    {
        private readonly string connectionString = "server=localhost;user=root;password=;database=astralis_reg_db;";
        private int _productId = 0;

        // --- (Constructor 1: สำหรับ "เพิ่มใหม่") ---
        public ProductEditForm()
        {
            InitializeComponent();
            this.Text = "เพิ่มสินค้าใหม่";
            InitializeControls();
        }

        // --- (Constructor 2: สำหรับ "แก้ไข") ---
        public ProductEditForm(int productId)
        {
            InitializeComponent();
            this.Text = "แก้ไขสินค้า ID: " + productId;
            this._productId = productId;
            InitializeControls();
            LoadProductData();
        }

        // (เมธอดช่วยตั้งค่า)
        private void InitializeControls()
        {
            numPrice.Maximum = 1000000;
            numQuantity.Maximum = 100000;
            // ตั้งค่าหน้าต่างเลือกไฟล์
            openFileDialog1.Title = "เลือกรูปภาพสินค้า";
            openFileDialog1.Filter = "ไฟล์รูปภาพ|*.jpg;*.jpeg;*.png;*.gif|All files|*.*";
        }

        // --- (สำหรับโหมดแก้ไข) โหลดข้อมูลเดิมมาแสดง ---
        private void LoadProductData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM products WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", this._productId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtName.Text = reader["name"].ToString();
                            txtDescription.Text = reader["description"].ToString();
                            txtCategory.Text = reader["category"].ToString();
                            numPrice.Value = Convert.ToDecimal(reader["price"]);
                            numQuantity.Value = Convert.ToInt32(reader["quantity"]);
                            txtImagePath.Text = reader["image_path"].ToString();

                            // (เพิ่มใหม่) โหลดรูปตัวอย่าง
                            ShowImagePreview(txtImagePath.Text);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading product: " + ex.Message);
            }
        }

        // --- (เพิ่มใหม่) เมธอดสำหรับปุ่ม "เลือกรูป..." ---
        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // 1. ดึง "ที่อยู่" ของไฟล์ที่เลือก
                    string sourceFile = openFileDialog1.FileName;

                    // 2. ดึง "ชื่อ" ของไฟล์
                    string fileName = Path.GetFileName(sourceFile);

                    // 3. กำหนด "ที่อยู่" ปลายทาง (ในโฟลเดอร์ image ของโปรแกรม)
                    // (สำคัญ: ต้องมั่นใจว่าโฟลเดอร์ "image" (หรือ "images") มีอยู่จริง)
                    // (จากโค้ด ProductCard ของคุณ ผมคิดว่ามันชื่อ "image" (เอกพจน์)?)
                    string destFolder = Path.Combine(Application.StartupPath, "image");
                    string destFile = Path.Combine(destFolder, fileName);

                    // 4. (สำคัญ) สร้างโฟลเดอร์ "image" ถ้ายังไม่มี
                    if (!Directory.Exists(destFolder))
                    {
                        Directory.CreateDirectory(destFolder);
                    }

                    // 5. "คัดลอก" ไฟล์ (true = อนุญาตให้เขียนทับไฟล์เดิม)
                    File.Copy(sourceFile, destFile, true);

                    // 6. อัปเดต TextBox และ รูปตัวอย่าง
                    txtImagePath.Text = fileName; // (บันทึกแค่ชื่อไฟล์)
                    ShowImagePreview(fileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดในการคัดลอกไฟล์: " + ex.Message, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // --- (เพิ่มใหม่) เมธอดแสดงรูปตัวอย่าง ---
        private void ShowImagePreview(string imageFileName)
        {
            if (string.IsNullOrEmpty(imageFileName))
            {
                picPreview.Image = null;
                return;
            }

            try
            {
                string fullPath = Path.Combine(Application.StartupPath, "image", imageFileName);
                if (File.Exists(fullPath))
                {
                    // (ต้องใช้ MemoryStream เพื่อป้องกันไฟล์ถูกล็อค)
                    using (FileStream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                    {
                        picPreview.Image = Image.FromStream(stream);
                    }
                }
                else
                {
                    picPreview.Image = null; // ไม่พบรูป
                }
            }
            catch (Exception)
            {
                picPreview.Image = null; // (รูปอาจจะเสีย)
            }
        }

        // --- ปุ่ม "บันทึก" ---
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || numPrice.Value <= 0)
            {
                MessageBox.Show("กรุณากรอกชื่อสินค้าและราคาให้ถูกต้อง", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query;
                    MySqlCommand cmd;

                    if (_productId == 0) // (INSERT)
                    {
                        query = "INSERT INTO products (name, description, category, price, quantity, image_path) " +
                                "VALUES (@name, @desc, @cat, @price, @qty, @img)";
                        cmd = new MySqlCommand(query, conn);
                    }
                    else // (UPDATE)
                    {
                        query = "UPDATE products SET name = @name, description = @desc, category = @cat, " +
                                "price = @price, quantity = @qty, image_path = @img WHERE id = @id";
                        cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", _productId);
                    }

                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@cat", txtCategory.Text.Trim());
                    cmd.Parameters.AddWithValue("@price", numPrice.Value);
                    cmd.Parameters.AddWithValue("@qty", numQuantity.Value);

                    // (สำคัญ) เราจะบันทึกค่าจาก TextBox (ซึ่งถูกอัปเดตโดยปุ่ม "เลือกรูป")
                    cmd.Parameters.AddWithValue("@img", txtImagePath.Text.Trim());

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("บันทึกข้อมูลสินค้าสำเร็จ", "Success");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving product: " + ex.Message);
            }
        }

        // --- ปุ่ม "ยกเลิก" ---
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}