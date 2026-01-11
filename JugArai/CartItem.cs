using System.ComponentModel;

namespace JugArai
{
    // นี่คือ "พิมพ์เขียว" ของสินค้า 1 ชิ้นในตะกร้า
    public class CartItem
    {
        [DisplayName("รหัสสินค้า")]
        public int ProductId { get; set; }

        [DisplayName("ชื่อสินค้า")]
        public string ProductName { get; set; }

        [DisplayName("ราคาต่อชิ้น")]
        public decimal Price { get; set; }

        [DisplayName("จำนวน")]
        public int Quantity { get; set; }

        // --- (นี่คือบรรทัดที่ต้องเพิ่ม ถ้ายังไม่มี) ---
        [DisplayName("สต็อก")]
        public int Stock { get; set; } // <-- นี่คือสต็อกสูงสุดที่มี
        // --- (จบส่วนที่เพิ่ม) ---

        [DisplayName("ราคารวม")]
        public decimal TotalPrice
        {
            get { return Price * Quantity; }
        }
    }
}