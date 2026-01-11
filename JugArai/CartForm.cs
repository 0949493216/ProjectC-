using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace JugArai
{
    public partial class CartForm : Form
    {
        public CartForm()
        {
            InitializeComponent();
            InitializeGridViewButtons();
        }

        private void InitializeGridViewButtons()
        {
            // --- ปุ่มบวก (+) ---
            DataGridViewButtonColumn btnIncrease = new DataGridViewButtonColumn();
            btnIncrease.Name = "btnIncrease";
            btnIncrease.HeaderText = "";
            btnIncrease.Text = "+";
            btnIncrease.UseColumnTextForButtonValue = true;
            btnIncrease.Width = 35;
            btnIncrease.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            this.dgvCart.Columns.Add(btnIncrease);

            // --- ปุ่มลบ (-) ---
            DataGridViewButtonColumn btnDecrease = new DataGridViewButtonColumn();
            btnDecrease.Name = "btnDecrease";
            btnDecrease.HeaderText = "";
            btnDecrease.Text = "-";
            btnDecrease.UseColumnTextForButtonValue = true;
            btnDecrease.Width = 35;
            btnDecrease.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            this.dgvCart.Columns.Add(btnDecrease);

            // --- ปุ่มลบ (X) ---
            DataGridViewButtonColumn btnRemove = new DataGridViewButtonColumn();
            btnRemove.Name = "btnRemove";
            btnRemove.HeaderText = "";
            btnRemove.Text = "ลบ";
            btnRemove.UseColumnTextForButtonValue = true;
            btnRemove.Width = 50;
            btnRemove.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            this.dgvCart.Columns.Add(btnRemove);
        }

        private void CartForm_Load(object sender, EventArgs e)
        {
            LoadCart();
        }

        // --- (เมธอดนี้ถูกแก้ไข: เพิ่มการจัดรูปแบบตัวเลขและตาราง) ---
        private void LoadCart()
        {
            // 1. รีเซ็ตและโหลดข้อมูลใหม่
            dgvCart.DataSource = null;
            dgvCart.DataSource = ShoppingCart.Items.ToList();

            // 2. ซ่อนคอลัมน์ที่ไม่จำเป็น
            if (dgvCart.Columns.Contains("ProductId")) dgvCart.Columns["ProductId"].Visible = false;
            if (dgvCart.Columns.Contains("Stock")) dgvCart.Columns["Stock"].Visible = false;

            // 3. --- [เพิ่มใหม่] วนลูปจัดรูปแบบตัวเลข (คอมม่า + ชิดขวา) ---
            foreach (DataGridViewColumn col in dgvCart.Columns)
            {
                // เช็คว่าเป็นคอลัมน์ตัวเลข หรือ ราคา หรือ จำนวน
                if (col.ValueType == typeof(decimal) ||
                    col.ValueType == typeof(int) ||
                    col.Name.Contains("Price") ||
                    col.Name.Contains("Total") ||
                    col.Name.Contains("Quantity"))
                {
                    // N2 = มีลูกน้ำ + ทศนิยม 2 ตำแหน่ง (เช่น 1,500.00)
                    col.DefaultCellStyle.Format = "N2";
                    // จัดชิดขวา
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }

            // 4. --- [เพิ่มใหม่] เปลี่ยนชื่อหัวตารางเป็นภาษาไทย ---
            if (dgvCart.Columns.Contains("ProductName")) dgvCart.Columns["ProductName"].HeaderText = "สินค้า";
            if (dgvCart.Columns.Contains("Price")) dgvCart.Columns["Price"].HeaderText = "ราคา/ชิ้น";
            if (dgvCart.Columns.Contains("Quantity")) dgvCart.Columns["Quantity"].HeaderText = "จำนวน";
            if (dgvCart.Columns.Contains("TotalPrice")) dgvCart.Columns["TotalPrice"].HeaderText = "รวม";

            // 5. จัดขนาดคอลัมน์ (Layout)
            if (dgvCart.Columns.Contains("ProductName"))
                dgvCart.Columns["ProductName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            if (dgvCart.Columns.Contains("Price"))
                dgvCart.Columns["Price"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            if (dgvCart.Columns.Contains("Quantity"))
                dgvCart.Columns["Quantity"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            if (dgvCart.Columns.Contains("TotalPrice"))
                dgvCart.Columns["TotalPrice"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;

            // 6. อัปเดตยอดรวมด้านล่าง
            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            decimal total = ShoppingCart.CalculateTotal();
            // แสดงยอดรวมแบบมีคอมม่า
            lblTotalPrice.Text = $"ยอดรวมทั้งหมด: {total:N2} บาท";
        }

        private void dgvCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // ตรวจสอบว่ามีคอลัมน์ ProductId อยู่จริงหรือไม่ก่อนดึงค่า
            if (dgvCart.Columns.Contains("ProductId") && dgvCart.Rows[e.RowIndex].Cells["ProductId"].Value != null)
            {
                int productId = (int)dgvCart.Rows[e.RowIndex].Cells["ProductId"].Value;

                if (e.ColumnIndex == dgvCart.Columns["btnIncrease"].Index)
                {
                    ShoppingCart.IncreaseQuantity(productId);
                }
                else if (e.ColumnIndex == dgvCart.Columns["btnDecrease"].Index)
                {
                    ShoppingCart.DecreaseQuantity(productId);
                }
                else if (e.ColumnIndex == dgvCart.Columns["btnRemove"].Index)
                {
                    if (MessageBox.Show("คุณต้องการลบสินค้านี้ออกจากตะกร้า?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        ShoppingCart.RemoveItem(productId);
                    }
                }

                LoadCart(); // รีเฟรชตาราง
            }
        }

        private void btnBackToShop_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (ShoppingCart.Items.Count == 0)
            {
                MessageBox.Show("ตะกร้าของคุณว่างเปล่า", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ใช้ ConfirmOrderForm ตัวใหม่ (ที่คุณสร้างไว้ล่าสุด)
            ConfirmOrderForm checkoutForm = new ConfirmOrderForm();

            this.Hide();
            DialogResult result = checkoutForm.ShowDialog();

            if (result == DialogResult.OK)
            {
                ShoppingCart.Clear();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                this.Show();
                LoadCart();
            }
        }
    }
}