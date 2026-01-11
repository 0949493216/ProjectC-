using System;
using System.Windows.Forms;

namespace JugArai
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            // กดปุ่ม Dashboard อัตโนมัติเมื่อเปิดโปรแกรม
            btnDashboard.PerformClick();
        }

        private void LoadPage(UserControl pageToLoad)
        {
            // *** จุดสังเกต: ตรงนี้คุณใช้ชื่อ dataGridView1 เป็นชื่อ Panel หรือเปล่า? ***
            // ปกติ Panel ที่เอาไว้แสดงหน้าจอควรชื่อ panelContainer หรือ mainPanel
            // แต่ถ้าในหน้า Design คุณตั้งชื่อ Panel ว่า dataGridView1 ก็ใช้ตามนี้ได้ครับ
            // แต่ถ้า Error ให้เปลี่ยนชื่อตรงนี้เป็นชื่อ Panel จริงๆ ของคุณ

            // ล้างหน้าเก่า
            if (dataGridView1.Controls.Count > 0)
                dataGridView1.Controls.Clear();

            // ใส่หน้าใหม่
            pageToLoad.Dock = DockStyle.Fill;
            dataGridView1.Controls.Add(pageToLoad);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Dashboard";
            // *** แก้ไขตรงนี้: เรียก New หน้าจอ ไม่ใช่ New ตาราง ***
            LoadPage(new Page_Dashboard());
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Stock";
            LoadPage(new Page_Stock());
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Sales";
            LoadPage(new Page_Profile()); 
        }

        private void btnLoginHistory_Click(object sender, EventArgs e)
        {
            lblHeaderTitle.Text = "Login History";
            LoadPage(new Page_OrderList());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}