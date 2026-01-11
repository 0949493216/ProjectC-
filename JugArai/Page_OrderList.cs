using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Text;

namespace JugArai
{
    public partial class Page_OrderList : UserControl
    {
        // 1. ตรวจสอบชื่อ Database ให้ตรงกับใน XAMPP ของคุณ
        private readonly string connectionString = "server=localhost;user=root;password=;database=astralis_reg_db;";
        private int selectedOrderId = -1;

        public Page_OrderList()
        {
            InitializeComponent();
            // ผูก Event การคลิกตาราง
            this.dgvOrders.CellClick += new DataGridViewCellEventHandler(this.dgvOrders_CellClick);
        }

        // --- แก้ไขจุดที่ 1: เปลี่ยนชื่อให้ตรงกับ Page_OrderList_Load ---
        private void Page_OrderList_Load(object sender, EventArgs e)
        {
            LoadAllOrders();
        }

        private void LoadAllOrders()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // ดึงข้อมูลหลักจากตาราง orders
                    string sql = @"SELECT id, customer_name AS 'ลูกค้า', order_date AS 'วันที่สั่งซื้อ', 
                                   total_amount AS 'ยอดรวม', status AS 'สถานะ' 
                                   FROM orders ORDER BY id DESC";

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvOrders.DataSource = dt;

                    // ตั้งค่าความสวยงามของตาราง
                    if (dgvOrders.Columns.Contains("ยอดรวม"))
                        dgvOrders.Columns["ยอดรวม"].DefaultCellStyle.Format = "N2";

                    dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex) { MessageBox.Show("โหลดข้อมูลล้มเหลว: " + ex.Message); }
        }

        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                // ดึงค่า ID จากแถวที่คลิก
                var valId = dgvOrders.Rows[e.RowIndex].Cells["id"].Value;
                if (valId != DBNull.Value)
                {
                    selectedOrderId = Convert.ToInt32(valId);

                    string customer = dgvOrders.Rows[e.RowIndex].Cells["ลูกค้า"].Value.ToString();
                    string status = dgvOrders.Rows[e.RowIndex].Cells["สถานะ"].Value.ToString();

                    // แสดงข้อมูลเบื้องต้นที่ Label
                    lblOrderId.Text = $"ออเดอร์หมายเลข #{selectedOrderId}";
                    lblCustomerInfo.Text = $"ผู้สั่งซื้อ: {customer}\nสถานะปัจจุบัน: {status}";

                    // เลือกค่าใน ComboBox ให้ตรงกับสถานะจริง
                    cboStatus.SelectedItem = status;

                    // โหลดรายการสินค้า และ รูปภาพสลิป
                    LoadOrderDetails(selectedOrderId);
                    LoadOrderSlip(selectedOrderId);
                }
            }
            catch (Exception ex) { MessageBox.Show("แสดงรายละเอียดไม่ได้: " + ex.Message); }
        }

        private void LoadOrderDetails(int orderId)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // เชื่อมตารางเพื่อดึงชื่อสินค้าและคำนวณราคาสุทธิ
                    string sql = @"SELECT 
                                    IFNULL(p.name, 'สินค้าถูกลบ') AS 'ชื่อสินค้า', 
                                    od.price_per_unit AS 'ราคาต่อชิ้น', 
                                    od.quantity AS 'จำนวน', 
                                    (od.price_per_unit * od.quantity) AS 'ราคารวม'
                                   FROM order_details od
                                   LEFT JOIN products p ON od.product_id = p.id
                                   WHERE od.order_id = @oid";

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@oid", orderId);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvOrderItems.DataSource = dt;

                    if (dgvOrderItems.Columns.Contains("ราคาต่อชิ้น")) dgvOrderItems.Columns["ราคาต่อชิ้น"].DefaultCellStyle.Format = "N2";
                    if (dgvOrderItems.Columns.Contains("ราคารวม")) dgvOrderItems.Columns["ราคารวม"].DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex) { MessageBox.Show("โหลดรายการสินค้าพัง: " + ex.Message); }
        }

        private void LoadOrderSlip(int orderId)
        {
            // ล้างรูปเก่าทิ้งก่อนเสมอ ป้องกันความสับสน
            if (picSlip.Image != null) { picSlip.Image.Dispose(); picSlip.Image = null; }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT slip_image FROM orders WHERE id = @oid";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@oid", orderId);

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        if (result is byte[] rawBytes)
                        {
                            try
                            {
                                // ลองโหลดแบบ Binary ก่อน
                                using (MemoryStream ms = new MemoryStream(rawBytes))
                                {
                                    picSlip.Image = Image.FromStream(ms);
                                }
                            }
                            catch
                            {
                                // ถ้าพัง แสดงว่า Bytes นั้นคือ "ชื่อไฟล์" (UTF-8)
                                string fileName = Encoding.UTF8.GetString(rawBytes);
                                LoadImageFromFile(fileName);
                            }
                        }
                        else
                        {
                            LoadImageFromFile(result.ToString());
                        }
                    }
                }
            }
            catch { /* ปล่อยว่างเพื่อไม่ให้โปรแกรมค้างหากหารูปไม่เจอ */ }
        }

        private void LoadImageFromFile(string fileName)
        {
            try
            {
                // หารูปในโฟลเดอร์ Debug/images หรือ Release/images
                string path = Path.Combine(Application.StartupPath, "images", fileName);
                if (File.Exists(path))
                {
                    // ใช้ MemoryStream เพื่อไม่ให้ไฟล์ถูก Lock (จะได้ลบหรือแก้ไขไฟล์ได้ภายหลัง)
                    byte[] bytes = File.ReadAllBytes(path);
                    using (MemoryStream ms = new MemoryStream(bytes))
                    {
                        picSlip.Image = Image.FromStream(ms);
                    }
                }
            }
            catch { }
        }

        private void btnSaveStatus_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == -1)
            {
                MessageBox.Show("กรุณาเลือกออเดอร์ก่อนครับ");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE orders SET status = @status WHERE id = @oid";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                    cmd.Parameters.AddWithValue("@oid", selectedOrderId);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("อัปเดตสถานะเป็น [" + cboStatus.Text + "] เรียบร้อยแล้ว");
                        LoadAllOrders(); // รีโหลดตารางเพื่อให้เห็นการเปลี่ยนแปลง
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("บันทึกไม่สำเร็จ: " + ex.Message); }
        }

        // ฟังก์ชันสำหรับระบบค้นหาออเดอร์
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvOrders.DataSource is DataTable dt)
            {
                try
                {
                    // กรองข้อมูลจาก ID หรือ ชื่อลูกค้า โดยใช้ค่าจากช่อง txtSearch
                    dt.DefaultView.RowFilter = string.Format("Convert(id, 'System.String') LIKE '%{0}%' OR ลูกค้า LIKE '%{0}%'",
                        txtSearch.Text.Replace("'", "''"));
                }
                catch
                {
                    // ป้องกัน Error กรณีใส่ตัวอักษรพิเศษที่ SQL ไม่รองรับ
                }
            }
        }
    }
}