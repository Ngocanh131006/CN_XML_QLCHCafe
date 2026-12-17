using QuanLyShopCF_XML.Model;
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Xml;

namespace QuanLyShopCF_XML
{
    public partial class QuanLyNhanVien_2 : Form
    {
        private readonly XMLFile XmlFile = new XMLFile();
        private int stt = 0;

        public QuanLyNhanVien_2()
        {
            InitializeComponent();
            ThemeHelper.StyleCard(panel1);
            ThemeHelper.StyleCard(panelTableCard);
            ThemeHelper.StyleGrid(dtvdataGridViewNhanVien);
            dtvdataGridViewNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            ThemeHelper.StyleButton(btn_them, ThemeHelper.AccentMatcha, Color.White);
            ThemeHelper.StyleButton(btn_sua, ThemeHelper.PrimaryCoffee, Color.White);
            ThemeHelper.StyleButton(btn_xoa, ThemeHelper.DangerCoral, Color.White);
            ThemeHelper.StyleOutlineButton(btn_lammoi, ThemeHelper.PrimaryCoffee);
            ThemeHelper.StyleButton(buttonTimKiemNhanVien, ThemeHelper.PrimaryCoffee, Color.White);
        }

        private void btn_lammoi_Click(object sender, EventArgs e)
        {
            textBoxTimKiem.Clear();
            capNhapBang();
            clear();
        }

        private void SetupColumns()
        {
            stt = 0;
            dtvdataGridViewNhanVien.Rows.Clear();
            dtvdataGridViewNhanVien.Columns.Clear();
            dtvdataGridViewNhanVien.Columns.Add("stt", "STT");
            dtvdataGridViewNhanVien.Columns.Add("maUser", "Mã User");
            dtvdataGridViewNhanVien.Columns.Add("tenUser", "Họ và tên");
            dtvdataGridViewNhanVien.Columns.Add("tenDN", "Tên đăng nhập");
            dtvdataGridViewNhanVien.Columns.Add("matkhau", "Mật khẩu");
            dtvdataGridViewNhanVien.Columns.Add("LoaiUser", "Vai trò");
            dtvdataGridViewNhanVien.Columns.Add("ngaysinh", "Ngày sinh");
            dtvdataGridViewNhanVien.Columns.Add("gioitinh", "Giới tính");
            dtvdataGridViewNhanVien.Columns.Add("email", "Email");
            dtvdataGridViewNhanVien.Columns.Add("sdt", "SĐT");
            dtvdataGridViewNhanVien.Columns.Add("diachi", "Địa chỉ");
            dtvdataGridViewNhanVien.Columns.Add("ngayThem", "Ngày thêm");
            dtvdataGridViewNhanVien.Columns.Add("nguoiThem", "Người thêm");
            dtvdataGridViewNhanVien.Columns.Add("nguoiSua", "Người sửa");
            dtvdataGridViewNhanVien.Columns.Add("ngaySua", "Ngày sửa");
        }

