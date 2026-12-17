using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace QuanLyShopCF_XML.Model
{
    internal class HoaDon
    {
        private readonly string userName = Application.UserAppDataRegistry.GetValue("UserName")?.ToString() ?? "Đỗ Thị Thùy Trang";
        private readonly string maUsers = Application.UserAppDataRegistry.GetValue("UserId")?.ToString() ?? "AD001";
        private readonly XMLFile XmlFile = new XMLFile();
        private readonly ConvertData convertData = new ConvertData();

        private string TaoMa(XmlDocument XDoc)
        {
            XmlNodeList nodes = XDoc.SelectNodes("/HoaDons/HoaDon");
            List<int> ids = new List<int>();
            if (nodes != null)
            {
                foreach (XmlNode n in nodes)
                {
                    string code = n["maHD"]?.InnerText ?? "";
                    if (code.StartsWith("HD") && int.TryParse(code.Substring(2), out int num))
                        ids.Add(num);
                }
            }
            int nextId = ids.Count > 0 ? ids.Max() + 1 : 1;
            return "HD" + nextId.ToString("D3");
        }

        public bool Them()
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("HoaDon.xml");
                XmlElement newHoaDon = XDoc.CreateElement("HoaDon");

                XmlElement maHD = XDoc.CreateElement("maHD");
                XmlElement ngayTao = XDoc.CreateElement("ngaytao");
                XmlElement maUser = XDoc.CreateElement("maUser");
                XmlElement ghiChu = XDoc.CreateElement("ghiChu");
                XmlElement tinhTrang = XDoc.CreateElement("tinhTrang");
                XmlElement nguoiThem = XDoc.CreateElement("nguoiThem");
                XmlElement ngaySua = XDoc.CreateElement("ngaySua");
                XmlElement nguoiSua = XDoc.CreateElement("nguoiSua");

                maHD.InnerText = TaoMa(XDoc);
                ngayTao.InnerText = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss+07:00");
                maUser.InnerText = maUsers;
                ghiChu.InnerText = " ";
                tinhTrang.InnerText = "Đang xử lý";
                nguoiThem.InnerText = userName;
                ngaySua.InnerText = "1900-01-01T00:00:00+07:00";
                nguoiSua.InnerText = string.Empty;

                newHoaDon.AppendChild(maHD);
                newHoaDon.AppendChild(ngayTao);
                newHoaDon.AppendChild(maUser);
                newHoaDon.AppendChild(ghiChu);
                newHoaDon.AppendChild(tinhTrang);
                newHoaDon.AppendChild(nguoiThem);
                newHoaDon.AppendChild(ngaySua);
                newHoaDon.AppendChild(nguoiSua);

                XDoc.DocumentElement.AppendChild(newHoaDon);
                XmlFile.SaveXmlDocument(XDoc, "HoaDon.xml");
                convertData.BackUpData();

                Console.WriteLine($"Thêm hóa đơn {maHD.InnerText} thành công!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi thêm hóa đơn: {ex.Message}");
                return false;
            }
        }

        public bool CapNhat(string maHD, string ghiChuMoi, string tinhTrangMoi)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("HoaDon.xml");
                XmlNode hoaDonNode = XDoc.SelectSingleNode($"/HoaDons/HoaDon[maHD='{maHD}']");

                if (hoaDonNode == null)
                {
                    Console.WriteLine("Hóa đơn không tồn tại.");
                    return false;
                }

                XmlNode ghiChuNode = hoaDonNode.SelectSingleNode("ghiChu");
                XmlNode tinhTrangNode = hoaDonNode.SelectSingleNode("tinhTrang");
                XmlNode nguoiSuaNode = hoaDonNode.SelectSingleNode("nguoiSua");
                XmlNode ngaySuaNode = hoaDonNode.SelectSingleNode("ngaySua");

                if (ghiChuNode != null && !string.IsNullOrEmpty(ghiChuMoi))
                    ghiChuNode.InnerText = ghiChuMoi;
                if (tinhTrangNode != null)
                    tinhTrangNode.InnerText = tinhTrangMoi;
                if (nguoiSuaNode != null)
                    nguoiSuaNode.InnerText = userName;
                if (ngaySuaNode != null)
                    ngaySuaNode.InnerText = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffK");

                XmlFile.SaveXmlDocument(XDoc, "HoaDon.xml");
                convertData.BackUpData();
                Console.WriteLine($"Cập nhật hóa đơn {maHD} thành công!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi cập nhật hóa đơn: {ex.Message}");
                return false;
            }
        }

        public string GetTinhTrang(string maHD)
        {
            if (string.IsNullOrEmpty(maHD)) return string.Empty;
            XmlDocument XDoc = XmlFile.getXmlDocument("HoaDon.xml");
            XmlNode node = XDoc.SelectSingleNode($"/HoaDons/HoaDon[maHD='{maHD}']");
            return node?.SelectSingleNode("tinhTrang")?.InnerText ?? string.Empty;
        }
    }
}
