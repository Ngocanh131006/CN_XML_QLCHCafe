using QuanLyShopCF_XML.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;

namespace QuanLyShopCF_XML
{
    public partial class QuanLyDanhMuc : Form
    {
        private readonly XMLFile XmlFile = new XMLFile();
        private int stt = 0;

        public QuanLyDanhMuc()
        {
            InitializeComponent();
            ThemeHelper.StyleCard(panelInput);
            ThemeHelper.StyleCard(panelTableCard);
            ThemeHelper.StyleGrid(dtvdataGridViewDanhMuc);

            ThemeHelper.StyleButton(btn_them, ThemeHelper.AccentMatcha, Color.White);
            ThemeHelper.StyleButton(btn_sua, ThemeHelper.PrimaryCoffee, Color.White);
            ThemeHelper.StyleButton(btn_xoa, ThemeHelper.DangerCoral, Color.White);
            ThemeHelper.StyleOutlineButton(btn_lammoi, ThemeHelper.PrimaryCoffee);
        }

        void LoadBang(string keyword = "")
        {
            stt = 0;
            dtvdataGridViewDanhMuc.Rows.Clear();
            dtvdataGridViewDanhMuc.Columns.Clear();
            dtvdataGridViewDanhMuc.Columns.Add("STT", "STT");
            dtvdataGridViewDanhMuc.Columns.Add("maDM", "Mã DM");
            dtvdataGridViewDanhMuc.Columns.Add("tenDM", "Tên danh mục");
            dtvdataGridViewDanhMuc.Columns.Add("mota", "Mô tả");
            dtvdataGridViewDanhMuc.Columns.Add("soMon", "Số món");
            dtvdataGridViewDanhMuc.Columns.Add("ngayThem", "Ngày thêm");
            dtvdataGridViewDanhMuc.Columns.Add("nguoiThem", "Người thêm");
            dtvdataGridViewDanhMuc.Columns.Add("ngaySua", "Ngày sửa");
            dtvdataGridViewDanhMuc.Columns.Add("nguoiSua", "Người sửa");
            dtvdataGridViewDanhMuc.Columns["STT"].FillWeight = 35;
            dtvdataGridViewDanhMuc.Columns["soMon"].FillWeight = 55;

            // Count drinks per category
            var drinkCounts = new Dictionary<string, int>();
            XmlDocument tuDoc = XmlFile.getXmlDocument("ThucUong.xml");
            XmlNodeList tuNodes = tuDoc.SelectNodes("/ThucUongs/ThucUong");
            if (tuNodes != null)
            {
                foreach (XmlNode tu in tuNodes)
                {
                    string dm = tu["maDM"]?.InnerText ?? "";
                    drinkCounts[dm] = (drinkCounts.ContainsKey(dm) ? drinkCounts[dm] : 0) + 1;
                }
            }

            XmlDocument XDoc = XmlFile.getXmlDocument("DanhMucThucUong.xml");
            XmlNodeList nodeList = XDoc.SelectNodes("/DanhMucThucUongs/DanhMucThucUong");
            if (nodeList == null) return;

            string kw = (keyword ?? "").Trim().ToLowerInvariant();
            foreach (XmlNode x in nodeList)
            {
                string maDM = x["maDM"]?.InnerText ?? "";
                string tenDM = x["tenDM"]?.InnerText ?? "";
                string mota = x["mota"]?.InnerText ?? "";

                if (!string.IsNullOrEmpty(kw) &&
                    !maDM.ToLowerInvariant().Contains(kw) &&
                    !tenDM.ToLowerInvariant().Contains(kw) &&
                    !mota.ToLowerInvariant().Contains(kw))
                {
                    continue;
                }

                DateTime ngayThemDate = DateTime.MinValue;
                XMLFile.TryParseXmlDate(x.SelectSingleNode("ngayThem")?.InnerText, out ngayThemDate);

                DateTime ngaySuaDate = DateTime.MinValue;
                XMLFile.TryParseXmlDate(x.SelectSingleNode("ngaySua")?.InnerText, out ngaySuaDate);

                int count = drinkCounts.ContainsKey(maDM) ? drinkCounts[maDM] : 0;

                dtvdataGridViewDanhMuc.Rows.Add(++stt,
                    maDM,
                    tenDM,
                    mota,
                    count + " món",
                    ngayThemDate.Year <= 1900 ? "" : ngayThemDate.ToString("dd/MM/yyyy"),
                    x["nguoiThem"]?.InnerText ?? "",
                    ngaySuaDate.Year <= 1900 ? "" : ngaySuaDate.ToString("dd/MM/yyyy"),
                    x["nguoiSua"]?.InnerText ?? "");
            }
        }

        private void QuanLyDanhMuc_Load(object sender, EventArgs e)
        {
            LoadBang();
        }

        private void dtvdataGridViewDanhMuc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtvdataGridViewDanhMuc.Rows[e.RowIndex];
                txt_ten.Text = row.Cells["tenDM"].Value?.ToString() ?? "";
                txt_mota.Text = row.Cells["mota"].Value?.ToString() ?? "";
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txt_ten.Text) || string.IsNullOrWhiteSpace(txt_mota.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin danh mục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DanhMucThucUong danhMucThucUong = new DanhMucThucUong();
                if (danhMucThucUong.ThemDanhMuc(txt_ten.Text.Trim(), txt_mota.Text.Trim()))
                {
                    MessageBox.Show("Thêm danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBang(txtTimDanhMuc.Text);
                    clear();
                }
                else
                {
                    MessageBox.Show("Lỗi khi thêm danh mục!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void clear()
        {
            txt_ten.Clear();
            txt_mota.Clear();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtvdataGridViewDanhMuc.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn danh mục cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txt_ten.Text) || string.IsNullOrWhiteSpace(txt_mota.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin danh mục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maDanhMuc = dtvdataGridViewDanhMuc.CurrentRow.Cells["maDM"].Value.ToString();
                DanhMucThucUong danhMucThucUong = new DanhMucThucUong();
                if (danhMucThucUong.SuaThongTin(maDanhMuc, txt_ten.Text.Trim(), txt_mota.Text.Trim()))
                {
                    MessageBox.Show("Sửa danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBang(txtTimDanhMuc.Text);
                    clear();
                }
                else
                {
                    MessageBox.Show("Lỗi khi sửa danh mục!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtvdataGridViewDanhMuc.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn danh mục cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maDanhMuc = dtvdataGridViewDanhMuc.CurrentRow.Cells["maDM"].Value.ToString();
                DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa danh mục này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.Yes)
                {
                    DanhMucThucUong danhMucThucUong = new DanhMucThucUong();
                    if (danhMucThucUong.XoaThongTin(maDanhMuc))
                    {
                        MessageBox.Show("Xóa danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadBang(txtTimDanhMuc.Text);
                        clear();
                    }
                    else
                    {
                        MessageBox.Show("Lỗi khi xóa danh mục!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_lammoi_Click(object sender, EventArgs e)
        {
            txtTimDanhMuc.Clear();
            clear();
            LoadBang();
        }

        private void txtTimDanhMuc_TextChanged(object sender, EventArgs e)
        {
            LoadBang(txtTimDanhMuc.Text);
        }
    }
}
