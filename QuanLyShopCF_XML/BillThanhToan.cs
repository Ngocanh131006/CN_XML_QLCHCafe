using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using PdfFont = iTextSharp.text.Font;

namespace QuanLyShopCF_XML
{
    public partial class BillThanhToan : Form
    {
        private double tamTinh = 0;
        private double thanhTien = 0;
        private readonly double _discountPercent;
        private readonly double _customerCash;
        private readonly XMLFile XmlFile = new XMLFile();
        private string mahoadon;
        private string ghichu = "Không có ghi chú";
        private string ngayTao = "";
        private string maUser = "AD001";
        private string tenNhanVien = "Đỗ Thị Thùy Trang";

        public BillThanhToan() : this(null, 0, 0)
        {
        }

        public BillThanhToan(string maHD, double discountPercent = 0, double customerCash = 0)
        {
            InitializeComponent();
            mahoadon = maHD;
            _discountPercent = discountPercent;
            _customerCash = customerCash;
            this.StartPosition = FormStartPosition.CenterScreen;
            pictureBoxTopBanner.Image = ThemeHelper.CreateCoffeeBanner(780, 40);
            ThemeHelper.StyleGrid(dataGridViewThucUong);
            ThemeHelper.StyleButton(buttonInBill, ThemeHelper.PrimaryCoffee, Color.White);
        }

        void LoadBangCTHD(string mahd)
        {
            tamTinh = 0;
            XmlDocument XDoc1 = XmlFile.getXmlDocument("ThucUong.xml");
            XmlNodeList nodeList1 = XDoc1.SelectNodes("/ThucUongs/ThucUong");
            int stt = 0;

            dataGridViewThucUong.Rows.Clear();
            dataGridViewThucUong.Columns.Clear();
            dataGridViewThucUong.Columns.Add("stt", "STT");
            dataGridViewThucUong.Columns.Add("maCTHD", "Mã CTHD");
            dataGridViewThucUong.Columns.Add("tenTU", "Tên thức uống");
            dataGridViewThucUong.Columns.Add("soluong", "SL");
            dataGridViewThucUong.Columns.Add("gia", "Đơn giá");
            dataGridViewThucUong.Columns.Add("tongTien", "Thành tiền");
            dataGridViewThucUong.Columns["stt"].FillWeight = 30;
            dataGridViewThucUong.Columns["soluong"].FillWeight = 35;

            XmlDocument XDoc = XmlFile.getXmlDocument("ChiTietHoaDon.xml");
            XmlNodeList nodeList = XDoc.SelectNodes("/ChiTietHoaDons/ChiTietHoaDon[maHD='" + mahd + "']");

            XmlDocument XDocHoaDon = XmlFile.getXmlDocument("HoaDon.xml");
            XmlNode hoaDonNode = XDocHoaDon.SelectSingleNode("/HoaDons/HoaDon[maHD='" + mahd + "']");

            if (hoaDonNode != null)
            {
                string rawNote = hoaDonNode.SelectSingleNode("ghiChu")?.InnerText;
                ghichu = !string.IsNullOrWhiteSpace(rawNote) ? rawNote : "Không có ghi chú";
                ngayTao = hoaDonNode.SelectSingleNode("ngaytao")?.InnerText ?? DateTime.Now.ToString("G");
                maUser = hoaDonNode.SelectSingleNode("maUser")?.InnerText ?? "AD001";

                XmlDocument XDocNhanVien = XmlFile.getXmlDocument("Users.xml");
                XmlNode nvNode = XDocNhanVien.SelectSingleNode("/Userss/Users[maUser='" + maUser + "']");
                tenNhanVien = nvNode?.SelectSingleNode("tenUser")?.InnerText ?? "Đỗ Thị Thùy Trang";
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
                            double lineTotal = soluong * gia;
                            tamTinh += lineTotal;

                            dataGridViewThucUong.Rows.Add(++stt,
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

            double discountVal = tamTinh * _discountPercent / 100.0;
            thanhTien = Math.Max(0, tamTinh - discountVal);

            lblTamTinhBill.Text = $"Tạm tính: {XMLFile.FormatVnd(tamTinh)}";
            lblGiamGiaBill.Text = _discountPercent > 0
                ? $"Giảm giá ({_discountPercent:0}%): -{XMLFile.FormatVnd(discountVal)}"
                : "Giảm giá: 0 VNĐ";
            labelThanhTien.Text = $"Thành tiền: {XMLFile.FormatVnd(thanhTien)}";

            if (_customerCash > 0)
            {
                double change = Math.Max(0, _customerCash - thanhTien);
                lblKhachDuaBill.Text = $"Khách đưa: {XMLFile.FormatVnd(_customerCash)}\r\nTiền thừa: {XMLFile.FormatVnd(change)}";
            }
            else
            {
                lblKhachDuaBill.Text = "Hình thức: Tiền mặt / Chuyển khoản QR";
            }

            labelGhiChu.Text = "Ghi chú:\r\n" + ghichu;
            labelGioVao.Text = "Ngày tạo: " + (XMLFile.TryParseXmlDate(ngayTao, out DateTime parsed)
                ? parsed.ToString("dd/MM/yyyy HH:mm:ss")
                : DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            txtNhanVien.Text = "Nhân viên: " + tenNhanVien;

            picQrCode.Image?.Dispose();
            picQrCode.Image = ThemeHelper.CreateOrderVietQrBitmap(mahd, (decimal)thanhTien, 130);
            lblQrCaption.Text = $"VietQR · AT206 {mahd}\n(Nhấn để phóng to)";
        }

        private void picQrCode_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(mahoadon))
            {
                ThemeHelper.ShowOrderQrDialog(this, mahoadon, (decimal)thanhTien, false);
            }
        }

        string LoadMHD()
        {
            XDocument doc = XDocument.Load(XMLFile.GetPath("HoaDon.xml"));
            return (string)doc.Descendants("maHD").LastOrDefault();
        }

        private void BillThanhToan_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(mahoadon))
                mahoadon = LoadMHD();

