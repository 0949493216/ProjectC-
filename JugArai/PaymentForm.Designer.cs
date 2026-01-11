namespace JugArai
{
    partial class PaymentForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PaymentForm));
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnAttachSlip = new System.Windows.Forms.Button();
            this.btnFinish = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.picSlip = new System.Windows.Forms.PictureBox();
            this.picQRCode = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picSlip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picQRCode)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.DarkMagenta;
            this.lblTotal.Location = new System.Drawing.Point(10, 320);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(294, 50);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "กำลังโหลด...";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblInfo
            // 
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblInfo.Location = new System.Drawing.Point(310, 70);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(300, 80);
            this.lblInfo.TabIndex = 4;
            this.lblInfo.Text = "ข้อมูลลูกค้า...";
            // 
            // btnAttachSlip
            // 
            this.btnAttachSlip.Location = new System.Drawing.Point(310, 160);
            this.btnAttachSlip.Name = "btnAttachSlip";
            this.btnAttachSlip.Size = new System.Drawing.Size(300, 40);
            this.btnAttachSlip.TabIndex = 3;
            this.btnAttachSlip.Text = "📎 แนบหลักฐานการโอนเงิน";
            this.btnAttachSlip.Click += new System.EventHandler(this.btnAttachSlip_Click);
            // 
            // btnFinish
            // 
            this.btnFinish.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnFinish.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnFinish.ForeColor = System.Drawing.Color.White;
            this.btnFinish.Location = new System.Drawing.Point(30, 400);
            this.btnFinish.Name = "btnFinish";
            this.btnFinish.Size = new System.Drawing.Size(580, 50);
            this.btnFinish.TabIndex = 1;
            this.btnFinish.Text = "ยืนยันการชำระเงิน / ไปหน้าใบเสร็จ";
            this.btnFinish.UseVisualStyleBackColor = false;
            this.btnFinish.Click += new System.EventHandler(this.btnFinish_Click);
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.labelTitle.Location = new System.Drawing.Point(30, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(207, 32);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "ชำระเงิน QR Code";
            // 
            // picSlip
            // 
            this.picSlip.BackColor = System.Drawing.Color.WhiteSmoke;
            this.picSlip.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picSlip.Location = new System.Drawing.Point(310, 210);
            this.picSlip.Name = "picSlip";
            this.picSlip.Size = new System.Drawing.Size(300, 160);
            this.picSlip.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSlip.TabIndex = 2;
            this.picSlip.TabStop = false;
            // 
            // picQRCode
            // 
            this.picQRCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picQRCode.Location = new System.Drawing.Point(30, 70);
            this.picQRCode.Name = "picQRCode";
            this.picQRCode.Size = new System.Drawing.Size(250, 250);
            this.picQRCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQRCode.TabIndex = 6;
            this.picQRCode.TabStop = false;
            // 
            // PaymentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(650, 480);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.btnFinish);
            this.Controls.Add(this.picSlip);
            this.Controls.Add(this.btnAttachSlip);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.picQRCode);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "PaymentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "แจ้งชำระเงิน";
            this.Load += new System.EventHandler(this.PaymentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picSlip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picQRCode)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private System.Windows.Forms.PictureBox picQRCode;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnAttachSlip;
        private System.Windows.Forms.PictureBox picSlip;
        private System.Windows.Forms.Button btnFinish;
        private System.Windows.Forms.Label labelTitle;
    }
}