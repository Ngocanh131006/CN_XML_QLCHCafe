using QuanLyShopCF_XML.Model;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace QuanLyShopCF_XML
{
    public partial class QuanlyThucUong : Form
    {
        private readonly XMLFile XmlFile = new XMLFile();
        private XmlNodeList nodeListDM;
        private int stt = 0;

        public QuanlyThucUong()
        {
            InitializeComponent();
            ThemeHelper.StyleCard(panelInput);
            ThemeHelper.StyleCard(panelTableCard);
            ThemeHelper.StyleGrid(dtvdataGridViewThucUong);

            ThemeHelper.StyleButton(btn_them, ThemeHelper.AccentMatcha, Color.White);
            ThemeHelper.StyleButton(btn_sua, ThemeHelper.PrimaryCoffee, Color.White);
            ThemeHelper.StyleButton(btn_xoa, ThemeHelper.DangerCoral, Color.White);
            ThemeHelper.StyleOutlineButton(btn_lammoi, ThemeHelper.PrimaryCoffee);
            ThemeHelper.StyleButton(btnKhoaMoMon, ThemeHelper.AccentAmber, Color.White);
            ThemeHelper.StyleButton(btnXuatMenuXslt, ThemeHelper.AccentBlue, Color.White);
        }

        void LoadBang()
        {
            stt = 0;
            dtvdataGridViewThucUong.Rows.Clear();
            dtvdataGridViewThucUong.Columns.Clear();
            dtvdataGridViewThucUong.Columns.Add("STT", "STT");
            dtvdataGridViewThucUong.Columns.Add("maTU", "Mã TU");
            dtvdataGridViewThucUong.Columns.Add("tenTU", "Tên thức uống");
            dtvdataGridViewThucUong.Columns.Add("gia", "Giá bán");
            dtvdataGridViewThucUong.Columns.Add("maDM", "Mã DM");
            dtvdataGridViewThucUong.Columns.Add("trangThai", "Trạng thái");
            dtvdataGridViewThucUong.Columns.Add("ngayThem", "Ngày thêm");
            dtvdataGridViewThucUong.Columns.Add("nguoiThem", "Người thêm");
            dtvdataGridViewThucUong.Columns.Add("ngaySua", "Ngày sửa");
            dtvdataGridViewThucUong.Columns.Add("nguoiSua", "Người sửa");
            dtvdataGridViewThucUong.Columns["STT"].FillWeight = 32;
            dtvdataGridViewThucUong.Columns["maTU"].FillWeight = 58;
            dtvdataGridViewThucUong.Columns["maDM"].FillWeight = 58;
            dtvdataGridViewThucUong.Columns["trangThai"].FillWeight = 95;

            string filterDM = (cbbLocDanhMuc.SelectedItem as ComboBoxItem)?.Value ?? "";
            string kw = (txtTimThucUong.Text ?? "").Trim().ToLowerInvariant();

            XmlDocument XDoc = XmlFile.getXmlDocument("ThucUong.xml");
            XmlNodeList nodeList = XDoc.SelectNodes("/ThucUongs/ThucUong");
            if (nodeList == null) return;

            int lockedCount = 0;
            foreach (XmlNode x in nodeList)
            {
                string maTU = x["maTU"]?.InnerText ?? "";
                string tenTU = x["tenTU"]?.InnerText ?? "";
                string maDM = x["maDM"]?.InnerText ?? "";
                string trangThai = ThucUong.NormalizeStatus(x["trangThai"]?.InnerText);
                bool isLocked = trangThai == ThucUong.TrangThaiHetNguyenLieu;
                if (isLocked) lockedCount++;

                if (!string.IsNullOrEmpty(filterDM) && !maDM.Equals(filterDM, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!string.IsNullOrEmpty(kw) &&
                    !maTU.ToLowerInvariant().Contains(kw) &&
                    !tenTU.ToLowerInvariant().Contains(kw))
                    continue;

                DateTime ngayThemDate = DateTime.MinValue;
                XMLFile.TryParseXmlDate(x.SelectSingleNode("ngayThem")?.InnerText, out ngayThemDate);

                DateTime ngaySuaDate = DateTime.MinValue;
                XMLFile.TryParseXmlDate(x.SelectSingleNode("ngaySua")?.InnerText, out ngaySuaDate);

                double.TryParse(x["gia"]?.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out double giaVal);

                int rowIdx = dtvdataGridViewThucUong.Rows.Add(++stt,
                    maTU,
                    tenTU,
                    XMLFile.FormatVnd(giaVal),
                    maDM,
                    trangThai,
                    ngayThemDate.Year <= 1900 ? "" : ngayThemDate.ToString("dd/MM/yyyy"),
                    x["nguoiThem"]?.InnerText ?? "",
                    ngaySuaDate.Year <= 1900 ? "" : ngaySuaDate.ToString("dd/MM/yyyy"),
                    x["nguoiSua"]?.InnerText ?? "");

                DataGridViewRow r = dtvdataGridViewThucUong.Rows[rowIdx];
                if (isLocked)
                {
                    r.DefaultCellStyle.BackColor = Color.FromArgb(253, 238, 238);
                    r.DefaultCellStyle.ForeColor = Color.FromArgb(145, 75, 75);
                    r.Cells["trangThai"].Style.ForeColor = ThemeHelper.DangerCoral;
                    r.Cells["trangThai"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else
                {
                    r.Cells["trangThai"].Style.ForeColor = ThemeHelper.AccentMatcha;
                    r.Cells["trangThai"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }

            lblDanhSach.Text = lockedCount > 0
                ? $"Danh sách thức uống (Khóa: {lockedCount})"
                : "Danh sách thức uống";
        }

        private void QuanlyThucUong_Load(object sender, EventArgs e)
        {
            cbb_danhmuc.Items.Clear();
            cbbLocDanhMuc.Items.Clear();
            cbbLocDanhMuc.Items.Add(new ComboBoxItem { Text = "Tất cả danh mục", Value = "" });

            DanhMucThucUong DMMA = new DanhMucThucUong();
            nodeListDM = DMMA.GetListDM();
            if (nodeListDM != null)
            {
                foreach (XmlNode x in nodeListDM)
                {
                    string ma = x["maDM"]?.InnerText ?? "";
                    string ten = x["tenDM"]?.InnerText ?? "";
                    var item = new ComboBoxItem { Text = $"[{ma}] - {ten}", Value = ma };
                    cbb_danhmuc.Items.Add(item);
                    cbbLocDanhMuc.Items.Add(new ComboBoxItem { Text = ten, Value = ma });
                }
            }

            cbbTrangThai.Items.Clear();
            cbbTrangThai.Items.Add(ThucUong.TrangThaiConHang);
            cbbTrangThai.Items.Add(ThucUong.TrangThaiHetNguyenLieu);
            cbbTrangThai.SelectedIndex = 0;

            cbbLocDanhMuc.SelectedIndex = 0;
            LoadBang();
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            ThucUong thuUong = new ThucUong();
            try
            {
                if (string.IsNullOrWhiteSpace(txt_ten.Text) ||
                    string.IsNullOrWhiteSpace(txt_gia.Text) ||
                    cbb_danhmuc.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ tên, giá và chọn danh mục cho thức uống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string rawGia = txt_gia.Text.Trim().Replace(".", "").Replace(",", "");
                if (!double.TryParse(rawGia, out double gia) || gia <= 0)
                {
                    MessageBox.Show("Giá thức uống không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cbb_danhmuc.SelectedItem is ComboBoxItem selectedItem)
                {
                    string trangThai = cbbTrangThai.SelectedItem?.ToString() ?? ThucUong.TrangThaiConHang;
                    if (thuUong.them(txt_ten.Text.Trim(), gia, selectedItem.Value, trangThai))
                    {
                        MessageBox.Show("Thêm thức uống thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBang();
                        clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm thức uống: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            ThucUong thuUong = new ThucUong();
            try
            {
                if (dtvdataGridViewThucUong.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn thức uống cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txt_ten.Text) ||
                    string.IsNullOrWhiteSpace(txt_gia.Text) ||
                    cbb_danhmuc.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ tên và giá thức uống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string rawGia = txt_gia.Text.Trim().Replace(".", "").Replace(",", "");
                if (!double.TryParse(rawGia, out double gia) || gia <= 0)
                {
                    MessageBox.Show("Giá thức uống không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maTU = dtvdataGridViewThucUong.CurrentRow.Cells["maTU"].Value.ToString();
                if (cbb_danhmuc.SelectedItem is ComboBoxItem selectedItem)
                {
                    string trangThai = cbbTrangThai.SelectedItem?.ToString() ?? ThucUong.TrangThaiConHang;
                    if (thuUong.suaThongTin(maTU, txt_ten.Text.Trim(), gia, selectedItem.Value, trangThai))
                    {
                        MessageBox.Show("Chỉnh sửa thông tin thức uống thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBang();
                        clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chỉnh sửa thức uống: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            ThucUong thucUong = new ThucUong();
            try
            {
                if (dtvdataGridViewThucUong.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn thức uống cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maTU = dtvdataGridViewThucUong.CurrentRow.Cells["maTU"].Value.ToString();
                DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa thức uống này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.Yes && thucUong.xoaThongTin(maTU))
                {
                    MessageBox.Show("Xóa thông tin thức uống thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBang();
                    clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa thức uống: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_lammoi_Click(object sender, EventArgs e)
        {
            txtTimThucUong.Clear();
            if (cbbLocDanhMuc.Items.Count > 0) cbbLocDanhMuc.SelectedIndex = 0;
            clear();
            LoadBang();
        }

        private void dtvdataGridViewThucUong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtvdataGridViewThucUong.Rows[e.RowIndex];
                txt_ten.Text = row.Cells["tenTU"]?.Value?.ToString() ?? "";
                string giaStr = row.Cells["gia"]?.Value?.ToString() ?? "";
                txt_gia.Text = giaStr.Replace(".", "").Replace(",", "").Split(' ')[0];

                string trangThai = row.Cells["trangThai"]?.Value?.ToString() ?? ThucUong.TrangThaiConHang;
                cbbTrangThai.SelectedItem = trangThai;
                btnKhoaMoMon.Text = trangThai == ThucUong.TrangThaiHetNguyenLieu ? "Mở bán lại" : "Khóa (Hết NL)";

                string maDM = row.Cells["maDM"]?.Value?.ToString();
                if (!string.IsNullOrEmpty(maDM))
                {
                    for (int i = 0; i < cbb_danhmuc.Items.Count; i++)
                    {
                        if (cbb_danhmuc.GetItemText(cbb_danhmuc.Items[i]).StartsWith($"[{maDM}]"))
                        {
                            cbb_danhmuc.SelectedIndex = i;
                            return;
                        }
                    }
                }
                cbb_danhmuc.SelectedIndex = -1;
            }
        }

        private void btnKhoaMoMon_Click(object sender, EventArgs e)
        {
            if (dtvdataGridViewThucUong.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một món trong danh sách để khóa hoặc mở bán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maTU = dtvdataGridViewThucUong.CurrentRow.Cells["maTU"].Value?.ToString();
            string tenTU = dtvdataGridViewThucUong.CurrentRow.Cells["tenTU"].Value?.ToString();
            string currentStatus = dtvdataGridViewThucUong.CurrentRow.Cells["trangThai"].Value?.ToString();
            bool willLock = !string.Equals(currentStatus, ThucUong.TrangThaiHetNguyenLieu, StringComparison.OrdinalIgnoreCase);
            string newStatus = willLock ? ThucUong.TrangThaiHetNguyenLieu : ThucUong.TrangThaiConHang;

            ThucUong model = new ThucUong();
            if (model.CapNhatTrangThai(maTU, newStatus))
            {
                LoadBang();
                cbbTrangThai.SelectedItem = newStatus;
                btnKhoaMoMon.Text = willLock ? "Mở bán lại" : "Khóa (Hết NL)";
                string msg = willLock
                    ? $"Đã khóa món \"{tenTU}\" do hết nguyên liệu. Màn hình Bán hàng sẽ không cho đặt món này!"
                    : $"Đã mở bán lại món \"{tenTU}\".";
                MessageBox.Show(msg, "Cập nhật thực đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXuatMenuXslt_Click(object sender, EventArgs e)
        {
            try
            {
                string outFile = Path.Combine(Path.GetTempPath(), $"ThucDon_AT206Coffee_{DateTime.Now:yyyyMMdd_HHmmss}.html");
                XmlToolsService service = new XmlToolsService();
                service.TransformXmlToHtml("ThucUong.xml", "Templates\\ThucDon.xslt", outFile);
                Process.Start(new ProcessStartInfo(outFile) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất thực đơn XSLT: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbbLocDanhMuc_SelectedIndexChanged(object sender, EventArgs e) => LoadBang();
        private void txtTimThucUong_TextChanged(object sender, EventArgs e) => LoadBang();

        public void clear()
        {
            txt_ten.Clear();
            txt_gia.Clear();
            cbb_danhmuc.SelectedIndex = -1;
            if (cbbTrangThai.Items.Count > 0) cbbTrangThai.SelectedIndex = 0;
            btnKhoaMoMon.Text = "Khóa / Mở món";
        }
    }
}
