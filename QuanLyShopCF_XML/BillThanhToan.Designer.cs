using System.Drawing;
using System.Windows.Forms;

namespace QuanLyShopCF_XML
{
    partial class BillThanhToan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pictureBoxTopBanner = new System.Windows.Forms.PictureBox();
            this.lblCafeName = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblBank = new System.Windows.Forms.Label();
            this.buttonInBill = new System.Windows.Forms.Button();
            this.lblBillTitle = new System.Windows.Forms.Label();
            this.txtNhanVien = new System.Windows.Forms.Label();
            this.labelHoaDon = new System.Windows.Forms.Label();
            this.labelGioVao = new System.Windows.Forms.Label();
            this.dataGridViewThucUong = new System.Windows.Forms.DataGridView();
            this.picQrCode = new System.Windows.Forms.PictureBox();
            this.lblQrCaption = new System.Windows.Forms.Label();
            this.labelGhiChu = new System.Windows.Forms.Label();
            this.lblTamTinhBill = new System.Windows.Forms.Label();
            this.lblGiamGiaBill = new System.Windows.Forms.Label();
            this.labelThanhTien = new System.Windows.Forms.Label();
            this.lblKhachDuaBill = new System.Windows.Forms.Label();
            this.lblThanks = new System.Windows.Forms.Label();
            this.labelGioIn = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxTopBanner)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewThucUong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picQrCode)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBoxTopBanner
            // 
            this.pictureBoxTopBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBoxTopBanner.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxTopBanner.Name = "pictureBoxTopBanner";
            this.pictureBoxTopBanner.Size = new System.Drawing.Size(780, 40);
            this.pictureBoxTopBanner.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxTopBanner.TabIndex = 0;
            this.pictureBoxTopBanner.TabStop = false;
            // 
            // lblCafeName
            // 
            this.lblCafeName.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblCafeName.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblCafeName.Location = new System.Drawing.Point(130, 50);
            this.lblCafeName.Name = "lblCafeName";
            this.lblCafeName.Size = new System.Drawing.Size(520, 32);
            this.lblCafeName.TabIndex = 1;
            this.lblCafeName.Text = "AT.206 Coffee";
            this.lblCafeName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAddress
            // 
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblAddress.Location = new System.Drawing.Point(130, 84);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(520, 18);
            this.lblAddress.TabIndex = 2;
            this.lblAddress.Text = "48 Cao Thắng, Thanh Bình, Hải Châu, Đà Nẵng · ĐT: 0836511567";
            this.lblAddress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPhone
            // 
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this.lblPhone.Location = new System.Drawing.Point(130, 104);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(520, 18);
            this.lblPhone.TabIndex = 3;
            this.lblPhone.Text = "Vietcombank · 09867538395 · DO THI THUY TRANG";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonInBill
            // 
            this.buttonInBill.Location = new System.Drawing.Point(642, 58);
            this.buttonInBill.Name = "buttonInBill";
            this.buttonInBill.Size = new System.Drawing.Size(112, 36);
            this.buttonInBill.TabIndex = 4;
            this.buttonInBill.Text = "Xuất PDF";
            this.buttonInBill.Click += new System.EventHandler(this.buttonInBill_Click_1);
            // 
            // lblBillTitle
            // 
            this.lblBillTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblBillTitle.ForeColor = System.Drawing.Color.FromArgb(46, 125, 91);
            this.lblBillTitle.Location = new System.Drawing.Point(130, 132);
            this.lblBillTitle.Name = "lblBillTitle";
            this.lblBillTitle.Size = new System.Drawing.Size(520, 26);
            this.lblBillTitle.TabIndex = 5;
            this.lblBillTitle.Text = "HÓA ĐƠN THANH TOÁN";
            this.lblBillTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtNhanVien
            // 
            this.txtNhanVien.AutoSize = true;
            this.txtNhanVien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNhanVien.Location = new System.Drawing.Point(40, 170);
            this.txtNhanVien.Name = "txtNhanVien";
            this.txtNhanVien.Size = new System.Drawing.Size(80, 17);
            this.txtNhanVien.TabIndex = 6;
            this.txtNhanVien.Text = "Nhân viên:";
            // 
            // labelHoaDon
            // 
            this.labelHoaDon.AutoSize = true;
            this.labelHoaDon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelHoaDon.Location = new System.Drawing.Point(510, 170);
            this.labelHoaDon.Name = "labelHoaDon";
            this.labelHoaDon.Size = new System.Drawing.Size(92, 17);
            this.labelHoaDon.TabIndex = 7;
            this.labelHoaDon.Text = "Mã hóa đơn:";
            // 
            // labelGioVao
            // 
            this.labelGioVao.AutoSize = true;
            this.labelGioVao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelGioVao.Location = new System.Drawing.Point(40, 194);
            this.labelGioVao.Name = "labelGioVao";
            this.labelGioVao.Size = new System.Drawing.Size(75, 17);
            this.labelGioVao.TabIndex = 8;
            this.labelGioVao.Text = "Ngày tạo:";
            // 
            // dataGridViewThucUong
            // 
            this.dataGridViewThucUong.Location = new System.Drawing.Point(40, 224);
            this.dataGridViewThucUong.Name = "dataGridViewThucUong";
            this.dataGridViewThucUong.Size = new System.Drawing.Size(700, 196);
            this.dataGridViewThucUong.TabIndex = 9;
            // 
            // picQrCode
            // 
            this.picQrCode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picQrCode.Location = new System.Drawing.Point(40, 430);
            this.picQrCode.Name = "picQrCode";
            this.picQrCode.Size = new System.Drawing.Size(120, 120);
            this.picQrCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQrCode.TabIndex = 10;
            this.picQrCode.TabStop = false;
            this.picQrCode.Click += new System.EventHandler(this.picQrCode_Click);
            // 
            // lblQrCaption
            // 
            this.lblQrCaption.Font = new System.Drawing.Font("Segoe UI", 7.75F, System.Drawing.FontStyle.Bold);
            this.lblQrCaption.ForeColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this.lblQrCaption.Location = new System.Drawing.Point(32, 552);
            this.lblQrCaption.Name = "lblQrCaption";
            this.lblQrCaption.Size = new System.Drawing.Size(136, 30);
            this.lblQrCaption.TabIndex = 11;
            this.lblQrCaption.Text = "Quét VietQR đơn hàng";
            this.lblQrCaption.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // labelGhiChu
            // 
            this.labelGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelGhiChu.Location = new System.Drawing.Point(174, 436);
            this.labelGhiChu.Name = "labelGhiChu";
            this.labelGhiChu.Size = new System.Drawing.Size(250, 114);
            this.labelGhiChu.TabIndex = 12;
            this.labelGhiChu.Text = "Ghi chú:";
            // 
            // lblTamTinhBill
            // 
            this.lblTamTinhBill.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTamTinhBill.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblTamTinhBill.Location = new System.Drawing.Point(440, 436);
            this.lblTamTinhBill.Name = "lblTamTinhBill";
            this.lblTamTinhBill.Size = new System.Drawing.Size(300, 22);
            this.lblTamTinhBill.TabIndex = 13;
            this.lblTamTinhBill.Text = "Tạm tính: 0 VNĐ";
            this.lblTamTinhBill.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblGiamGiaBill
            // 
            this.lblGiamGiaBill.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGiamGiaBill.ForeColor = System.Drawing.Color.FromArgb(214, 69, 69);
            this.lblGiamGiaBill.Location = new System.Drawing.Point(440, 460);
            this.lblGiamGiaBill.Name = "lblGiamGiaBill";
            this.lblGiamGiaBill.Size = new System.Drawing.Size(300, 22);
            this.lblGiamGiaBill.TabIndex = 14;
            this.lblGiamGiaBill.Text = "Giảm giá: 0 VNĐ";
            this.lblGiamGiaBill.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelThanhTien
            // 
            this.labelThanhTien.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.labelThanhTien.ForeColor = System.Drawing.Color.FromArgb(46, 125, 91);
            this.labelThanhTien.Location = new System.Drawing.Point(440, 488);
            this.labelThanhTien.Name = "labelThanhTien";
            this.labelThanhTien.Size = new System.Drawing.Size(300, 28);
            this.labelThanhTien.TabIndex = 15;
            this.labelThanhTien.Text = "Thành tiền: 0 VNĐ";
            this.labelThanhTien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblKhachDuaBill
            // 
            this.lblKhachDuaBill.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKhachDuaBill.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblKhachDuaBill.Location = new System.Drawing.Point(440, 522);
            this.lblKhachDuaBill.Name = "lblKhachDuaBill";
            this.lblKhachDuaBill.Size = new System.Drawing.Size(300, 42);
            this.lblKhachDuaBill.TabIndex = 16;
            this.lblKhachDuaBill.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblThanks
            // 
            this.lblThanks.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblThanks.ForeColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this.lblThanks.Location = new System.Drawing.Point(130, 586);
            this.lblThanks.Name = "lblThanks";
            this.lblThanks.Size = new System.Drawing.Size(520, 22);
            this.lblThanks.TabIndex = 17;
            this.lblThanks.Text = "Cảm ơn quý khách đã ghé thăm AT.206 Coffee · Hẹn gặp lại!";
            this.lblThanks.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelGioIn
            // 
            this.labelGioIn.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.labelGioIn.ForeColor = System.Drawing.Color.Gray;
            this.labelGioIn.Location = new System.Drawing.Point(440, 616);
            this.labelGioIn.Name = "labelGioIn";
            this.labelGioIn.Size = new System.Drawing.Size(300, 18);
            this.labelGioIn.TabIndex = 18;
            this.labelGioIn.Text = "Giờ in:";
            this.labelGioIn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // BillThanhToan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(780, 646);
            this.Controls.Add(this.labelGioIn);
            this.Controls.Add(this.lblThanks);
            this.Controls.Add(this.lblKhachDuaBill);
            this.Controls.Add(this.labelThanhTien);
            this.Controls.Add(this.lblGiamGiaBill);
            this.Controls.Add(this.lblTamTinhBill);
            this.Controls.Add(this.labelGhiChu);
            this.Controls.Add(this.lblQrCaption);
            this.Controls.Add(this.picQrCode);
            this.Controls.Add(this.dataGridViewThucUong);
            this.Controls.Add(this.labelGioVao);
            this.Controls.Add(this.labelHoaDon);
            this.Controls.Add(this.txtNhanVien);
            this.Controls.Add(this.lblBillTitle);
            this.Controls.Add(this.buttonInBill);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.lblCafeName);
            this.Controls.Add(this.pictureBoxTopBanner);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "BillThanhToan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hóa đơn thanh toán - AT.206 Coffee";
            this.Load += new System.EventHandler(this.BillThanhToan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxTopBanner)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewThucUong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picQrCode)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.PictureBox pictureBoxTopBanner;
        private System.Windows.Forms.Label lblCafeName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblBank;
        private System.Windows.Forms.Button buttonInBill;
        private System.Windows.Forms.Label lblBillTitle;
        private System.Windows.Forms.Label txtNhanVien;
        private System.Windows.Forms.Label labelHoaDon;
        private System.Windows.Forms.Label labelGioVao;
        private System.Windows.Forms.DataGridView dataGridViewThucUong;
        private System.Windows.Forms.PictureBox picQrCode;
        private System.Windows.Forms.Label lblQrCaption;
        private System.Windows.Forms.Label labelGhiChu;
        private System.Windows.Forms.Label lblTamTinhBill;
        private System.Windows.Forms.Label lblGiamGiaBill;
        private System.Windows.Forms.Label labelThanhTien;
        private System.Windows.Forms.Label lblKhachDuaBill;
        private System.Windows.Forms.Label lblThanks;
        private System.Windows.Forms.Label labelGioIn;
    }
}
