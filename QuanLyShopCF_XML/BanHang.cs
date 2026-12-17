using QuanLyShopCF_XML.Model;
using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

namespace QuanLyShopCF_XML
{
    public partial class BanHang : Form
    {
        private readonly Home _currentHome;
        private readonly XMLFile XmlFile = new XMLFile();
        private string mahoadon;
        private double tamTinh = 0;
        private double thanhTienSauGiam = 0;

        public BanHang(Home currentHome)
        {
            InitializeComponent();
            _currentHome = currentHome;

            ThemeHelper.StyleCard(panelMenuCard);
            ThemeHelper.StyleCard(panelCartCard);
            ThemeHelper.StyleGrid(dataGridViewThucUong1);
            ThemeHelper.StyleGrid(dataGridViewChiTietHoaDon);

            ThemeHelper.StyleButton(taoMoiDonHang, ThemeHelper.AccentMatcha, Color.White);
            ThemeHelper.StyleButton(btn_them, ThemeHelper.PrimaryCoffee, Color.White);
            ThemeHelper.StyleButton(btnKhoaMonNhanh, ThemeHelper.AccentAmber, Color.White);
            ThemeHelper.StyleOutlineButton(btn_lamMoiAdd, ThemeHelper.PrimaryCoffee);
            ThemeHelper.StyleButton(btn_capNhatCTDH, ThemeHelper.PrimaryCoffee, Color.White);
            ThemeHelper.StyleButton(btn_xoaCTHD, ThemeHelper.DangerCoral, Color.White);
            ThemeHelper.StyleButton(btnQrDonHang, ThemeHelper.AccentBlue, Color.White);
            ThemeHelper.StyleButton(btnHoanThanhDon, ThemeHelper.AccentMatcha, Color.White);
        }

        private void LoadDanhMucFilter()
        {
            cbbLocDanhMuc.Items.Clear();
            cbbLocDanhMuc.Items.Add(new ComboBoxItem { Text = "Tất cả danh mục", Value = "" });
            DanhMucThucUong dm = new DanhMucThucUong();
            XmlNodeList list = dm.GetListDM();
            if (list != null)
            {
                foreach (XmlNode n in list)
                {
                    cbbLocDanhMuc.Items.Add(new ComboBoxItem
                    {
                        Text = n["tenDM"]?.InnerText ?? "",
                        Value = n["maDM"]?.InnerText ?? ""
                    });
                }
            }
            cbbLocDanhMuc.SelectedIndex = 0;
        }