        private void capNhapBang(string keyword = "")
        {
            SetupColumns();
            XmlDocument XDoc = XmlFile.getXmlDocument("Users.xml");
            XmlNodeList nodeList = XDoc.SelectNodes("/Userss/Users");
            if (nodeList == null) return;

            string kw = (keyword ?? "").Trim().ToLowerInvariant();

            foreach (XmlNode x in nodeList)
            {
                string ma = x.SelectSingleNode("maUser")?.InnerText ?? "";
                string ten = x.SelectSingleNode("tenUser")?.InnerText ?? "";
                string tenDN = x.SelectSingleNode("tenDN")?.InnerText ?? "";
                string sdt = x.SelectSingleNode("sdt")?.InnerText ?? "";

                if (!string.IsNullOrEmpty(kw) &&
                    !ma.ToLowerInvariant().Contains(kw) &&
                    !ten.ToLowerInvariant().Contains(kw) &&
                    !tenDN.ToLowerInvariant().Contains(kw) &&
                    !sdt.ToLowerInvariant().Contains(kw))
                {
                    continue;
                }

                DateTime? ngaysinhDate = null;
                DateTime? ngayThemDate = null;
                DateTime? ngaySua = null;

                if (XMLFile.TryParseXmlDate(x.SelectSingleNode("ngaysinh")?.InnerText, out DateTime tempNgaysinh))
                    ngaysinhDate = tempNgaysinh;

                if (XMLFile.TryParseXmlDate(x.SelectSingleNode("ngayThem")?.InnerText, out DateTime tempNgayThem))
                    ngayThemDate = tempNgayThem;

                string ngaySuaText = x.SelectSingleNode("ngaySua")?.InnerText;
                if (!string.IsNullOrEmpty(ngaySuaText) && XMLFile.TryParseXmlDate(ngaySuaText, out DateTime tempngaySua) && tempngaySua.Year > 1900)
                    ngaySua = tempngaySua;

                dtvdataGridViewNhanVien.Rows.Add(
                    ++stt,
                    ma,
                    ten,
                    tenDN,
                    x.SelectSingleNode("matkhau")?.InnerText ?? "",
                    x.SelectSingleNode("LoaiUser")?.InnerText ?? "",
                    ngaysinhDate?.ToString("dd/MM/yyyy") ?? "",
                    x.SelectSingleNode("gioitinh")?.InnerText ?? "",
                    x.SelectSingleNode("email")?.InnerText ?? "",
                    sdt,
                    x.SelectSingleNode("diachi")?.InnerText ?? "",
                    ngayThemDate?.ToString("dd/MM/yyyy") ?? "",
                    x.SelectSingleNode("nguoiThem")?.InnerText ?? "",
                    x.SelectSingleNode("nguoiSua")?.InnerText ?? "",
                    ngaySua?.ToString("dd/MM/yyyy") ?? ""
                );
            }
        }

        void clear()
        {
            txt_ten.Text = "";
            cbb_gioitinh.SelectedIndex = -1;
            cbb_loaiUser.SelectedIndex = 0;
            txt_email.Text = "";
            txt_diachi.Text = "";
            txt_sdt.Text = "";
            ngaysinh.Value = DateTime.Now.AddYears(-20);
            txtMatKhau.Clear();
            txtTenDangNhap.Clear();
        }

        private void dtvdataGridViewNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtvdataGridViewNhanVien.Rows[e.RowIndex];
                txt_ten.Text = row.Cells["tenUser"].Value?.ToString() ?? "";
                txtTenDangNhap.Text = row.Cells["tenDN"].Value?.ToString() ?? "";
                txtMatKhau.Text = row.Cells["matkhau"].Value?.ToString() ?? "";

                string roleVal = row.Cells["LoaiUser"].Value?.ToString() ?? "Nhân viên";
                cbb_loaiUser.SelectedItem = roleVal.Equals("Admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "Nhân viên";

                string nsText = row.Cells["ngaysinh"].Value?.ToString() ?? "";
                if (DateTime.TryParseExact(nsText, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime ngaySinh)
                    || XMLFile.TryParseXmlDate(nsText, out ngaySinh))
                {
                    if (ngaySinh >= ngaysinh.MinDate && ngaySinh <= ngaysinh.MaxDate)
                        ngaysinh.Value = ngaySinh;
                }

                if (row.Cells["gioitinh"].Value != null)
                    cbb_gioitinh.SelectedItem = row.Cells["gioitinh"].Value.ToString();

                txt_email.Text = row.Cells["email"].Value?.ToString() ?? "";
                txt_sdt.Text = row.Cells["sdt"].Value?.ToString() ?? "";
                txt_diachi.Text = row.Cells["diachi"].Value?.ToString() ?? "";
            }
        }

