using System.Drawing;
using System.Windows.Forms;

namespace QuanLyShopCF_XML
{
    partial class SaoLuuDuLieu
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
            this.tabControlXml = new System.Windows.Forms.TabControl();
            this.tabBackup = new System.Windows.Forms.TabPage();
            this.panelBackupCard = new System.Windows.Forms.Panel();
            this.lblSqlConn = new System.Windows.Forms.Label();
            this.txtConnectionString = new System.Windows.Forms.TextBox();
            this.panelCardSqlToXml = new System.Windows.Forms.Panel();
            this.btnSqlToXml = new System.Windows.Forms.Button();
            this.lblSqlToXmlDesc = new System.Windows.Forms.Label();
            this.picSqlToXml = new System.Windows.Forms.PictureBox();
            this.panelCardXmlToSql = new System.Windows.Forms.Panel();
            this.btnXmlToSql = new System.Windows.Forms.Button();
            this.lblXmlToSqlDesc = new System.Windows.Forms.Label();
            this.picXmlToSql = new System.Windows.Forms.PictureBox();
            this.tabXsd = new System.Windows.Forms.TabPage();
            this.panelXsdCard = new System.Windows.Forms.Panel();
            this.lblXsdSummary = new System.Windows.Forms.Label();
            this.btnValidateAllXsd = new System.Windows.Forms.Button();
            this.dgvXsdResult = new System.Windows.Forms.DataGridView();
            this.tabXsltXPath = new System.Windows.Forms.TabPage();
            this.panelXsltCard = new System.Windows.Forms.Panel();
            this.btnExportHoaDonXslt = new System.Windows.Forms.Button();
            this.btnExportMenuXslt = new System.Windows.Forms.Button();
            this.lblXsltTitle = new System.Windows.Forms.Label();
            this.panelXPathCard = new System.Windows.Forms.Panel();
            this.lblXPathCount = new System.Windows.Forms.Label();
            this.dgvXPathResult = new System.Windows.Forms.DataGridView();
            this.btnRunXPath = new System.Windows.Forms.Button();
            this.txtXPath = new System.Windows.Forms.TextBox();
            this.cbbSampleXPath = new System.Windows.Forms.ComboBox();
            this.cbbXmlFile = new System.Windows.Forms.ComboBox();
            this.lblXPathTitle = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.tabControlXml.SuspendLayout();
            this.tabBackup.SuspendLayout();
            this.panelBackupCard.SuspendLayout();
            this.panelCardSqlToXml.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSqlToXml)).BeginInit();
            this.panelCardXmlToSql.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picXmlToSql)).BeginInit();
            this.tabXsd.SuspendLayout();
            this.panelXsdCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXsdResult)).BeginInit();
            this.tabXsltXPath.SuspendLayout();
            this.panelXsltCard.SuspendLayout();
            this.panelXPathCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXPathResult)).BeginInit();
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
            this.lblTitle.Size = new System.Drawing.Size(320, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Công cụ XML && Sao lưu SQL";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblSubTitle.Location = new System.Drawing.Point(26, 46);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(520, 17);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "Đồng bộ XML ↔ SQL Server · Kiểm tra hợp lệ XML Schema (XSD) · Xuất XSLT && Truy vấn XPath";
            // 
            // tabControlXml
            // 
            this.tabControlXml.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControlXml.Controls.Add(this.tabBackup);
            this.tabControlXml.Controls.Add(this.tabXsd);
            this.tabControlXml.Controls.Add(this.tabXsltXPath);
            this.tabControlXml.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tabControlXml.Location = new System.Drawing.Point(24, 94);
            this.tabControlXml.Name = "tabControlXml";
            this.tabControlXml.SelectedIndex = 0;
            this.tabControlXml.Size = new System.Drawing.Size(972, 626);
            this.tabControlXml.TabIndex = 1;
            // 
            // tabBackup
            // 
            this.tabBackup.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.tabBackup.Controls.Add(this.panelBackupCard);
            this.tabBackup.Location = new System.Drawing.Point(4, 28);
            this.tabBackup.Name = "tabBackup";
            this.tabBackup.Padding = new System.Windows.Forms.Padding(12);
            this.tabBackup.Size = new System.Drawing.Size(964, 594);
            this.tabBackup.TabIndex = 0;
            this.tabBackup.Text = "  Sao lưu XML ↔ SQL  ";
            // 
            // panelBackupCard
            // 
            this.panelBackupCard.BackColor = System.Drawing.Color.White;
            this.panelBackupCard.Controls.Add(this.panelCardSqlToXml);
            this.panelBackupCard.Controls.Add(this.panelCardXmlToSql);
            this.panelBackupCard.Controls.Add(this.txtConnectionString);
            this.panelBackupCard.Controls.Add(this.lblSqlConn);
            this.panelBackupCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBackupCard.Location = new System.Drawing.Point(12, 12);
            this.panelBackupCard.Name = "panelBackupCard";
            this.panelBackupCard.Size = new System.Drawing.Size(940, 570);
            this.panelBackupCard.TabIndex = 0;
            // 
            // lblSqlConn
            // 
            this.lblSqlConn.AutoSize = true;
            this.lblSqlConn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSqlConn.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblSqlConn.Location = new System.Drawing.Point(28, 24);
            this.lblSqlConn.Name = "lblSqlConn";
            this.lblSqlConn.Size = new System.Drawing.Size(220, 17);
            this.lblSqlConn.TabIndex = 0;
            this.lblSqlConn.Text = "Chuỗi kết nối SQL Server (App.config):";
            // 
            // txtConnectionString
            // 
            this.txtConnectionString.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtConnectionString.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtConnectionString.Location = new System.Drawing.Point(28, 48);
            this.txtConnectionString.Name = "txtConnectionString";
            this.txtConnectionString.Size = new System.Drawing.Size(884, 24);
            this.txtConnectionString.TabIndex = 1;
            // 
            // panelCardXmlToSql
            // 
            this.panelCardXmlToSql.BackColor = System.Drawing.Color.FromArgb(250, 247, 243);
            this.panelCardXmlToSql.Controls.Add(this.btnXmlToSql);
            this.panelCardXmlToSql.Controls.Add(this.lblXmlToSqlDesc);
            this.panelCardXmlToSql.Controls.Add(this.picXmlToSql);
            this.panelCardXmlToSql.Location = new System.Drawing.Point(74, 114);
            this.panelCardXmlToSql.Name = "panelCardXmlToSql";
            this.panelCardXmlToSql.Size = new System.Drawing.Size(360, 320);
            this.panelCardXmlToSql.TabIndex = 2;
            // 
            // picXmlToSql
            // 
            this.picXmlToSql.Location = new System.Drawing.Point(132, 34);
            this.picXmlToSql.Name = "picXmlToSql";
            this.picXmlToSql.Size = new System.Drawing.Size(96, 96);
            this.picXmlToSql.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picXmlToSql.TabIndex = 0;
            this.picXmlToSql.TabStop = false;
            // 
            // lblXmlToSqlDesc
            // 
            this.lblXmlToSqlDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblXmlToSqlDesc.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblXmlToSqlDesc.Location = new System.Drawing.Point(24, 148);
            this.lblXmlToSqlDesc.Name = "lblXmlToSqlDesc";
            this.lblXmlToSqlDesc.Size = new System.Drawing.Size(312, 74);
            this.lblXmlToSqlDesc.TabIndex = 1;
            this.lblXmlToSqlDesc.Text = "Đẩy toàn bộ dữ liệu từ 5 file XML (Users, DanhMucThucUong, ThucUong, HoaDon, ChiTietHoaDon) lên SQL Server QUANLICAFE.";
            this.lblXmlToSqlDesc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnXmlToSql
            // 
            this.btnXmlToSql.Location = new System.Drawing.Point(64, 244);
            this.btnXmlToSql.Name = "btnXmlToSql";
            this.btnXmlToSql.Size = new System.Drawing.Size(232, 42);
            this.btnXmlToSql.TabIndex = 2;
            this.btnXmlToSql.Text = "Sao lưu XML  ➜  SQL";
            this.btnXmlToSql.Click += new System.EventHandler(this.xml_to_sql_Click);
            // 
            // panelCardSqlToXml
            // 
            this.panelCardSqlToXml.BackColor = System.Drawing.Color.FromArgb(250, 247, 243);
            this.panelCardSqlToXml.Controls.Add(this.btnSqlToXml);
            this.panelCardSqlToXml.Controls.Add(this.lblSqlToXmlDesc);
            this.panelCardSqlToXml.Controls.Add(this.picSqlToXml);
            this.panelCardSqlToXml.Location = new System.Drawing.Point(506, 114);
            this.panelCardSqlToXml.Name = "panelCardSqlToXml";
            this.panelCardSqlToXml.Size = new System.Drawing.Size(360, 320);
            this.panelCardSqlToXml.TabIndex = 3;
            // 
            // picSqlToXml
            // 
            this.picSqlToXml.Location = new System.Drawing.Point(132, 34);
            this.picSqlToXml.Name = "picSqlToXml";
            this.picSqlToXml.Size = new System.Drawing.Size(96, 96);
            this.picSqlToXml.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSqlToXml.TabIndex = 0;
            this.picSqlToXml.TabStop = false;
            // 
            // lblSqlToXmlDesc
            // 
            this.lblSqlToXmlDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSqlToXmlDesc.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblSqlToXmlDesc.Location = new System.Drawing.Point(24, 148);
            this.lblSqlToXmlDesc.Name = "lblSqlToXmlDesc";
            this.lblSqlToXmlDesc.Size = new System.Drawing.Size(312, 74);
            this.lblSqlToXmlDesc.TabIndex = 1;
            this.lblSqlToXmlDesc.Text = "Khôi phục dữ liệu từ cơ sở dữ liệu SQL Server QUANLICAFE ngược về 5 tập tin XML cục bộ của ứng dụng.";
            this.lblSqlToXmlDesc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSqlToXml
            // 
            this.btnSqlToXml.Location = new System.Drawing.Point(64, 244);
            this.btnSqlToXml.Name = "btnSqlToXml";
            this.btnSqlToXml.Size = new System.Drawing.Size(232, 42);
            this.btnSqlToXml.TabIndex = 2;
            this.btnSqlToXml.Text = "Khôi phục SQL  ➜  XML";
            this.btnSqlToXml.Click += new System.EventHandler(this.sql_to_xml_Click);
            // 
            // tabXsd
            // 
            this.tabXsd.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.tabXsd.Controls.Add(this.panelXsdCard);
            this.tabXsd.Location = new System.Drawing.Point(4, 28);
            this.tabXsd.Name = "tabXsd";
            this.tabXsd.Padding = new System.Windows.Forms.Padding(12);
            this.tabXsd.Size = new System.Drawing.Size(964, 594);
            this.tabXsd.TabIndex = 1;
            this.tabXsd.Text = "  Kiểm tra XML Schema (XSD)  ";
            // 
            // panelXsdCard
            // 
            this.panelXsdCard.BackColor = System.Drawing.Color.White;
            this.panelXsdCard.Controls.Add(this.dgvXsdResult);
            this.panelXsdCard.Controls.Add(this.btnValidateAllXsd);
            this.panelXsdCard.Controls.Add(this.lblXsdSummary);
            this.panelXsdCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelXsdCard.Location = new System.Drawing.Point(12, 12);
            this.panelXsdCard.Name = "panelXsdCard";
            this.panelXsdCard.Size = new System.Drawing.Size(940, 570);
            this.panelXsdCard.TabIndex = 0;
            // 
            // lblXsdSummary
            // 
            this.lblXsdSummary.AutoSize = true;
            this.lblXsdSummary.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblXsdSummary.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblXsdSummary.Location = new System.Drawing.Point(20, 22);
            this.lblXsdSummary.Name = "lblXsdSummary";
            this.lblXsdSummary.Size = new System.Drawing.Size(390, 20);
            this.lblXsdSummary.TabIndex = 0;
            this.lblXsdSummary.Text = "Xác thực cấu trúc 5 tệp XML theo lược đồ chuẩn W3C XSD";
            // 
            // btnValidateAllXsd
            // 
            this.btnValidateAllXsd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnValidateAllXsd.Location = new System.Drawing.Point(712, 14);
            this.btnValidateAllXsd.Name = "btnValidateAllXsd";
            this.btnValidateAllXsd.Size = new System.Drawing.Size(208, 38);
            this.btnValidateAllXsd.TabIndex = 1;
            this.btnValidateAllXsd.Text = "✓  Kiểm tra toàn bộ XSD";
            this.btnValidateAllXsd.Click += new System.EventHandler(this.btnValidateAllXsd_Click);
            // 
            // dgvXsdResult
            // 
            this.dgvXsdResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvXsdResult.Location = new System.Drawing.Point(20, 68);
            this.dgvXsdResult.Name = "dgvXsdResult";
            this.dgvXsdResult.Size = new System.Drawing.Size(900, 480);
            this.dgvXsdResult.TabIndex = 2;
            // 
            // tabXsltXPath
            // 
            this.tabXsltXPath.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.tabXsltXPath.Controls.Add(this.panelXPathCard);
            this.tabXsltXPath.Controls.Add(this.panelXsltCard);
            this.tabXsltXPath.Location = new System.Drawing.Point(4, 28);
            this.tabXsltXPath.Name = "tabXsltXPath";
            this.tabXsltXPath.Padding = new System.Windows.Forms.Padding(12);
            this.tabXsltXPath.Size = new System.Drawing.Size(964, 594);
            this.tabXsltXPath.TabIndex = 2;
            this.tabXsltXPath.Text = "  Xuất XSLT & Truy vấn XPath  ";
            // 
            // panelXsltCard
            // 
            this.panelXsltCard.BackColor = System.Drawing.Color.White;
            this.panelXsltCard.Controls.Add(this.btnExportHoaDonXslt);
            this.panelXsltCard.Controls.Add(this.btnExportMenuXslt);
            this.panelXsltCard.Controls.Add(this.lblXsltTitle);
            this.panelXsltCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelXsltCard.Location = new System.Drawing.Point(12, 12);
            this.panelXsltCard.Name = "panelXsltCard";
            this.panelXsltCard.Size = new System.Drawing.Size(940, 88);
            this.panelXsltCard.TabIndex = 0;
            // 
            // lblXsltTitle
            // 
            this.lblXsltTitle.AutoSize = true;
            this.lblXsltTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblXsltTitle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblXsltTitle.Location = new System.Drawing.Point(20, 14);
            this.lblXsltTitle.Name = "lblXsltTitle";
            this.lblXsltTitle.Size = new System.Drawing.Size(340, 20);
            this.lblXsltTitle.TabIndex = 0;
            this.lblXsltTitle.Text = "Chuyển đổi XML → HTML bằng XSLT (XslCompiledTransform)";
            // 
            // btnExportMenuXslt
            // 
            this.btnExportMenuXslt.Location = new System.Drawing.Point(20, 42);
            this.btnExportMenuXslt.Name = "btnExportMenuXslt";
            this.btnExportMenuXslt.Size = new System.Drawing.Size(250, 34);
            this.btnExportMenuXslt.TabIndex = 1;
            this.btnExportMenuXslt.Text = "Xuất Thực Đơn HTML (ThucDon.xslt)";
            this.btnExportMenuXslt.Click += new System.EventHandler(this.btnExportMenuXslt_Click);
            // 
            // btnExportHoaDonXslt
            // 
            this.btnExportHoaDonXslt.Location = new System.Drawing.Point(286, 42);
            this.btnExportHoaDonXslt.Name = "btnExportHoaDonXslt";
            this.btnExportHoaDonXslt.Size = new System.Drawing.Size(280, 34);
            this.btnExportHoaDonXslt.TabIndex = 2;
            this.btnExportHoaDonXslt.Text = "Xuất Báo Cáo Hóa Đơn (BaoCaoHoaDon.xslt)";
            this.btnExportHoaDonXslt.Click += new System.EventHandler(this.btnExportHoaDonXslt_Click);
            // 
            // panelXPathCard
            // 
            this.panelXPathCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelXPathCard.BackColor = System.Drawing.Color.White;
            this.panelXPathCard.Controls.Add(this.lblXPathCount);
            this.panelXPathCard.Controls.Add(this.dgvXPathResult);
            this.panelXPathCard.Controls.Add(this.btnRunXPath);
            this.panelXPathCard.Controls.Add(this.txtXPath);
            this.panelXPathCard.Controls.Add(this.cbbSampleXPath);
            this.panelXPathCard.Controls.Add(this.cbbXmlFile);
            this.panelXPathCard.Controls.Add(this.lblXPathTitle);
            this.panelXPathCard.Location = new System.Drawing.Point(12, 114);
            this.panelXPathCard.Name = "panelXPathCard";
            this.panelXPathCard.Size = new System.Drawing.Size(940, 468);
            this.panelXPathCard.TabIndex = 1;
            // 
            // lblXPathTitle
            // 
            this.lblXPathTitle.AutoSize = true;
            this.lblXPathTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblXPathTitle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblXPathTitle.Location = new System.Drawing.Point(20, 14);
            this.lblXPathTitle.Name = "lblXPathTitle";
            this.lblXPathTitle.Size = new System.Drawing.Size(260, 20);
            this.lblXPathTitle.TabIndex = 0;
            this.lblXPathTitle.Text = "Truy vấn dữ liệu trực tiếp bằng XPath";
            // 
            // cbbXmlFile
            // 
            this.cbbXmlFile.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbXmlFile.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbbXmlFile.Location = new System.Drawing.Point(20, 44);
            this.cbbXmlFile.Name = "cbbXmlFile";
            this.cbbXmlFile.Size = new System.Drawing.Size(190, 24);
            this.cbbXmlFile.TabIndex = 1;
            // 
            // cbbSampleXPath
            // 
            this.cbbSampleXPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbSampleXPath.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSampleXPath.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbbSampleXPath.Location = new System.Drawing.Point(220, 44);
            this.cbbSampleXPath.Name = "cbbSampleXPath";
            this.cbbSampleXPath.Size = new System.Drawing.Size(700, 24);
            this.cbbSampleXPath.TabIndex = 2;
            this.cbbSampleXPath.SelectedIndexChanged += new System.EventHandler(this.cbbSampleXPath_SelectedIndexChanged);
            // 
            // txtXPath
            // 
            this.txtXPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtXPath.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtXPath.Location = new System.Drawing.Point(20, 78);
            this.txtXPath.Name = "txtXPath";
            this.txtXPath.Size = new System.Drawing.Size(748, 24);
            this.txtXPath.TabIndex = 3;
            // 
            // btnRunXPath
            // 
            this.btnRunXPath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRunXPath.Location = new System.Drawing.Point(778, 74);
            this.btnRunXPath.Name = "btnRunXPath";
            this.btnRunXPath.Size = new System.Drawing.Size(142, 32);
            this.btnRunXPath.TabIndex = 4;
            this.btnRunXPath.Text = "▶  Thực thi XPath";
            this.btnRunXPath.Click += new System.EventHandler(this.btnRunXPath_Click);
            // 
            // lblXPathCount
            // 
            this.lblXPathCount.AutoSize = true;
            this.lblXPathCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblXPathCount.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblXPathCount.Location = new System.Drawing.Point(20, 108);
            this.lblXPathCount.Name = "lblXPathCount";
            this.lblXPathCount.Size = new System.Drawing.Size(190, 15);
            this.lblXPathCount.TabIndex = 5;
            this.lblXPathCount.Text = "Chọn truy vấn mẫu hoặc nhập XPath";
            // 
            // dgvXPathResult
            // 
            this.dgvXPathResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvXPathResult.Location = new System.Drawing.Point(20, 130);
            this.dgvXPathResult.Name = "dgvXPathResult";
            this.dgvXPathResult.Size = new System.Drawing.Size(900, 322);
            this.dgvXPathResult.TabIndex = 6;
            // 
            // SaoLuuDuLieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.ClientSize = new System.Drawing.Size(1020, 740);
            this.Controls.Add(this.tabControlXml);
            this.Controls.Add(this.panelHeader);
            this.Name = "SaoLuuDuLieu";
            this.Text = "Công cụ XML & Sao lưu SQL";
            this.Load += new System.EventHandler(this.SaoLuuDuLieu_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.tabControlXml.ResumeLayout(false);
            this.tabBackup.ResumeLayout(false);
            this.panelBackupCard.ResumeLayout(false);
            this.panelBackupCard.PerformLayout();
            this.panelCardSqlToXml.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picSqlToXml)).EndInit();
            this.panelCardXmlToSql.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picXmlToSql)).EndInit();
            this.tabXsd.ResumeLayout(false);
            this.panelXsdCard.ResumeLayout(false);
            this.panelXsdCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXsdResult)).EndInit();
            this.tabXsltXPath.ResumeLayout(false);
            this.panelXsltCard.ResumeLayout(false);
            this.panelXsltCard.PerformLayout();
            this.panelXPathCard.ResumeLayout(false);
            this.panelXPathCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXPathResult)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.TabControl tabControlXml;
        private System.Windows.Forms.TabPage tabBackup;
        private System.Windows.Forms.Panel panelBackupCard;
        private System.Windows.Forms.Label lblSqlConn;
        private System.Windows.Forms.TextBox txtConnectionString;
        private System.Windows.Forms.Panel panelCardXmlToSql;
        private System.Windows.Forms.PictureBox picXmlToSql;
        private System.Windows.Forms.Label lblXmlToSqlDesc;
        private System.Windows.Forms.Button btnXmlToSql;
        private System.Windows.Forms.Panel panelCardSqlToXml;
        private System.Windows.Forms.PictureBox picSqlToXml;
        private System.Windows.Forms.Label lblSqlToXmlDesc;
        private System.Windows.Forms.Button btnSqlToXml;
        private System.Windows.Forms.TabPage tabXsd;
        private System.Windows.Forms.Panel panelXsdCard;
        private System.Windows.Forms.Label lblXsdSummary;
        private System.Windows.Forms.Button btnValidateAllXsd;
        private System.Windows.Forms.DataGridView dgvXsdResult;
        private System.Windows.Forms.TabPage tabXsltXPath;
        private System.Windows.Forms.Panel panelXsltCard;
        private System.Windows.Forms.Label lblXsltTitle;
        private System.Windows.Forms.Button btnExportMenuXslt;
        private System.Windows.Forms.Button btnExportHoaDonXslt;
        private System.Windows.Forms.Panel panelXPathCard;
        private System.Windows.Forms.Label lblXPathTitle;
        private System.Windows.Forms.ComboBox cbbXmlFile;
        private System.Windows.Forms.ComboBox cbbSampleXPath;
        private System.Windows.Forms.TextBox txtXPath;
        private System.Windows.Forms.Button btnRunXPath;
        private System.Windows.Forms.Label lblXPathCount;
        private System.Windows.Forms.DataGridView dgvXPathResult;
    }
}