        void LoadBangThucUong()
        {
            int stt = 0;
            dataGridViewThucUong1.Rows.Clear();
            dataGridViewThucUong1.Columns.Clear();
            dataGridViewThucUong1.Columns.Add("STT", "#");
            dataGridViewThucUong1.Columns.Add("maTU", "Mã");
            dataGridViewThucUong1.Columns.Add("tenTU", "Tên thức uống");
            dataGridViewThucUong1.Columns.Add("gia", "Giá bán");
            dataGridViewThucUong1.Columns.Add("trangThai", "Trạng thái");
            dataGridViewThucUong1.Columns["STT"].FillWeight = 22;
            dataGridViewThucUong1.Columns["maTU"].FillWeight = 48;
            dataGridViewThucUong1.Columns["tenTU"].FillWeight = 115;
            dataGridViewThucUong1.Columns["gia"].FillWeight = 72;
            dataGridViewThucUong1.Columns["trangThai"].FillWeight = 82;

            string filterDM = (cbbLocDanhMuc.SelectedItem as ComboBoxItem)?.Value ?? "";
            string kw = (txtTimMon.Text ?? "").Trim().ToLowerInvariant();
            bool hideLocked = chkAnMonKhoa != null && chkAnMonKhoa.Checked;

            XmlDocument XDoc = XmlFile.getXmlDocument("ThucUong.xml");
            XmlNodeList nodeList = XDoc.SelectNodes("/ThucUongs/ThucUong");
            if (nodeList == null) return;

            foreach (XmlNode x in nodeList)
            {
                string ma = x["maTU"]?.InnerText ?? "";
                string ten = x["tenTU"]?.InnerText ?? "";
                string dm = x["maDM"]?.InnerText ?? "";
                string trangThai = ThucUong.NormalizeStatus(x["trangThai"]?.InnerText);
                bool isLocked = trangThai == ThucUong.TrangThaiHetNguyenLieu;

                if (hideLocked && isLocked)
                    continue;
                if (!string.IsNullOrEmpty(filterDM) && !dm.Equals(filterDM, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (!string.IsNullOrEmpty(kw) && !ten.ToLowerInvariant().Contains(kw) && !ma.ToLowerInvariant().Contains(kw))
                    continue;

                double.TryParse(x["gia"]?.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out double giaVal);
                int idx = dataGridViewThucUong1.Rows.Add(++stt, ma, ten, XMLFile.FormatVnd(giaVal), isLocked ? "Hết nguyên liệu" : "Còn hàng");

                DataGridViewRow row = dataGridViewThucUong1.Rows[idx];
                if (isLocked)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(248, 236, 236);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(145, 90, 90);
                    row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(242, 214, 214);
                    row.DefaultCellStyle.SelectionForeColor = Color.FromArgb(130, 35, 35);
                    row.Cells["trangThai"].Style.ForeColor = ThemeHelper.DangerCoral;
                    row.Cells["trangThai"].Style.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                }
                else
                {
                    row.Cells["trangThai"].Style.ForeColor = ThemeHelper.AccentMatcha;
                    row.Cells["trangThai"].Style.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                }
            }
        }

        private void EnsureActiveOrder()
        {
            HoaDon hd = new HoaDon();
            if (string.IsNullOrEmpty(mahoadon) || !string.Equals(hd.GetTinhTrang(mahoadon), "Đang xử lý", StringComparison.OrdinalIgnoreCase))
            {
                hd.Them();
                mahoadon = LoadMHD();
            }
            UpdateOrderBadge();
        }

        private void UpdateOrderBadge()
        {
            lblOrderBadge.Text = string.IsNullOrEmpty(mahoadon) ? "Đơn: Sẵn sàng" : $"Đơn hiện tại: {mahoadon}";
        }

        private void AddDrinkToOrder(string maTU, int solg)
        {
            ThucUong tuModel = new ThucUong();
            if (tuModel.IsLocked(maTU))
            {
                MessageBox.Show(
                    "Món này hiện đang bị KHÓA do hết nguyên liệu nên không thể thêm vào đơn!\n\nBạn có thể chọn món khác hoặc bấm 'Mở bán lại' khi đã bổ sung nguyên liệu.",
                    "Món đang tạm khóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EnsureActiveOrder();
            ChiTietHoaDon cthoaDon = new ChiTietHoaDon();
            if (cthoaDon.Them(maTU, solg, mahoadon))
            {
                LoadBangCTHD(mahoadon);
                clear();
            }
            else
            {
                MessageBox.Show("Thêm thức uống không thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txt_ten.Text) || dataGridViewThucUong1.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một thức uống từ thực đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int solg = (int)numSoLuong.Value;
                string maTU = dataGridViewThucUong1.CurrentRow.Cells["maTU"].Value.ToString();
                AddDrinkToOrder(maTU, solg);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm thức uống: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewThucUong1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maTU = dataGridViewThucUong1.Rows[e.RowIndex].Cells["maTU"].Value?.ToString();
                if (!string.IsNullOrEmpty(maTU))
                {
                    AddDrinkToOrder(maTU, 1);
                }
            }
        }

        private void btn_lamMoiAdd_Click(object sender, EventArgs e)
        {
            txtTimMon.Clear();
            if (cbbLocDanhMuc.Items.Count > 0) cbbLocDanhMuc.SelectedIndex = 0;
            clear();
            LoadBangThucUong();
        }

        void clear()
        {
            txt_ten.Clear();
            txt_gia.Clear();
            numSoLuong.Value = 1;
            btn_them.Enabled = true;
            btn_them.Text = "+ Thêm vào đơn hàng";
            btn_them.BackColor = ThemeHelper.PrimaryCoffee;
            btnKhoaMonNhanh.Text = "Khóa / Mở món";
        }

        private void dataGridViewChiTietHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridViewChiTietHoaDon.RowCount)
            {
                var selectedRow = dataGridViewChiTietHoaDon.Rows[e.RowIndex];
                txt_CTDH.Text = selectedRow.Cells["maCTHD"].Value?.ToString() ?? "";
                txt_tenTUCTDH.Text = selectedRow.Cells["tenTU"].Value?.ToString() ?? "";
                txt_soLuongCTHD.Text = selectedRow.Cells["soluong"].Value?.ToString() ?? "";
            }
        }

        void LoadBangCTHD(string mahd)
        {
            tamTinh = 0;
            dataGridViewChiTietHoaDon.Rows.Clear();
            dataGridViewChiTietHoaDon.Columns.Clear();
            dataGridViewChiTietHoaDon.Columns.Add("maCTHD", "Mã CT");
            dataGridViewChiTietHoaDon.Columns.Add("tenTU", "Tên thức uống");
            dataGridViewChiTietHoaDon.Columns.Add("soluong", "SL");
            dataGridViewChiTietHoaDon.Columns.Add("gia", "Đơn giá");
            dataGridViewChiTietHoaDon.Columns.Add("tongTien", "Thành tiền");
            dataGridViewChiTietHoaDon.Columns["maCTHD"].FillWeight = 45;
            dataGridViewChiTietHoaDon.Columns["soluong"].FillWeight = 30;

            if (!string.IsNullOrEmpty(mahd))
            {
                XmlDocument XDoc1 = XmlFile.getXmlDocument("ThucUong.xml");
                XmlNodeList nodeList1 = XDoc1.SelectNodes("/ThucUongs/ThucUong");

                XmlDocument XDoc = XmlFile.getXmlDocument("ChiTietHoaDon.xml");
                XmlNodeList nodeList = XDoc.SelectNodes("/ChiTietHoaDons/ChiTietHoaDon[maHD='" + mahd + "']");

                if (nodeList != null && nodeList1 != null)
                {
                    foreach (XmlNode x in nodeList)
                    {
                        string maTU = x.SelectSingleNode("maTU")?.InnerText ?? "";
                        int.TryParse(x.SelectSingleNode("soluong")?.InnerText, out int soluong);

                        foreach (XmlNode y in nodeList1)
                        {
                            if ((y.SelectSingleNode("maTU")?.InnerText ?? "").Equals(maTU))
                            {
                                string tenTU = y.SelectSingleNode("tenTU")?.InnerText ?? "";
                                double.TryParse(y.SelectSingleNode("gia")?.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out double gia);
                                double lineTotal = soluong * gia;
                                tamTinh += lineTotal;

                                dataGridViewChiTietHoaDon.Rows.Add(
                                    x.SelectSingleNode("maCTHD")?.InnerText ?? "",
                                    tenTU,
                                    soluong,
                                    XMLFile.FormatVnd(gia),
                                    XMLFile.FormatVnd(lineTotal));
                                break;
                            }
                        }
                    }
                }
            }

            RecalculatePayment();
        }

        private void RecalculatePayment()
        {
            double discountPercent = (double)numGiamGia.Value;
            double discountAmount = tamTinh * discountPercent / 100.0;
            thanhTienSauGiam = Math.Max(0, tamTinh - discountAmount);

            lblTamTinh.Text = $"Tạm tính: {XMLFile.FormatVnd(tamTinh)}";
            lb_thanhTien.Text = discountPercent > 0
                ? $"Thành tiền (-{discountPercent:0}%): {XMLFile.FormatVnd(thanhTienSauGiam)}"
                : $"Thành tiền: {XMLFile.FormatVnd(thanhTienSauGiam)}";

            string rawCash = (txtKhachDua.Text ?? "").Trim().Replace(".", "").Replace(",", "");
            if (double.TryParse(rawCash, out double cash) && cash > 0)
            {
                double change = cash - thanhTienSauGiam;
                lblTienThua.Text = change >= 0
                    ? $"Tiền thừa: {XMLFile.FormatVnd(change)}"
                    : $"Còn thiếu: {XMLFile.FormatVnd(-change)}";
                lblTienThua.ForeColor = change >= 0 ? ThemeHelper.AccentMatcha : ThemeHelper.DangerCoral;
            }
            else
            {
                lblTienThua.Text = "Tiền thừa: 0 VNĐ";
                lblTienThua.ForeColor = ThemeHelper.PrimaryCoffee;
            }
        }

        string LoadMHD()
        {
            XDocument doc = XDocument.Load(XMLFile.GetPath("HoaDon.xml"));
            return (string)doc.Descendants("maHD").LastOrDefault();
        }

        private void BanHang_Load(object sender, EventArgs e)
        {
            LoadDanhMucFilter();
            LoadBangThucUong();

            string latestId = LoadMHD();
            HoaDon hd = new HoaDon();
            if (!string.IsNullOrEmpty(latestId) && string.Equals(hd.GetTinhTrang(latestId), "Đang xử lý", StringComparison.OrdinalIgnoreCase))
            {
                mahoadon = latestId;
                LoadBangCTHD(mahoadon);
            }
            else
            {
                mahoadon = null;
                LoadBangCTHD(null);
            }
            UpdateOrderBadge();
        }

        private void dataGridViewThucUong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewThucUong1.Rows[e.RowIndex];
                txt_ten.Text = row.Cells["tenTU"].Value?.ToString() ?? "";
                txt_gia.Text = row.Cells["gia"].Value?.ToString() ?? "";
                string status = row.Cells["trangThai"].Value?.ToString() ?? ThucUong.TrangThaiConHang;
                bool isLocked = status == ThucUong.TrangThaiHetNguyenLieu;

                btn_them.Enabled = !isLocked;
                btn_them.Text = isLocked ? "Đang khóa (Hết nguyên liệu)" : "+ Thêm vào đơn hàng";
                btn_them.BackColor = isLocked ? ThemeHelper.SecondaryGray : ThemeHelper.PrimaryCoffee;
                btnKhoaMonNhanh.Text = isLocked ? "Mở bán lại" : "Khóa (Hết NL)";
            }
        }

