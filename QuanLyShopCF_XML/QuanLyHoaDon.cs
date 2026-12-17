using iTextSharp.text;
using iTextSharp.text.pdf;
using QuanLyShopCF_XML.Model;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using PdfFont = iTextSharp.text.Font;

namespace QuanLyShopCF_XML
{
    public partial class QuanLyHoaDon : Form
    {
        private readonly XMLFile XmlFile = new XMLFile();
        private double thanhTien = 0;
        private string trangThai = "";
        private string mahoadon = "";
        private string ghichu = "";
        private string ngayTao = "";
        private string maUser = "";
        private string tenNhanVien = "Đỗ Thị Thùy Trang";

        public QuanLyHoaDon()
        {
            InitializeComponent();
            ThemeHelper.StyleCard(panelHoaDon);
            ThemeHelper.StyleCard(panelChiTiet);
            ThemeHelper.StyleGrid(dataGridViewHoaDon);
            ThemeHelper.StyleGrid(dataGridViewChiTietHoaDon);

            ThemeHelper.StyleButton(btnXuatBaoCaoXslt, ThemeHelper.AccentBlue, Color.White);
            ThemeHelper.StyleButton(btnCapNhatTrangThai, ThemeHelper.AccentMatcha, Color.White);
            ThemeHelper.StyleOutlineButton(btnXemQrHoaDon, ThemeHelper.AccentBlue);
            ThemeHelper.StyleButton(btn_inPhieuThanhToan, ThemeHelper.PrimaryCoffee, Color.White);
        }

