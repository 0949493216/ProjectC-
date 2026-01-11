using System;
using System.Windows.Forms;

namespace JugArai
{
    // *** นี่คือโค้ด Logic ที่ถูกต้องสำหรับ AdminPasswordForm ***
    public partial class AdminPasswordForm : Form
    {
        // (สร้าง Property นี้ เพื่อให้หน้า Login ดึงรหัสที่กรอกไปใช้ได้)
        public string Password { get; private set; }

        public AdminPasswordForm()
        {
            InitializeComponent();
        }

        // --- ปุ่ม "ตกลง" ---
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // 1. เก็บค่ารหัสผ่านที่กรอก
            this.Password = txtPassword.Text;

            // 2. ส่งสัญญาณว่า "OK"
            this.DialogResult = DialogResult.OK;

            // 3. ปิดฟอร์ม
            this.Close();
        }

        // --- ปุ่ม "ยกเลิก" ---
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // 1. ส่งสัญญาณว่า "Cancel"
            this.DialogResult = DialogResult.Cancel;

            // 2. ปิดฟอร์ม
            this.Close();
        }
    }
}