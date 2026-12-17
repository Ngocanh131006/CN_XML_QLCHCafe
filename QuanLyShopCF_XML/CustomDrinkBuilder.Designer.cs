using System.Drawing;
using System.Windows.Forms;

namespace QuanLyShopCF_XML
{
    partial class CustomDrinkBuilder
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
            this.btnViewXml = new System.Windows.Forms.Button();
            this.btnResetDna = new System.Windows.Forms.Button();
            this.lblDnaBadge = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelBuilderCard = new System.Windows.Forms.Panel();
            this.txtKhachHang = new System.Windows.Forms.TextBox();
            this.lblKhach = new System.Windows.Forms.Label();
            this.txtTenCongThuc = new System.Windows.Forms.TextBox();
            this.lblTenCT = new System.Windows.Forms.Label();
            this.lblSaveSection = new System.Windows.Forms.Label();
            this.clbToppings = new System.Windows.Forms.CheckedListBox();
            this.lblToppings = new System.Windows.Forms.Label();
            this.cbbDa = new System.Windows.Forms.ComboBox();
            this.lblDa = new System.Windows.Forms.Label();
            this.cbbDuong = new System.Windows.Forms.ComboBox();
            this.lblDuong = new System.Windows.Forms.Label();
            this.cbbSize = new System.Windows.Forms.ComboBox();
            this.lblSize = new System.Windows.Forms.Label();
            this.cbbBase = new System.Windows.Forms.ComboBox();
            this.lblBase = new System.Windows.Forms.Label();
            this.lblBuilderTitle = new System.Windows.Forms.Label();
            this.panelPreviewCard = new System.Windows.Forms.Panel();
            this.btnExportTicket = new System.Windows.Forms.Button();
            this.btnSaveSecret = new System.Windows.Forms.Button();
            this.btnPushToPos = new System.Windows.Forms.Button();
            this.lblSummaryText = new System.Windows.Forms.Label();
            this.lblWarning = new System.Windows.Forms.Label();
            this.panelCaffTrack = new System.Windows.Forms.Panel();
            this.panelCaffFill = new System.Windows.Forms.Panel();
            this.lblCaffVal = new System.Windows.Forms.Label();
            this.panelCaloTrack = new System.Windows.Forms.Panel();
            this.panelCaloFill = new System.Windows.Forms.Panel();
            this.lblCaloVal = new System.Windows.Forms.Label();
            this.lblLivePrice = new System.Windows.Forms.Label();
            this.picCupPreview = new System.Windows.Forms.PictureBox();
            this.lblPreviewTitle = new System.Windows.Forms.Label();
            this.panelSecretCard = new System.Windows.Forms.Panel();
            this.btnDeleteSecret = new System.Windows.Forms.Button();
            this.btnLoadSecret = new System.Windows.Forms.Button();
            this.dgvSecretMenu = new System.Windows.Forms.DataGridView();
            this.lblSecretHint = new System.Windows.Forms.Label();
            this.txtSearchSecret = new System.Windows.Forms.TextBox();
            this.lblSearchSecret = new System.Windows.Forms.Label();
            this.lblSecretTitle = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelBuilderCard.SuspendLayout();
            this.panelPreviewCard.SuspendLayout();
            this.panelCaffTrack.SuspendLayout();
            this.panelCaloTrack.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCupPreview)).BeginInit();
            this.panelSecretCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSecretMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.btnResetDna);
            this.panelHeader.Controls.Add(this.btnViewXml);
            this.panelHeader.Controls.Add(this.lblDnaBadge);
            this.panelHeader.Controls.Add(this.lblSubTitle);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1020, 74);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(268, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Pha Chế Theo Yêu Cầu";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblSubTitle.Location = new System.Drawing.Point(22, 44);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(486, 17);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "Chọn vị, đường, đá && topping theo ý khách · Tự tính giá và lưu công thức khách quen";
            // 
            // lblDnaBadge
            // 
            this.lblDnaBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDnaBadge.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.lblDnaBadge.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDnaBadge.ForeColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this.lblDnaBadge.Location = new System.Drawing.Point(640, 19);
            this.lblDnaBadge.Name = "lblDnaBadge";
            this.lblDnaBadge.Size = new System.Drawing.Size(108, 36);
            this.lblDnaBadge.TabIndex = 2;
            this.lblDnaBadge.Text = "Mã: DNA004";
            this.lblDnaBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnViewXml
            // 
            this.btnViewXml.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewXml.Location = new System.Drawing.Point(758, 19);
            this.btnViewXml.Name = "btnViewXml";
            this.btnViewXml.Size = new System.Drawing.Size(118, 36);
            this.btnViewXml.TabIndex = 3;
            this.btnViewXml.Text = "Xem mã XML";
            this.btnViewXml.Click += new System.EventHandler(this.btnViewXml_Click);
            // 
            // btnResetDna
            // 
            this.btnResetDna.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResetDna.Location = new System.Drawing.Point(886, 19);
            this.btnResetDna.Name = "btnResetDna";
            this.btnResetDna.Size = new System.Drawing.Size(116, 36);
            this.btnResetDna.TabIndex = 4;
            this.btnResetDna.Text = "↺  Tạo ly mới";
            this.btnResetDna.Click += new System.EventHandler(this.btnResetDna_Click);
            // 
            // panelBuilderCard (Left Column - Chọn nguyên liệu)
            // 
            this.panelBuilderCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.panelBuilderCard.BackColor = System.Drawing.Color.White;
            this.panelBuilderCard.Controls.Add(this.txtKhachHang);
            this.panelBuilderCard.Controls.Add(this.lblKhach);
            this.panelBuilderCard.Controls.Add(this.txtTenCongThuc);
            this.panelBuilderCard.Controls.Add(this.lblTenCT);
            this.panelBuilderCard.Controls.Add(this.lblSaveSection);
            this.panelBuilderCard.Controls.Add(this.clbToppings);
            this.panelBuilderCard.Controls.Add(this.lblToppings);
            this.panelBuilderCard.Controls.Add(this.cbbDa);
            this.panelBuilderCard.Controls.Add(this.lblDa);
            this.panelBuilderCard.Controls.Add(this.cbbDuong);
            this.panelBuilderCard.Controls.Add(this.lblDuong);
            this.panelBuilderCard.Controls.Add(this.cbbSize);
            this.panelBuilderCard.Controls.Add(this.lblSize);
            this.panelBuilderCard.Controls.Add(this.cbbBase);
            this.panelBuilderCard.Controls.Add(this.lblBase);
            this.panelBuilderCard.Controls.Add(this.lblBuilderTitle);
            this.panelBuilderCard.Location = new System.Drawing.Point(16, 88);
            this.panelBuilderCard.Name = "panelBuilderCard";
            this.panelBuilderCard.Size = new System.Drawing.Size(348, 636);
            this.panelBuilderCard.TabIndex = 1;
            // 
            // lblBuilderTitle
            // 
            this.lblBuilderTitle.AutoSize = true;
            this.lblBuilderTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBuilderTitle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblBuilderTitle.Location = new System.Drawing.Point(16, 14);
            this.lblBuilderTitle.Name = "lblBuilderTitle";
            this.lblBuilderTitle.Size = new System.Drawing.Size(210, 20);
            this.lblBuilderTitle.TabIndex = 0;
            this.lblBuilderTitle.Text = "1. Chọn đồ uống && Topping";
            // 
            // lblBase
            // 
            this.lblBase.AutoSize = true;
            this.lblBase.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBase.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblBase.Location = new System.Drawing.Point(16, 48);
            this.lblBase.Name = "lblBase";
            this.lblBase.Size = new System.Drawing.Size(102, 17);
            this.lblBase.TabIndex = 1;
            this.lblBase.Text = "Chọn món gốc";
            // 
            // cbbBase
            // 
            this.cbbBase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbBase.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbbBase.Location = new System.Drawing.Point(16, 70);
            this.cbbBase.Name = "cbbBase";
            this.cbbBase.Size = new System.Drawing.Size(316, 25);
            this.cbbBase.TabIndex = 2;
            this.cbbBase.SelectedIndexChanged += new System.EventHandler(this.RecipeOption_Changed);
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSize.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblSize.Location = new System.Drawing.Point(16, 110);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(56, 17);
            this.lblSize.TabIndex = 3;
            this.lblSize.Text = "Kích cỡ";
            // 
            // cbbSize
            // 
            this.cbbSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSize.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbbSize.Location = new System.Drawing.Point(16, 132);
            this.cbbSize.Name = "cbbSize";
            this.cbbSize.Size = new System.Drawing.Size(84, 25);
            this.cbbSize.TabIndex = 4;
            this.cbbSize.SelectedIndexChanged += new System.EventHandler(this.RecipeOption_Changed);
            // 
            // lblDuong
            // 
            this.lblDuong.AutoSize = true;
            this.lblDuong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDuong.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblDuong.Location = new System.Drawing.Point(112, 110);
            this.lblDuong.Name = "lblDuong";
            this.lblDuong.Size = new System.Drawing.Size(78, 17);
            this.lblDuong.TabIndex = 5;
            this.lblDuong.Text = "Mức đường";
            // 
            // cbbDuong
            // 
            this.cbbDuong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDuong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbbDuong.Location = new System.Drawing.Point(112, 132);
            this.cbbDuong.Name = "cbbDuong";
            this.cbbDuong.Size = new System.Drawing.Size(96, 25);
            this.cbbDuong.TabIndex = 6;
            this.cbbDuong.SelectedIndexChanged += new System.EventHandler(this.RecipeOption_Changed);
            // 
            // lblDa
            // 
            this.lblDa.AutoSize = true;
            this.lblDa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDa.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblDa.Location = new System.Drawing.Point(220, 110);
            this.lblDa.Name = "lblDa";
            this.lblDa.Size = new System.Drawing.Size(56, 17);
            this.lblDa.TabIndex = 7;
            this.lblDa.Text = "Mức đá";
            // 
            // cbbDa
            // 
            this.cbbDa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbbDa.Location = new System.Drawing.Point(220, 132);
            this.cbbDa.Name = "cbbDa";
            this.cbbDa.Size = new System.Drawing.Size(112, 25);
            this.cbbDa.TabIndex = 8;
            this.cbbDa.SelectedIndexChanged += new System.EventHandler(this.RecipeOption_Changed);
            // 
            // lblToppings
            // 
            this.lblToppings.AutoSize = true;
            this.lblToppings.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblToppings.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblToppings.Location = new System.Drawing.Point(16, 174);
            this.lblToppings.Name = "lblToppings";
            this.lblToppings.Size = new System.Drawing.Size(218, 17);
            this.lblToppings.TabIndex = 9;
            this.lblToppings.Text = "Thêm Topping (tích chọn bên dưới)";
            // 
            // clbToppings
            // 
            this.clbToppings.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.clbToppings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.clbToppings.CheckOnClick = true;
            this.clbToppings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.clbToppings.FormattingEnabled = true;
            this.clbToppings.Location = new System.Drawing.Point(16, 198);
            this.clbToppings.Name = "clbToppings";
            this.clbToppings.Size = new System.Drawing.Size(316, 260);
            this.clbToppings.TabIndex = 10;
            this.clbToppings.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbToppings_ItemCheck);
            // 
            // lblSaveSection
            // 
            this.lblSaveSection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSaveSection.AutoSize = true;
            this.lblSaveSection.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSaveSection.ForeColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this.lblSaveSection.Location = new System.Drawing.Point(16, 474);
            this.lblSaveSection.Name = "lblSaveSection";
            this.lblSaveSection.Size = new System.Drawing.Size(226, 17);
            this.lblSaveSection.TabIndex = 11;
            this.lblSaveSection.Text = "Thông tin ghi nhớ cho khách quen";
            // 
            // lblTenCT
            // 
            this.lblTenCT.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTenCT.AutoSize = true;
            this.lblTenCT.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTenCT.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblTenCT.Location = new System.Drawing.Point(16, 500);
            this.lblTenCT.Name = "lblTenCT";
            this.lblTenCT.Size = new System.Drawing.Size(64, 15);
            this.lblTenCT.TabIndex = 12;
            this.lblTenCT.Text = "Tên món";
            // 
            // txtTenCongThuc
            // 
            this.txtTenCongThuc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTenCongThuc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTenCongThuc.Location = new System.Drawing.Point(16, 520);
            this.txtTenCongThuc.Name = "txtTenCongThuc";
            this.txtTenCongThuc.Size = new System.Drawing.Size(316, 25);
            this.txtTenCongThuc.TabIndex = 13;
            this.txtTenCongThuc.TextChanged += new System.EventHandler(this.RecipeOption_Changed);
            // 
            // lblKhach
            // 
            this.lblKhach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblKhach.AutoSize = true;
            this.lblKhach.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKhach.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblKhach.Location = new System.Drawing.Point(16, 558);
            this.lblKhach.Name = "lblKhach";
            this.lblKhach.Size = new System.Drawing.Size(102, 15);
            this.lblKhach.TabIndex = 14;
            this.lblKhach.Text = "Tên khách hàng";
            // 
            // txtKhachHang
            // 
            this.txtKhachHang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtKhachHang.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKhachHang.Location = new System.Drawing.Point(16, 578);
            this.txtKhachHang.Name = "txtKhachHang";
            this.txtKhachHang.Size = new System.Drawing.Size(316, 25);
            this.txtKhachHang.TabIndex = 15;
            this.txtKhachHang.TextChanged += new System.EventHandler(this.RecipeOption_Changed);
            // 
            // panelPreviewCard (Center Column - Xem trước & Thao tác)
            // 
            this.panelPreviewCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.panelPreviewCard.BackColor = System.Drawing.Color.White;
            this.panelPreviewCard.Controls.Add(this.btnExportTicket);
            this.panelPreviewCard.Controls.Add(this.btnSaveSecret);
            this.panelPreviewCard.Controls.Add(this.btnPushToPos);
            this.panelPreviewCard.Controls.Add(this.lblSummaryText);
            this.panelPreviewCard.Controls.Add(this.lblWarning);
            this.panelPreviewCard.Controls.Add(this.panelCaffTrack);
            this.panelPreviewCard.Controls.Add(this.lblCaffVal);
            this.panelPreviewCard.Controls.Add(this.panelCaloTrack);
            this.panelPreviewCard.Controls.Add(this.lblCaloVal);
            this.panelPreviewCard.Controls.Add(this.lblLivePrice);
            this.panelPreviewCard.Controls.Add(this.picCupPreview);
            this.panelPreviewCard.Controls.Add(this.lblPreviewTitle);
            this.panelPreviewCard.Location = new System.Drawing.Point(378, 88);
            this.panelPreviewCard.Name = "panelPreviewCard";
            this.panelPreviewCard.Size = new System.Drawing.Size(316, 636);
            this.panelPreviewCard.TabIndex = 2;
            // 
            // lblPreviewTitle
            // 
            this.lblPreviewTitle.AutoSize = true;
            this.lblPreviewTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPreviewTitle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblPreviewTitle.Location = new System.Drawing.Point(16, 14);
            this.lblPreviewTitle.Name = "lblPreviewTitle";
            this.lblPreviewTitle.Size = new System.Drawing.Size(176, 20);
            this.lblPreviewTitle.TabIndex = 0;
            this.lblPreviewTitle.Text = "2. Xem trước ly nước";
            // 
            // picCupPreview
            // 
            this.picCupPreview.Location = new System.Drawing.Point(16, 42);
            this.picCupPreview.Name = "picCupPreview";
            this.picCupPreview.Size = new System.Drawing.Size(284, 178);
            this.picCupPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCupPreview.TabIndex = 1;
            this.picCupPreview.TabStop = false;
            // 
            // lblLivePrice
            // 
            this.lblLivePrice.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblLivePrice.ForeColor = System.Drawing.Color.FromArgb(46, 125, 91);
            this.lblLivePrice.Location = new System.Drawing.Point(16, 224);
            this.lblLivePrice.Name = "lblLivePrice";
            this.lblLivePrice.Size = new System.Drawing.Size(284, 32);
            this.lblLivePrice.TabIndex = 2;
            this.lblLivePrice.Text = "0 VNĐ";
            this.lblLivePrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSummaryText
            // 
            this.lblSummaryText.BackColor = System.Drawing.Color.FromArgb(250, 247, 243);
            this.lblSummaryText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSummaryText.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblSummaryText.Location = new System.Drawing.Point(16, 264);
            this.lblSummaryText.Name = "lblSummaryText";
            this.lblSummaryText.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.lblSummaryText.Size = new System.Drawing.Size(284, 72);
            this.lblSummaryText.TabIndex = 3;
            this.lblSummaryText.Text = "Món gốc: Espresso\nCỡ M · Đường 50% · Vừa đá\nTopping: Không thêm";
            // 
            // lblCaloVal
            // 
            this.lblCaloVal.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblCaloVal.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblCaloVal.Location = new System.Drawing.Point(16, 348);
            this.lblCaloVal.Name = "lblCaloVal";
            this.lblCaloVal.Size = new System.Drawing.Size(284, 18);
            this.lblCaloVal.TabIndex = 4;
            this.lblCaloVal.Text = "Năng lượng (Calo): 0 kcal";
            // 
            // panelCaloTrack
            // 
            this.panelCaloTrack.BackColor = System.Drawing.Color.FromArgb(236, 229, 221);
            this.panelCaloTrack.Controls.Add(this.panelCaloFill);
            this.panelCaloTrack.Location = new System.Drawing.Point(16, 369);
            this.panelCaloTrack.Name = "panelCaloTrack";
            this.panelCaloTrack.Size = new System.Drawing.Size(284, 10);
            this.panelCaloTrack.TabIndex = 5;
            // 
            // panelCaloFill
            // 
            this.panelCaloFill.BackColor = System.Drawing.Color.FromArgb(46, 125, 91);
            this.panelCaloFill.Location = new System.Drawing.Point(0, 0);
            this.panelCaloFill.Name = "panelCaloFill";
            this.panelCaloFill.Size = new System.Drawing.Size(80, 10);
            this.panelCaloFill.TabIndex = 0;
            // 
            // lblCaffVal
            // 
            this.lblCaffVal.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblCaffVal.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblCaffVal.Location = new System.Drawing.Point(16, 386);
            this.lblCaffVal.Name = "lblCaffVal";
            this.lblCaffVal.Size = new System.Drawing.Size(284, 18);
            this.lblCaffVal.TabIndex = 6;
            this.lblCaffVal.Text = "Lượng Caffeine: 0 mg";
            // 
            // panelCaffTrack
            // 
            this.panelCaffTrack.BackColor = System.Drawing.Color.FromArgb(236, 229, 221);
            this.panelCaffTrack.Controls.Add(this.panelCaffFill);
            this.panelCaffTrack.Location = new System.Drawing.Point(16, 407);
            this.panelCaffTrack.Name = "panelCaffTrack";
            this.panelCaffTrack.Size = new System.Drawing.Size(284, 10);
            this.panelCaffTrack.TabIndex = 7;
            // 
            // panelCaffFill
            // 
            this.panelCaffFill.BackColor = System.Drawing.Color.FromArgb(200, 138, 75);
            this.panelCaffFill.Location = new System.Drawing.Point(0, 0);
            this.panelCaffFill.Name = "panelCaffFill";
            this.panelCaffFill.Size = new System.Drawing.Size(80, 10);
            this.panelCaffFill.TabIndex = 0;
            // 
            // lblWarning
            // 
            this.lblWarning.BackColor = System.Drawing.Color.FromArgb(230, 244, 238);
            this.lblWarning.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblWarning.ForeColor = System.Drawing.Color.FromArgb(30, 96, 68);
            this.lblWarning.Location = new System.Drawing.Point(16, 426);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblWarning.Size = new System.Drawing.Size(284, 42);
            this.lblWarning.TabIndex = 8;
            this.lblWarning.Text = "Cân bằng lành mạnh";
            this.lblWarning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnPushToPos
            // 
            this.btnPushToPos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPushToPos.Location = new System.Drawing.Point(16, 484);
            this.btnPushToPos.Name = "btnPushToPos";
            this.btnPushToPos.Size = new System.Drawing.Size(284, 42);
            this.btnPushToPos.TabIndex = 9;
            this.btnPushToPos.Text = "+  Thêm vào đơn hàng";
            this.btnPushToPos.Click += new System.EventHandler(this.btnPushToPos_Click);
            // 
            // btnSaveSecret
            // 
            this.btnSaveSecret.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveSecret.Location = new System.Drawing.Point(16, 534);
            this.btnSaveSecret.Name = "btnSaveSecret";
            this.btnSaveSecret.Size = new System.Drawing.Size(284, 38);
            this.btnSaveSecret.TabIndex = 10;
            this.btnSaveSecret.Text = "Lưu công thức khách quen";
            this.btnSaveSecret.Click += new System.EventHandler(this.btnSaveSecret_Click);
            // 
            // btnExportTicket
            // 
            this.btnExportTicket.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnExportTicket.Location = new System.Drawing.Point(16, 580);
            this.btnExportTicket.Name = "btnExportTicket";
            this.btnExportTicket.Size = new System.Drawing.Size(284, 38);
            this.btnExportTicket.TabIndex = 11;
            this.btnExportTicket.Text = "In phiếu pha chế cho quầy";
            this.btnExportTicket.Click += new System.EventHandler(this.btnExportTicket_Click);
            // 
            // panelSecretCard (Right Column - Danh sách công thức đã lưu)
            // 
            this.panelSecretCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.panelSecretCard.BackColor = System.Drawing.Color.White;
            this.panelSecretCard.Controls.Add(this.btnDeleteSecret);
            this.panelSecretCard.Controls.Add(this.btnLoadSecret);
            this.panelSecretCard.Controls.Add(this.dgvSecretMenu);
            this.panelSecretCard.Controls.Add(this.lblSecretHint);
            this.panelSecretCard.Controls.Add(this.txtSearchSecret);
            this.panelSecretCard.Controls.Add(this.lblSearchSecret);
            this.panelSecretCard.Controls.Add(this.lblSecretTitle);
            this.panelSecretCard.Location = new System.Drawing.Point(708, 88);
            this.panelSecretCard.Name = "panelSecretCard";
            this.panelSecretCard.Size = new System.Drawing.Size(296, 636);
            this.panelSecretCard.TabIndex = 3;
            // 
            // lblSecretTitle
            // 
            this.lblSecretTitle.AutoSize = true;
            this.lblSecretTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSecretTitle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 24);
            this.lblSecretTitle.Location = new System.Drawing.Point(16, 14);
            this.lblSecretTitle.Name = "lblSecretTitle";
            this.lblSecretTitle.Size = new System.Drawing.Size(176, 20);
            this.lblSecretTitle.TabIndex = 0;
            this.lblSecretTitle.Text = "3. Công thức khách quen";
            // 
            // lblSearchSecret
            // 
            this.lblSearchSecret.AutoSize = true;
            this.lblSearchSecret.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblSearchSecret.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblSearchSecret.Location = new System.Drawing.Point(16, 44);
            this.lblSearchSecret.Name = "lblSearchSecret";
            this.lblSearchSecret.Size = new System.Drawing.Size(190, 15);
            this.lblSearchSecret.TabIndex = 1;
            this.lblSearchSecret.Text = "Tìm theo tên món hoặc tên khách:";
            // 
            // txtSearchSecret
            // 
            this.txtSearchSecret.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchSecret.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearchSecret.Location = new System.Drawing.Point(16, 64);
            this.txtSearchSecret.Name = "txtSearchSecret";
            this.txtSearchSecret.Size = new System.Drawing.Size(264, 25);
            this.txtSearchSecret.TabIndex = 2;
            this.txtSearchSecret.TextChanged += new System.EventHandler(this.txtSearchSecret_TextChanged);
            // 
            // lblSecretHint
            // 
            this.lblSecretHint.AutoSize = true;
            this.lblSecretHint.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblSecretHint.ForeColor = System.Drawing.Color.FromArgb(120, 104, 94);
            this.lblSecretHint.Location = new System.Drawing.Point(16, 96);
            this.lblSecretHint.Name = "lblSecretHint";
            this.lblSecretHint.Size = new System.Drawing.Size(230, 13);
            this.lblSecretHint.TabIndex = 3;
            this.lblSecretHint.Text = "Nhấp vào 1 dòng để chọn nhanh công thức";
            // 
            // dgvSecretMenu
            // 
            this.dgvSecretMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSecretMenu.Location = new System.Drawing.Point(16, 118);
            this.dgvSecretMenu.Name = "dgvSecretMenu";
            this.dgvSecretMenu.Size = new System.Drawing.Size(264, 450);
            this.dgvSecretMenu.TabIndex = 4;
            this.dgvSecretMenu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSecretMenu_CellClick);
            // 
            // btnLoadSecret
            // 
            this.btnLoadSecret.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLoadSecret.Location = new System.Drawing.Point(16, 580);
            this.btnLoadSecret.Name = "btnLoadSecret";
            this.btnLoadSecret.Size = new System.Drawing.Size(166, 38);
            this.btnLoadSecret.TabIndex = 5;
            this.btnLoadSecret.Text = "Dùng công thức này";
            this.btnLoadSecret.Click += new System.EventHandler(this.btnLoadSecret_Click);
            // 
            // btnDeleteSecret
            // 
            this.btnDeleteSecret.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeleteSecret.Location = new System.Drawing.Point(192, 580);
            this.btnDeleteSecret.Name = "btnDeleteSecret";
            this.btnDeleteSecret.Size = new System.Drawing.Size(88, 38);
            this.btnDeleteSecret.TabIndex = 6;
            this.btnDeleteSecret.Text = "Xóa";
            this.btnDeleteSecret.Click += new System.EventHandler(this.btnDeleteSecret_Click);
            // 
            // CustomDrinkBuilder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 243, 238);
            this.ClientSize = new System.Drawing.Size(1020, 740);
            this.Controls.Add(this.panelSecretCard);
            this.Controls.Add(this.panelPreviewCard);
            this.Controls.Add(this.panelBuilderCard);
            this.Controls.Add(this.panelHeader);
            this.Name = "CustomDrinkBuilder";
            this.Text = "Pha Chế Theo Yêu Cầu - AT.206 Coffee";
            this.Load += new System.EventHandler(this.CustomDrinkBuilder_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelBuilderCard.ResumeLayout(false);
            this.panelBuilderCard.PerformLayout();
            this.panelPreviewCard.ResumeLayout(false);
            this.panelPreviewCard.PerformLayout();
            this.panelCaffTrack.ResumeLayout(false);
            this.panelCaloTrack.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCupPreview)).EndInit();
            this.panelSecretCard.ResumeLayout(false);
            this.panelSecretCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSecretMenu)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label lblDnaBadge;
        private System.Windows.Forms.Button btnViewXml;
        private System.Windows.Forms.Button btnResetDna;
        private System.Windows.Forms.Panel panelBuilderCard;
        private System.Windows.Forms.Label lblBuilderTitle;
        private System.Windows.Forms.Label lblBase;
        private System.Windows.Forms.ComboBox cbbBase;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.ComboBox cbbSize;
        private System.Windows.Forms.Label lblDuong;
        private System.Windows.Forms.ComboBox cbbDuong;
        private System.Windows.Forms.Label lblDa;
        private System.Windows.Forms.ComboBox cbbDa;
        private System.Windows.Forms.Label lblToppings;
        private System.Windows.Forms.CheckedListBox clbToppings;
        private System.Windows.Forms.Label lblSaveSection;
        private System.Windows.Forms.Label lblTenCT;
        private System.Windows.Forms.TextBox txtTenCongThuc;
        private System.Windows.Forms.Label lblKhach;
        private System.Windows.Forms.TextBox txtKhachHang;
        private System.Windows.Forms.Panel panelPreviewCard;
        private System.Windows.Forms.Label lblPreviewTitle;
        private System.Windows.Forms.PictureBox picCupPreview;
        private System.Windows.Forms.Label lblLivePrice;
        private System.Windows.Forms.Label lblSummaryText;
        private System.Windows.Forms.Label lblCaloVal;
        private System.Windows.Forms.Panel panelCaloTrack;
        private System.Windows.Forms.Panel panelCaloFill;
        private System.Windows.Forms.Label lblCaffVal;
        private System.Windows.Forms.Panel panelCaffTrack;
        private System.Windows.Forms.Panel panelCaffFill;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.Button btnPushToPos;
        private System.Windows.Forms.Button btnSaveSecret;
        private System.Windows.Forms.Button btnExportTicket;
        private System.Windows.Forms.Panel panelSecretCard;
        private System.Windows.Forms.Label lblSecretTitle;
        private System.Windows.Forms.Label lblSearchSecret;
        private System.Windows.Forms.TextBox txtSearchSecret;
        private System.Windows.Forms.Label lblSecretHint;
        private System.Windows.Forms.DataGridView dgvSecretMenu;
        private System.Windows.Forms.Button btnLoadSecret;
        private System.Windows.Forms.Button btnDeleteSecret;
    }
}