            LoadBangCTHD(mahoadon);
            labelHoaDon.Text = "Mã hóa đơn: " + (mahoadon ?? "");
            labelGioIn.Text = "Giờ in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void buttonInBill_Click_1(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF Files|*.pdf";
                saveFileDialog.Title = "Chọn nơi lưu file PDF";
                saveFileDialog.FileName = $"Bill_{mahoadon}.pdf";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToPDF(saveFileDialog.FileName);
                }
            }
        }

        internal static BaseFont GetVietnameseBaseFont()
        {
            string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            string[] candidates = { "times.ttf", "arial.ttf", "tahoma.ttf", "segoeui.ttf" };
            foreach (string file in candidates)
            {
                string path = Path.Combine(fontsFolder, file);
                if (File.Exists(path))
                    return BaseFont.CreateFont(path, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
            }
            return BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
        }

        private void ExportToPDF(string filePath)
        {
            Document doc = new Document(PageSize.A4);
            bool success = false;
            try
            {
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();

                BaseFont baseFont = GetVietnameseBaseFont();
                PdfFont infoFont1 = new PdfFont(baseFont, 20, PdfFont.BOLD);
                PdfFont infoFont = new PdfFont(baseFont, 12);

                doc.Add(new Paragraph("AT.206 Coffee", infoFont1) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("HÓA ĐƠN THANH TOÁN", infoFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("Địa chỉ: 48 Cao Thắng, Thanh Bình, Hải Châu, Đà Nẵng", infoFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("Điện thoại: 0836511567 · Vietcombank: 09867538395", infoFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Chunk("\n"));

                doc.Add(new Paragraph($"Mã Hóa Đơn: {mahoadon}", infoFont) { IndentationLeft = 20f });
                doc.Add(new Paragraph($"Ngày Tạo: {DateTime.Now:dd/MM/yyyy HH:mm:ss}", infoFont) { IndentationLeft = 20f });
                doc.Add(new Paragraph($"Nhân Viên: {tenNhanVien}", infoFont) { IndentationLeft = 20f });
                doc.Add(new Paragraph($"Ghi Chú: {ghichu}", infoFont) { IndentationLeft = 20f });
                doc.Add(new Chunk("\n"));

                PdfPTable table = new PdfPTable(dataGridViewThucUong.ColumnCount)
                {
                    WidthPercentage = 100,
                    HorizontalAlignment = Element.ALIGN_CENTER
                };

                foreach (DataGridViewColumn column in dataGridViewThucUong.Columns)
                {
                    table.AddCell(new PdfPCell(new Phrase(column.HeaderText, infoFont))
                    {
                        BackgroundColor = BaseColor.LIGHT_GRAY,
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Padding = 5
                    });
                }

                foreach (DataGridViewRow row in dataGridViewThucUong.Rows)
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
                doc.Add(new Paragraph($"\nTạm tính: {XMLFile.FormatVnd(tamTinh)}", infoFont) { Alignment = Element.ALIGN_RIGHT });
                if (_discountPercent > 0)
                    doc.Add(new Paragraph($"Giảm giá ({_discountPercent:0}%): -{XMLFile.FormatVnd(tamTinh - thanhTien)}", infoFont) { Alignment = Element.ALIGN_RIGHT });
                doc.Add(new Paragraph($"Thành tiền: {XMLFile.FormatVnd(thanhTien)}", new PdfFont(baseFont, 13, PdfFont.BOLD)) { Alignment = Element.ALIGN_RIGHT });
                if (_customerCash > 0)
                {
                    doc.Add(new Paragraph($"Tiền khách đưa: {XMLFile.FormatVnd(_customerCash)}", infoFont) { Alignment = Element.ALIGN_RIGHT });
                    doc.Add(new Paragraph($"Tiền thừa: {XMLFile.FormatVnd(Math.Max(0, _customerCash - thanhTien))}", infoFont) { Alignment = Element.ALIGN_RIGHT });
                }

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
    }
}
