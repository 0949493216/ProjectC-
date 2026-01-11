using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace JugArai
{
    public partial class Page_Stock : UserControl
    {
        private readonly string connectionString = "server=localhost;user=root;password=;database=astralis_reg_db;";

        // 1. ประกาศตัวแปรหลักไว้ตรงนี้ เพื่อให้ทุกฟังก์ชันมองเห็น (แก้ปัญหาตัวแดง)
        private DataTable dtStock = new DataTable();

        public Page_Stock()
        {
            InitializeComponent();
        }

        private void Page_Stock_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // ดึงข้อมูลโดยใช้ชื่อคอลัมน์ภาษาอังกฤษ (id, name, category...)
                    string query = "SELECT id, name, category, price, quantity FROM products ORDER BY id DESC;";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);

                    dtStock.Clear(); // ล้างของเก่า
                    adapter.Fill(dtStock);

                    // --- สร้างคอลัมน์ "สถานะ" (Status) ---
                    if (!dtStock.Columns.Contains("status"))
                    {
                        dtStock.Columns.Add("status", typeof(string));
                    }

                    // --- คำนวณสถานะ ---
                    foreach (DataRow row in dtStock.Rows)
                    {
                        int quantity = Convert.ToInt32(row["quantity"]);
                        if (quantity == 0) row["status"] = "สินค้าหมด";
                        else if (quantity <= 10) row["status"] = "สต็อกต่ำ";
                        else row["status"] = "ปกติ";
                    }

                    // เอาข้อมูลใส่ตาราง
                    dgvProducts.DataSource = dtStock;

                    // --- ตั้งค่าหัวคอลัมน์ (ชื่อไทย) และจัดรูปแบบตัวเลข ---
                    if (dgvProducts.Columns.Contains("id"))
                        dgvProducts.Columns["id"].HeaderText = "รหัสสินค้า";

                    if (dgvProducts.Columns.Contains("name"))
                        dgvProducts.Columns["name"].HeaderText = "ชื่อสินค้า";

                    if (dgvProducts.Columns.Contains("category"))
                        dgvProducts.Columns["category"].HeaderText = "หมวดหมู่";

                    if (dgvProducts.Columns.Contains("price"))
                    {
                        dgvProducts.Columns["price"].HeaderText = "ราคา";
                        dgvProducts.Columns["price"].DefaultCellStyle.Format = "N2"; // ใส่คอมม่า + ทศนิยม 2 ตำแหน่ง
                        dgvProducts.Columns["price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    if (dgvProducts.Columns.Contains("quantity"))
                    {
                        dgvProducts.Columns["quantity"].HeaderText = "จำนวน";
                        dgvProducts.Columns["quantity"].DefaultCellStyle.Format = "N0"; // ใส่คอมม่า ไม่มีทศนิยม
                        dgvProducts.Columns["quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    if (dgvProducts.Columns.Contains("status"))
                        dgvProducts.Columns["status"].HeaderText = "สถานะ";

                    // ขยายช่องให้เต็มจอ
                    dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        // --- ระบบค้นหา ---
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // เช็กว่ามีข้อมูลไหม
            if (dtStock.Rows.Count > 0)
            {
                string keyword = txtSearch.Text.Trim();

                try
                {
                    // 2. แก้ไขการค้นหา: ใช้ชื่อคอลัมน์ภาษาอังกฤษ 'name' และ 'id' ตามที่ดึงมาจาก SQL
                    // (แม้หน้าจอจะโชว์ว่า "ชื่อสินค้า" แต่โปรแกรมรู้จักมันในชื่อ "name")
                    string filter = string.Format("name LIKE '%{0}%' OR Convert(id, 'System.String') LIKE '%{0}%'", keyword);
                    dtStock.DefaultView.RowFilter = filter;
                }
                catch (Exception)
                {
                    // กัน Error กรณีพิมพ์อักขระพิเศษ
                }
            }
        }

        // --- จัดสีตามสถานะ ---
        private void dgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvProducts.Columns.Contains("status") && e.ColumnIndex == dgvProducts.Columns["status"].Index && e.Value != null)
            {
                string status = e.Value.ToString();

                if (status == "สินค้าหมด")
                {
                    e.CellStyle.BackColor = Color.Salmon;
                    e.CellStyle.ForeColor = Color.White;
                }
                else if (status == "สต็อกต่ำ")
                {
                    e.CellStyle.BackColor = Color.Gold;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else // ปกติ
                {
                    e.CellStyle.BackColor = Color.MediumSeaGreen;
                    e.CellStyle.ForeColor = Color.White;
                }
            }
        }

        // --- ปุ่มเพิ่มสินค้า ---
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            ProductEditForm form = new ProductEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
            }
        }

        // --- ปุ่มแก้ไขสินค้า ---
        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกสินค้าที่ต้องการแก้ไข", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ใช้ชื่อคอลัมน์ "id" (ตาม SQL)
            int selectedProductId = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["id"].Value);

            ProductEditForm form = new ProductEditForm(selectedProductId);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}