        private void QuanLyNhanVien_2_Load(object sender, EventArgs e)
        {
            cbb_gioitinh.Items.Clear();
            cbb_gioitinh.Items.Add("Nam");
            cbb_gioitinh.Items.Add("Nữ");

            cbb_loaiUser.Items.Clear();
            cbb_loaiUser.Items.Add("Nhân viên");
            cbb_loaiUser.Items.Add("Admin");
            cbb_loaiUser.SelectedIndex = 0;

            capNhapBang();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (dtvdataGridViewNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_ten.Text) ||
                string.IsNullOrWhiteSpace(txt_email.Text) ||
                string.IsNullOrWhiteSpace(txt_diachi.Text) ||
                string.IsNullOrWhiteSpace(txt_sdt.Text) ||
                string.IsNullOrWhiteSpace(txtTenDangNhap.Text) ||
                string.IsNullOrWhiteSpace(txtMatKhau.Text) ||
                cbb_gioitinh.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maNhanVien = dtvdataGridViewNhanVien.CurrentRow.Cells["maUser"].Value.ToString();
                string loaiUser = cbb_loaiUser.SelectedItem?.ToString() ?? "Nhân viên";
                NhanVien nv = new NhanVien();
                bool isUpdated = nv.suaThongTin(
                    maNhanVien,
                    txt_ten.Text.Trim(),
                    txtTenDangNhap.Text.Trim(),
                    txtMatKhau.Text.Trim(),
                    ngaysinh.Value.ToString("yyyy-MM-dd"),
                    cbb_gioitinh.SelectedItem.ToString(),
                    txt_diachi.Text.Trim(),
                    txt_email.Text.Trim(),
                    txt_sdt.Text.Trim(),
                    loaiUser
                );

                if (isUpdated)
                {
                    MessageBox.Show("Đã sửa thông tin thành công.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clear();
                    capNhapBang(textBoxTimKiem.Text);
                }
                else
                {
                    MessageBox.Show("Sửa thông tin thất bại.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (dtvdataGridViewNhanVien.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    NhanVien nv = new NhanVien();
                    string maUser = dtvdataGridViewNhanVien.CurrentRow.Cells["maUser"].Value.ToString();
                    if (nv.xoaThongTin(maUser))
                    {
                        MessageBox.Show("Đã xóa thông tin nhân viên thành công.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    capNhapBang(textBoxTimKiem.Text);
                    clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_them_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_ten.Text) ||
                string.IsNullOrWhiteSpace(txtTenDangNhap.Text) ||
                string.IsNullOrWhiteSpace(txtMatKhau.Text) ||
                string.IsNullOrWhiteSpace(txt_diachi.Text) ||
                string.IsNullOrWhiteSpace(txt_email.Text) ||
                string.IsNullOrWhiteSpace(txt_sdt.Text) ||
                cbb_gioitinh.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string loaiUser = cbb_loaiUser.SelectedItem?.ToString() ?? "Nhân viên";
                string nguoiThem = Application.UserAppDataRegistry.GetValue("UserName")?.ToString() ?? "Đỗ Thị Thùy Trang";

                NhanVien nv = new NhanVien();
                bool isAdded = nv.themNhanVien(
                    txt_ten.Text.Trim(),
                    ngaysinh.Value.ToString("yyyy-MM-dd"),
                    cbb_gioitinh.SelectedItem.ToString(),
                    txt_diachi.Text.Trim(),
                    txt_email.Text.Trim(),
                    txt_sdt.Text.Trim(),
                    txtTenDangNhap.Text.Trim(),
                    txtMatKhau.Text.Trim(),
                    loaiUser,
                    nguoiThem);

                if (isAdded)
                {
                    MessageBox.Show("Thêm nhân viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    capNhapBang(textBoxTimKiem.Text);
                    clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonTimKiemNhanVien_Click(object sender, EventArgs e)
        {
            capNhapBang(textBoxTimKiem.Text);
        }

        private void textBoxTimKiem_TextChanged(object sender, EventArgs e)
        {
            capNhapBang(textBoxTimKiem.Text);
        }
    }
}
