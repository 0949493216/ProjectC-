namespace JugArai
{
    partial class ReceiptForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReceiptForm));
            this.txtReceipt = new System.Windows.Forms.TextBox();
            this.picSlipShow = new System.Windows.Forms.PictureBox();
            this.btnPrintPDF = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picSlipShow)).BeginInit();
            this.SuspendLayout();
            // 
            // txtReceipt
            // 
            this.txtReceipt.BackColor = System.Drawing.Color.White;
            this.txtReceipt.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtReceipt.Location = new System.Drawing.Point(30, 30);
            this.txtReceipt.Multiline = true;
            this.txtReceipt.Name = "txtReceipt";
            this.txtReceipt.ReadOnly = true;
            this.txtReceipt.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReceipt.Size = new System.Drawing.Size(400, 400);
            this.txtReceipt.TabIndex = 3;
            // 
            // picSlipShow
            // 
            this.picSlipShow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picSlipShow.Location = new System.Drawing.Point(450, 30);
            this.picSlipShow.Name = "picSlipShow";
            this.picSlipShow.Size = new System.Drawing.Size(250, 400);
            this.picSlipShow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSlipShow.TabIndex = 2;
            this.picSlipShow.TabStop = false;
            // 
            // btnPrintPDF
            // 
            this.btnPrintPDF.BackColor = System.Drawing.Color.DarkBlue;
            this.btnPrintPDF.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPrintPDF.ForeColor = System.Drawing.Color.White;
            this.btnPrintPDF.Location = new System.Drawing.Point(30, 450);
            this.btnPrintPDF.Name = "btnPrintPDF";
            this.btnPrintPDF.Size = new System.Drawing.Size(300, 50);
            this.btnPrintPDF.TabIndex = 1;
            this.btnPrintPDF.Text = "💾 บันทึกรูปใบเสร็จลงเครื่อง";
            this.btnPrintPDF.UseVisualStyleBackColor = false;
            this.btnPrintPDF.Click += new System.EventHandler(this.btnPrintPDF_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(550, 450);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(150, 50);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "ปิดโปรแกรม";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ReceiptForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(740, 530);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnPrintPDF);
            this.Controls.Add(this.picSlipShow);
            this.Controls.Add(this.txtReceipt);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "ReceiptForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ใบเสร็จรับเงิน";
            this.Load += new System.EventHandler(this.ReceiptForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picSlipShow)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private System.Windows.Forms.TextBox txtReceipt;
        private System.Windows.Forms.PictureBox picSlipShow;
        private System.Windows.Forms.Button btnPrintPDF;
        private System.Windows.Forms.Button btnClose;
    }
}