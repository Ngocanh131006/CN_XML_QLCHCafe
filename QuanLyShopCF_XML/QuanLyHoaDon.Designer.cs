using System.Drawing;
using System.Windows.Forms;

namespace QuanLyShopCF_XML
{
    partial class QuanLyHoaDon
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnXuatBaoCaoXslt = new System.Windows.Forms.Button();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelHoaDon = new System.Windows.Forms.Panel();
            this.btnCapNhatTrangThai = new System.Windows.Forms.Button();
            this.cbbDoiTrangThai = new System.Windows.Forms.ComboBox();
            this.cbbLocTrangThai = new System.Windows.Forms.ComboBox();
            this.txtTimHoaDon = new System.Windows.Forms.TextBox();
            this.dataGridViewHoaDon = new System.Windows.Forms.DataGridView();
            this.lblDanhSachHD = new System.Windows.Forms.Label();
            this.panelChiTiet = new System.Windows.Forms.Panel();
            this.btnXemQrHoaDon = new System.Windows.Forms.Button();
            this.labelThanhTien = new System.Windows.Forms.Label();
            this.lb_trangThai = new System.Windows.Forms.Label();
            this.labelGhiChu = new System.Windows.Forms.Label();
            this.dataGridViewChiTietHoaDon = new System.Windows.Forms.DataGridView();
            this.btn_inPhieuThanhToan = new System.Windows.Forms.Button();
            this.lblThongTinCTHD = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelHoaDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewHoaDon)).BeginInit();
            this.panelChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewChiTietHoaDon)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.btnXuatBaoCaoXslt);
            this.panelHeader.Controls.Add(this.lblSubTitle);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1020, 76);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblTitle.Location = new System.Drawing.Point(24, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(208, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Quản lý hóa đơn";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblSubTitle.Location = new System.Drawing.Point(26, 46);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(410, 17);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "Tra cứu lịch sử đơn hàng, cập nhật trạng thái và xuất báo cáo XSLT / PDF";
            // 
            // btnXuatBaoCaoXslt
            // 
            this.btnXuatBaoCaoXslt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatBaoCaoXslt.Location = new System.Drawing.Point(812, 20);
            this.btnXuatBaoCaoXslt.Name = "btnXuatBaoCaoXslt";
            this.btnXuatBaoCaoXslt.Size = new System.Drawing.Size(184, 36);
            this.btnXuatBaoCaoXslt.TabIndex = 2;
            this.btnXuatBaoCaoXslt.Text = "Xuất Báo Cáo (XSLT)";
            this.btnXuatBaoCaoXslt.Click += new System.EventHandler(this.btnXuatBaoCaoXslt_Click);
            // 
            // panelHoaDon
            // 
            this.panelHoaDon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelHoaDon.BackColor = System.Drawing.Color.White;
            this.panelHoaDon.Controls.Add(this.btnCapNhatTrangThai);
            this.panelHoaDon.Controls.Add(this.cbbDoiTrangThai);
            this.panelHoaDon.Controls.Add(this.cbbLocTrangThai);
            this.panelHoaDon.Controls.Add(this.txtTimHoaDon);
            this.panelHoaDon.Controls.Add(this.dataGridViewHoaDon);
            this.panelHoaDon.Controls.Add(this.lblDanhSachHD);
            this.panelHoaDon.Location = new System.Drawing.Point(24, 94);
            this.panelHoaDon.Name = "panelHoaDon";
            this.panelHoaDon.Size = new System.Drawing.Size(972, 280);
            this.panelHoaDon.TabIndex = 1;
            // 
            // lblDanhSachHD
            // 
            this.lblDanhSachHD.AutoSize = true;
            this.lblDanhSachHD.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDanhSachHD.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblDanhSachHD.Location = new System.Drawing.Point(16, 16);
            this.lblDanhSachHD.Name = "lblDanhSachHD";
            this.lblDanhSachHD.Size = new System.Drawing.Size(148, 20);
            this.lblDanhSachHD.TabIndex = 0;
            this.lblDanhSachHD.Text = "Danh sách hóa đơn";
            // 
            // txtTimHoaDon
            // 
            this.txtTimHoaDon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTimHoaDon.Location = new System.Drawing.Point(188, 14);
            this.txtTimHoaDon.Name = "txtTimHoaDon";
            this.txtTimHoaDon.Size = new System.Drawing.Size(210, 24);
            this.txtTimHoaDon.TabIndex = 1;
            this.txtTimHoaDon.TextChanged += new System.EventHandler(this.FilterChanged);
            // 
            // cbbLocTrangThai
            // 
            this.cbbLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLocTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbbLocTrangThai.Location = new System.Drawing.Point(408, 14);
            this.cbbLocTrangThai.Name = "cbbLocTrangThai";
            this.cbbLocTrangThai.Size = new System.Drawing.Size(156, 24);
            this.cbbLocTrangThai.TabIndex = 2;
            this.cbbLocTrangThai.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // cbbDoiTrangThai
            // 
            this.cbbDoiTrangThai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbDoiTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDoiTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbbDoiTrangThai.Location = new System.Drawing.Point(650, 14);
            this.cbbDoiTrangThai.Name = "cbbDoiTrangThai";
            this.cbbDoiTrangThai.Size = new System.Drawing.Size(152, 24);
            this.cbbDoiTrangThai.TabIndex = 3;
            // 
            // btnCapNhatTrangThai
            // 
            this.btnCapNhatTrangThai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCapNhatTrangThai.Location = new System.Drawing.Point(812, 12);
            this.btnCapNhatTrangThai.Name = "btnCapNhatTrangThai";
            this.btnCapNhatTrangThai.Size = new System.Drawing.Size(142, 30);
            this.btnCapNhatTrangThai.TabIndex = 4;
            this.btnCapNhatTrangThai.Text = "Đổi trạng thái";
            this.btnCapNhatTrangThai.Click += new System.EventHandler(this.btnCapNhatTrangThai_Click);
            // 
            // dataGridViewHoaDon
            // 
            this.dataGridViewHoaDon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewHoaDon.Location = new System.Drawing.Point(16, 52);
            this.dataGridViewHoaDon.Name = "dataGridViewHoaDon";
            this.dataGridViewHoaDon.Size = new System.Drawing.Size(938, 212);
            this.dataGridViewHoaDon.TabIndex = 5;
            this.dataGridViewHoaDon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewHoaDon_CellContentClick);
            // 
            // panelChiTiet
            // 
            this.panelChiTiet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelChiTiet.BackColor = System.Drawing.Color.White;
            this.panelChiTiet.Controls.Add(this.labelThanhTien);
            this.panelChiTiet.Controls.Add(this.lb_trangThai);
            this.panelChiTiet.Controls.Add(this.labelGhiChu);
            this.panelChiTiet.Controls.Add(this.dataGridViewChiTietHoaDon);
            this.panelChiTiet.Controls.Add(this.btnXemQrHoaDon);
            this.panelChiTiet.Controls.Add(this.btn_inPhieuThanhToan);
            this.panelChiTiet.Controls.Add(this.lblThongTinCTHD);
            this.panelChiTiet.Location = new System.Drawing.Point(24, 392);
            this.panelChiTiet.Name = "panelChiTiet";
            this.panelChiTiet.Size = new System.Drawing.Size(972, 328);
            this.panelChiTiet.TabIndex = 2;
            // 
            // lblThongTinCTHD
            // 
            this.lblThongTinCTHD.AutoSize = true;
            this.lblThongTinCTHD.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblThongTinCTHD.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblThongTinCTHD.Location = new System.Drawing.Point(16, 16);
            this.lblThongTinCTHD.Name = "lblThongTinCTHD";
            this.lblThongTinCTHD.Size = new System.Drawing.Size(188, 20);
            this.lblThongTinCTHD.TabIndex = 0;
            this.lblThongTinCTHD.Text = "Chi tiết hóa đơn đã chọn";
            // 
            // btnXemQrHoaDon
            // 
            this.btnXemQrHoaDon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXemQrHoaDon.Location = new System.Drawing.Point(612, 12);
            this.btnXemQrHoaDon.Name = "btnXemQrHoaDon";
            this.btnXemQrHoaDon.Size = new System.Drawing.Size(154, 32);
            this.btnXemQrHoaDon.TabIndex = 1;
            this.btnXemQrHoaDon.Text = "Mã QR đơn hàng";
            this.btnXemQrHoaDon.Click += new System.EventHandler(this.btnXemQrHoaDon_Click);
            // 
            // btn_inPhieuThanhToan
            // 
            this.btn_inPhieuThanhToan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_inPhieuThanhToan.Location = new System.Drawing.Point(776, 12);
            this.btn_inPhieuThanhToan.Name = "btn_inPhieuThanhToan";
            this.btn_inPhieuThanhToan.Size = new System.Drawing.Size(178, 32);
            this.btn_inPhieuThanhToan.TabIndex = 1;
            this.btn_inPhieuThanhToan.Text = "In phiếu thanh toán (PDF)";
            this.btn_inPhieuThanhToan.Click += new System.EventHandler(this.btn_inPhieuThanhToan_Click);
            // 
            // dataGridViewChiTietHoaDon
            // 
            this.dataGridViewChiTietHoaDon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewChiTietHoaDon.Location = new System.Drawing.Point(16, 54);
            this.dataGridViewChiTietHoaDon.Name = "dataGridViewChiTietHoaDon";
            this.dataGridViewChiTietHoaDon.Size = new System.Drawing.Size(938, 198);
            this.dataGridViewChiTietHoaDon.TabIndex = 2;
            // 
            // labelGhiChu
            // 
            this.labelGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelGhiChu.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.labelGhiChu.Location = new System.Drawing.Point(16, 266);
            this.labelGhiChu.Name = "labelGhiChu";
            this.labelGhiChu.Size = new System.Drawing.Size(440, 48);
            this.labelGhiChu.TabIndex = 3;
            this.labelGhiChu.Text = "Ghi chú:";
            // 
            // lb_trangThai
            // 
            this.lb_trangThai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lb_trangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lb_trangThai.ForeColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this.lb_trangThai.Location = new System.Drawing.Point(560, 264);
            this.lb_trangThai.Name = "lb_trangThai";
            this.lb_trangThai.Size = new System.Drawing.Size(394, 22);
            this.lb_trangThai.TabIndex = 4;
            this.lb_trangThai.Text = "Trạng thái:";
            this.lb_trangThai.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelThanhTien
            // 
            this.labelThanhTien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelThanhTien.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.labelThanhTien.ForeColor = System.Drawing.Color.FromArgb(46, 125, 91);
            this.labelThanhTien.Location = new System.Drawing.Point(560, 288);
            this.labelThanhTien.Name = "labelThanhTien";
            this.labelThanhTien.Size = new System.Drawing.Size(394, 28);
            this.labelThanhTien.TabIndex = 5;
            this.labelThanhTien.Text = "Thành tiền: 0 VNĐ";
            this.labelThanhTien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // QuanLyHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.ClientSize = new System.Drawing.Size(1020, 740);
            this.Controls.Add(this.panelChiTiet);
            this.Controls.Add(this.panelHoaDon);
            this.Controls.Add(this.panelHeader);
            this.Name = "QuanLyHoaDon";
            this.Text = "Quản lý hóa đơn";
            this.Load += new System.EventHandler(this.QuanLyHoaDon_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelHoaDon.ResumeLayout(false);
            this.panelHoaDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewHoaDon)).EndInit();
            this.panelChiTiet.ResumeLayout(false);
            this.panelChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewChiTietHoaDon)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Button btnXuatBaoCaoXslt;
        private System.Windows.Forms.Panel panelHoaDon;
        private System.Windows.Forms.Label lblDanhSachHD;
        private System.Windows.Forms.TextBox txtTimHoaDon;
        private System.Windows.Forms.ComboBox cbbLocTrangThai;
        private System.Windows.Forms.ComboBox cbbDoiTrangThai;
        private System.Windows.Forms.Button btnCapNhatTrangThai;
        private System.Windows.Forms.DataGridView dataGridViewHoaDon;
        private System.Windows.Forms.Panel panelChiTiet;
        private System.Windows.Forms.Label lblThongTinCTHD;
        private System.Windows.Forms.Button btnXemQrHoaDon;
        private System.Windows.Forms.Button btn_inPhieuThanhToan;
        private System.Windows.Forms.DataGridView dataGridViewChiTietHoaDon;
        private System.Windows.Forms.Label labelGhiChu;
        private System.Windows.Forms.Label lb_trangThai;
        private System.Windows.Forms.Label labelThanhTien;
    }
}
