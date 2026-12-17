using System.Drawing;
using System.Windows.Forms;

namespace QuanLyShopCF_XML
{
    partial class Home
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnSaoLuuDuLieu = new System.Windows.Forms.Button();
            this.buttonThongKe = new System.Windows.Forms.Button();
            this.buttonQuanLyNhanVien = new System.Windows.Forms.Button();
            this.buttonQuanLyDanhMuc = new System.Windows.Forms.Button();
            this.buttonQuanLyThucUong = new System.Windows.Forms.Button();
            this.button_quanLiHoaDon = new System.Windows.Forms.Button();
            this.btnCustomMix = new System.Windows.Forms.Button();
            this.banHang = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.panelActiveBar = new System.Windows.Forms.Panel();
            this.panelUserCard = new System.Windows.Forms.Panel();
            this.lblRoleBadge = new System.Windows.Forms.Label();
            this.labelTenDangNhap = new System.Windows.Forms.Label();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.lblCafeSub = new System.Windows.Forms.Label();
            this.lblCafeTitle = new System.Windows.Forms.Label();
            this.pictureBoxCafeLogo = new System.Windows.Forms.PictureBox();
            this.containerpanel = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panelUserCard.SuspendLayout();
            this.panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCafeLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1 (Modern Deep Espresso Sidebar)
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(31, 22, 18);
            this.panel1.Controls.Add(this.btnThoat);
            this.panel1.Controls.Add(this.panelActiveBar);
            this.panel1.Controls.Add(this.btnSaoLuuDuLieu);
            this.panel1.Controls.Add(this.buttonThongKe);
            this.panel1.Controls.Add(this.buttonQuanLyNhanVien);
            this.panel1.Controls.Add(this.buttonQuanLyDanhMuc);
            this.panel1.Controls.Add(this.buttonQuanLyThucUong);
            this.panel1.Controls.Add(this.button_quanLiHoaDon);
            this.panel1.Controls.Add(this.btnCustomMix);
            this.panel1.Controls.Add(this.banHang);
            this.panel1.Controls.Add(this.btnDashboard);
            this.panel1.Controls.Add(this.panelUserCard);
            this.panel1.Controls.Add(this.panelLogo);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(240, 740);
            this.panel1.TabIndex = 0;
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(24, 17, 14);
            this.panelLogo.Controls.Add(this.lblCafeSub);
            this.panelLogo.Controls.Add(this.lblCafeTitle);
            this.panelLogo.Controls.Add(this.pictureBoxCafeLogo);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(240, 92);
            this.panelLogo.TabIndex = 0;
            // 
            // pictureBoxCafeLogo
            // 
            this.pictureBoxCafeLogo.Location = new System.Drawing.Point(16, 18);
            this.pictureBoxCafeLogo.Name = "pictureBoxCafeLogo";
            this.pictureBoxCafeLogo.Size = new System.Drawing.Size(54, 54);
            this.pictureBoxCafeLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxCafeLogo.TabIndex = 0;
            this.pictureBoxCafeLogo.TabStop = false;
            // 
            // lblCafeTitle
            // 
            this.lblCafeTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCafeTitle.ForeColor = System.Drawing.Color.FromArgb(250, 243, 232);
            this.lblCafeTitle.Location = new System.Drawing.Point(78, 22);
            this.lblCafeTitle.Name = "lblCafeTitle";
            this.lblCafeTitle.Size = new System.Drawing.Size(152, 24);
            this.lblCafeTitle.TabIndex = 1;
            this.lblCafeTitle.Text = "AT.206 Coffee";
            // 
            // lblCafeSub
            // 
            this.lblCafeSub.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCafeSub.ForeColor = System.Drawing.Color.FromArgb(200, 138, 75);
            this.lblCafeSub.Location = new System.Drawing.Point(79, 47);
            this.lblCafeSub.Name = "lblCafeSub";
            this.lblCafeSub.Size = new System.Drawing.Size(148, 18);
            this.lblCafeSub.TabIndex = 2;
            this.lblCafeSub.Text = "COFFEE POS · XML";
            // 
            // panelUserCard
            // 
            this.panelUserCard.BackColor = System.Drawing.Color.FromArgb(45, 33, 27);
            this.panelUserCard.Controls.Add(this.lblRoleBadge);
            this.panelUserCard.Controls.Add(this.labelTenDangNhap);
            this.panelUserCard.Location = new System.Drawing.Point(14, 106);
            this.panelUserCard.Name = "panelUserCard";
            this.panelUserCard.Size = new System.Drawing.Size(212, 62);
            this.panelUserCard.TabIndex = 1;
            // 
            // labelTenDangNhap
            // 
            this.labelTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelTenDangNhap.ForeColor = System.Drawing.Color.White;
            this.labelTenDangNhap.Location = new System.Drawing.Point(12, 10);
            this.labelTenDangNhap.Name = "labelTenDangNhap";
            this.labelTenDangNhap.Size = new System.Drawing.Size(188, 20);
            this.labelTenDangNhap.TabIndex = 0;
            this.labelTenDangNhap.Text = "Đỗ Thị Thùy Trang";
            // 
            // lblRoleBadge
            // 
            this.lblRoleBadge.BackColor = System.Drawing.Color.FromArgb(200, 138, 75);
            this.lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblRoleBadge.ForeColor = System.Drawing.Color.FromArgb(31, 22, 18);
            this.lblRoleBadge.Location = new System.Drawing.Point(12, 34);
            this.lblRoleBadge.Name = "lblRoleBadge";
            this.lblRoleBadge.Size = new System.Drawing.Size(88, 18);
            this.lblRoleBadge.TabIndex = 1;
            this.lblRoleBadge.Text = "ADMIN";
            this.lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelActiveBar
            // 
            this.panelActiveBar.BackColor = System.Drawing.Color.FromArgb(200, 138, 75);
            this.panelActiveBar.Location = new System.Drawing.Point(0, 188);
            this.panelActiveBar.Name = "panelActiveBar";
            this.panelActiveBar.Size = new System.Drawing.Size(4, 44);
            this.panelActiveBar.TabIndex = 10;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(54, 39, 32);
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(0, 188);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(240, 44);
            this.btnDashboard.TabIndex = 2;
            this.btnDashboard.Text = "🏠   Tổng quan";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // banHang
            // 
            this.banHang.BackColor = System.Drawing.Color.FromArgb(31, 22, 18);
            this.banHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.banHang.FlatAppearance.BorderSize = 0;
            this.banHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.banHang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.banHang.ForeColor = System.Drawing.Color.FromArgb(222, 210, 198);
            this.banHang.Location = new System.Drawing.Point(0, 236);
            this.banHang.Name = "banHang";
            this.banHang.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.banHang.Size = new System.Drawing.Size(240, 44);
            this.banHang.TabIndex = 3;
            this.banHang.Text = "☕   Bán hàng (POS)";
            this.banHang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.banHang.UseVisualStyleBackColor = false;
            this.banHang.Click += new System.EventHandler(this.BanHang_Click);
            // 
            // btnCustomMix
            // 
            this.btnCustomMix.BackColor = System.Drawing.Color.FromArgb(31, 22, 18);
            this.btnCustomMix.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomMix.FlatAppearance.BorderSize = 0;
            this.btnCustomMix.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomMix.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCustomMix.ForeColor = System.Drawing.Color.FromArgb(245, 206, 152);
            this.btnCustomMix.Location = new System.Drawing.Point(0, 282);
            this.btnCustomMix.Name = "btnCustomMix";
            this.btnCustomMix.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnCustomMix.Size = new System.Drawing.Size(240, 44);
            this.btnCustomMix.TabIndex = 4;
            this.btnCustomMix.Text = "☕   Pha chế theo yêu cầu";
            this.btnCustomMix.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomMix.UseVisualStyleBackColor = false;
            this.btnCustomMix.Click += new System.EventHandler(this.btnCustomMix_Click);
            // 
            // button_quanLiHoaDon
            // 
            this.button_quanLiHoaDon.BackColor = System.Drawing.Color.FromArgb(31, 22, 18);
            this.button_quanLiHoaDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_quanLiHoaDon.FlatAppearance.BorderSize = 0;
            this.button_quanLiHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_quanLiHoaDon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.button_quanLiHoaDon.ForeColor = System.Drawing.Color.FromArgb(222, 210, 198);
            this.button_quanLiHoaDon.Location = new System.Drawing.Point(0, 328);
            this.button_quanLiHoaDon.Name = "button_quanLiHoaDon";
            this.button_quanLiHoaDon.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.button_quanLiHoaDon.Size = new System.Drawing.Size(240, 44);
            this.button_quanLiHoaDon.TabIndex = 5;
            this.button_quanLiHoaDon.Text = "🧾   Quản lý hóa đơn";
            this.button_quanLiHoaDon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button_quanLiHoaDon.UseVisualStyleBackColor = false;
            this.button_quanLiHoaDon.Click += new System.EventHandler(this.button_quanLiHoaDon_Click);
            // 
            // buttonQuanLyThucUong
            // 
            this.buttonQuanLyThucUong.BackColor = System.Drawing.Color.FromArgb(31, 22, 18);
            this.buttonQuanLyThucUong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonQuanLyThucUong.FlatAppearance.BorderSize = 0;
            this.buttonQuanLyThucUong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonQuanLyThucUong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonQuanLyThucUong.ForeColor = System.Drawing.Color.FromArgb(222, 210, 198);
            this.buttonQuanLyThucUong.Location = new System.Drawing.Point(0, 374);
            this.buttonQuanLyThucUong.Name = "buttonQuanLyThucUong";
            this.buttonQuanLyThucUong.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.buttonQuanLyThucUong.Size = new System.Drawing.Size(240, 44);
            this.buttonQuanLyThucUong.TabIndex = 6;
            this.buttonQuanLyThucUong.Text = "🥤   Quản lý thức uống";
            this.buttonQuanLyThucUong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonQuanLyThucUong.UseVisualStyleBackColor = false;
            this.buttonQuanLyThucUong.Click += new System.EventHandler(this.quanLyThucUong_Click);
            // 
            // buttonQuanLyDanhMuc
            // 
            this.buttonQuanLyDanhMuc.BackColor = System.Drawing.Color.FromArgb(31, 22, 18);
            this.buttonQuanLyDanhMuc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonQuanLyDanhMuc.FlatAppearance.BorderSize = 0;
            this.buttonQuanLyDanhMuc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonQuanLyDanhMuc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonQuanLyDanhMuc.ForeColor = System.Drawing.Color.FromArgb(222, 210, 198);
            this.buttonQuanLyDanhMuc.Location = new System.Drawing.Point(0, 420);
            this.buttonQuanLyDanhMuc.Name = "buttonQuanLyDanhMuc";
            this.buttonQuanLyDanhMuc.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.buttonQuanLyDanhMuc.Size = new System.Drawing.Size(240, 44);
            this.buttonQuanLyDanhMuc.TabIndex = 7;
            this.buttonQuanLyDanhMuc.Text = "📂   Quản lý danh mục";
            this.buttonQuanLyDanhMuc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonQuanLyDanhMuc.UseVisualStyleBackColor = false;
            this.buttonQuanLyDanhMuc.Click += new System.EventHandler(this.quanlyDanhMuc_Click);
            // 
            // buttonQuanLyNhanVien
            // 
            this.buttonQuanLyNhanVien.BackColor = System.Drawing.Color.FromArgb(31, 22, 18);
            this.buttonQuanLyNhanVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonQuanLyNhanVien.FlatAppearance.BorderSize = 0;
            this.buttonQuanLyNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonQuanLyNhanVien.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonQuanLyNhanVien.ForeColor = System.Drawing.Color.FromArgb(222, 210, 198);
            this.buttonQuanLyNhanVien.Location = new System.Drawing.Point(0, 466);
            this.buttonQuanLyNhanVien.Name = "buttonQuanLyNhanVien";
            this.buttonQuanLyNhanVien.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.buttonQuanLyNhanVien.Size = new System.Drawing.Size(240, 44);
            this.buttonQuanLyNhanVien.TabIndex = 8;
            this.buttonQuanLyNhanVien.Text = "👥   Quản lý nhân viên";
            this.buttonQuanLyNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonQuanLyNhanVien.UseVisualStyleBackColor = false;
            this.buttonQuanLyNhanVien.Click += new System.EventHandler(this.quanLyNhanVien_Click);
            // 
            // buttonThongKe
            // 
            this.buttonThongKe.BackColor = System.Drawing.Color.FromArgb(31, 22, 18);
            this.buttonThongKe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonThongKe.FlatAppearance.BorderSize = 0;
            this.buttonThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonThongKe.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.buttonThongKe.ForeColor = System.Drawing.Color.FromArgb(222, 210, 198);
            this.buttonThongKe.Location = new System.Drawing.Point(0, 512);
            this.buttonThongKe.Name = "buttonThongKe";
            this.buttonThongKe.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.buttonThongKe.Size = new System.Drawing.Size(240, 44);
            this.buttonThongKe.TabIndex = 9;
            this.buttonThongKe.Text = "📊   Thống kê doanh thu";
            this.buttonThongKe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonThongKe.UseVisualStyleBackColor = false;
            this.buttonThongKe.Click += new System.EventHandler(this.buttonThongKe_Click);
            // 
            // btnSaoLuuDuLieu
            // 
            this.btnSaoLuuDuLieu.BackColor = System.Drawing.Color.FromArgb(31, 22, 18);
            this.btnSaoLuuDuLieu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaoLuuDuLieu.FlatAppearance.BorderSize = 0;
            this.btnSaoLuuDuLieu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaoLuuDuLieu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSaoLuuDuLieu.ForeColor = System.Drawing.Color.FromArgb(222, 210, 198);
            this.btnSaoLuuDuLieu.Location = new System.Drawing.Point(0, 558);
            this.btnSaoLuuDuLieu.Name = "btnSaoLuuDuLieu";
            this.btnSaoLuuDuLieu.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnSaoLuuDuLieu.Size = new System.Drawing.Size(240, 44);
            this.btnSaoLuuDuLieu.TabIndex = 10;
            this.btnSaoLuuDuLieu.Text = "⚙   Công cụ XML && SQL";
            this.btnSaoLuuDuLieu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSaoLuuDuLieu.UseVisualStyleBackColor = false;
            this.btnSaoLuuDuLieu.Click += new System.EventHandler(this.SaoLuuDuLieu_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThoat.BackColor = System.Drawing.Color.FromArgb(54, 39, 32);
            this.btnThoat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThoat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(92, 68, 56);
            this.btnThoat.FlatAppearance.BorderSize = 1;
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThoat.ForeColor = System.Drawing.Color.FromArgb(245, 228, 210);
            this.btnThoat.Location = new System.Drawing.Point(16, 680);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(208, 40);
            this.btnThoat.TabIndex = 11;
            this.btnThoat.Text = "Đăng xuất";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // containerpanel
            // 
            this.containerpanel.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.containerpanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.containerpanel.Location = new System.Drawing.Point(240, 0);
            this.containerpanel.Name = "containerpanel";
            this.containerpanel.Size = new System.Drawing.Size(1020, 740);
            this.containerpanel.TabIndex = 1;
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1260, 740);
            this.Controls.Add(this.containerpanel);
            this.Controls.Add(this.panel1);
            this.MinimumSize = new System.Drawing.Size(1180, 700);
            this.Name = "Home";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AT.206 Coffee - Hệ thống Quản lý Cửa hàng Cà phê (XML)";
            this.Load += new System.EventHandler(this.Home_Load);
            this.panel1.ResumeLayout(false);
            this.panelUserCard.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCafeLogo)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.PictureBox pictureBoxCafeLogo;
        private System.Windows.Forms.Label lblCafeTitle;
        private System.Windows.Forms.Label lblCafeSub;
        private System.Windows.Forms.Panel panelUserCard;
        private System.Windows.Forms.Label labelTenDangNhap;
        private System.Windows.Forms.Label lblRoleBadge;
        private System.Windows.Forms.Panel panelActiveBar;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button banHang;
        private System.Windows.Forms.Button btnCustomMix;
        private System.Windows.Forms.Button button_quanLiHoaDon;
        private System.Windows.Forms.Button buttonQuanLyThucUong;
        private System.Windows.Forms.Button buttonQuanLyDanhMuc;
        private System.Windows.Forms.Button buttonQuanLyNhanVien;
        private System.Windows.Forms.Button buttonThongKe;
        private System.Windows.Forms.Button btnSaoLuuDuLieu;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Panel containerpanel;
    }
}
