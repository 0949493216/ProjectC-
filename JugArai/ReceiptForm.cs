using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.Windows.Forms;

namespace JugArai
{
    public partial class ReceiptForm : Form
    {
        private long _orderId;
        private string _name, _addr, _phone;
        private decimal _total;
        private Image _slip;
        private List<CartItem> _items;

        // เลขประจำตัวผู้เสียภาษี (สมมติขึ้นมา)
        private const string TAX_ID = "0105566001234";

        public ReceiptForm(long orderId, string name, string addr, string phone, decimal total, Image slip, List<CartItem> items)
        {
            InitializeComponent();
            _orderId = orderId;
            _name = name;
            _addr = addr;
            _phone = phone;
            _total = total;
            _slip = slip;
            _items = items;
        }

        private void ReceiptForm_Load(object sender, EventArgs e)
        {
            // --- คำนวณ VAT (ถอดใน) ---
            decimal priceBeforeVat = _total * 100m / 107m;
            decimal vatAmount = _total - priceBeforeVat;

            // สร้างรายการสินค้า (Text)
            string itemsText = "";
            if (_items != null)
            {
                foreach (var item in _items)
                {
                    itemsText += $"{item.ProductName} (x{item.Quantity}) - {item.TotalPrice.ToString("N2")} บ.\r\n";
                }
            }

            // [แก้ไขจุดที่ 1] เพิ่มเลขผู้เสียภาษีใน TextBox ที่แสดงหน้าจอ
            txtReceipt.Text =
                "            ใบเสร็จรับเงิน (Receipt)\r\n" +
                $"      เลขประจำตัวผู้เสียภาษี: {TAX_ID}\r\n" + // <-- เพิ่มบรรทัดนี้
                "--------------------------------------------------\r\n" +
                $"เลขที่คำสั่งซื้อ: #{_orderId}\r\n" +
                $"วันที่: {DateTime.Now:dd/MM/yyyy HH:mm}\r\n\r\n" +
                $"ลูกค้า: {_name}\r\n" +
                $"เบอร์โทร: {_phone}\r\n" +
                $"ที่อยู่จัดส่ง: {_addr}\r\n" +
                "--------------------------------------------------\r\n" +
                "รายการสินค้า:\r\n" +
                itemsText +
                "--------------------------------------------------\r\n" +
                $"รวมเป็นเงิน:      {priceBeforeVat.ToString("N2")} บาท\r\n" +
                $"ภาษีมูลค่าเพิ่ม 7%: {vatAmount.ToString("N2")} บาท\r\n" +
                $"ยอดสุทธิ:        {_total.ToString("N2")} บาท\r\n" +
                "--------------------------------------------------\r\n" +
                "สถานะ: ชำระเงินแล้ว (แนบสลิปเรียบร้อย)\r\n" +
                "ขอบคุณที่อุดหนุน Astralis Jewelry";

            if (_slip != null) picSlipShow.Image = _slip;
        }

