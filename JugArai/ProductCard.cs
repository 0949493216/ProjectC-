using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace JugArai
{
    // *** นี่คือ "การ์ด" สินค้า 1 ชิ้น (ฉบับแก้ไข) ***
    public partial class ProductCard : UserControl
    {
        // --- 1. "ช่อง" รับข้อมูล (รวมสต็อก) ---
        public int CardProductId { get; set; }
        public string CardProductName { get; set; }
        public string CardProductCategory { get; set; }
        public decimal CardProductPrice { get; set; }
        public string CardProductImageName { get; set; }

        // --- (นี่คือบรรทัดที่ต้องเพิ่ม) ---
        public int CardProductStock { get; set; } // <-- ช่องรับค่าสตอกจาก ShopForm

        public ProductCard()
        {
            InitializeComponent();
        }

        private void ProductCard_Load(object sender, EventArgs e)
        {
            lblName.Text = this.CardProductName;
            lblCategory.Text = this.CardProductCategory;
            lblPrice.Text = "฿" + this.CardProductPrice.ToString("N2");
            SetProductImage(this.CardProductImageName);
        }

        private void SetProductImage(string imageFileName)
        {
            try
            {
                if (string.IsNullOrEmpty(imageFileName)) { picProduct.Image = null; return; }

                // (ถ้าโฟลเดอร์รูปของคุณชื่อ "images" ให้แก้ตรงนี้)
                string fullPath = Path.Combine(Application.StartupPath, "image", imageFileName);

                if (File.Exists(fullPath))
                {
                    using (FileStream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                    {
                        picProduct.Image = Image.FromStream(stream);
                    }
                }
                else
                {
                    picProduct.Image = null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading image: " + ex.Message);
                picProduct.Image = null;
            }
        }

        // --- 2. (แก้ไข) ปุ่ม "เพิ่มลงตะกร้า" ---
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            // สร้าง CartItem ใหม่
            CartItem newItem = new CartItem
            {
                ProductId = this.CardProductId,
                ProductName = this.CardProductName,
                Price = this.CardProductPrice,
                Quantity = 1, // (เพิ่ม 1 ชิ้น)

                // --- (นี่คือบรรทัดที่แก้ไข) ---
                Stock = this.CardProductStock // <-- ส่งค่าสต็อกที่รับมา ไปให้ตะกร้า
            };

            // 3. เรียก "ตะกร้าส่วนกลาง" (ที่อัปเกรดแล้ว)
            ShoppingCart.AddItem(newItem);
        }
    }
}