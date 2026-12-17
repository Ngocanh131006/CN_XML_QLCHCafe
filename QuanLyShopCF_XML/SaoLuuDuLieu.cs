using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyShopCF_XML
{
    public partial class SaoLuuDuLieu : Form
    {
        private readonly ConvertData convertData = new ConvertData();
        private readonly XmlToolsService xmlService = new XmlToolsService();

        private readonly (string Label, string XmlFile, string XPath)[] _sampleQueries =
        {
            ("Thức uống có giá từ 30.000 VNĐ trở lên", "ThucUong.xml", "/ThucUongs/ThucUong[gia >= 30000]"),
            ("Thức uống thuộc danh mục Cà phê (DM001)", "ThucUong.xml", "/ThucUongs/ThucUong[maDM='DM001']"),
            ("Thức uống đang khóa do hết nguyên liệu", "ThucUong.xml", "/ThucUongs/ThucUong[trangThai='Hết nguyên liệu']"),
            ("Tất cả nhân viên nữ", "Users.xml", "/Userss/Users[gioitinh='Nữ']"),
            ("Tài khoản Quản trị viên (Admin)", "Users.xml", "/Userss/Users[LoaiUser='Admin']"),
            ("Các hóa đơn đã hoàn thành", "HoaDon.xml", "/HoaDons/HoaDon[tinhTrang='Hoàn thành']"),
            ("Chi tiết hóa đơn mua từ 2 ly trở lên", "ChiTietHoaDon.xml", "/ChiTietHoaDons/ChiTietHoaDon[soluong >= 2]"),
            ("Công thức khách quen có Caffeine >= 100mg", "CustomDrinks.xml", "/CustomDrinks/CustomDrink[DinhDuong/TongCaffeine >= 100]"),
            ("Công thức khách quen có Topping Kem cheese", "CustomDrinks.xml", "/CustomDrinks/CustomDrink[Toppings/Topping[@ma='KEM']]"),
            ("Tất cả danh mục thức uống", "DanhMucThucUong.xml", "/DanhMucThucUongs/DanhMucThucUong")
        };

        public SaoLuuDuLieu()
        {
            InitializeComponent();
            ThemeHelper.StyleCard(panelBackupCard);
            ThemeHelper.StyleCard(panelCardXmlToSql);
            ThemeHelper.StyleCard(panelCardSqlToXml);
            ThemeHelper.StyleCard(panelXsdCard);
            ThemeHelper.StyleCard(panelXsltCard);
            ThemeHelper.StyleCard(panelXPathCard);
            ThemeHelper.StyleGrid(dgvXsdResult);
            ThemeHelper.StyleGrid(dgvXPathResult);

            picXmlToSql.Image = ThemeHelper.CreateDatabaseSyncIcon(true, 96);
            picSqlToXml.Image = ThemeHelper.CreateDatabaseSyncIcon(false, 96);

            ThemeHelper.StyleButton(btnXmlToSql, ThemeHelper.AccentBlue, Color.White);
            ThemeHelper.StyleButton(btnSqlToXml, ThemeHelper.AccentMatcha, Color.White);
            ThemeHelper.StyleButton(btnValidateAllXsd, ThemeHelper.AccentMatcha, Color.White);
            ThemeHelper.StyleButton(btnExportMenuXslt, ThemeHelper.PrimaryCoffee, Color.White);
            ThemeHelper.StyleButton(btnExportHoaDonXslt, ThemeHelper.AccentBlue, Color.White);
            ThemeHelper.StyleButton(btnRunXPath, ThemeHelper.PrimaryCoffee, Color.White);
        }

        private void SaoLuuDuLieu_Load(object sender, EventArgs e)
        {
            txtConnectionString.Text = convertData.ConnectionString;

            cbbXmlFile.Items.Clear();
            foreach (var ent in XmlToolsService.XmlEntities)
                cbbXmlFile.Items.Add(ent.XmlName);
            if (cbbXmlFile.Items.Count > 0) cbbXmlFile.SelectedIndex = 2;

            cbbSampleXPath.Items.Clear();
            foreach (var q in _sampleQueries)
                cbbSampleXPath.Items.Add($"[Mẫu] {q.Label}");
            if (cbbSampleXPath.Items.Count > 0) cbbSampleXPath.SelectedIndex = 0;

            RunXsdValidation();
        }

        private void xml_to_sql_Click(object sender, EventArgs e)
        {
            convertData.ConnectionString = txtConnectionString.Text.Trim();
            Cursor = Cursors.WaitCursor;
            try
            {
                if (convertData.TryBackUpData(out string err))
                {
                    MessageBox.Show("Đã sao lưu toàn bộ dữ liệu XML lên SQL Server thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Không thể kết nối SQL Server.\nChi tiết: " + err +
                        "\n\nHãy đảm bảo đã chạy script Database\\QUANLICAFE.sql và nhập đúng Data Source ở ô phía trên.",
                        "Lỗi kết nối SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void sql_to_xml_Click(object sender, EventArgs e)
        {
            convertData.ConnectionString = txtConnectionString.Text.Trim();
            Cursor = Cursors.WaitCursor;
            try
            {
                if (convertData.TryRestoreData(out string err))
                {
                    MessageBox.Show("Đã khôi phục dữ liệu từ SQL Server sang XML thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RunXsdValidation();
                }
                else
                {
                    MessageBox.Show(
                        "Không thể khôi phục từ SQL Server.\nChi tiết: " + err +
                        "\n\nHãy đảm bảo đã chạy script Database\\QUANLICAFE.sql và nhập đúng Data Source ở ô phía trên.",
                        "Lỗi kết nối SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void RunXsdValidation()
        {
            List<XsdValidationResult> results = xmlService.ValidateAllXmlFiles();
            dgvXsdResult.Rows.Clear();
            dgvXsdResult.Columns.Clear();
            dgvXsdResult.Columns.Add("xml", "Tệp XML");
            dgvXsdResult.Columns.Add("xsd", "Lược đồ XSD");
            dgvXsdResult.Columns.Add("count", "Số bản ghi");
            dgvXsdResult.Columns.Add("status", "Trạng thái");
            dgvXsdResult.Columns.Add("detail", "Chi tiết kiểm tra");

            int validCount = 0;
            foreach (var r in results)
            {
                if (r.IsValid) validCount++;
                string statusText = r.IsValid ? "✓ Hợp lệ (Valid)" : "✗ Lỗi lược đồ";
                string detailText = r.IsValid ? "Cấu trúc khớp 100% với XSD Schema" : string.Join(" | ", r.Errors);
                int idx = dgvXsdResult.Rows.Add(r.XmlFile, r.XsdFile, r.RecordCount, statusText, detailText);
                dgvXsdResult.Rows[idx].Cells["status"].Style.ForeColor = r.IsValid ? ThemeHelper.AccentMatcha : ThemeHelper.DangerCoral;
                dgvXsdResult.Rows[idx].Cells["status"].Style.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }

            lblXsdSummary.Text = $"Kết quả kiểm tra XSD: {validCount}/{results.Count} tập tin XML hợp lệ";
            lblXsdSummary.ForeColor = validCount == results.Count ? ThemeHelper.AccentMatcha : ThemeHelper.DangerCoral;
        }

        private void btnValidateAllXsd_Click(object sender, EventArgs e)
        {
            RunXsdValidation();
            MessageBox.Show(lblXsdSummary.Text, "Kiểm tra XML Schema (XSD)", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExportMenuXslt_Click(object sender, EventArgs e)
        {
            try
            {
                string outFile = Path.Combine(Path.GetTempPath(), $"ThucDon_AT206Coffee_{DateTime.Now:yyyyMMdd_HHmmss}.html");
                xmlService.TransformXmlToHtml("ThucUong.xml", "Templates\\ThucDon.xslt", outFile);
                Process.Start(new ProcessStartInfo(outFile) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chuyển đổi XSLT: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportHoaDonXslt_Click(object sender, EventArgs e)
        {
            try
            {
                string outFile = Path.Combine(Path.GetTempPath(), $"BaoCaoHoaDon_{DateTime.Now:yyyyMMdd_HHmmss}.html");
                xmlService.TransformXmlToHtml("HoaDon.xml", "Templates\\BaoCaoHoaDon.xslt", outFile);
                Process.Start(new ProcessStartInfo(outFile) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chuyển đổi XSLT: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbbSampleXPath_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = cbbSampleXPath.SelectedIndex;
            if (idx >= 0 && idx < _sampleQueries.Length)
            {
                var q = _sampleQueries[idx];
                cbbXmlFile.SelectedItem = q.XmlFile;
                txtXPath.Text = q.XPath;
            }
        }

        private void btnRunXPath_Click(object sender, EventArgs e)
        {
            try
            {
                string xmlFile = cbbXmlFile.SelectedItem?.ToString();
                string xpath = txtXPath.Text.Trim();
                if (string.IsNullOrEmpty(xmlFile) || string.IsNullOrEmpty(xpath))
                {
                    MessageBox.Show("Vui lòng chọn tệp XML và nhập biểu thức XPath.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable dt = xmlService.ExecuteXPathQuery(xmlFile, xpath, out int matchCount);
                dgvXPathResult.DataSource = dt;
                lblXPathCount.Text = $"Tìm thấy {matchCount} node khớp biểu thức \"{xpath}\" trong {xmlFile}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Biểu thức XPath không hợp lệ:\n" + ex.Message, "Lỗi XPath", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
