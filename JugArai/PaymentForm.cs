using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;                // [เพิ่ม] สำหรับจัดการไฟล์
using MySql.Data.MySqlClient;   // [เพิ่ม] สำหรับต่อ Database

namespace JugArai
{
    public partial class PaymentForm : Form
    {
        // Connection String (แก้เป็น 127.0.0.1 เพื่อความชัวร์)
        private readonly string connectionString = "server=127.0.0.1;user=root;password=;database=astralis_reg_db;";

        public long OrderId { get; set; }
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Note { get; set; }
        public decimal TotalAmount { get; set; }
        public Image SlipImage { get; set; }

        // ตัวแปรเก็บรายการสินค้า
        public List<CartItem> CartItems { get; set; }

        public PaymentForm(long orderId, string name, string address, string phone, string note, decimal total, List<CartItem> items)
        {
            InitializeComponent();
            this.OrderId = orderId;
            this.CustomerName = name;
            this.Address = address;
            this.Phone = phone;
            this.Note = note;
            this.TotalAmount = total;
            this.CartItems = items;
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            lblTotal.Text = $"ยอดโอน: {TotalAmount:C2}";
            lblInfo.Text = $"คุณ: {CustomerName}\r\nเบอร์: {Phone}\r\nที่อยู่: {Address}";

            try { picQRCode.Image = Properties.Resources.MyPromptPayQR; } catch { }
        }

        private void btnAttachSlip_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // โหลดรูปเข้าตัวแปร
                this.SlipImage = Image.FromFile(ofd.FileName);
                picSlip.Image = this.SlipImage;
                picSlip.SizeMode = PictureBoxSizeMode.Zoom; // จัดให้สวยงาม
                btnFinish.Enabled = true;
            }
        }

        // --- [จุดแก้ไขสำคัญ] ---
        private void btnFinish_Click(object sender, EventArgs e)
        {
            if (this.SlipImage == null)
            {
                MessageBox.Show("กรุณาแนบสลิปก่อนดำเนินการต่อ", "แจ้งเตือน");
                return;
            }

            try
            {
                // 1. ตั้งชื่อไฟล์รูปใหม่ (ใช้ OrderID นำหน้า จะได้ไม่ซ้ำ)
                // เช่น slip_25.jpg
                string fileName = $"slip_{this.OrderId}.jpg";

                // 2. กำหนดโฟลเดอร์ที่จะเก็บ (bin/Debug/images)
                string folderPath = Path.Combine(Application.StartupPath, "images");

                // ถ้าไม่มีโฟลเดอร์ images ให้สร้างใหม่
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // 3. บันทึกไฟล์รูปลงคอมพิวเตอร์
                string fullPath = Path.Combine(folderPath, fileName);
                this.SlipImage.Save(fullPath, System.Drawing.Imaging.ImageFormat.Jpeg);

                // 4. อัปเดตชื่อไฟล์ลง Database (ตาราง orders)
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // อัปเดตฟิลด์ slip_image ให้เป็นชื่อไฟล์ที่เราเพิ่งเซฟ
                    string sql = "UPDATE orders SET slip_image = @slipName, status = 'รอตรวจสอบ' WHERE id = @oid";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@slipName", fileName);
                        cmd.Parameters.AddWithValue("@oid", this.OrderId);
                        cmd.ExecuteNonQuery();
                    }
                }

                // 5. ไปหน้าใบเสร็จ (ส่งข้อมูลตามเดิม)
                ReceiptForm receipt = new ReceiptForm(OrderId, CustomerName, Address, Phone, TotalAmount, SlipImage, CartItems);
                this.Hide();
                receipt.ShowDialog();
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการบันทึกสลิป: " + ex.Message);
            }
        }
    }
}