        private void btnKhoaMonNhanh_Click(object sender, EventArgs e)
        {
            if (dataGridViewThucUong1.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một thức uống trong thực đơn để khóa hoặc mở bán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maTU = dataGridViewThucUong1.CurrentRow.Cells["maTU"].Value?.ToString();
            string tenTU = dataGridViewThucUong1.CurrentRow.Cells["tenTU"].Value?.ToString();
            string curStatus = dataGridViewThucUong1.CurrentRow.Cells["trangThai"].Value?.ToString();
            bool willLock = !string.Equals(curStatus, ThucUong.TrangThaiHetNguyenLieu, StringComparison.OrdinalIgnoreCase);
            string newStatus = willLock ? ThucUong.TrangThaiHetNguyenLieu : ThucUong.TrangThaiConHang;

            ThucUong tuModel = new ThucUong();
            if (tuModel.CapNhatTrangThai(maTU, newStatus))
            {
                LoadBangThucUong();
                clear();
                MessageBox.Show(
                    willLock
                        ? $"Đã khóa món \"{tenTU}\" do hết nguyên liệu!"
                        : $"Đã mở bán lại món \"{tenTU}\"!",
                    "Cập nhật thực đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void taoMoiDonHang_Click(object sender, EventArgs e)
        {
            HoaDon hoaDon = new HoaDon();
            if (hoaDon.Them())
            {
                mahoadon = LoadMHD();
                txtGhiChu.Clear();
                txtKhachDua.Clear();
                numGiamGia.Value = 0;
                txt_CTDH.Clear();
                txt_tenTUCTDH.Clear();
                txt_soLuongCTHD.Clear();
                clear();
                LoadBangCTHD(mahoadon);
                UpdateOrderBadge();
                MessageBox.Show($"Đã tạo đơn hàng mới: {mahoadon}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_capNhatCTDH_Click(object sender, EventArgs e)
        {
            try
            {
                string maCTHD = txt_CTDH.Text.Trim();
                if (string.IsNullOrEmpty(maCTHD))
                {
                    MessageBox.Show("Vui lòng chọn món trong giỏ hàng cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txt_soLuongCTHD.Text.Trim(), out int soLuong) || soLuong <= 0)
                {
                    MessageBox.Show("Vui lòng nhập số lượng hợp lệ (> 0)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ChiTietHoaDon cthd = new ChiTietHoaDon();
                if (cthd.ChinhSua(mahoadon, maCTHD, soLuong))
                {
                    LoadBangCTHD(mahoadon);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_xoaCTHD_Click(object sender, EventArgs e)
        {
            try
            {
                string maCTHD = txt_CTDH.Text.Trim();
                if (string.IsNullOrEmpty(maCTHD))
                {
                    MessageBox.Show("Vui lòng chọn món trong giỏ hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("Bạn có chắc chắn muốn xóa món này khỏi đơn?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ChiTietHoaDon cthd = new ChiTietHoaDon();
                    if (cthd.Xoa(maCTHD))
                    {
                        txt_CTDH.Clear();
                        txt_tenTUCTDH.Clear();
                        txt_soLuongCTHD.Clear();
                        LoadBangCTHD(mahoadon);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQrDonHang_Click(object sender, EventArgs e)
        {
            if (tamTinh <= 0 || string.IsNullOrEmpty(mahoadon))
            {
                MessageBox.Show("Vui lòng thêm ít nhất một món vào đơn hàng trước khi tạo mã QR thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = ThemeHelper.ShowOrderQrDialog(this, mahoadon, (decimal)thanhTienSauGiam, true);
            if (dr == DialogResult.OK)
            {
                CompleteCurrentOrder("Chuyển khoản VietQR");
            }
        }

        private void btnHoanThanhDon_Click(object sender, EventArgs e)
        {
            CompleteCurrentOrder(null);
        }

        private void CompleteCurrentOrder(string extraPaymentNote)
        {
            if (tamTinh <= 0 || string.IsNullOrEmpty(mahoadon))
            {
                MessageBox.Show("Vui lòng chọn ít nhất một món trước khi hoàn thành đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double discountPct = (double)numGiamGia.Value;
            double customerCash = 0;
            string rawCash = (txtKhachDua.Text ?? "").Trim().Replace(".", "").Replace(",", "");
            double.TryParse(rawCash, out customerCash);

            if (string.IsNullOrEmpty(extraPaymentNote) && customerCash > 0 && customerCash < thanhTienSauGiam)
            {
                MessageBox.Show("Số tiền khách đưa chưa đủ để thanh toán hóa đơn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ghiChu = txtGhiChu.Text.Trim();
            if (!string.IsNullOrEmpty(extraPaymentNote))
            {
                ghiChu = string.IsNullOrEmpty(ghiChu) ? extraPaymentNote : $"{ghiChu} · {extraPaymentNote}";
            }
            if (discountPct > 0)
            {
                ghiChu = string.IsNullOrEmpty(ghiChu)
                    ? $"Giảm giá {discountPct:0}%"
                    : $"{ghiChu} (Giảm {discountPct:0}%)";
            }

            HoaDon hoaDon = new HoaDon();
            if (hoaDon.CapNhat(mahoadon, ghiChu, "Hoàn thành"))
            {
                string completedMaHD = mahoadon;
                BillThanhToan bill = new BillThanhToan(completedMaHD, discountPct, customerCash);
                bill.Show();

                mahoadon = null;
                txtGhiChu.Clear();
                txtKhachDua.Clear();
                numGiamGia.Value = 0;
                txt_CTDH.Clear();
                txt_tenTUCTDH.Clear();
                txt_soLuongCTHD.Clear();
                clear();
                LoadBangCTHD(null);
                UpdateOrderBadge();
            }
            else
            {
                MessageBox.Show("Đã xảy ra lỗi khi hoàn thành đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterChanged(object sender, EventArgs e) => LoadBangThucUong();
        private void PaymentInput_Changed(object sender, EventArgs e) => RecalculatePayment();
    }
}
