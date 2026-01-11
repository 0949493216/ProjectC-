namespace JugArai
{
    partial class Page_Dashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new System.Windows.Forms.Label();
            this.cardSales = new System.Windows.Forms.Panel();
            this.lblSalesAmount = new System.Windows.Forms.Label();
            this.lblSalesTitle = new System.Windows.Forms.Label();
            this.chartTopProducts = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.dgvCategorySummary = new System.Windows.Forms.DataGridView();
            this.lblCategoryTitle = new System.Windows.Forms.Label();
            this.dgvProductSummary = new System.Windows.Forms.DataGridView();
            this.lblTableTitle = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.panelFilters = new System.Windows.Forms.Panel();
            this.lblFilterLabel = new System.Windows.Forms.Label();
            this.cboYear = new System.Windows.Forms.ComboBox();
            this.cboMonth = new System.Windows.Forms.ComboBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.btnYearly = new System.Windows.Forms.Button();
            this.btnMonthly = new System.Windows.Forms.Button();
            this.btnDaily = new System.Windows.Forms.Button();
            this.btnAllTime = new System.Windows.Forms.Button();
            this.cardSales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorySummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductSummary)).BeginInit();
            this.panelFilters.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(229, 54);
            this.lblTitle.TabIndex = 10;
            this.lblTitle.Text = "Dashboard";
            // 
            // cardSales
            // 
            this.cardSales.BackColor = System.Drawing.Color.White;
            this.cardSales.Controls.Add(this.lblSalesAmount);
            this.cardSales.Controls.Add(this.lblSalesTitle);
            this.cardSales.Location = new System.Drawing.Point(39, 180);
            this.cardSales.Name = "cardSales";
            this.cardSales.Size = new System.Drawing.Size(391, 132);
            this.cardSales.TabIndex = 1;
            // 
            // lblSalesAmount
            // 
            this.lblSalesAmount.AutoSize = true;
            this.lblSalesAmount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblSalesAmount.ForeColor = System.Drawing.Color.Green;
            this.lblSalesAmount.Location = new System.Drawing.Point(14, 36);
            this.lblSalesAmount.Name = "lblSalesAmount";
            this.lblSalesAmount.Size = new System.Drawing.Size(126, 54);
            this.lblSalesAmount.TabIndex = 0;
            this.lblSalesAmount.Text = "฿0.00";
            // 
            // lblSalesTitle
            // 
            this.lblSalesTitle.AutoSize = true;
            this.lblSalesTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblSalesTitle.Location = new System.Drawing.Point(20, 20);
            this.lblSalesTitle.Name = "lblSalesTitle";
            this.lblSalesTitle.Size = new System.Drawing.Size(63, 16);
            this.lblSalesTitle.TabIndex = 1;
            this.lblSalesTitle.Text = "ยอดขายรวม";
            // 
            // chartTopProducts
            // 
            chartArea1.Name = "ChartArea1";
            this.chartTopProducts.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            this.chartTopProducts.Legends.Add(legend1);
            this.chartTopProducts.Location = new System.Drawing.Point(39, 351);
            this.chartTopProducts.Name = "chartTopProducts";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartTopProducts.Series.Add(series1);
            this.chartTopProducts.Size = new System.Drawing.Size(500, 360);
            this.chartTopProducts.TabIndex = 5;
            // 
            // lblChartTitle
            // 
            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblChartTitle.Location = new System.Drawing.Point(39, 321);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(187, 28);
            this.lblChartTitle.TabIndex = 4;
            this.lblChartTitle.Text = "5 อันดับ สินค้าขายดี";
            // 
            // dgvCategorySummary
            // 
            this.dgvCategorySummary.AllowUserToAddRows = false;
            this.dgvCategorySummary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvCategorySummary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCategorySummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCategorySummary.Location = new System.Drawing.Point(469, 194);
            this.dgvCategorySummary.Name = "dgvCategorySummary";
            this.dgvCategorySummary.ReadOnly = true;
            this.dgvCategorySummary.RowHeadersWidth = 51;
            this.dgvCategorySummary.Size = new System.Drawing.Size(590, 118);
            this.dgvCategorySummary.TabIndex = 3;
            // 
            // lblCategoryTitle
            // 
            this.lblCategoryTitle.AutoSize = true;
            this.lblCategoryTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCategoryTitle.Location = new System.Drawing.Point(464, 163);
            this.lblCategoryTitle.Name = "lblCategoryTitle";
            this.lblCategoryTitle.Size = new System.Drawing.Size(237, 28);
            this.lblCategoryTitle.TabIndex = 2;
            this.lblCategoryTitle.Text = "ยอดขายแยกตามหมวดหมู่";
            // 
            // dgvProductSummary
            // 
            this.dgvProductSummary.AllowUserToAddRows = false;
            this.dgvProductSummary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductSummary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvProductSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductSummary.Location = new System.Drawing.Point(560, 351);
            this.dgvProductSummary.Name = "dgvProductSummary";
            this.dgvProductSummary.ReadOnly = true;
            this.dgvProductSummary.RowHeadersWidth = 51;
            this.dgvProductSummary.Size = new System.Drawing.Size(500, 360);
            this.dgvProductSummary.TabIndex = 9;
            // 
            // lblTableTitle
            // 
            this.lblTableTitle.AutoSize = true;
            this.lblTableTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTableTitle.Location = new System.Drawing.Point(560, 321);
            this.lblTableTitle.Name = "lblTableTitle";
            this.lblTableTitle.Size = new System.Drawing.Size(203, 28);
            this.lblTableTitle.TabIndex = 6;
            this.lblTableTitle.Text = "สรุปยอดขายรายสินค้า";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(830, 323);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(230, 22);
            this.txtSearch.TabIndex = 8;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(780, 326);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(37, 16);
            this.lblSearch.TabIndex = 7;
            this.lblSearch.Text = "ค้นหา:";
            // 
            // panelFilters
            // 
            this.panelFilters.BackColor = System.Drawing.Color.White;
            this.panelFilters.Controls.Add(this.lblFilterLabel);
            this.panelFilters.Controls.Add(this.cboYear);
            this.panelFilters.Controls.Add(this.cboMonth);
            this.panelFilters.Controls.Add(this.dtpDate);
            this.panelFilters.Controls.Add(this.btnYearly);
            this.panelFilters.Controls.Add(this.btnMonthly);
            this.panelFilters.Controls.Add(this.btnDaily);
            this.panelFilters.Controls.Add(this.btnAllTime);
            this.panelFilters.Location = new System.Drawing.Point(39, 90);
            this.panelFilters.Name = "panelFilters";
            this.panelFilters.Size = new System.Drawing.Size(1020, 70);
            this.panelFilters.TabIndex = 0;
            // 
            // lblFilterLabel
            // 
            this.lblFilterLabel.AutoSize = true;
            this.lblFilterLabel.ForeColor = System.Drawing.Color.Gray;
            this.lblFilterLabel.Location = new System.Drawing.Point(690, 28);
            this.lblFilterLabel.Name = "lblFilterLabel";
            this.lblFilterLabel.Size = new System.Drawing.Size(80, 16);
            this.lblFilterLabel.TabIndex = 0;
            this.lblFilterLabel.Text = "สถานะ: ทั้งหมด";
            // 
            // cboYear
            // 
            this.cboYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboYear.Location = new System.Drawing.Point(570, 25);
            this.cboYear.Name = "cboYear";
            this.cboYear.Size = new System.Drawing.Size(100, 24);
            this.cboYear.TabIndex = 1;
            this.cboYear.Visible = false;
            this.cboYear.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // cboMonth
            // 
            this.cboMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMonth.Location = new System.Drawing.Point(430, 25);
            this.cboMonth.Name = "cboMonth";
            this.cboMonth.Size = new System.Drawing.Size(130, 24);
            this.cboMonth.TabIndex = 2;
            this.cboMonth.Visible = false;
            this.cboMonth.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(430, 25);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(130, 22);
            this.dtpDate.TabIndex = 3;
            this.dtpDate.Visible = false;
            this.dtpDate.ValueChanged += new System.EventHandler(this.FilterChanged);
            // 
            // btnYearly
            // 
            this.btnYearly.Location = new System.Drawing.Point(320, 20);
            this.btnYearly.Name = "btnYearly";
            this.btnYearly.Size = new System.Drawing.Size(90, 35);
            this.btnYearly.TabIndex = 4;
            this.btnYearly.Text = "รายปี";
            this.btnYearly.Click += new System.EventHandler(this.btnYearly_Click);
            // 
            // btnMonthly
            // 
            this.btnMonthly.Location = new System.Drawing.Point(220, 20);
            this.btnMonthly.Name = "btnMonthly";
            this.btnMonthly.Size = new System.Drawing.Size(90, 35);
            this.btnMonthly.TabIndex = 5;
            this.btnMonthly.Text = "รายเดือน";
            this.btnMonthly.Click += new System.EventHandler(this.btnMonthly_Click);
            // 
            // btnDaily
            // 
            this.btnDaily.Location = new System.Drawing.Point(120, 20);
            this.btnDaily.Name = "btnDaily";
            this.btnDaily.Size = new System.Drawing.Size(90, 35);
            this.btnDaily.TabIndex = 6;
            this.btnDaily.Text = "รายวัน";
            this.btnDaily.Click += new System.EventHandler(this.btnDaily_Click);
            // 
            // btnAllTime
            // 
            this.btnAllTime.Location = new System.Drawing.Point(20, 20);
            this.btnAllTime.Name = "btnAllTime";
            this.btnAllTime.Size = new System.Drawing.Size(90, 35);
            this.btnAllTime.TabIndex = 7;
            this.btnAllTime.Text = "ทั้งหมด";
            this.btnAllTime.Click += new System.EventHandler(this.btnAllTime_Click);
            // 
            // Page_Dashboard
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.panelFilters);
            this.Controls.Add(this.cardSales);
            this.Controls.Add(this.lblCategoryTitle);
            this.Controls.Add(this.dgvCategorySummary);
            this.Controls.Add(this.lblChartTitle);
            this.Controls.Add(this.chartTopProducts);
            this.Controls.Add(this.lblTableTitle);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.dgvProductSummary);
            this.Controls.Add(this.lblTitle);
            this.Name = "Page_Dashboard";
            this.Size = new System.Drawing.Size(1100, 800);
            this.Load += new System.EventHandler(this.Page_Dashboard_Load);
            this.cardSales.ResumeLayout(false);
            this.cardSales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategorySummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductSummary)).EndInit();
            this.panelFilters.ResumeLayout(false);
            this.panelFilters.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel cardSales;
        private System.Windows.Forms.Label lblSalesAmount;
        private System.Windows.Forms.Label lblSalesTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopProducts;
        private System.Windows.Forms.Label lblChartTitle;

        // (เปลี่ยน) เป็น DataGridView แทน Chart
        private System.Windows.Forms.DataGridView dgvCategorySummary;
        private System.Windows.Forms.Label lblCategoryTitle;

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.DataGridView dgvProductSummary;
        private System.Windows.Forms.Label lblTableTitle;
        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.Button btnAllTime;
        private System.Windows.Forms.Button btnDaily;
        private System.Windows.Forms.Button btnMonthly;
        private System.Windows.Forms.Button btnYearly;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cboMonth;
        private System.Windows.Forms.ComboBox cboYear;
        private System.Windows.Forms.Label lblFilterLabel;
    }
}