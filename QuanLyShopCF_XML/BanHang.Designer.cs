using System.Drawing;
using System.Windows.Forms;

namespace QuanLyShopCF_XML
{
    partial class BanHang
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
            this.taoMoiDonHang = new System.Windows.Forms.Button();
            this.lblOrderBadge = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMenuCard = new System.Windows.Forms.Panel();
            this.chkAnMonKhoa = new System.Windows.Forms.CheckBox();
            this.btnKhoaMonNhanh = new System.Windows.Forms.Button();
            this.btn_lamMoiAdd = new System.Windows.Forms.Button();
            this.btn_them = new System.Windows.Forms.Button();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.txt_gia = new System.Windows.Forms.TextBox();
            this.lblGia = new System.Windows.Forms.Label();
            this.txt_ten = new System.Windows.Forms.TextBox();
            this.lblTenTU = new System.Windows.Forms.Label();
            this.dataGridViewThucUong1 = new System.Windows.Forms.DataGridView();
            this.txtTimMon = new System.Windows.Forms.TextBox();
            this.cbbLocDanhMuc = new System.Windows.Forms.ComboBox();
            this.lblDanhSachTU = new System.Windows.Forms.Label();
            this.panelCartCard = new System.Windows.Forms.Panel();
            this.btnQrDonHang = new System.Windows.Forms.Button();
            this.btnHoanThanhDon = new System.Windows.Forms.Button();
            this.lblTienThua = new System.Windows.Forms.Label();
            this.txtKhachDua = new System.Windows.Forms.TextBox();
            this.lblKhachDua = new System.Windows.Forms.Label();
            this.lb_thanhTien = new System.Windows.Forms.Label();
            this.numGiamGia = new System.Windows.Forms.NumericUpDown();
            this.lblGiamGia = new System.Windows.Forms.Label();
            this.lblTamTinh = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.panelQuickEdit = new System.Windows.Forms.Panel();
            this.btn_xoaCTHD = new System.Windows.Forms.Button();
            this.btn_capNhatCTDH = new System.Windows.Forms.Button();
            this.txt_soLuongCTHD = new System.Windows.Forms.TextBox();
            this.lblSoLuongCTHD = new System.Windows.Forms.Label();
            this.txt_tenTUCTDH = new System.Windows.Forms.TextBox();
            this.txt_CTDH = new System.Windows.Forms.TextBox();
            this.dataGridViewChiTietHoaDon = new System.Windows.Forms.DataGridView();
            this.lblThongTinCTHD = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelMenuCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewThucUong1)).BeginInit();
            this.panelCartCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGiamGia)).BeginInit();
            this.panelQuickEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewChiTietHoaDon)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.taoMoiDonHang);
            this.panelHeader.Controls.Add(this.lblOrderBadge);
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
            this.lblTitle.Size = new System.Drawing.Size(188, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Bán hàng (POS)";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblSubTitle.Location = new System.Drawing.Point(26, 46);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(375, 17);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "Nhấp đúp vào món để thêm nhanh · Tự động cộng dồn số lượng";
            // 
            // lblOrderBadge
            // 
            this.lblOrderBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOrderBadge.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.lblOrderBadge.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOrderBadge.ForeColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this.lblOrderBadge.Location = new System.Drawing.Point(680, 20);
            this.lblOrderBadge.Name = "lblOrderBadge";
            this.lblOrderBadge.Size = new System.Drawing.Size(172, 36);
            this.lblOrderBadge.TabIndex = 2;
            this.lblOrderBadge.Text = "Đơn: Chưa tạo";
            this.lblOrderBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // taoMoiDonHang
            // 
            this.taoMoiDonHang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.taoMoiDonHang.Location = new System.Drawing.Point(862, 20);
            this.taoMoiDonHang.Name = "taoMoiDonHang";
            this.taoMoiDonHang.Size = new System.Drawing.Size(134, 36);
            this.taoMoiDonHang.TabIndex = 3;
            this.taoMoiDonHang.Text = "+ Tạo đơn mới";
            this.taoMoiDonHang.Click += new System.EventHandler(this.taoMoiDonHang_Click);
            // 
            // panelMenuCard (Left Column)
            // 
            this.panelMenuCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.panelMenuCard.BackColor = System.Drawing.Color.White;
            this.panelMenuCard.Controls.Add(this.chkAnMonKhoa);
            this.panelMenuCard.Controls.Add(this.btnKhoaMonNhanh);
            this.panelMenuCard.Controls.Add(this.btn_lamMoiAdd);
            this.panelMenuCard.Controls.Add(this.btn_them);
            this.panelMenuCard.Controls.Add(this.numSoLuong);
            this.panelMenuCard.Controls.Add(this.lblSoLuong);
            this.panelMenuCard.Controls.Add(this.txt_gia);
            this.panelMenuCard.Controls.Add(this.lblGia);
            this.panelMenuCard.Controls.Add(this.txt_ten);
            this.panelMenuCard.Controls.Add(this.lblTenTU);
            this.panelMenuCard.Controls.Add(this.dataGridViewThucUong1);
            this.panelMenuCard.Controls.Add(this.txtTimMon);
            this.panelMenuCard.Controls.Add(this.cbbLocDanhMuc);
            this.panelMenuCard.Controls.Add(this.lblDanhSachTU);
            this.panelMenuCard.Location = new System.Drawing.Point(20, 94);
            this.panelMenuCard.Name = "panelMenuCard";
            this.panelMenuCard.Size = new System.Drawing.Size(465, 626);
            this.panelMenuCard.TabIndex = 1;
            // 
            // lblDanhSachTU
            // 
            this.lblDanhSachTU.AutoSize = true;
            this.lblDanhSachTU.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDanhSachTU.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblDanhSachTU.Location = new System.Drawing.Point(16, 14);
            this.lblDanhSachTU.Name = "lblDanhSachTU";
            this.lblDanhSachTU.Size = new System.Drawing.Size(148, 20);
            this.lblDanhSachTU.TabIndex = 0;
            this.lblDanhSachTU.Text = "Thực đơn thức uống";
            // 
            // chkAnMonKhoa
            // 
            this.chkAnMonKhoa.AutoSize = true;
            this.chkAnMonKhoa.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.chkAnMonKhoa.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.chkAnMonKhoa.Location = new System.Drawing.Point(278, 16);
            this.chkAnMonKhoa.Name = "chkAnMonKhoa";
            this.chkAnMonKhoa.Size = new System.Drawing.Size(172, 19);
            this.chkAnMonKhoa.TabIndex = 12;
            this.chkAnMonKhoa.Text = "Ẩn món hết nguyên liệu";
            this.chkAnMonKhoa.UseVisualStyleBackColor = true;
            this.chkAnMonKhoa.CheckedChanged += new System.EventHandler(this.FilterChanged);
            // 
            // cbbLocDanhMuc
            // 
            this.cbbLocDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLocDanhMuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbbLocDanhMuc.Location = new System.Drawing.Point(16, 44);
            this.cbbLocDanhMuc.Name = "cbbLocDanhMuc";
            this.cbbLocDanhMuc.Size = new System.Drawing.Size(175, 24);
            this.cbbLocDanhMuc.TabIndex = 1;
            this.cbbLocDanhMuc.SelectedIndexChanged += new System.EventHandler(this.FilterChanged);
            // 
            // txtTimMon
            // 
            this.txtTimMon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTimMon.Location = new System.Drawing.Point(201, 44);
            this.txtTimMon.Name = "txtTimMon";
            this.txtTimMon.Size = new System.Drawing.Size(248, 24);
            this.txtTimMon.TabIndex = 2;
            this.txtTimMon.TextChanged += new System.EventHandler(this.FilterChanged);
            // 
            // dataGridViewThucUong1
            // 
            this.dataGridViewThucUong1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewThucUong1.Location = new System.Drawing.Point(16, 78);
            this.dataGridViewThucUong1.Name = "dataGridViewThucUong1";
            this.dataGridViewThucUong1.Size = new System.Drawing.Size(433, 376);
            this.dataGridViewThucUong1.TabIndex = 3;
            this.dataGridViewThucUong1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewThucUong_CellContentClick);
            this.dataGridViewThucUong1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewThucUong1_CellDoubleClick);
            // 
            // lblTenTU
            // 
            this.lblTenTU.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTenTU.AutoSize = true;
            this.lblTenTU.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenTU.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblTenTU.Location = new System.Drawing.Point(16, 468);
            this.lblTenTU.Name = "lblTenTU";
            this.lblTenTU.Size = new System.Drawing.Size(92, 15);
            this.lblTenTU.TabIndex = 4;
            this.lblTenTU.Text = "Món đang chọn";
            // 
            // txt_ten
            // 
            this.txt_ten.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txt_ten.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txt_ten.Location = new System.Drawing.Point(16, 488);
            this.txt_ten.Name = "txt_ten";
            this.txt_ten.ReadOnly = true;
            this.txt_ten.Size = new System.Drawing.Size(214, 24);
            this.txt_ten.TabIndex = 5;
            // 
            // lblGia
            // 
            this.lblGia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblGia.AutoSize = true;
            this.lblGia.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGia.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblGia.Location = new System.Drawing.Point(242, 468);
            this.lblGia.Name = "lblGia";
            this.lblGia.Size = new System.Drawing.Size(55, 15);
            this.lblGia.TabIndex = 6;
            this.lblGia.Text = "Đơn giá";
            // 
            // txt_gia
            // 
            this.txt_gia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txt_gia.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txt_gia.Location = new System.Drawing.Point(242, 488);
            this.txt_gia.Name = "txt_gia";
            this.txt_gia.ReadOnly = true;
            this.txt_gia.Size = new System.Drawing.Size(118, 24);
            this.txt_gia.TabIndex = 7;
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSoLuong.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblSoLuong.Location = new System.Drawing.Point(372, 468);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(60, 15);
            this.lblSoLuong.TabIndex = 8;
            this.lblSoLuong.Text = "Số lượng";
            // 
            // numSoLuong
            // 
            this.numSoLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.numSoLuong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.numSoLuong.Location = new System.Drawing.Point(372, 488);
            this.numSoLuong.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSoLuong.Name = "numSoLuong";
            this.numSoLuong.Size = new System.Drawing.Size(77, 24);
            this.numSoLuong.TabIndex = 9;
            this.numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btn_them
            // 
            this.btn_them.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_them.Location = new System.Drawing.Point(16, 566);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(218, 40);
            this.btn_them.TabIndex = 10;
            this.btn_them.Text = "+ Thêm vào đơn hàng";
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
            // 
            // btnKhoaMonNhanh
            // 
            this.btnKhoaMonNhanh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKhoaMonNhanh.Location = new System.Drawing.Point(242, 566);
            this.btnKhoaMonNhanh.Name = "btnKhoaMonNhanh";
            this.btnKhoaMonNhanh.Size = new System.Drawing.Size(116, 40);
            this.btnKhoaMonNhanh.TabIndex = 11;
            this.btnKhoaMonNhanh.Text = "Khóa / Mở món";
            this.btnKhoaMonNhanh.Click += new System.EventHandler(this.btnKhoaMonNhanh_Click);
            // 
            // btn_lamMoiAdd
            // 
            this.btn_lamMoiAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_lamMoiAdd.Location = new System.Drawing.Point(366, 566);
            this.btn_lamMoiAdd.Name = "btn_lamMoiAdd";
            this.btn_lamMoiAdd.Size = new System.Drawing.Size(83, 40);
            this.btn_lamMoiAdd.TabIndex = 12;
            this.btn_lamMoiAdd.Text = "Làm mới";
            this.btn_lamMoiAdd.Click += new System.EventHandler(this.btn_lamMoiAdd_Click);
            // 
            // panelCartCard (Right Column)
            // 
            this.panelCartCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelCartCard.BackColor = System.Drawing.Color.White;
            this.panelCartCard.Controls.Add(this.btnQrDonHang);
            this.panelCartCard.Controls.Add(this.btnHoanThanhDon);
            this.panelCartCard.Controls.Add(this.lblTienThua);
            this.panelCartCard.Controls.Add(this.txtKhachDua);
            this.panelCartCard.Controls.Add(this.lblKhachDua);
            this.panelCartCard.Controls.Add(this.lb_thanhTien);
            this.panelCartCard.Controls.Add(this.numGiamGia);
            this.panelCartCard.Controls.Add(this.lblGiamGia);
            this.panelCartCard.Controls.Add(this.lblTamTinh);
            this.panelCartCard.Controls.Add(this.txtGhiChu);
            this.panelCartCard.Controls.Add(this.lblGhiChu);
            this.panelCartCard.Controls.Add(this.panelQuickEdit);
            this.panelCartCard.Controls.Add(this.dataGridViewChiTietHoaDon);
            this.panelCartCard.Controls.Add(this.lblThongTinCTHD);
            this.panelCartCard.Location = new System.Drawing.Point(500, 94);
            this.panelCartCard.Name = "panelCartCard";
            this.panelCartCard.Size = new System.Drawing.Size(500, 626);
            this.panelCartCard.TabIndex = 2;
            // 
            // lblThongTinCTHD
            // 
            this.lblThongTinCTHD.AutoSize = true;
            this.lblThongTinCTHD.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblThongTinCTHD.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblThongTinCTHD.Location = new System.Drawing.Point(16, 14);
            this.lblThongTinCTHD.Name = "lblThongTinCTHD";
            this.lblThongTinCTHD.Size = new System.Drawing.Size(172, 20);
            this.lblThongTinCTHD.TabIndex = 0;
            this.lblThongTinCTHD.Text = "Chi tiết hóa đơn hiện tại";
            // 
            // dataGridViewChiTietHoaDon
            // 
            this.dataGridViewChiTietHoaDon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewChiTietHoaDon.Location = new System.Drawing.Point(16, 44);
            this.dataGridViewChiTietHoaDon.Name = "dataGridViewChiTietHoaDon";
            this.dataGridViewChiTietHoaDon.Size = new System.Drawing.Size(468, 266);
            this.dataGridViewChiTietHoaDon.TabIndex = 1;
            this.dataGridViewChiTietHoaDon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewChiTietHoaDon_CellClick);
            // 
            // panelQuickEdit
            // 
            this.panelQuickEdit.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelQuickEdit.BackColor = System.Drawing.Color.FromArgb(250, 247, 243);
            this.panelQuickEdit.Controls.Add(this.btn_xoaCTHD);
            this.panelQuickEdit.Controls.Add(this.btn_capNhatCTDH);
            this.panelQuickEdit.Controls.Add(this.txt_soLuongCTHD);
            this.panelQuickEdit.Controls.Add(this.lblSoLuongCTHD);
            this.panelQuickEdit.Controls.Add(this.txt_tenTUCTDH);
            this.panelQuickEdit.Controls.Add(this.txt_CTDH);
            this.panelQuickEdit.Location = new System.Drawing.Point(16, 320);
            this.panelQuickEdit.Name = "panelQuickEdit";
            this.panelQuickEdit.Size = new System.Drawing.Size(468, 52);
            this.panelQuickEdit.TabIndex = 2;
            // 
            // txt_CTDH
            // 
            this.txt_CTDH.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_CTDH.Location = new System.Drawing.Point(8, 14);
            this.txt_CTDH.Name = "txt_CTDH";
            this.txt_CTDH.ReadOnly = true;
            this.txt_CTDH.Size = new System.Drawing.Size(60, 23);
            this.txt_CTDH.TabIndex = 0;
            // 
            // txt_tenTUCTDH
            // 
            this.txt_tenTUCTDH.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_tenTUCTDH.Location = new System.Drawing.Point(74, 14);
            this.txt_tenTUCTDH.Name = "txt_tenTUCTDH";
            this.txt_tenTUCTDH.ReadOnly = true;
            this.txt_tenTUCTDH.Size = new System.Drawing.Size(134, 23);
            this.txt_tenTUCTDH.TabIndex = 1;
            // 
            // lblSoLuongCTHD
            // 
            this.lblSoLuongCTHD.AutoSize = true;
            this.lblSoLuongCTHD.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSoLuongCTHD.Location = new System.Drawing.Point(214, 18);
            this.lblSoLuongCTHD.Name = "lblSoLuongCTHD";
            this.lblSoLuongCTHD.Size = new System.Drawing.Size(24, 15);
            this.lblSoLuongCTHD.TabIndex = 2;
            this.lblSoLuongCTHD.Text = "SL:";
            // 
            // txt_soLuongCTHD
            // 
            this.txt_soLuongCTHD.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_soLuongCTHD.Location = new System.Drawing.Point(242, 14);
            this.txt_soLuongCTHD.Name = "txt_soLuongCTHD";
            this.txt_soLuongCTHD.Size = new System.Drawing.Size(48, 23);
            this.txt_soLuongCTHD.TabIndex = 3;
            // 
            // btn_capNhatCTDH
            // 
            this.btn_capNhatCTDH.Location = new System.Drawing.Point(298, 11);
            this.btn_capNhatCTDH.Name = "btn_capNhatCTDH";
            this.btn_capNhatCTDH.Size = new System.Drawing.Size(80, 30);
            this.btn_capNhatCTDH.TabIndex = 4;
            this.btn_capNhatCTDH.Text = "Cập nhật";
            this.btn_capNhatCTDH.Click += new System.EventHandler(this.btn_capNhatCTDH_Click);
            // 
            // btn_xoaCTHD
            // 
            this.btn_xoaCTHD.Location = new System.Drawing.Point(384, 11);
            this.btn_xoaCTHD.Name = "btn_xoaCTHD";
            this.btn_xoaCTHD.Size = new System.Drawing.Size(76, 30);
            this.btn_xoaCTHD.TabIndex = 5;
            this.btn_xoaCTHD.Text = "Xóa";
            this.btn_xoaCTHD.Click += new System.EventHandler(this.btn_xoaCTHD_Click);
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGhiChu.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblGhiChu.Location = new System.Drawing.Point(16, 384);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(110, 15);
            this.lblGhiChu.TabIndex = 3;
            this.lblGhiChu.Text = "Ghi chú đơn hàng:";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGhiChu.Location = new System.Drawing.Point(16, 404);
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(468, 42);
            this.txtGhiChu.TabIndex = 4;
            // 
            // lblTamTinh
            // 
            this.lblTamTinh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTamTinh.AutoSize = true;
            this.lblTamTinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTamTinh.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblTamTinh.Location = new System.Drawing.Point(16, 458);
            this.lblTamTinh.Name = "lblTamTinh";
            this.lblTamTinh.Size = new System.Drawing.Size(112, 17);
            this.lblTamTinh.TabIndex = 5;
            this.lblTamTinh.Text = "Tạm tính: 0 VNĐ";
            // 
            // lblGiamGia
            // 
            this.lblGiamGia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGiamGia.AutoSize = true;
            this.lblGiamGia.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGiamGia.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblGiamGia.Location = new System.Drawing.Point(314, 458);
            this.lblGiamGia.Name = "lblGiamGia";
            this.lblGiamGia.Size = new System.Drawing.Size(90, 17);
            this.lblGiamGia.TabIndex = 6;
            this.lblGiamGia.Text = "Giảm giá (%):";
            // 
            // numGiamGia
            // 
            this.numGiamGia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.numGiamGia.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.numGiamGia.Location = new System.Drawing.Point(412, 454);
            this.numGiamGia.Name = "numGiamGia";
            this.numGiamGia.Size = new System.Drawing.Size(72, 24);
            this.numGiamGia.TabIndex = 7;
            this.numGiamGia.ValueChanged += new System.EventHandler(this.PaymentInput_Changed);
            // 
            // lb_thanhTien
            // 
            this.lb_thanhTien.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lb_thanhTien.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lb_thanhTien.ForeColor = System.Drawing.Color.FromArgb(46, 125, 91);
            this.lb_thanhTien.Location = new System.Drawing.Point(16, 486);
            this.lb_thanhTien.Name = "lb_thanhTien";
            this.lb_thanhTien.Size = new System.Drawing.Size(468, 28);
            this.lb_thanhTien.TabIndex = 8;
            this.lb_thanhTien.Text = "Thành tiền: 0 VNĐ";
            // 
            // lblKhachDua
            // 
            this.lblKhachDua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblKhachDua.AutoSize = true;
            this.lblKhachDua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKhachDua.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblKhachDua.Location = new System.Drawing.Point(16, 526);
            this.lblKhachDua.Name = "lblKhachDua";
            this.lblKhachDua.Size = new System.Drawing.Size(96, 15);
            this.lblKhachDua.TabIndex = 9;
            this.lblKhachDua.Text = "Tiền khách đưa:";
            // 
            // txtKhachDua
            // 
            this.txtKhachDua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtKhachDua.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtKhachDua.Location = new System.Drawing.Point(120, 522);
            this.txtKhachDua.Name = "txtKhachDua";
            this.txtKhachDua.Size = new System.Drawing.Size(134, 24);
            this.txtKhachDua.TabIndex = 10;
            this.txtKhachDua.TextChanged += new System.EventHandler(this.PaymentInput_Changed);
            // 
            // lblTienThua
            // 
            this.lblTienThua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTienThua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTienThua.ForeColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this.lblTienThua.Location = new System.Drawing.Point(264, 524);
            this.lblTienThua.Name = "lblTienThua";
            this.lblTienThua.Size = new System.Drawing.Size(220, 22);
            this.lblTienThua.TabIndex = 11;
            this.lblTienThua.Text = "Tiền thừa: 0 VNĐ";
            this.lblTienThua.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnQrDonHang
            // 
            this.btnQrDonHang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnQrDonHang.Location = new System.Drawing.Point(16, 564);
            this.btnQrDonHang.Name = "btnQrDonHang";
            this.btnQrDonHang.Size = new System.Drawing.Size(156, 44);
            this.btnQrDonHang.TabIndex = 12;
            this.btnQrDonHang.Text = "Mã QR đơn hàng";
            this.btnQrDonHang.Click += new System.EventHandler(this.btnQrDonHang_Click);
            // 
            // btnHoanThanhDon
            // 
            this.btnHoanThanhDon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHoanThanhDon.Location = new System.Drawing.Point(182, 564);
            this.btnHoanThanhDon.Name = "btnHoanThanhDon";
            this.btnHoanThanhDon.Size = new System.Drawing.Size(302, 44);
            this.btnHoanThanhDon.TabIndex = 13;
            this.btnHoanThanhDon.Text = "✓  Hoàn thành && Xuất Bill";
            this.btnHoanThanhDon.Click += new System.EventHandler(this.btnHoanThanhDon_Click);
            // 
            // BanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.ClientSize = new System.Drawing.Size(1020, 740);
            this.Controls.Add(this.panelCartCard);
            this.Controls.Add(this.panelMenuCard);
            this.Controls.Add(this.panelHeader);
            this.Name = "BanHang";
            this.Text = "Bán hàng (POS)";
            this.Load += new System.EventHandler(this.BanHang_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMenuCard.ResumeLayout(false);
            this.panelMenuCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewThucUong1)).EndInit();
            this.panelCartCard.ResumeLayout(false);
            this.panelCartCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGiamGia)).EndInit();
            this.panelQuickEdit.ResumeLayout(false);
            this.panelQuickEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewChiTietHoaDon)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label lblOrderBadge;
        private System.Windows.Forms.Button taoMoiDonHang;
        private System.Windows.Forms.Panel panelMenuCard;
        private System.Windows.Forms.Label lblDanhSachTU;
        private System.Windows.Forms.ComboBox cbbLocDanhMuc;
        private System.Windows.Forms.TextBox txtTimMon;
        private System.Windows.Forms.DataGridView dataGridViewThucUong1;
        private System.Windows.Forms.Label lblTenTU;
        private System.Windows.Forms.TextBox txt_ten;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.TextBox txt_gia;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.CheckBox chkAnMonKhoa;
        private System.Windows.Forms.Button btnKhoaMonNhanh;
        private System.Windows.Forms.Button btn_lamMoiAdd;
        private System.Windows.Forms.Panel panelCartCard;
        private System.Windows.Forms.Label lblThongTinCTHD;
        private System.Windows.Forms.DataGridView dataGridViewChiTietHoaDon;
        private System.Windows.Forms.Panel panelQuickEdit;
        private System.Windows.Forms.TextBox txt_CTDH;
        private System.Windows.Forms.TextBox txt_tenTUCTDH;
        private System.Windows.Forms.Label lblSoLuongCTHD;
        private System.Windows.Forms.TextBox txt_soLuongCTHD;
        private System.Windows.Forms.Button btn_capNhatCTDH;
        private System.Windows.Forms.Button btn_xoaCTHD;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Label lblTamTinh;
        private System.Windows.Forms.Label lblGiamGia;
        private System.Windows.Forms.NumericUpDown numGiamGia;
        private System.Windows.Forms.Label lb_thanhTien;
        private System.Windows.Forms.Label lblKhachDua;
        private System.Windows.Forms.TextBox txtKhachDua;
        private System.Windows.Forms.Label lblTienThua;
        private System.Windows.Forms.Button btnQrDonHang;
        private System.Windows.Forms.Button btnHoanThanhDon;
    }
}
