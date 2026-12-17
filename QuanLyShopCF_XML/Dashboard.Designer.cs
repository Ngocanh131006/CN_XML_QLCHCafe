using System.Drawing;
using System.Windows.Forms;

namespace QuanLyShopCF_XML
{
    partial class Dashboard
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
            this.btnQuickXml = new System.Windows.Forms.Button();
            this.btnQuickMenuHtml = new System.Windows.Forms.Button();
            this.btnQuickBanHang = new System.Windows.Forms.Button();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblGreeting = new System.Windows.Forms.Label();
            this.cardRevenue = new System.Windows.Forms.Panel();
            this.barRevenue = new System.Windows.Forms.Panel();
            this.lblRevenueSub = new System.Windows.Forms.Label();
            this.lblRevenueVal = new System.Windows.Forms.Label();
            this.lblRevenueTitle = new System.Windows.Forms.Label();
            this.cardOrders = new System.Windows.Forms.Panel();
            this.barOrders = new System.Windows.Forms.Panel();
            this.lblOrdersSub = new System.Windows.Forms.Label();
            this.lblOrdersVal = new System.Windows.Forms.Label();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.cardMenu = new System.Windows.Forms.Panel();
            this.barMenu = new System.Windows.Forms.Panel();
            this.lblMenuSub = new System.Windows.Forms.Label();
            this.lblMenuVal = new System.Windows.Forms.Label();
            this.lblMenuTitle = new System.Windows.Forms.Label();
            this.cardStaff = new System.Windows.Forms.Panel();
            this.barStaff = new System.Windows.Forms.Panel();
            this.lblStaffSub = new System.Windows.Forms.Label();
            this.lblStaffVal = new System.Windows.Forms.Label();
            this.lblStaffTitle = new System.Windows.Forms.Label();
            this.panelTopDrinks = new System.Windows.Forms.Panel();
            this.dgvTopDrinks = new System.Windows.Forms.DataGridView();
            this.lblTopDrinks = new System.Windows.Forms.Label();
            this.panelRecentOrders = new System.Windows.Forms.Panel();
            this.dgvRecentOrders = new System.Windows.Forms.DataGridView();
            this.lblRecentOrders = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            this.cardOrders.SuspendLayout();
            this.cardMenu.SuspendLayout();
            this.cardStaff.SuspendLayout();
            this.panelTopDrinks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopDrinks)).BeginInit();
            this.panelRecentOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentOrders)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.btnQuickXml);
            this.panelHeader.Controls.Add(this.btnQuickMenuHtml);
            this.panelHeader.Controls.Add(this.btnQuickBanHang);
            this.panelHeader.Controls.Add(this.lblSubtitle);
            this.panelHeader.Controls.Add(this.lblGreeting);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1020, 86);
            this.panelHeader.TabIndex = 0;
            // 
            // lblGreeting
            // 
            this.lblGreeting.AutoSize = true;
            this.lblGreeting.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblGreeting.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblGreeting.Location = new System.Drawing.Point(24, 16);
            this.lblGreeting.Name = "lblGreeting";
            this.lblGreeting.Size = new System.Drawing.Size(260, 30);
            this.lblGreeting.TabIndex = 0;
            this.lblGreeting.Text = "Tổng quan cửa hàng";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblSubtitle.Location = new System.Drawing.Point(26, 50);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(340, 17);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Dữ liệu thời gian thực từ cơ sở dữ liệu XML";
            // 
            // btnQuickBanHang
            // 
            this.btnQuickBanHang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuickBanHang.Location = new System.Drawing.Point(568, 24);
            this.btnQuickBanHang.Name = "btnQuickBanHang";
            this.btnQuickBanHang.Size = new System.Drawing.Size(148, 38);
            this.btnQuickBanHang.TabIndex = 2;
            this.btnQuickBanHang.Text = "+ Bán hàng ngay";
            this.btnQuickBanHang.Click += new System.EventHandler(this.btnQuickBanHang_Click);
            // 
            // btnQuickMenuHtml
            // 
            this.btnQuickMenuHtml.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuickMenuHtml.Location = new System.Drawing.Point(726, 24);
            this.btnQuickMenuHtml.Name = "btnQuickMenuHtml";
            this.btnQuickMenuHtml.Size = new System.Drawing.Size(140, 38);
            this.btnQuickMenuHtml.TabIndex = 3;
            this.btnQuickMenuHtml.Text = "Pha chế riêng";
            this.btnQuickMenuHtml.Click += new System.EventHandler(this.btnQuickMenuHtml_Click);
            // 
            // btnQuickXml
            // 
            this.btnQuickXml.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuickXml.Location = new System.Drawing.Point(876, 24);
            this.btnQuickXml.Name = "btnQuickXml";
            this.btnQuickXml.Size = new System.Drawing.Size(120, 38);
            this.btnQuickXml.TabIndex = 4;
            this.btnQuickXml.Text = "Kiểm tra XSD";
            this.btnQuickXml.Click += new System.EventHandler(this.btnQuickXml_Click);
            // 
            // cardRevenue
            // 
            this.cardRevenue.BackColor = System.Drawing.Color.White;
            this.cardRevenue.Controls.Add(this.lblRevenueSub);
            this.cardRevenue.Controls.Add(this.lblRevenueVal);
            this.cardRevenue.Controls.Add(this.lblRevenueTitle);
            this.cardRevenue.Controls.Add(this.barRevenue);
            this.cardRevenue.Location = new System.Drawing.Point(24, 108);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.Size = new System.Drawing.Size(230, 118);
            this.cardRevenue.TabIndex = 1;
            // 
            // barRevenue
            // 
            this.barRevenue.BackColor = System.Drawing.Color.FromArgb(46, 125, 91);
            this.barRevenue.Dock = System.Windows.Forms.DockStyle.Top;
            this.barRevenue.Location = new System.Drawing.Point(0, 0);
            this.barRevenue.Name = "barRevenue";
            this.barRevenue.Size = new System.Drawing.Size(230, 5);
            this.barRevenue.TabIndex = 0;
            // 
            // lblRevenueTitle
            // 
            this.lblRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblRevenueTitle.Location = new System.Drawing.Point(16, 18);
            this.lblRevenueTitle.Name = "lblRevenueTitle";
            this.lblRevenueTitle.Size = new System.Drawing.Size(198, 18);
            this.lblRevenueTitle.TabIndex = 1;
            this.lblRevenueTitle.Text = "TỔNG DOANH THU";
            // 
            // lblRevenueVal
            // 
            this.lblRevenueVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblRevenueVal.ForeColor = System.Drawing.Color.FromArgb(46, 125, 91);
            this.lblRevenueVal.Location = new System.Drawing.Point(16, 44);
            this.lblRevenueVal.Name = "lblRevenueVal";
            this.lblRevenueVal.Size = new System.Drawing.Size(202, 34);
            this.lblRevenueVal.TabIndex = 2;
            this.lblRevenueVal.Text = "0 VNĐ";
            // 
            // lblRevenueSub
            // 
            this.lblRevenueSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRevenueSub.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblRevenueSub.Location = new System.Drawing.Point(16, 86);
            this.lblRevenueSub.Name = "lblRevenueSub";
            this.lblRevenueSub.Size = new System.Drawing.Size(198, 18);
            this.lblRevenueSub.TabIndex = 3;
            this.lblRevenueSub.Text = "Tính từ tất cả hóa đơn";
            // 
            // cardOrders
            // 
            this.cardOrders.BackColor = System.Drawing.Color.White;
            this.cardOrders.Controls.Add(this.lblOrdersSub);
            this.cardOrders.Controls.Add(this.lblOrdersVal);
            this.cardOrders.Controls.Add(this.lblOrdersTitle);
            this.cardOrders.Controls.Add(this.barOrders);
            this.cardOrders.Location = new System.Drawing.Point(272, 108);
            this.cardOrders.Name = "cardOrders";
            this.cardOrders.Size = new System.Drawing.Size(230, 118);
            this.cardOrders.TabIndex = 2;
            // 
            // barOrders
            // 
            this.barOrders.BackColor = System.Drawing.Color.FromArgb(200, 138, 75);
            this.barOrders.Dock = System.Windows.Forms.DockStyle.Top;
            this.barOrders.Location = new System.Drawing.Point(0, 0);
            this.barOrders.Name = "barOrders";
            this.barOrders.Size = new System.Drawing.Size(230, 5);
            this.barOrders.TabIndex = 0;
            // 
            // lblOrdersTitle
            // 
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblOrdersTitle.Location = new System.Drawing.Point(16, 18);
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            this.lblOrdersTitle.Size = new System.Drawing.Size(198, 18);
            this.lblOrdersTitle.TabIndex = 1;
            this.lblOrdersTitle.Text = "TỔNG HÓA ĐƠN";
            // 
            // lblOrdersVal
            // 
            this.lblOrdersVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblOrdersVal.ForeColor = System.Drawing.Color.FromArgb(175, 108, 42);
            this.lblOrdersVal.Location = new System.Drawing.Point(16, 42);
            this.lblOrdersVal.Name = "lblOrdersVal";
            this.lblOrdersVal.Size = new System.Drawing.Size(198, 36);
            this.lblOrdersVal.TabIndex = 2;
            this.lblOrdersVal.Text = "0";
            // 
            // lblOrdersSub
            // 
            this.lblOrdersSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblOrdersSub.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblOrdersSub.Location = new System.Drawing.Point(16, 86);
            this.lblOrdersSub.Name = "lblOrdersSub";
            this.lblOrdersSub.Size = new System.Drawing.Size(198, 18);
            this.lblOrdersSub.TabIndex = 3;
            this.lblOrdersSub.Text = "0 hoàn thành";
            // 
            // cardMenu
            // 
            this.cardMenu.BackColor = System.Drawing.Color.White;
            this.cardMenu.Controls.Add(this.lblMenuSub);
            this.cardMenu.Controls.Add(this.lblMenuVal);
            this.cardMenu.Controls.Add(this.lblMenuTitle);
            this.cardMenu.Controls.Add(this.barMenu);
            this.cardMenu.Location = new System.Drawing.Point(520, 108);
            this.cardMenu.Name = "cardMenu";
            this.cardMenu.Size = new System.Drawing.Size(230, 118);
            this.cardMenu.TabIndex = 3;
            // 
            // barMenu
            // 
            this.barMenu.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this.barMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.barMenu.Location = new System.Drawing.Point(0, 0);
            this.barMenu.Name = "barMenu";
            this.barMenu.Size = new System.Drawing.Size(230, 5);
            this.barMenu.TabIndex = 0;
            // 
            // lblMenuTitle
            // 
            this.lblMenuTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMenuTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblMenuTitle.Location = new System.Drawing.Point(16, 18);
            this.lblMenuTitle.Name = "lblMenuTitle";
            this.lblMenuTitle.Size = new System.Drawing.Size(198, 18);
            this.lblMenuTitle.TabIndex = 1;
            this.lblMenuTitle.Text = "THỨC UỐNG MENU";
            // 
            // lblMenuVal
            // 
            this.lblMenuVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblMenuVal.ForeColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this.lblMenuVal.Location = new System.Drawing.Point(16, 42);
            this.lblMenuVal.Name = "lblMenuVal";
            this.lblMenuVal.Size = new System.Drawing.Size(198, 36);
            this.lblMenuVal.TabIndex = 2;
            this.lblMenuVal.Text = "0";
            // 
            // lblMenuSub
            // 
            this.lblMenuSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblMenuSub.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblMenuSub.Location = new System.Drawing.Point(16, 86);
            this.lblMenuSub.Name = "lblMenuSub";
            this.lblMenuSub.Size = new System.Drawing.Size(198, 18);
            this.lblMenuSub.TabIndex = 3;
            this.lblMenuSub.Text = "0 danh mục đồ uống";
            // 
            // cardStaff
            // 
            this.cardStaff.BackColor = System.Drawing.Color.White;
            this.cardStaff.Controls.Add(this.lblStaffSub);
            this.cardStaff.Controls.Add(this.lblStaffVal);
            this.cardStaff.Controls.Add(this.lblStaffTitle);
            this.cardStaff.Controls.Add(this.barStaff);
            this.cardStaff.Location = new System.Drawing.Point(768, 108);
            this.cardStaff.Name = "cardStaff";
            this.cardStaff.Size = new System.Drawing.Size(228, 118);
            this.cardStaff.TabIndex = 4;
            // 
            // barStaff
            // 
            this.barStaff.BackColor = System.Drawing.Color.FromArgb(43, 108, 176);
            this.barStaff.Dock = System.Windows.Forms.DockStyle.Top;
            this.barStaff.Location = new System.Drawing.Point(0, 0);
            this.barStaff.Name = "barStaff";
            this.barStaff.Size = new System.Drawing.Size(228, 5);
            this.barStaff.TabIndex = 0;
            // 
            // lblStaffTitle
            // 
            this.lblStaffTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStaffTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblStaffTitle.Location = new System.Drawing.Point(16, 18);
            this.lblStaffTitle.Name = "lblStaffTitle";
            this.lblStaffTitle.Size = new System.Drawing.Size(196, 18);
            this.lblStaffTitle.TabIndex = 1;
            this.lblStaffTitle.Text = "NHÂN SỰ HỆ THỐNG";
            // 
            // lblStaffVal
            // 
            this.lblStaffVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStaffVal.ForeColor = System.Drawing.Color.FromArgb(43, 108, 176);
            this.lblStaffVal.Location = new System.Drawing.Point(16, 42);
            this.lblStaffVal.Name = "lblStaffVal";
            this.lblStaffVal.Size = new System.Drawing.Size(196, 36);
            this.lblStaffVal.TabIndex = 2;
            this.lblStaffVal.Text = "0";
            // 
            // lblStaffSub
            // 
            this.lblStaffSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStaffSub.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblStaffSub.Location = new System.Drawing.Point(16, 86);
            this.lblStaffSub.Name = "lblStaffSub";
            this.lblStaffSub.Size = new System.Drawing.Size(196, 18);
            this.lblStaffSub.TabIndex = 3;
            this.lblStaffSub.Text = "Quản trị & Nhân viên";
            // 
            // panelTopDrinks
            // 
            this.panelTopDrinks.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.panelTopDrinks.BackColor = System.Drawing.Color.White;
            this.panelTopDrinks.Controls.Add(this.dgvTopDrinks);
            this.panelTopDrinks.Controls.Add(this.lblTopDrinks);
            this.panelTopDrinks.Location = new System.Drawing.Point(24, 246);
            this.panelTopDrinks.Name = "panelTopDrinks";
            this.panelTopDrinks.Size = new System.Drawing.Size(478, 468);
            this.panelTopDrinks.TabIndex = 5;
            // 
            // lblTopDrinks
            // 
            this.lblTopDrinks.AutoSize = true;
            this.lblTopDrinks.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTopDrinks.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblTopDrinks.Location = new System.Drawing.Point(18, 16);
            this.lblTopDrinks.Name = "lblTopDrinks";
            this.lblTopDrinks.Size = new System.Drawing.Size(224, 21);
            this.lblTopDrinks.TabIndex = 0;
            this.lblTopDrinks.Text = "Top thức uống bán chạy nhất";
            // 
            // dgvTopDrinks
            // 
            this.dgvTopDrinks.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTopDrinks.Location = new System.Drawing.Point(16, 50);
            this.dgvTopDrinks.Name = "dgvTopDrinks";
            this.dgvTopDrinks.Size = new System.Drawing.Size(446, 400);
            this.dgvTopDrinks.TabIndex = 1;
            // 
            // panelRecentOrders
            // 
            this.panelRecentOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelRecentOrders.BackColor = System.Drawing.Color.White;
            this.panelRecentOrders.Controls.Add(this.dgvRecentOrders);
            this.panelRecentOrders.Controls.Add(this.lblRecentOrders);
            this.panelRecentOrders.Location = new System.Drawing.Point(520, 246);
            this.panelRecentOrders.Name = "panelRecentOrders";
            this.panelRecentOrders.Size = new System.Drawing.Size(476, 468);
            this.panelRecentOrders.TabIndex = 6;
            // 
            // lblRecentOrders
            // 
            this.lblRecentOrders.AutoSize = true;
            this.lblRecentOrders.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblRecentOrders.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblRecentOrders.Location = new System.Drawing.Point(18, 16);
            this.lblRecentOrders.Name = "lblRecentOrders";
            this.lblRecentOrders.Size = new System.Drawing.Size(148, 21);
            this.lblRecentOrders.TabIndex = 0;
            this.lblRecentOrders.Text = "Hóa đơn gần đây";
            // 
            // dgvRecentOrders
            // 
            this.dgvRecentOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRecentOrders.Location = new System.Drawing.Point(16, 50);
            this.dgvRecentOrders.Name = "dgvRecentOrders";
            this.dgvRecentOrders.Size = new System.Drawing.Size(444, 400);
            this.dgvRecentOrders.TabIndex = 1;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.ClientSize = new System.Drawing.Size(1020, 740);
            this.Controls.Add(this.panelRecentOrders);
            this.Controls.Add(this.panelTopDrinks);
            this.Controls.Add(this.cardStaff);
            this.Controls.Add(this.cardMenu);
            this.Controls.Add(this.cardOrders);
            this.Controls.Add(this.cardRevenue);
            this.Controls.Add(this.panelHeader);
            this.Name = "Dashboard";
            this.Text = "Tổng quan";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.cardRevenue.ResumeLayout(false);
            this.cardOrders.ResumeLayout(false);
            this.cardMenu.ResumeLayout(false);
            this.cardStaff.ResumeLayout(false);
            this.panelTopDrinks.ResumeLayout(false);
            this.panelTopDrinks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopDrinks)).EndInit();
            this.panelRecentOrders.ResumeLayout(false);
            this.panelRecentOrders.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentOrders)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblGreeting;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnQuickBanHang;
        private System.Windows.Forms.Button btnQuickMenuHtml;
        private System.Windows.Forms.Button btnQuickXml;
        private System.Windows.Forms.Panel cardRevenue;
        private System.Windows.Forms.Panel barRevenue;
        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Label lblRevenueVal;
        private System.Windows.Forms.Label lblRevenueSub;
        private System.Windows.Forms.Panel cardOrders;
        private System.Windows.Forms.Panel barOrders;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.Label lblOrdersVal;
        private System.Windows.Forms.Label lblOrdersSub;
        private System.Windows.Forms.Panel cardMenu;
        private System.Windows.Forms.Panel barMenu;
        private System.Windows.Forms.Label lblMenuTitle;
        private System.Windows.Forms.Label lblMenuVal;
        private System.Windows.Forms.Label lblMenuSub;
        private System.Windows.Forms.Panel cardStaff;
        private System.Windows.Forms.Panel barStaff;
        private System.Windows.Forms.Label lblStaffTitle;
        private System.Windows.Forms.Label lblStaffVal;
        private System.Windows.Forms.Label lblStaffSub;
        private System.Windows.Forms.Panel panelTopDrinks;
        private System.Windows.Forms.Label lblTopDrinks;
        private System.Windows.Forms.DataGridView dgvTopDrinks;
        private System.Windows.Forms.Panel panelRecentOrders;
        private System.Windows.Forms.Label lblRecentOrders;
        private System.Windows.Forms.DataGridView dgvRecentOrders;
    }
}
