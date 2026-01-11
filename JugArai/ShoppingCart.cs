using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms; // (ต้องมี! สำหรับ MessageBox)

namespace JugArai
{
    // *** นี่คือ "สมอง" ตะกร้า (ฉบับแก้ไข) ***
    public static class ShoppingCart
    {
        public static List<CartItem> Items { get; private set; }

        static ShoppingCart()
        {
            Items = new List<CartItem>();
        }

        // --- 1. (แก้ไข) เมธอด AddItem ต้องเช็คสต็อก ---
        public static void AddItem(CartItem item)
        {
            var existingItem = Items.FirstOrDefault(i => i.ProductId == item.ProductId);

            if (existingItem != null)
            {
                // --- (ถ้ามีอยู่แล้ว) ---
                // (เช็คว่า "จำนวนในตะกร้า" น้อยกว่า "สต็อก" หรือไม่)
                if (existingItem.Quantity < existingItem.Stock)
                {
                    existingItem.Quantity++;
                    MessageBox.Show($"เพิ่ม '{existingItem.ProductName}' ลงในตะกร้า (ตอนนี้มี {existingItem.Quantity} ชิ้น)", "ตะกร้าสินค้า", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // (ถ้าสต็อกเต็ม)
                    MessageBox.Show($"สินค้า '{existingItem.ProductName}' มีในสต็อกเพียง {existingItem.Stock} ชิ้น ไม่สามารถเพิ่มได้อีก", "สต็อกเต็ม", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                // --- (ถ้าเป็นของใหม่) ---
                // (เช็คว่าสต็อกที่รับมา (item.Stock) ไม่เป็น 0)
                if (item.Stock > 0)
                {
                    Items.Add(item);
                    MessageBox.Show($"เพิ่ม '{item.ProductName}' ลงในตะกร้าแล้ว!", "ตะกร้าสินค้า", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // (นี่คือ Error ที่คุณเจอตอนนี้)
                    MessageBox.Show($"สินค้า '{item.ProductName}' หมดสต็อก", "สินค้าหมด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // (เมธอด +, -, ลบ - ไม่ต้องแก้)
        public static void IncreaseQuantity(int productId)
        {
            var existingItem = Items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                if (existingItem.Quantity < existingItem.Stock)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    MessageBox.Show($"สต็อกสินค้า '{existingItem.ProductName}' มีเพียง {existingItem.Stock} ชิ้น", "สต็อกเต็ม", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        public static void DecreaseQuantity(int productId)
        {
            var existingItem = Items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                if (existingItem.Quantity > 1)
                {
                    existingItem.Quantity--;
                }
            }
        }

        public static void RemoveItem(int productId)
        {
            var existingItem = Items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                Items.Remove(existingItem);
            }
        }

        // (เมธอดคำนวณ/ล้าง - ไม่ต้องแก้)
        public static decimal CalculateTotal()
        {
            return Items.Sum(item => item.TotalPrice);
        }

        public static void Clear()
        {
            Items.Clear();
        }
    }
}