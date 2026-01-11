using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Windows.Forms.DataVisualization.Charting;

namespace JugArai
{
    public partial class Page_Dashboard : UserControl
    {
        private readonly string connectionString = "server=localhost;user=root;password=;database=astralis_reg_db;";
        private string currentMode = "AllTime";

        private DataTable dtProductSummary = new DataTable();

        public Page_Dashboard()
        {
            InitializeComponent();
        }

        private void Page_Dashboard_Load(object sender, EventArgs e)
        {
            SetupFilters();
            LoadDashboardData();
        }

        private void SetupFilters()
        {
            string[] months = { "มกราคม", "กุมภาพันธ์", "มีนาคม", "เมษายน", "พฤษภาคม", "มิถุนายน",
                                "กรกฎาคม", "สิงหาคม", "กันยายน", "ตุลาคม", "พฤศจิกายน", "ธันวาคม" };
            cboMonth.Items.AddRange(months);
            cboMonth.SelectedIndex = DateTime.Now.Month - 1;

            int currentYear = DateTime.Now.Year;
            for (int i = currentYear - 5; i <= currentYear + 1; i++) cboYear.Items.Add(i);
            cboYear.SelectedItem = currentYear;

            btnAllTime.PerformClick();
        }

        private void btnAllTime_Click(object sender, EventArgs e) => SetMode("AllTime");
        private void btnDaily_Click(object sender, EventArgs e) => SetMode("Daily");
        private void btnMonthly_Click(object sender, EventArgs e) => SetMode("Monthly");
        private void btnYearly_Click(object sender, EventArgs e) => SetMode("Yearly");

        private void SetMode(string mode)
        {
            currentMode = mode;
            Color gray = Color.LightGray, active = Color.DodgerBlue;

            btnAllTime.BackColor = btnDaily.BackColor = btnMonthly.BackColor = btnYearly.BackColor = gray;
            btnAllTime.ForeColor = btnDaily.ForeColor = btnMonthly.ForeColor = btnYearly.ForeColor = Color.Black;

            dtpDate.Visible = cboMonth.Visible = cboYear.Visible = false;

            Button btn = mode == "AllTime" ? btnAllTime : mode == "Daily" ? btnDaily : mode == "Monthly" ? btnMonthly : btnYearly;
            btn.BackColor = active;
            btn.ForeColor = Color.White;

            if (mode == "AllTime") lblFilterLabel.Text = "ยอดขาย: ทั้งหมด";
            else if (mode == "Daily") { dtpDate.Visible = true; lblFilterLabel.Text = "ยอดขายวันที่: " + dtpDate.Value.ToString("dd/MM/yyyy"); }
            else if (mode == "Monthly") { cboMonth.Visible = cboYear.Visible = true; lblFilterLabel.Text = $"ยอดขายเดือน: {cboMonth.Text} {cboYear.Text}"; }
            else if (mode == "Yearly") { cboYear.Visible = true; lblFilterLabel.Text = $"ยอดขายปี: {cboYear.Text}"; }

            LoadDashboardData();
        }

        private void FilterChanged(object sender, EventArgs e) => LoadDashboardData();

        private void LoadDashboardData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string dateCondition = GetDateCondition();

