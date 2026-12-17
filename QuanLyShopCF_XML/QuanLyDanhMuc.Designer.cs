using System.Drawing;
using System.Windows.Forms;

namespace QuanLyShopCF_XML
{
    partial class QuanLyDanhMuc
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
            this.panelInput = new System.Windows.Forms.Panel();
            this.btn_lammoi = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btn_sua = new System.Windows.Forms.Button();
            this.btn_them = new System.Windows.Forms.Button();
            this.txt_mota = new System.Windows.Forms.TextBox();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.txt_ten = new System.Windows.Forms.TextBox();
            this.lblTenDM = new System.Windows.Forms.Label();
            this.panelTableCard = new System.Windows.Forms.Panel();
            this.txtTimDanhMuc = new System.Windows.Forms.TextBox();
            this.lblTimDM = new System.Windows.Forms.Label();
            this.lblDanhSach = new System.Windows.Forms.Label();
            this.dtvdataGridViewDanhMuc = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelInput.SuspendLayout();
            this.panelTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtvdataGridViewDanhMuc)).BeginInit();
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
            this.lblTitle.Size = new System.Drawing.Size(224, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Quản lý danh mục";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblSubTitle.Location = new System.Drawing.Point(26, 46);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(350, 17);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "Phân nhóm thực đơn thức uống lưu trữ trong DanhMucThucUong.xml";
            // 
            // panelInput
            // 
            this.panelInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelInput.BackColor = System.Drawing.Color.White;
            this.panelInput.Controls.Add(this.btn_lammoi);
            this.panelInput.Controls.Add(this.btn_xoa);
            this.panelInput.Controls.Add(this.btn_sua);
            this.panelInput.Controls.Add(this.btn_them);
            this.panelInput.Controls.Add(this.txt_mota);
            this.panelInput.Controls.Add(this.lblMoTa);
            this.panelInput.Controls.Add(this.txt_ten);
            this.panelInput.Controls.Add(this.lblTenDM);
            this.panelInput.Location = new System.Drawing.Point(24, 96);
            this.panelInput.Name = "panelInput";
            this.panelInput.Size = new System.Drawing.Size(972, 184);
            this.panelInput.TabIndex = 1;
            // 
            // lblTenDM
            // 
            this.lblTenDM.AutoSize = true;
            this.lblTenDM.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTenDM.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblTenDM.Location = new System.Drawing.Point(24, 24);
            this.lblTenDM.Name = "lblTenDM";
            this.lblTenDM.Size = new System.Drawing.Size(102, 17);
            this.lblTenDM.TabIndex = 0;
            this.lblTenDM.Text = "Tên danh mục:";
            // 
            // txt_ten
            // 
            this.txt_ten.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_ten.Location = new System.Drawing.Point(140, 20);
            this.txt_ten.Name = "txt_ten";
            this.txt_ten.Size = new System.Drawing.Size(340, 25);
            this.txt_ten.TabIndex = 1;
            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblMoTa.Location = new System.Drawing.Point(24, 62);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(48, 17);
            this.lblMoTa.TabIndex = 2;
            this.lblMoTa.Text = "Mô tả:";
            // 
            // txt_mota
            // 
            this.txt_mota.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_mota.Location = new System.Drawing.Point(140, 58);
            this.txt_mota.Multiline = true;
            this.txt_mota.Name = "txt_mota";
            this.txt_mota.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_mota.Size = new System.Drawing.Size(520, 62);
            this.txt_mota.TabIndex = 3;
            // 
            // btn_them
            // 
            this.btn_them.Location = new System.Drawing.Point(140, 134);
            this.btn_them.Name = "btn_them";
            this.btn_them.Size = new System.Drawing.Size(106, 34);
            this.btn_them.TabIndex = 4;
            this.btn_them.Text = "+ Thêm mới";
            this.btn_them.Click += new System.EventHandler(this.btn_them_Click);
            // 
            // btn_sua
            // 
            this.btn_sua.Location = new System.Drawing.Point(260, 134);
            this.btn_sua.Name = "btn_sua";
            this.btn_sua.Size = new System.Drawing.Size(100, 34);
            this.btn_sua.TabIndex = 5;
            this.btn_sua.Text = "Cập nhật";
            this.btn_sua.Click += new System.EventHandler(this.btn_sua_Click);
            // 
            // btn_xoa
            // 
            this.btn_xoa.Location = new System.Drawing.Point(374, 134);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(94, 34);
            this.btn_xoa.TabIndex = 6;
            this.btn_xoa.Text = "Xóa";
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // btn_lammoi
            // 
            this.btn_lammoi.Location = new System.Drawing.Point(482, 134);
            this.btn_lammoi.Name = "btn_lammoi";
            this.btn_lammoi.Size = new System.Drawing.Size(100, 34);
            this.btn_lammoi.TabIndex = 7;
            this.btn_lammoi.Text = "Làm mới";
            this.btn_lammoi.Click += new System.EventHandler(this.btn_lammoi_Click);
            // 
            // panelTableCard
            // 
            this.panelTableCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTableCard.BackColor = System.Drawing.Color.White;
            this.panelTableCard.Controls.Add(this.txtTimDanhMuc);
            this.panelTableCard.Controls.Add(this.lblTimDM);
            this.panelTableCard.Controls.Add(this.dtvdataGridViewDanhMuc);
            this.panelTableCard.Controls.Add(this.lblDanhSach);
            this.panelTableCard.Location = new System.Drawing.Point(24, 298);
            this.panelTableCard.Name = "panelTableCard";
            this.panelTableCard.Size = new System.Drawing.Size(972, 422);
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
            this.lblDanhSach.Text = "Danh sách danh mục";
            // 
            // lblTimDM
            // 
            this.lblTimDM.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTimDM.AutoSize = true;
            this.lblTimDM.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTimDM.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblTimDM.Location = new System.Drawing.Point(622, 18);
            this.lblTimDM.Name = "lblTimDM";
            this.lblTimDM.Size = new System.Drawing.Size(68, 17);
            this.lblTimDM.TabIndex = 1;
            this.lblTimDM.Text = "Tìm kiếm:";
            // 
            // txtTimDanhMuc
            // 
            this.txtTimDanhMuc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimDanhMuc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTimDanhMuc.Location = new System.Drawing.Point(696, 14);
            this.txtTimDanhMuc.Name = "txtTimDanhMuc";
            this.txtTimDanhMuc.Size = new System.Drawing.Size(256, 24);
            this.txtTimDanhMuc.TabIndex = 2;
            this.txtTimDanhMuc.TextChanged += new System.EventHandler(this.txtTimDanhMuc_TextChanged);
            // 
            // dtvdataGridViewDanhMuc
            // 
            this.dtvdataGridViewDanhMuc.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dtvdataGridViewDanhMuc.Location = new System.Drawing.Point(18, 50);
            this.dtvdataGridViewDanhMuc.Name = "dtvdataGridViewDanhMuc";
            this.dtvdataGridViewDanhMuc.Size = new System.Drawing.Size(934, 354);
            this.dtvdataGridViewDanhMuc.TabIndex = 3;
            this.dtvdataGridViewDanhMuc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtvdataGridViewDanhMuc_CellContentClick);
            this.dtvdataGridViewDanhMuc.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtvdataGridViewDanhMuc_CellContentClick);
            // 
            // QuanLyDanhMuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.ClientSize = new System.Drawing.Size(1020, 740);
            this.Controls.Add(this.panelTableCard);
            this.Controls.Add(this.panelInput);
            this.Controls.Add(this.panelHeader);
            this.Name = "QuanLyDanhMuc";
            this.Text = "Quản lý danh mục";
            this.Load += new System.EventHandler(this.QuanLyDanhMuc_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelInput.ResumeLayout(false);
            this.panelInput.PerformLayout();
            this.panelTableCard.ResumeLayout(false);
            this.panelTableCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtvdataGridViewDanhMuc)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Panel panelInput;
        private System.Windows.Forms.Label lblTenDM;
        private System.Windows.Forms.TextBox txt_ten;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txt_mota;
        private System.Windows.Forms.Button btn_them;
        private System.Windows.Forms.Button btn_sua;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Button btn_lammoi;
        private System.Windows.Forms.Panel panelTableCard;
        private System.Windows.Forms.Label lblDanhSach;
        private System.Windows.Forms.Label lblTimDM;
        private System.Windows.Forms.TextBox txtTimDanhMuc;
        private System.Windows.Forms.DataGridView dtvdataGridViewDanhMuc;
    }
}
