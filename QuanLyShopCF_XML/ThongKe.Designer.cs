using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyShopCF_XML
{
    partial class ThongKe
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
            ChartArea chartArea1 = new ChartArea();
            Legend legend1 = new Legend();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.cardKpiRev = new System.Windows.Forms.Panel();
            this.lblKpiRevVal = new System.Windows.Forms.Label();
            this.lblKpiRevTitle = new System.Windows.Forms.Label();
            this.cardKpiOrders = new System.Windows.Forms.Panel();
            this.lblKpiOrdersVal = new System.Windows.Forms.Label();
            this.lblKpiOrdersTitle = new System.Windows.Forms.Label();
            this.cardKpiBest = new System.Windows.Forms.Panel();
            this.lblKpiBestVal = new System.Windows.Forms.Label();
            this.lblKpiBestTitle = new System.Windows.Forms.Label();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.cbb_chonthang = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cbb_chonnam = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbb_kieuthongke = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_donhang = new System.Windows.Forms.Button();
            this.btn_douong = new System.Windows.Forms.Button();
            this.btn_doanhthu = new System.Windows.Forms.Button();
            this.panelChartCard = new System.Windows.Forms.Panel();
            this.chart_Nam = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelHeader.SuspendLayout();
            this.cardKpiRev.SuspendLayout();
            this.cardKpiOrders.SuspendLayout();
            this.cardKpiBest.SuspendLayout();
            this.panelFilter.SuspendLayout();
            this.panelChartCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Nam)).BeginInit();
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
            this.lblTitle.Size = new System.Drawing.Size(260, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Thống kê doanh thu";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblSubTitle.Location = new System.Drawing.Point(26, 46);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(390, 17);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "Phân tích doanh thu, thức uống bán chạy và số lượng đơn hàng theo năm / tháng";
            // 
            // cardKpiRev
            // 
            this.cardKpiRev.BackColor = System.Drawing.Color.White;
            this.cardKpiRev.Controls.Add(this.lblKpiRevVal);
            this.cardKpiRev.Controls.Add(this.lblKpiRevTitle);
            this.cardKpiRev.Location = new System.Drawing.Point(24, 94);
            this.cardKpiRev.Name = "cardKpiRev";
            this.cardKpiRev.Size = new System.Drawing.Size(312, 82);
            this.cardKpiRev.TabIndex = 1;
            // 
            // lblKpiRevTitle
            // 
            this.lblKpiRevTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiRevTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblKpiRevTitle.Location = new System.Drawing.Point(16, 12);
            this.lblKpiRevTitle.Name = "lblKpiRevTitle";
            this.lblKpiRevTitle.Size = new System.Drawing.Size(280, 18);
            this.lblKpiRevTitle.TabIndex = 0;
            this.lblKpiRevTitle.Text = "DOANH THU KỲ ĐANG XEM";
            // 
            // lblKpiRevVal
            // 
            this.lblKpiRevVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblKpiRevVal.ForeColor = System.Drawing.Color.FromArgb(46, 125, 91);
            this.lblKpiRevVal.Location = new System.Drawing.Point(16, 36);
            this.lblKpiRevVal.Name = "lblKpiRevVal";
            this.lblKpiRevVal.Size = new System.Drawing.Size(280, 32);
            this.lblKpiRevVal.TabIndex = 1;
            this.lblKpiRevVal.Text = "0 VNĐ";
            // 
            // cardKpiOrders
            // 
            this.cardKpiOrders.BackColor = System.Drawing.Color.White;
            this.cardKpiOrders.Controls.Add(this.lblKpiOrdersVal);
            this.cardKpiOrders.Controls.Add(this.lblKpiOrdersTitle);
            this.cardKpiOrders.Location = new System.Drawing.Point(354, 94);
            this.cardKpiOrders.Name = "cardKpiOrders";
            this.cardKpiOrders.Size = new System.Drawing.Size(312, 82);
            this.cardKpiOrders.TabIndex = 2;
            // 
            // lblKpiOrdersTitle
            // 
            this.lblKpiOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblKpiOrdersTitle.Location = new System.Drawing.Point(16, 12);
            this.lblKpiOrdersTitle.Name = "lblKpiOrdersTitle";
            this.lblKpiOrdersTitle.Size = new System.Drawing.Size(280, 18);
            this.lblKpiOrdersTitle.TabIndex = 0;
            this.lblKpiOrdersTitle.Text = "TỔNG ĐƠN HÀNG KỲ ĐANG XEM";
            // 
            // lblKpiOrdersVal
            // 
            this.lblKpiOrdersVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblKpiOrdersVal.ForeColor = System.Drawing.Color.FromArgb(200, 138, 75);
            this.lblKpiOrdersVal.Location = new System.Drawing.Point(16, 36);
            this.lblKpiOrdersVal.Name = "lblKpiOrdersVal";
            this.lblKpiOrdersVal.Size = new System.Drawing.Size(280, 32);
            this.lblKpiOrdersVal.TabIndex = 1;
            this.lblKpiOrdersVal.Text = "0 đơn";
            // 
            // cardKpiBest
            // 
            this.cardKpiBest.BackColor = System.Drawing.Color.White;
            this.cardKpiBest.Controls.Add(this.lblKpiBestVal);
            this.cardKpiBest.Controls.Add(this.lblKpiBestTitle);
            this.cardKpiBest.Location = new System.Drawing.Point(684, 94);
            this.cardKpiBest.Name = "cardKpiBest";
            this.cardKpiBest.Size = new System.Drawing.Size(312, 82);
            this.cardKpiBest.TabIndex = 3;
            // 
            // lblKpiBestTitle
            // 
            this.lblKpiBestTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiBestTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblKpiBestTitle.Location = new System.Drawing.Point(16, 12);
            this.lblKpiBestTitle.Name = "lblKpiBestTitle";
            this.lblKpiBestTitle.Size = new System.Drawing.Size(280, 18);
            this.lblKpiBestTitle.TabIndex = 0;
            this.lblKpiBestTitle.Text = "THỨC UỐNG BÁN CHẠY NHẤT";
            // 
            // lblKpiBestVal
            // 
            this.lblKpiBestVal.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiBestVal.ForeColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this.lblKpiBestVal.Location = new System.Drawing.Point(16, 38);
            this.lblKpiBestVal.Name = "lblKpiBestVal";
            this.lblKpiBestVal.Size = new System.Drawing.Size(280, 30);
            this.lblKpiBestVal.TabIndex = 1;
            this.lblKpiBestVal.Text = "-";
            // 
            // panelFilter
            // 
            this.panelFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.Controls.Add(this.cbb_chonthang);
            this.panelFilter.Controls.Add(this.label3);
            this.panelFilter.Controls.Add(this.cbb_chonnam);
            this.panelFilter.Controls.Add(this.label2);
            this.panelFilter.Controls.Add(this.cbb_kieuthongke);
            this.panelFilter.Controls.Add(this.label1);
            this.panelFilter.Controls.Add(this.btn_donhang);
            this.panelFilter.Controls.Add(this.btn_douong);
            this.panelFilter.Controls.Add(this.btn_doanhthu);
            this.panelFilter.Location = new System.Drawing.Point(24, 192);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(972, 74);
            this.panelFilter.TabIndex = 4;
            // 
            // btn_doanhthu
            // 
            this.btn_doanhthu.Location = new System.Drawing.Point(16, 18);
            this.btn_doanhthu.Name = "btn_doanhthu";
            this.btn_doanhthu.Size = new System.Drawing.Size(112, 36);
            this.btn_doanhthu.TabIndex = 0;
            this.btn_doanhthu.Text = "Doanh thu";
            this.btn_doanhthu.Click += new System.EventHandler(this.btn_doanhthu_Click);
            // 
            // btn_douong
            // 
            this.btn_douong.Location = new System.Drawing.Point(138, 18);
            this.btn_douong.Name = "btn_douong";
            this.btn_douong.Size = new System.Drawing.Size(112, 36);
            this.btn_douong.TabIndex = 1;
            this.btn_douong.Text = "Đồ uống";
            this.btn_douong.Click += new System.EventHandler(this.btn_douong_Click);
            // 
            // btn_donhang
            // 
            this.btn_donhang.Location = new System.Drawing.Point(260, 18);
            this.btn_donhang.Name = "btn_donhang";
            this.btn_donhang.Size = new System.Drawing.Size(112, 36);
            this.btn_donhang.TabIndex = 2;
            this.btn_donhang.Text = "Đơn hàng";
            this.btn_donhang.Click += new System.EventHandler(this.btn_donhang_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.label1.Location = new System.Drawing.Point(408, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Kiểu:";
            // 
            // cbb_kieuthongke
            // 
            this.cbb_kieuthongke.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_kieuthongke.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbb_kieuthongke.Location = new System.Drawing.Point(448, 24);
            this.cbb_kieuthongke.Name = "cbb_kieuthongke";
            this.cbb_kieuthongke.Size = new System.Drawing.Size(166, 24);
            this.cbb_kieuthongke.TabIndex = 4;
            this.cbb_kieuthongke.SelectedIndexChanged += new System.EventHandler(this.cbb_kieuthongke_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.label2.Location = new System.Drawing.Point(634, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 15);
            this.label2.TabIndex = 5;
            this.label2.Text = "Năm:";
            // 
            // cbb_chonnam
            // 
            this.cbb_chonnam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_chonnam.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbb_chonnam.Location = new System.Drawing.Point(676, 24);
            this.cbb_chonnam.Name = "cbb_chonnam";
            this.cbb_chonnam.Size = new System.Drawing.Size(96, 24);
            this.cbb_chonnam.TabIndex = 6;
            this.cbb_chonnam.SelectedIndexChanged += new System.EventHandler(this.cbb_chonnam_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.label3.Location = new System.Drawing.Point(790, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 15);
            this.label3.TabIndex = 7;
            this.label3.Text = "Tháng:";
            this.label3.Visible = false;
            // 
            // cbb_chonthang
            // 
            this.cbb_chonthang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_chonthang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbb_chonthang.Location = new System.Drawing.Point(842, 24);
            this.cbb_chonthang.Name = "cbb_chonthang";
            this.cbb_chonthang.Size = new System.Drawing.Size(96, 24);
            this.cbb_chonthang.TabIndex = 8;
            this.cbb_chonthang.Visible = false;
            this.cbb_chonthang.SelectedIndexChanged += new System.EventHandler(this.cbb_chonthang_SelectedIndexChanged);
            // 
            // panelChartCard
            // 
            this.panelChartCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelChartCard.BackColor = System.Drawing.Color.White;
            this.panelChartCard.Controls.Add(this.chart_Nam);
            this.panelChartCard.Location = new System.Drawing.Point(24, 282);
            this.panelChartCard.Name = "panelChartCard";
            this.panelChartCard.Size = new System.Drawing.Size(972, 438);
            this.panelChartCard.TabIndex = 5;
            // 
            // chart_Nam
            // 
            this.chart_Nam.BackColor = System.Drawing.Color.White;
            chartArea1.Name = "ChartArea1";
            this.chart_Nam.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart_Nam.Legends.Add(legend1);
            this.chart_Nam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chart_Nam.Location = new System.Drawing.Point(0, 0);
            this.chart_Nam.Name = "chart_Nam";
            this.chart_Nam.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.EarthTones;
            this.chart_Nam.Size = new System.Drawing.Size(972, 438);
            this.chart_Nam.TabIndex = 0;
            // 
            // ThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.ClientSize = new System.Drawing.Size(1020, 740);
            this.Controls.Add(this.panelChartCard);
            this.Controls.Add(this.panelFilter);
            this.Controls.Add(this.cardKpiBest);
            this.Controls.Add(this.cardKpiOrders);
            this.Controls.Add(this.cardKpiRev);
            this.Controls.Add(this.panelHeader);
            this.Name = "ThongKe";
            this.Text = "Thống kê";
            this.Load += new System.EventHandler(this.ThongKe_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.cardKpiRev.ResumeLayout(false);
            this.cardKpiOrders.ResumeLayout(false);
            this.cardKpiBest.ResumeLayout(false);
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.panelChartCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart_Nam)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Panel cardKpiRev;
        private System.Windows.Forms.Label lblKpiRevTitle;
        private System.Windows.Forms.Label lblKpiRevVal;
        private System.Windows.Forms.Panel cardKpiOrders;
        private System.Windows.Forms.Label lblKpiOrdersTitle;
        private System.Windows.Forms.Label lblKpiOrdersVal;
        private System.Windows.Forms.Panel cardKpiBest;
        private System.Windows.Forms.Label lblKpiBestTitle;
        private System.Windows.Forms.Label lblKpiBestVal;
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Button btn_doanhthu;
        private System.Windows.Forms.Button btn_douong;
        private System.Windows.Forms.Button btn_donhang;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbb_kieuthongke;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbb_chonnam;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbb_chonthang;
        private System.Windows.Forms.Panel panelChartCard;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_Nam;
    }
}