        void LoadHoaDon()
        {
            XmlDocument XDoc = XmlFile.getXmlDocument("HoaDon.xml");
            XmlNodeList nodeList = XDoc.SelectNodes("/HoaDons/HoaDon");

            dataGridViewHoaDon.Rows.Clear();
            dataGridViewHoaDon.Columns.Clear();
            dataGridViewHoaDon.Columns.Add("maHD", "Mã HĐ");
            dataGridViewHoaDon.Columns.Add("ngayTao", "Ngày tạo");
            dataGridViewHoaDon.Columns.Add("maUser", "Mã NV");
            dataGridViewHoaDon.Columns.Add("ghiChu", "Ghi chú");
            dataGridViewHoaDon.Columns.Add("tinhTrang", "Trạng thái");
            dataGridViewHoaDon.Columns.Add("nguoiThem", "Người lập");
            dataGridViewHoaDon.Columns.Add("ngaySua", "Ngày sửa");
            dataGridViewHoaDon.Columns.Add("nguoiSua", "Người sửa");

            if (nodeList == null) return;

            string kw = (txtTimHoaDon.Text ?? "").Trim().ToLowerInvariant();
            string statusFilter = cbbLocTrangThai.SelectedItem?.ToString() ?? "Tất cả trạng thái";

            foreach (XmlNode x in nodeList)
            {
                string maHD = x.SelectSingleNode("maHD")?.InnerText ?? "";
                string ngayTaoRaw = x.SelectSingleNode("ngaytao")?.InnerText ?? "";
                string maUserVal = x.SelectSingleNode("maUser")?.InnerText ?? "";
                string ghiChuVal = x.SelectSingleNode("ghiChu")?.InnerText ?? "";
                string tinhTrangVal = x.SelectSingleNode("tinhTrang")?.InnerText ?? "";
                string nguoiThemVal = x.SelectSingleNode("nguoiThem")?.InnerText ?? "";
                string ngaySuaRaw = x.SelectSingleNode("ngaySua")?.InnerText ?? "";
                string nguoiSuaVal = x.SelectSingleNode("nguoiSua")?.InnerText ?? "";

                if (statusFilter != "Tất cả trạng thái" && !tinhTrangVal.Equals(statusFilter, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!string.IsNullOrEmpty(kw) &&
                    !maHD.ToLowerInvariant().Contains(kw) &&
                    !maUserVal.ToLowerInvariant().Contains(kw) &&
                    !ghiChuVal.ToLowerInvariant().Contains(kw))
                    continue;

                string ngayTaoDisp = XMLFile.TryParseXmlDate(ngayTaoRaw, out DateTime dt1) ? dt1.ToString("dd/MM/yyyy HH:mm") : ngayTaoRaw;
                string ngaySuaDisp = XMLFile.TryParseXmlDate(ngaySuaRaw, out DateTime dt2) && dt2.Year > 1900 ? dt2.ToString("dd/MM/yyyy HH:mm") : "";

                dataGridViewHoaDon.Rows.Add(maHD, ngayTaoDisp, maUserVal, ghiChuVal, tinhTrangVal, nguoiThemVal, ngaySuaDisp, nguoiSuaVal);
            }
        }

        private void QuanLyHoaDon_Load(object sender, EventArgs e)
        {
            cbbLocTrangThai.Items.Clear();
            cbbLocTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang xử lý", "Đang giao hàng", "Hoàn thành", "Đã hủy" });
            cbbLocTrangThai.SelectedIndex = 0;

            cbbDoiTrangThai.Items.Clear();
            cbbDoiTrangThai.Items.AddRange(new object[] { "Đang xử lý", "Đang giao hàng", "Hoàn thành", "Đã hủy" });
            cbbDoiTrangThai.SelectedIndex = 2;

            LoadHoaDon();

            if (dataGridViewHoaDon.Rows.Count > 0)
            {
                mahoadon = dataGridViewHoaDon.Rows[0].Cells["maHD"].Value?.ToString() ?? "";
                LoadBangCTHD(mahoadon);
            }
        }

        void LoadBangCTHD(string mahd)
        {
            thanhTien = 0;
            XmlDocument XDoc1 = XmlFile.getXmlDocument("ThucUong.xml");
            XmlNodeList nodeList1 = XDoc1.SelectNodes("/ThucUongs/ThucUong");
            int stt = 0;

            dataGridViewChiTietHoaDon.Rows.Clear();
            dataGridViewChiTietHoaDon.Columns.Clear();
            dataGridViewChiTietHoaDon.Columns.Add("stt", "STT");
            dataGridViewChiTietHoaDon.Columns.Add("maCTHD", "Mã CTHD");
            dataGridViewChiTietHoaDon.Columns.Add("maTU", "Mã TU");
            dataGridViewChiTietHoaDon.Columns.Add("tenTU", "Tên thức uống");
            dataGridViewChiTietHoaDon.Columns.Add("soluong", "Số lượng");
            dataGridViewChiTietHoaDon.Columns.Add("gia", "Đơn giá");
            dataGridViewChiTietHoaDon.Columns.Add("tongTien", "Tổng tiền");
            dataGridViewChiTietHoaDon.Columns["stt"].FillWeight = 30;

            XmlDocument XDoc = XmlFile.getXmlDocument("ChiTietHoaDon.xml");
            XmlNodeList nodeList = XDoc.SelectNodes("/ChiTietHoaDons/ChiTietHoaDon[maHD='" + mahd + "']");

            XmlDocument XDocHoaDon = XmlFile.getXmlDocument("HoaDon.xml");
            XmlNode hoaDonNode = XDocHoaDon.SelectSingleNode("/HoaDons/HoaDon[maHD='" + mahd + "']");

            if (hoaDonNode != null)
            {
                string rawNote = hoaDonNode.SelectSingleNode("ghiChu")?.InnerText;
                ghichu = !string.IsNullOrWhiteSpace(rawNote) ? rawNote : "Không có ghi chú";
                trangThai = hoaDonNode.SelectSingleNode("tinhTrang")?.InnerText ?? "Đang xử lý";
                ngayTao = hoaDonNode.SelectSingleNode("ngaytao")?.InnerText ?? DateTime.Now.ToString("G");
                maUser = hoaDonNode.SelectSingleNode("maUser")?.InnerText ?? "AD001";

                XmlDocument XDocNhanVien = XmlFile.getXmlDocument("Users.xml");
                XmlNode nvNode = XDocNhanVien.SelectSingleNode("/Userss/Users[maUser='" + maUser + "']");
                tenNhanVien = nvNode?.SelectSingleNode("tenUser")?.InnerText ?? "Đỗ Thị Thùy Trang";

                cbbDoiTrangThai.SelectedItem = trangThai;
            }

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
                            double tongTien = soluong * gia;
                            thanhTien += tongTien;

                            dataGridViewChiTietHoaDon.Rows.Add(++stt,
                                x.SelectSingleNode("maCTHD")?.InnerText ?? "",
                                maTU,
                                tenTU,
                                soluong,
                                XMLFile.FormatVnd(gia),
                                XMLFile.FormatVnd(tongTien));
                            break;
                        }
                    }
                }
            }

            lblThongTinCTHD.Text = $"Chi tiết hóa đơn: {mahd}";
            labelThanhTien.Text = "Thành tiền: " + XMLFile.FormatVnd(thanhTien);
            labelGhiChu.Text = "Ghi chú: " + ghichu;
            lb_trangThai.Text = "Trạng thái đơn hàng: " + trangThai;
        }

        private void dataGridViewHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maHD = dataGridViewHoaDon.Rows[e.RowIndex].Cells["maHD"].Value?.ToString();
                if (!string.IsNullOrEmpty(maHD))
                {
                    mahoadon = maHD;
                    LoadBangCTHD(maHD);
                }
            }
        }

        private void btnCapNhatTrangThai_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(mahoadon) || cbbDoiTrangThai.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần đổi trạng thái!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newStatus = cbbDoiTrangThai.SelectedItem.ToString();
            HoaDon hd = new HoaDon();
            if (hd.CapNhat(mahoadon, "", newStatus))
            {
                MessageBox.Show($"Đã cập nhật trạng thái hóa đơn {mahoadon} thành \"{newStatus}\".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadHoaDon();
                LoadBangCTHD(mahoadon);
            }
        }

        private void btnXuatBaoCaoXslt_Click(object sender, EventArgs e)
        {
            try
            {
                string outFile = Path.Combine(Path.GetTempPath(), $"BaoCaoHoaDon_{DateTime.Now:yyyyMMdd_HHmmss}.html");
                XmlToolsService service = new XmlToolsService();
                service.TransformXmlToHtml("HoaDon.xml", "Templates\\BaoCaoHoaDon.xslt", outFile);
                Process.Start(new ProcessStartInfo(outFile) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất báo cáo XSLT: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_inPhieuThanhToan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(mahoadon))
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để in phiếu thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF Files|*.pdf";
                saveFileDialog.Title = "Chọn nơi lưu file PDF";
                saveFileDialog.FileName = $"HoaDon_{mahoadon}.pdf";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToPDF(saveFileDialog.FileName);
                }
            }
        }

        private void btnXemQrHoaDon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(mahoadon) || thanhTien <= 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn có món để xem mã QR thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ThemeHelper.ShowOrderQrDialog(this, mahoadon, (decimal)thanhTien, false);
        }

        private void ExportToPDF(string filePath)
        {
            Document doc = new Document(PageSize.A4);
            bool success = false;
            try
            {
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();

                BaseFont baseFont = BillThanhToan.GetVietnameseBaseFont();
                PdfFont infoFont1 = new PdfFont(baseFont, 20, PdfFont.BOLD);
                PdfFont infoFont = new PdfFont(baseFont, 12);

                doc.Add(new Paragraph("AT.206 Coffee", infoFont1) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("HÓA ĐƠN THANH TOÁN", infoFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("Địa chỉ: 48 Cao Thắng, Thanh Bình, Hải Châu, Đà Nẵng", infoFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("Điện thoại: 0836511567 · Vietcombank: 09867538395", infoFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Chunk("\n"));

                string ngayTaoDisplay = XMLFile.TryParseXmlDate(ngayTao, out DateTime parsedDate)
                    ? parsedDate.ToString("dd/MM/yyyy HH:mm:ss")
                    : DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

                doc.Add(new Paragraph($"Mã Hóa Đơn: {mahoadon}", infoFont) { IndentationLeft = 20f });
                doc.Add(new Paragraph($"Ngày Tạo: {ngayTaoDisplay}", infoFont) { IndentationLeft = 20f });
                doc.Add(new Paragraph($"Nhân Viên: {tenNhanVien}", infoFont) { IndentationLeft = 20f });
                doc.Add(new Paragraph($"Trạng Thái: {trangThai}", infoFont) { IndentationLeft = 20f });
                doc.Add(new Paragraph($"Ghi Chú: {ghichu}", infoFont) { IndentationLeft = 20f });
                doc.Add(new Chunk("\n"));

                PdfPTable table = new PdfPTable(dataGridViewChiTietHoaDon.ColumnCount)
                {
                    WidthPercentage = 100,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                foreach (DataGridViewColumn column in dataGridViewChiTietHoaDon.Columns)
                {
                    table.AddCell(new PdfPCell(new Phrase(column.HeaderText, infoFont))
                    {
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Padding = 5
                    });
                }

                foreach (DataGridViewRow row in dataGridViewChiTietHoaDon.Rows)
                {
                    if (row.IsNewRow) continue;
                    for (int i = 0; i < row.Cells.Count; i++)
                    {
                        table.AddCell(new PdfPCell(new Phrase(row.Cells[i].Value?.ToString() ?? "", infoFont))
                        {
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            Padding = 5
                        });
                    }
                }

                doc.Add(table);
                doc.Add(new Paragraph($"\nThành Tiền: {XMLFile.FormatVnd(thanhTien)}", new PdfFont(baseFont, 13, PdfFont.BOLD)) { Alignment = Element.ALIGN_RIGHT });
                doc.Add(new Paragraph("\nMã VietQR thanh toán riêng cho đơn hàng " + mahoadon + ":", new PdfFont(baseFont, 11, PdfFont.BOLD)) { Alignment = Element.ALIGN_CENTER });
                string qrPayload = ThemeHelper.BuildVietQrPayload(mahoadon, (decimal)thanhTien);
                BarcodeQRCode pdfQr = new BarcodeQRCode(qrPayload, 130, 130, null);
                iTextSharp.text.Image qrImg = pdfQr.GetImage();
                qrImg.Alignment = Element.ALIGN_CENTER;
                qrImg.ScaleAbsolute(115f, 115f);
                doc.Add(qrImg);
                doc.Add(new Paragraph($"Nội dung CK: AT206 {mahoadon} · Số tiền: {XMLFile.FormatVnd(thanhTien)}", new PdfFont(baseFont, 10)) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("\n---------------------------------------------------------------------------", infoFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("Cảm ơn quý khách đã đến với AT.206 Coffee, hẹn gặp lại!", infoFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph($"Giờ in: {DateTime.Now:dd/MM/yyyy HH:mm:ss}", infoFont) { Alignment = Element.ALIGN_CENTER });
                success = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi tạo PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (doc.IsOpen())
                    doc.Close();
            }

            if (success)
                MessageBox.Show("Xuất file PDF thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FilterChanged(object sender, EventArgs e) => LoadHoaDon();
    }
}
