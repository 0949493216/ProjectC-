namespace JugArai
{
    partial class ProductDetailForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductDetailForm));
            this.lblNameDetail = new System.Windows.Forms.Label();
            this.lblPriceDetail = new System.Windows.Forms.Label();
            this.lblCategoryDetail = new System.Windows.Forms.Label();
            this.lblDescriptionDetail = new System.Windows.Forms.Label();
            this.picDetail = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picDetail)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNameDetail
            // 
            this.lblNameDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameDetail.ForeColor = System.Drawing.Color.Purple;
            this.lblNameDetail.Location = new System.Drawing.Point(354, 29);
            this.lblNameDetail.Name = "lblNameDetail";
            this.lblNameDetail.Size = new System.Drawing.Size(296, 60);
            this.lblNameDetail.TabIndex = 1;
            this.lblNameDetail.Text = "Product Name";
            // 
            // lblPriceDetail
            // 
            this.lblPriceDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPriceDetail.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblPriceDetail.Location = new System.Drawing.Point(354, 73);
            this.lblPriceDetail.Name = "lblPriceDetail";
            this.lblPriceDetail.Size = new System.Drawing.Size(296, 60);
            this.lblPriceDetail.TabIndex = 2;
            this.lblPriceDetail.Text = "฿999";
            // 
            // lblCategoryDetail
            // 
            this.lblCategoryDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategoryDetail.ForeColor = System.Drawing.Color.DimGray;
            this.lblCategoryDetail.Location = new System.Drawing.Point(357, 192);
            this.lblCategoryDetail.Name = "lblCategoryDetail";
            this.lblCategoryDetail.Size = new System.Drawing.Size(138, 29);
            this.lblCategoryDetail.TabIndex = 3;
            this.lblCategoryDetail.Text = "Category";
            // 
            // lblDescriptionDetail
            // 
            this.lblDescriptionDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescriptionDetail.ForeColor = System.Drawing.Color.Black;
            this.lblDescriptionDetail.Location = new System.Drawing.Point(357, 221);
            this.lblDescriptionDetail.Name = "lblDescriptionDetail";
            this.lblDescriptionDetail.Size = new System.Drawing.Size(302, 29);
            this.lblDescriptionDetail.TabIndex = 4;
            this.lblDescriptionDetail.Text = "Description";
            // 
            // picDetail
            // 
            this.picDetail.Location = new System.Drawing.Point(16, 26);
            this.picDetail.Name = "picDetail";
            this.picDetail.Size = new System.Drawing.Size(309, 281);
            this.picDetail.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDetail.TabIndex = 0;
            this.picDetail.TabStop = false;
            // 
            // ProductDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(715, 331);
            this.Controls.Add(this.lblDescriptionDetail);
            this.Controls.Add(this.lblCategoryDetail);
            this.Controls.Add(this.lblPriceDetail);
            this.Controls.Add(this.lblNameDetail);
            this.Controls.Add(this.picDetail);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "ProductDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "รายละเอียดสินค้า";
            ((System.ComponentModel.ISupportInitialize)(this.picDetail)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox picDetail;
        private System.Windows.Forms.Label lblNameDetail;
        private System.Windows.Forms.Label lblPriceDetail;
        private System.Windows.Forms.Label lblCategoryDetail;
        private System.Windows.Forms.Label lblDescriptionDetail;
    }
}