                    LoadTotalSales(conn, dateCondition);
                    LoadChartTopProducts(conn, dateCondition);
                    LoadCategoryTable(conn, dateCondition); // (ใหม่) โหลดตารางหมวดหมู่
                    LoadProductSummaryTable(conn, dateCondition);
                }
            }
            catch (Exception ex) { /* Debug: MessageBox.Show(ex.Message); */ }
        }

        private string GetDateCondition()
        {
            System.Globalization.CultureInfo c = System.Globalization.CultureInfo.InvariantCulture;
            if (currentMode == "Daily") return $"DATE(o.order_date) = '{dtpDate.Value.ToString("yyyy-MM-dd", c)}'";
            if (currentMode == "Monthly") return $"MONTH(o.order_date) = {cboMonth.SelectedIndex + 1} AND YEAR(o.order_date) = {cboYear.SelectedItem}";
            if (currentMode == "Yearly") return $"YEAR(o.order_date) = {cboYear.SelectedItem}";
            return "1=1";
        }

        private void LoadTotalSales(MySqlConnection conn, string dateCondition)
        {
            string sql = $"SELECT IFNULL(SUM(total_amount), 0) FROM orders o WHERE {dateCondition}";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            lblSalesAmount.Text = Convert.ToDecimal(cmd.ExecuteScalar()).ToString("N2") + " บาท";
        }

        private void LoadChartTopProducts(MySqlConnection conn, string dateCondition)
        {
            string sql = $@"SELECT p.name, SUM(od.quantity) as total_qty
                            FROM order_details od
                            JOIN products p ON od.product_id = p.id
                            JOIN orders o ON od.order_id = o.id
                            WHERE {dateCondition}
                            GROUP BY p.id
                            ORDER BY total_qty DESC LIMIT 5";

            MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            chartTopProducts.Series.Clear();
            Series series = new Series("SoldUnits");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            foreach (DataRow row in dt.Rows) series.Points.AddXY(row["name"], row["total_qty"]);
            chartTopProducts.Series.Add(series);
        }

        // --- (ใหม่) โหลดตารางหมวดหมู่ (มีคอมม่า) ---
        private void LoadCategoryTable(MySqlConnection conn, string dateCondition)
        {
            string sql = $@"SELECT p.category AS 'หมวดหมู่', 
                                   SUM(od.quantity * p.price) as 'ยอดขายรวม (บาท)'
                            FROM order_details od
                            JOIN products p ON od.product_id = p.id
                            JOIN orders o ON od.order_id = o.id
                            WHERE {dateCondition}
                            GROUP BY p.category
                            ORDER BY SUM(od.quantity * p.price) DESC";

            MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvCategorySummary.DataSource = dt;

            // ตั้งค่าคอมม่า (N2 = มีทศนิยม 2 หลักและลูกน้ำ)
            if (dgvCategorySummary.Columns.Contains("ยอดขายรวม (บาท)"))
            {
                dgvCategorySummary.Columns["ยอดขายรวม (บาท)"].DefaultCellStyle.Format = "N2";
                dgvCategorySummary.Columns["ยอดขายรวม (บาท)"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        // --- โหลดตารางสินค้า (มีคอมม่า) ---
        private void LoadProductSummaryTable(MySqlConnection conn, string dateCondition)
        {
            string sql = $@"SELECT p.name AS 'สินค้า', 
                                   SUM(od.quantity) AS 'ขายได้ (ชิ้น)', 
                                   SUM(od.quantity * p.price) AS 'ยอดเงินรวม (บาท)'
                            FROM order_details od
                            JOIN products p ON od.product_id = p.id
                            JOIN orders o ON od.order_id = o.id
                            WHERE {dateCondition}
                            GROUP BY p.id
                            ORDER BY SUM(od.quantity) DESC";

            MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
            dtProductSummary = new DataTable();
            da.Fill(dtProductSummary);
            dgvProductSummary.DataSource = dtProductSummary;
            dgvProductSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ตั้งค่าคอมม่า (N0 = จำนวนเต็มมีลูกน้ำ, N2 = เงินมีลูกน้ำ)
            if (dgvProductSummary.Columns.Contains("ขายได้ (ชิ้น)"))
            {
                dgvProductSummary.Columns["ขายได้ (ชิ้น)"].DefaultCellStyle.Format = "N0";
                dgvProductSummary.Columns["ขายได้ (ชิ้น)"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvProductSummary.Columns.Contains("ยอดเงินรวม (บาท)"))
            {
                dgvProductSummary.Columns["ยอดเงินรวม (บาท)"].DefaultCellStyle.Format = "N2";
                dgvProductSummary.Columns["ยอดเงินรวม (บาท)"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dtProductSummary.Rows.Count > 0)
            {
                string keyword = txtSearch.Text.Trim().Replace("'", "''");
                try { dtProductSummary.DefaultView.RowFilter = $"สินค้า LIKE '%{keyword}%'"; } catch { }
            }
        }
    }
}