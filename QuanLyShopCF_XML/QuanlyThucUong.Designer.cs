using System.Drawing;
using System.Windows.Forms;

namespace QuanLyShopCF_XML
{
    partial class QuanlyThucUong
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
            this.btnXuatMenuXslt = new System.Windows.Forms.Button();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelInput = new System.Windows.Forms.Panel();
            this.btnKhoaMoMon = new System.Windows.Forms.Button();
            this.cbbTrangThai = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.btn_lammoi = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btn_sua = new System.Windows.Forms.Button();
            this.btn_them = new System.Windows.Forms.Button();
            this.cbb_danhmuc = new System.Windows.Forms.ComboBox();
            this.lblDanhMuc = new System.Windows.Forms.Label();
            this.txt_gia = new System.Windows.Forms.TextBox();
            this.lblGia = new System.Windows.Forms.Label();
            this.txt_ten = new System.Windows.Forms.TextBox();
            this.lblTenTU = new System.Windows.Forms.Label();
            this.panelTableCard = new System.Windows.Forms.Panel();
            this.cbbLocDanhMuc = new System.Windows.Forms.ComboBox();
            this.lblLocDM = new System.Windows.Forms.Label();
            this.txtTimThucUong = new System.Windows.Forms.TextBox();
            this.lblTimTU = new System.Windows.Forms.Label();
            this.lblDanhSach = new System.Windows.Forms.Label();
            this.dtvdataGridViewThucUong = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelInput.SuspendLayout();
            this.panelTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtvdataGridViewThucUong)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.btnXuatMenuXslt);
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
            this.lblTitle.Size = new System.Drawing.Size(224, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Quản lý thức uống";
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
            this.lblSubTitle.Text = "Quản lý thực đơn, giá bán và xuất menu HTML tự động bằng XSLT";
            // 
            // btnXuatMenuXslt
            // 
            this.btnXuatMenuXslt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatMenuXslt.Location = new System.Drawing.Point(820, 20);
            this.btnXuatMenuXslt.Name = "btnXuatMenuXslt";
            this.btnXuatMenuXslt.Size = new System.Drawing.Size(176, 36);
            this.btnXuatMenuXslt.TabIndex = 2;
            this.btnXuatMenuXslt.Text = "Xuất Thực Đơn (XSLT)";
            this.btnXuatMenuXslt.Click += new System.EventHandler(this.btnXuatMenuXslt_Click);
            // 
            // panelInput
            // 
            this.panelInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelInput.BackColor = System.Drawing.Color.White;
            this.panelInput.Controls.Add(this.btnKhoaMoMon);
            this.panelInput.Controls.Add(this.cbbTrangThai);
            this.panelInput.Controls.Add(this.lblTrangThai);
            this.panelInput.Controls.Add(this.btn_lammoi);
            this.panelInput.Controls.Add(this.btn_xoa);
            this.panelInput.Controls.Add(this.btn_sua);
            this.panelInput.Controls.Add(this.btn_them);
            this.panelInput.Controls.Add(this.cbb_danhmuc);
            this.panelInput.Controls.Add(this.lblDanhMuc);
            this.panelInput.Controls.Add(this.txt_gia);
            this.panelInput.Controls.Add(this.lblGia);
            this.panelInput.Controls.Add(this.txt_ten);
            this.panelInput.Controls.Add(this.lblTenTU);
            this.panelInput.Location = new System.Drawing.Point(24, 96);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(972, 146);
            this.panelInput.TabIndex = 1;
            // 
            // lblTenTU
            // 
            this.lblTenTU.AutoSize = true;
            this.lblTenTU.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTenTU.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblTenTU.Location = new System.Drawing.Point(24, 24);
            this.lblTenTU.Name = "lblTenTU";
            this.lblTenTU.Size = new System.Drawing.Size(102, 17);
            this.lblTenTU.TabIndex = 0;
            this.lblTenTU.Text = "Tên thức uống:";
            // 
            // txt_ten
            // 
            this.txt_ten.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_ten.Location = new System.Drawing.Point(136, 20);
            this.txt_ten.Name = "txt_ten";
            this.txt_ten.Size = new System.Drawing.Size(260, 25);
            this.txt_ten.TabIndex = 1;
            // 
            // lblGia
            // 
            this.lblGia.AutoSize = true;
            this.lblGia.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGia.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblGia.Location = new System.Drawing.Point(424, 24);
            this.lblGia.Name = "lblGia";
            this.lblGia.Size = new System.Drawing.Size(78, 17);
            this.lblGia.TabIndex = 2;
            this.lblGia.Text = "Giá (VNĐ):";
            // 
            // txt_gia
            // 
            this.txt_gia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_gia.Location = new System.Drawing.Point(508, 20);
            this.txt_gia.Name = "txt_gia";
            this.txt_gia.Size = new System.Drawing.Size(150, 25);
            this.txt_gia.TabIndex = 3;
            // 
            // lblDanhMuc
            // 
            this.lblDanhMuc.AutoSize = true;
            this.lblDanhMuc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDanhMuc.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblDanhMuc.Location = new System.Drawing.Point(682, 24);
            this.lblDanhMuc.Name = "lblDanhMuc";
            this.lblDanhMuc.Size = new System.Drawing.Size(74, 17);
            this.lblDanhMuc.TabIndex = 4;
            this.lblDanhMuc.Text = "Danh mục:";
            // 
            // cbb_danhmuc
            // 
            this.cbb_danhmuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_danhmuc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbb_danhmuc.Location = new System.Drawing.Point(762, 20);
            this.cbb_danhmuc.Name = "cbb_danhmuc";
            this.cbb_danhmuc.Size = new System.Drawing.Size(186, 25);
            this.cbb_danhmuc.TabIndex = 5;
            // 
            // btn_them
            // 
            this.btn_them.Location = new System.Drawing.Point(136, 86);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(108, 36);
            this.btn_them.TabIndex = 6;
            this.btn_them.Text = "+ Thêm món";
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
            // 
            // btn_sua
            // 
            this.btn_sua.Location = new System.Drawing.Point(258, 86);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(100, 36);
            this.btn_sua.TabIndex = 7;
            this.btn_sua.Text = "Cập nhật";
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // btn_xoa
            // 
            this.btn_xoa.Location = new System.Drawing.Point(372, 86);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(96, 36);
            this.btn_xoa.TabIndex = 8;
            this.btn_xoa.Text = "Xóa";
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // btn_lammoi
            // 
            this.btn_lammoi.Location = new System.Drawing.Point(482, 86);
            this.btn_lammoi.Name = "btn_lammoi";
            this.btn_lammoi.Size = new System.Drawing.Size(100, 36);
            this.btn_lammoi.TabIndex = 9;
            this.btn_lammoi.Text = "Làm mới";
            this.btn_lammoi.Click += new System.EventHandler(this.btn_lammoi_Click);
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblTrangThai.Location = new System.Drawing.Point(604, 94);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(78, 17);
            this.lblTrangThai.TabIndex = 10;
            this.lblTrangThai.Text = "Trạng thái:";
            // 
            // cbbTrangThai
            // 
            this.cbbTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbbTrangThai.Location = new System.Drawing.Point(686, 90);
            this.cbbTrangThai.Name = "cbbTrangThai";
            this.cbbTrangThai.Size = new System.Drawing.Size(134, 24);
            this.cbbTrangThai.TabIndex = 11;
            // 
            // btnKhoaMoMon
            // 
            this.btnKhoaMoMon.Location = new System.Drawing.Point(828, 86);
            this.btnKhoaMoMon.Name = "btnKhoaMoMon";
            this.btnKhoaMoMon.Size = new System.Drawing.Size(124, 36);
            this.btnKhoaMoMon.TabIndex = 12;
            this.btnKhoaMoMon.Text = "Khóa / Mở món";
            this.btnKhoaMoMon.Click += new System.EventHandler(this.btnKhoaMoMon_Click);
            // 
            // panelTableCard
            // 
            this.panelTableCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTableCard.BackColor = System.Drawing.Color.White;
            this.panelTableCard.Controls.Add(this.cbbLocDanhMuc);
            this.panelTableCard.Controls.Add(this.lblLocDM);
            this.panelTableCard.Controls.Add(this.txtTimThucUong);
            this.panelTableCard.Controls.Add(this.lblTimTU);
            this.panelTableCard.Controls.Add(this.dtvdataGridViewThucUong);
            this.panelTableCard.Controls.Add(this.lblDanhSach);
            this.panelTableCard.Location = new System.Drawing.Point(24, 260);
            this.panelTableCard.Name = "panelTableCard";
            this.panelTableCard.Size = new System.Drawing.Size(972, 460);
            this.panelTableCard.TabIndex = 2;
            // 
            // lblDanhSach
            // 
            this.lblDanhSach.AutoSize = true;
            this.lblDanhSach.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDanhSach.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblDanhSach.Location = new System.Drawing.Point(18, 16);
            this.lblDanhSach.Name = "lblDanhSach";
            this.lblDanhSach.Size = new System.Drawing.Size(160, 20);
            this.lblDanhSach.TabIndex = 0;
            this.lblDanhSach.Text = "Danh sách thức uống";
            // 
            // lblLocDM
            // 
            this.lblLocDM.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLocDM.AutoSize = true;
            this.lblLocDM.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLocDM.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblLocDM.Location = new System.Drawing.Point(378, 18);
            this.lblLocDM.Name = "lblLocDM";
            this.lblLocDM.Size = new System.Drawing.Size(94, 17);
            this.lblLocDM.TabIndex = 1;
            this.lblLocDM.Text = "Lọc danh mục:";
            // 
            // cbbLocDanhMuc
            // 
            this.cbbLocDanhMuc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbLocDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLocDanhMuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbbLocDanhMuc.Location = new System.Drawing.Point(478, 14);
            this.cbbLocDanhMuc.Name = "cbbLocDanhMuc";
            this.cbbLocDanhMuc.Size = new System.Drawing.Size(172, 24);
            this.cbbLocDanhMuc.TabIndex = 2;
            this.cbbLocDanhMuc.SelectedIndexChanged += new System.EventHandler(this.cbbLocDanhMuc_SelectedIndexChanged);
            // 
            // lblTimTU
            // 
            this.lblTimTU.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTimTU.AutoSize = true;
            this.lblTimTU.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTimTU.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblTimTU.Location = new System.Drawing.Point(668, 18);
            this.lblTimTU.Name = "lblTimTU";
            this.lblTimTU.Size = new System.Drawing.Size(66, 17);
            this.lblTimTU.TabIndex = 3;
            this.lblTimTU.Text = "Tìm món:";
            // 
            // txtTimThucUong
            // 
            this.txtTimThucUong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimThucUong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTimThucUong.Location = new System.Drawing.Point(740, 14);
            this.txtTimThucUong.Name = "txtTimThucUong";
            this.txtTimThucUong.Size = new System.Drawing.Size(212, 24);
            this.txtTimThucUong.TabIndex = 4;
            this.txtTimThucUong.TextChanged += new System.EventHandler(this.txtTimThucUong_TextChanged);
            // 
            // dtvdataGridViewThucUong
            // 
            this.dtvdataGridViewThucUong.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dtvdataGridViewThucUong.Location = new System.Drawing.Point(18, 52);
            this.dtvdataGridViewThucUong.Name = "dtvdataGridViewThucUong";
            this.dtvdataGridViewThucUong.Size = new System.Drawing.Size(934, 390);
            this.dtvdataGridViewThucUong.TabIndex = 5;
            this.dtvdataGridViewThucUong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtvdataGridViewThucUong_CellClick);
            // 
            // QuanlyThucUong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.ClientSize = new System.Drawing.Size(1020, 740);
            this.Controls.Add(this.panelTableCard);
            this.Controls.Add(this.panelInput);
            this.Controls.Add(this.panelHeader);
            this.Name = "QuanlyThucUong";
            this.Text = "Quản lý thức uống";
            this.Load += new System.EventHandler(this.QuanlyThucUong_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            this.panelTableCard.ResumeLayout(false);
            this.panelTableCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtvdataGridViewThucUong)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Button btnXuatMenuXslt;
        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.Label lblTenTU;
        private System.Windows.Forms.TextBox txt_ten;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.TextBox txt_gia;
        private System.Windows.Forms.Label lblDanhMuc;
        private System.Windows.Forms.ComboBox cbb_danhmuc;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Button btn_lammoi;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cbbTrangThai;
        private System.Windows.Forms.Button btnKhoaMoMon;
        private System.Windows.Forms.Panel panelTableCard;
        private System.Windows.Forms.Label lblDanhSach;
        private System.Windows.Forms.Label lblLocDM;
        private System.Windows.Forms.ComboBox cbbLocDanhMuc;
        private System.Windows.Forms.Label lblTimTU;
        private System.Windows.Forms.TextBox txtTimThucUong;
        private System.Windows.Forms.DataGridView dtvdataGridViewThucUong;
    }
}