        private void btnPrintPDF_Click(object sender, EventArgs e)
        {
            int width = 850;
            int itemCount = (_items != null) ? _items.Count : 0;
            // เพิ่มความสูงกระดาษเผื่อพื้นที่บรรทัดใหม่
            int height = 1550 + (itemCount * 40);

            using (Bitmap bmp = new Bitmap(width, height))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    DrawReceiptContent(g);

                    SaveFileDialog sfd = new SaveFileDialog();
                    sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
                    sfd.FileName = $"Receipt_{_orderId}_{DateTime.Now:yyyyMMdd}";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        bmp.Save(sfd.FileName, ImageFormat.Png);

                        try
                        {
                            Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("บันทึกสำเร็จ แต่เปิดไฟล์อัตโนมัติไม่ได้: " + ex.Message);
                        }
                    }
                }
            }
        }

        private void DrawReceiptContent(Graphics g)
        {
            Font titleFont = new Font("Arial", 24, FontStyle.Bold);
            Font headerFont = new Font("Arial", 16, FontStyle.Bold);
            Font bodyFont = new Font("Arial", 14);
            Font itemFont = new Font("Arial", 14);
            // เพิ่มฟอนต์ตัวเล็กหน่อยสำหรับเลข Tax ID
            Font smallFont = new Font("Arial", 12);

            float x = 50;
            float y = 50;

            // [แก้ไขจุดที่ 2] เพิ่มเลขผู้เสียภาษีตอนวาดรูป
            g.DrawString("Astralis Jewelry", titleFont, Brushes.DarkBlue, x, y); y += 45;

            // วาดเลขผู้เสียภาษีใต้ชื่อร้าน
            g.DrawString($"เลขประจำตัวผู้เสียภาษี: {TAX_ID}", smallFont, Brushes.Gray, x, y); y += 40;

            g.DrawString("ใบเสร็จรับเงิน / Receipt", headerFont, Brushes.Black, x, y); y += 50;
            g.DrawLine(Pens.Black, x, y, 800, y); y += 20;

            // ข้อมูลทั่วไป
            g.DrawString($"เลขที่คำสั่งซื้อ: #{_orderId}", bodyFont, Brushes.Black, x, y); y += 35;
            g.DrawString($"วันที่: {DateTime.Now:dd/MM/yyyy HH:mm}", bodyFont, Brushes.Black, x, y); y += 45;

            g.DrawString($"ลูกค้า: {_name}", bodyFont, Brushes.Black, x, y); y += 35;
            g.DrawString($"เบอร์โทร: {_phone}", bodyFont, Brushes.Black, x, y); y += 35;

            RectangleF rectAddress = new RectangleF(x, y, 750, 80);
            g.DrawString($"ที่อยู่: {_addr}", bodyFont, Brushes.Black, rectAddress); y += 80;

            g.DrawLine(Pens.Black, x, y, 800, y); y += 20;

            // --- รายการสินค้า ---
            g.DrawString("รายการสินค้า:", headerFont, Brushes.Black, x, y); y += 40;
            if (_items != null)
            {
                foreach (var item in _items)
                {
                    g.DrawString($"- {item.ProductName} (x{item.Quantity})", itemFont, Brushes.Black, x, y);

                    string priceText = item.TotalPrice.ToString("N2");
                    float textWidth = g.MeasureString(priceText, itemFont).Width;
                    g.DrawString(priceText, itemFont, Brushes.Black, 800 - textWidth, y);
                    y += 35;
                }
            }

            g.DrawLine(Pens.Black, x, y, 800, y); y += 20;

            // --- ส่วนคำนวณ VAT และ ยอดรวม ---
            decimal priceBeforeVat = _total * 100m / 107m;
            decimal vatAmount = _total - priceBeforeVat;

            // 1. ราคารวมสินค้า
            g.DrawString("รวมเป็นเงิน:", bodyFont, Brushes.Black, x, y);
            string subText = priceBeforeVat.ToString("N2");
            g.DrawString(subText, bodyFont, Brushes.Black, 800 - g.MeasureString(subText, bodyFont).Width, y);
            y += 35;

            // 2. VAT
            g.DrawString("ภาษีมูลค่าเพิ่ม 7%:", bodyFont, Brushes.Black, x, y);
            string vatText = vatAmount.ToString("N2");
            g.DrawString(vatText, bodyFont, Brushes.Black, 800 - g.MeasureString(vatText, bodyFont).Width, y);
            y += 45;

            // 3. ยอดสุทธิ
            g.DrawString("ยอดสุทธิ:", titleFont, Brushes.DarkMagenta, x, y);
            string totalText = _total.ToString("N2") + " บาท";
            g.DrawString(totalText, titleFont, Brushes.DarkMagenta, 800 - g.MeasureString(totalText, titleFont).Width, y);
            y += 60;

            g.DrawString("สถานะ: ชำระเงินเรียบร้อย", bodyFont, Brushes.Green, x, y); y += 50;

            if (_slip != null)
            {
                y += 20;
                g.DrawString("หลักฐานการโอนเงิน:", headerFont, Brushes.Gray, x, y); y += 40;
                g.DrawImage(_slip, (int)x, (int)y, 300, 400);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
    }
}