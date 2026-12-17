using System.Drawing;
using System.Windows.Forms;

namespace QuanLyShopCF_XML
{
    partial class QuanLyNhanVien_2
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
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbb_loaiUser = new System.Windows.Forms.ComboBox();
            this.lblLoaiUser = new System.Windows.Forms.Label();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btn_sua = new System.Windows.Forms.Button();
            this.btn_them = new System.Windows.Forms.Button();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblTenDN = new System.Windows.Forms.Label();
            this.txt_sdt = new System.Windows.Forms.TextBox();
            this.lblSdt = new System.Windows.Forms.Label();
            this.txt_diachi = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txt_email = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.ngaysinh = new System.Windows.Forms.DateTimePicker();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.cbb_gioitinh = new System.Windows.Forms.ComboBox();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.txt_ten = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.btn_lammoi = new System.Windows.Forms.Button();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.panelTableCard = new System.Windows.Forms.Panel();
            this.dtvdataGridViewNhanVien = new System.Windows.Forms.DataGridView();
            this.buttonTimKiemNhanVien = new System.Windows.Forms.Button();
            this.textBoxTimKiem = new System.Windows.Forms.TextBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtvdataGridViewNhanVien)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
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
            this.lblTitle.Size = new System.Drawing.Size(220, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Quản lý nhân viên";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblSubTitle.Location = new System.Drawing.Point(26, 46);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(340, 17);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "Quản lý tài khoản, vai trò Admin/Nhân viên và thông tin liên hệ";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.cbb_loaiUser);
            this.panel1.Controls.Add(this.lblLoaiUser);
            this.panel1.Controls.Add(this.btn_xoa);
            this.panel1.Controls.Add(this.btn_sua);
            this.panel1.Controls.Add(this.btn_them);
            this.panel1.Controls.Add(this.txtMatKhau);
            this.panel1.Controls.Add(this.lblMatKhau);
            this.panel1.Controls.Add(this.txtTenDangNhap);
            this.panel1.Controls.Add(this.lblTenDN);
            this.panel1.Controls.Add(this.txt_sdt);
            this.panel1.Controls.Add(this.lblSdt);
            this.panel1.Controls.Add(this.txt_diachi);
            this.panel1.Controls.Add(this.lblDiaChi);
            this.panel1.Controls.Add(this.txt_email);
            this.panel1.Controls.Add(this.lblEmail);
            this.panel1.Controls.Add(this.ngaysinh);
            this.panel1.Controls.Add(this.lblNgaySinh);
            this.panel1.Controls.Add(this.cbb_gioitinh);
            this.panel1.Controls.Add(this.lblGioiTinh);
            this.panel1.Controls.Add(this.txt_ten);
            this.panel1.Controls.Add(this.lblHoTen);
            this.panel1.Controls.Add(this.btn_lammoi);
            this.panel1.Controls.Add(this.lblThongTin);
            this.panel1.Location = new System.Drawing.Point(20, 94);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(330, 626);
            this.panel1.TabIndex = 1;
            // 
            // lblThongTin
            // 
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblThongTin.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblThongTin.Location = new System.Drawing.Point(16, 16);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(160, 21);
            this.lblThongTin.TabIndex = 0;
            this.lblThongTin.Text = "Thông tin nhân viên";
            // 
            // btn_lammoi
            // 
            this.btn_lammoi.Location = new System.Drawing.Point(234, 14);
            this.btn_lammoi.Name = "btn_lammoi";
            this.btn_lammoi.Size = new System.Drawing.Size(80, 28);
            this.btn_lammoi.TabIndex = 1;
            this.btn_lammoi.Text = "Làm mới";
            this.btn_lammoi.Click += new System.EventHandler(this.btn_lammoi_Click);
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHoTen.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblHoTen.Location = new System.Drawing.Point(16, 58);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(65, 15);
            this.lblHoTen.TabIndex = 2;
            this.lblHoTen.Text = "Họ và tên";
            // 
            // txt_ten
            // 
            this.txt_ten.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txt_ten.Location = new System.Drawing.Point(16, 76);
            this.txt_ten.Name = "txt_ten";
            this.txt_ten.Size = new System.Drawing.Size(298, 24);
            this.txt_ten.TabIndex = 3;
            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGioiTinh.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblGioiTinh.Location = new System.Drawing.Point(16, 110);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(58, 15);
            this.lblGioiTinh.TabIndex = 4;
            this.lblGioiTinh.Text = "Giới tính";
            // 
            // cbb_gioitinh
            // 
            this.cbb_gioitinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_gioitinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbb_gioitinh.Location = new System.Drawing.Point(16, 128);
            this.cbb_gioitinh.Name = "cbb_gioitinh";
            this.cbb_gioitinh.Size = new System.Drawing.Size(138, 24);
            this.cbb_gioitinh.TabIndex = 5;
            // 
            // lblLoaiUser
            // 
            this.lblLoaiUser.AutoSize = true;
            this.lblLoaiUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLoaiUser.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblLoaiUser.Location = new System.Drawing.Point(168, 110);
            this.lblLoaiUser.Name = "lblLoaiUser";
            this.lblLoaiUser.Size = new System.Drawing.Size(52, 15);
            this.lblLoaiUser.TabIndex = 6;
            this.lblLoaiUser.Text = "Vai trò";
            // 
            // cbb_loaiUser
            // 
            this.cbb_loaiUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_loaiUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbb_loaiUser.Location = new System.Drawing.Point(168, 128);
            this.cbb_loaiUser.Name = "cbb_loaiUser";
            this.cbb_loaiUser.Size = new System.Drawing.Size(146, 24);
            this.cbb_loaiUser.TabIndex = 7;
            // 
            // lblNgaySinh
            // 
            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNgaySinh.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblNgaySinh.Location = new System.Drawing.Point(16, 162);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Size = new System.Drawing.Size(66, 15);
            this.lblNgaySinh.TabIndex = 8;
            this.lblNgaySinh.Text = "Ngày sinh";
            // 
            // ngaysinh
            // 
            this.ngaysinh.CustomFormat = "dd/MM/yyyy";
            this.ngaysinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ngaysinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.ngaysinh.Location = new System.Drawing.Point(16, 180);
            this.ngaysinh.Name = "ngaysinh";
            this.ngaysinh.Size = new System.Drawing.Size(298, 24);
            this.ngaysinh.TabIndex = 9;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblEmail.Location = new System.Drawing.Point(16, 214);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(40, 15);
            this.lblEmail.TabIndex = 10;
            this.lblEmail.Text = "Email";
            // 
            // txt_email
            // 
            this.txt_email.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txt_email.Location = new System.Drawing.Point(16, 232);
            this.txt_email.Name = "txt_email";
            this.txt_email.Size = new System.Drawing.Size(298, 24);
            this.txt_email.TabIndex = 11;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDiaChi.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblDiaChi.Location = new System.Drawing.Point(16, 266);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(48, 15);
            this.lblDiaChi.TabIndex = 12;
            this.lblDiaChi.Text = "Địa chỉ";
            // 
            // txt_diachi
            // 
            this.txt_diachi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txt_diachi.Location = new System.Drawing.Point(16, 284);
            this.txt_diachi.Name = "txt_diachi";
            this.txt_diachi.Size = new System.Drawing.Size(298, 24);
            this.txt_diachi.TabIndex = 13;
            // 
            // lblSdt
            // 
            this.lblSdt.AutoSize = true;
            this.lblSdt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSdt.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblSdt.Location = new System.Drawing.Point(16, 318);
            this.lblSdt.Name = "lblSdt";
            this.lblSdt.Size = new System.Drawing.Size(85, 15);
            this.lblSdt.TabIndex = 14;
            this.lblSdt.Text = "Số điện thoại";
            // 
            // txt_sdt
            // 
            this.txt_sdt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txt_sdt.Location = new System.Drawing.Point(16, 336);
            this.txt_sdt.Name = "txt_sdt";
            this.txt_sdt.Size = new System.Drawing.Size(298, 24);
            this.txt_sdt.TabIndex = 15;
            // 
            // lblTenDN
            // 
            this.lblTenDN.AutoSize = true;
            this.lblTenDN.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenDN.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblTenDN.Location = new System.Drawing.Point(16, 370);
            this.lblTenDN.Name = "lblTenDN";
            this.lblTenDN.Size = new System.Drawing.Size(92, 15);
            this.lblTenDN.TabIndex = 16;
            this.lblTenDN.Text = "Tên đăng nhập";
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTenDangNhap.Location = new System.Drawing.Point(16, 388);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(298, 24);
            this.txtTenDangNhap.TabIndex = 17;
            // 
            // lblMatKhau
            // 
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMatKhau.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblMatKhau.Location = new System.Drawing.Point(16, 422);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(61, 15);
            this.lblMatKhau.TabIndex = 18;
            this.lblMatKhau.Text = "Mật khẩu";
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMatKhau.Location = new System.Drawing.Point(16, 440);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(298, 24);
            this.txtMatKhau.TabIndex = 19;
            // 
            // btn_them
            // 
            this.btn_them.Location = new System.Drawing.Point(16, 492);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(92, 36);
            this.btn_them.TabIndex = 20;
            this.btn_them.Text = "+ Thêm";
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click_1);
            // 
            // btn_sua
            // 
            this.btn_sua.Location = new System.Drawing.Point(118, 492);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(92, 36);
            this.btn_sua.TabIndex = 21;
            this.btn_sua.Text = "Cập nhật";
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // btn_xoa
            // 
            this.btn_xoa.Location = new System.Drawing.Point(220, 492);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(94, 36);
            this.btn_xoa.TabIndex = 22;
            this.btn_xoa.Text = "Xóa";
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // panelTableCard
            // 
            this.panelTableCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTableCard.BackColor = System.Drawing.Color.White;
            this.panelTableCard.Controls.Add(this.dtvdataGridViewNhanVien);
            this.panelTableCard.Controls.Add(this.buttonTimKiemNhanVien);
            this.panelTableCard.Controls.Add(this.textBoxTimKiem);
            this.panelTableCard.Controls.Add(this.lblTimKiem);
            this.panelTableCard.Location = new System.Drawing.Point(368, 94);
            this.panelTableCard.Name = "panelTableCard";
            this.panelTableCard.Size = new System.Drawing.Size(632, 626);
            this.panelTableCard.TabIndex = 2;
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTimKiem.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblTimKiem.Location = new System.Drawing.Point(16, 20);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(128, 17);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm kiếm nhân viên:";
            // 
            // textBoxTimKiem
            // 
            this.textBoxTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.textBoxTimKiem.Location = new System.Drawing.Point(150, 17);
            this.textBoxTimKiem.Name = "textBoxTimKiem";
            this.textBoxTimKiem.Size = new System.Drawing.Size(376, 24);
            this.textBoxTimKiem.TabIndex = 1;
            this.textBoxTimKiem.TextChanged += new System.EventHandler(this.textBoxTimKiem_TextChanged);
            // 
            // buttonTimKiemNhanVien
            // 
            this.buttonTimKiemNhanVien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonTimKiemNhanVien.Location = new System.Drawing.Point(536, 15);
            this.buttonTimKiemNhanVien.Name = "buttonTimKiemNhanVien";
            this.buttonTimKiemNhanVien.Size = new System.Drawing.Size(80, 28);
            this.buttonTimKiemNhanVien.TabIndex = 2;
            this.buttonTimKiemNhanVien.Text = "Tìm";
            this.buttonTimKiemNhanVien.Click += new System.EventHandler(this.buttonTimKiemNhanVien_Click);
            // 
            // dtvdataGridViewNhanVien
            // 
            this.dtvdataGridViewNhanVien.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dtvdataGridViewNhanVien.Location = new System.Drawing.Point(16, 56);
            this.dtvdataGridViewNhanVien.Name = "dtvdataGridViewNhanVien";
            this.dtvdataGridViewNhanVien.Size = new System.Drawing.Size(600, 554);
            this.dtvdataGridViewNhanVien.TabIndex = 3;
            this.dtvdataGridViewNhanVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtvdataGridViewNhanVien_CellClick);
            // 
            // QuanLyNhanVien_2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.ClientSize = new System.Drawing.Size(1020, 740);
            this.Controls.Add(this.panelTableCard);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelHeader);
            this.Name = "QuanLyNhanVien_2";
            this.Text = "Quản lý nhân viên";
            this.Load += new System.EventHandler(this.QuanLyNhanVien_2_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panelTableCard.ResumeLayout(false);
            this.panelTableCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtvdataGridViewNhanVien)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Button btn_lammoi;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txt_ten;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.ComboBox cbb_gioitinh;
        private System.Windows.Forms.Label lblLoaiUser;
        private System.Windows.Forms.ComboBox cbb_loaiUser;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker ngaysinh;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txt_email;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txt_diachi;
        private System.Windows.Forms.Label lblSdt;
        private System.Windows.Forms.TextBox txt_sdt;
        private System.Windows.Forms.Label lblTenDN;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Panel panelTableCard;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox textBoxTimKiem;
        private System.Windows.Forms.Button buttonTimKiemNhanVien;
        private System.Windows.Forms.DataGridView dtvdataGridViewNhanVien;
    }
}
