using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace JugArai
{
    public partial class ConfirmOrderForm : Form
    {
        // [แก้จุดที่ 1] เปลี่ยน localhost เป็น 127.0.0.1
        private readonly string connectionString = "server=127.0.0.1;user=root;password=;database=astralis_reg_db;";
        private decimal subTotal = 0m, vat = 0m, total = 0m;

        public ConfirmOrderForm() { InitializeComponent(); }

        private void ConfirmOrderForm_Load(object sender, EventArgs e)
        {
            try
            {
                dgvSummary.DataSource = ShoppingCart.Items.ToList();

                if (dgvSummary.Columns.Contains("Price"))
                {
                    dgvSummary.Columns["Price"].DefaultCellStyle.Format = "N2";
                    dgvSummary.Columns["Price"].HeaderText = "ราคา/ชิ้น";
                    dgvSummary.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                if (dgvSummary.Columns.Contains("TotalPrice"))
                {
                    dgvSummary.Columns["TotalPrice"].DefaultCellStyle.Format = "N2";
                    dgvSummary.Columns["TotalPrice"].HeaderText = "รวม";
                    dgvSummary.Columns["TotalPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                this.subTotal = ShoppingCart.CalculateTotal();
                this.vat = this.subTotal * 0.07m;
                this.total = this.subTotal + this.vat;

                lblSubtotal.Text = this.subTotal.ToString("C2");
                lblVat.Text = this.vat.ToString("C2");
                lblTotal.Text = this.total.ToString("C2");

                if (dgvSummary.Columns.Contains("ProductId")) dgvSummary.Columns["ProductId"].Visible = false;
                if (dgvSummary.Columns.Contains("Stock")) dgvSummary.Columns["Stock"].Visible = false;

                dgvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch { }
        }

        private void btnCancel_Click(object sender, EventArgs e) { this.DialogResult = DialogResult.Cancel; this.Close(); }

        private void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAddress.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบถ้วน", "แจ้งเตือน");
                return;
            }

            // เพิ่ม Try-Catch เพื่อดู Error ถ้าบันทึกไม่ได้
            try
            {
                long orderId = SaveOrderToDatabase();

                if (orderId > 0)
                {
                    PaymentForm paymentForm = new PaymentForm(
                        orderId,
                        txtName.Text,
                        txtAddress.Text,
                        txtPhone.Text,
                        txtNotes.Text,
                        this.total,
                        ShoppingCart.Items
                    );

                    this.Hide();
                    paymentForm.ShowDialog();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("บันทึกออเดอร์ล้มเหลว: " + ex.Message, "Error");
            }
        }

        private long SaveOrderToDatabase()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                // [แก้จุดที่ 2] เพิ่ม column 'status' ลงไปใน SQL (ตั้งค่าเริ่มต้นเป็น 'รอชำระเงิน')
                // เพื่อป้องกัน Error กรณี Database ห้ามเป็นค่าว่าง
                string sqlOrder = @"INSERT INTO orders 
                                   (user_id, total_amount, subtotal, vat, customer_name, address, phone, notes, order_date, status) 
                                   VALUES 
                                   (@uid, @total, @sub, @vat, @name, @addr, @phone, @note, NOW(), 'รอชำระเงิน')";

                MySqlCommand cmd = new MySqlCommand(sqlOrder, conn);
                int uid = (CurrentUser.UserId == 0) ? 1 : CurrentUser.UserId;

                cmd.Parameters.AddWithValue("@uid", uid);
                cmd.Parameters.AddWithValue("@total", this.total);
                cmd.Parameters.AddWithValue("@sub", this.subTotal);
                cmd.Parameters.AddWithValue("@vat", this.vat);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@addr", txtAddress.Text);
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@note", txtNotes.Text);

                cmd.ExecuteNonQuery();
                long newOrderId = cmd.LastInsertedId; // ดึง ID ของออเดอร์ที่เพิ่งสร้าง

                // บันทึกรายการสินค้าลง order_details
                foreach (var item in ShoppingCart.Items)
                {
                    string sqlDetail = "INSERT INTO order_details (order_id, product_id, quantity, price_per_unit) VALUES (@oid, @pid, @qty, @price)";
                    MySqlCommand cmdDetail = new MySqlCommand(sqlDetail, conn);
                    cmdDetail.Parameters.AddWithValue("@oid", newOrderId);
                    cmdDetail.Parameters.AddWithValue("@pid", item.ProductId);
                    cmdDetail.Parameters.AddWithValue("@qty", item.Quantity);
                    cmdDetail.Parameters.AddWithValue("@price", item.Price); // ใช้ Price (ราคาต่อชิ้น) ไม่ใช่ TotalPrice
                    cmdDetail.ExecuteNonQuery();
                }
                return newOrderId;
            }
        }
    }
}