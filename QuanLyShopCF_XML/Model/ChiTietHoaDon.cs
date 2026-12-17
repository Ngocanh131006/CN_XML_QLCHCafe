using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace QuanLyShopCF_XML.Model
{
    internal class ChiTietHoaDon
    {
        private readonly XMLFile XmlFile = new XMLFile();
        private readonly string userName = Application.UserAppDataRegistry.GetValue("UserName")?.ToString() ?? "Đỗ Thị Thùy Trang";
        private readonly ConvertData convertData = new ConvertData();

        private string TaoMa(XmlDocument XDoc)
        {
            XmlNodeList nodes = XDoc.SelectNodes("/ChiTietHoaDons/ChiTietHoaDon");
            List<int> ids = new List<int>();
            if (nodes != null)
            {
                foreach (XmlNode n in nodes)
                {
                    string code = n["maCTHD"]?.InnerText ?? "";
                    if (code.StartsWith("CT") && int.TryParse(code.Substring(2), out int num))
                        ids.Add(num);
                }
            }
            int nextId = ids.Count > 0 ? ids.Max() + 1 : 1;
            return "CT" + nextId.ToString("D3");
        }

        public bool Them(string maTU, int solg, string hd)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("ChiTietHoaDon.xml");

                // Tự động cộng dồn nếu thức uống đã có trong hóa đơn hiện tại
                XmlNode existing = XDoc.SelectSingleNode($"/ChiTietHoaDons/ChiTietHoaDon[maHD='{hd}' and maTU='{maTU}']");
                if (existing != null)
                {
                    int currentQty = 0;
                    int.TryParse(existing["soluong"]?.InnerText, out currentQty);
                    existing["soluong"].InnerText = (currentQty + solg).ToString();
                    XmlFile.SaveXmlDocument(XDoc, "ChiTietHoaDon.xml");
                    convertData.BackUpData();
                    return true;
                }

                XmlElement newChiTiet = XDoc.CreateElement("ChiTietHoaDon");
                XmlElement maCTHD = XDoc.CreateElement("maCTHD");
                XmlElement maThucUong = XDoc.CreateElement("maTU");
                XmlElement soLuong = XDoc.CreateElement("soluong");
                XmlElement maHD = XDoc.CreateElement("maHD");

                maCTHD.InnerText = TaoMa(XDoc);
                maThucUong.InnerText = maTU;
                soLuong.InnerText = solg.ToString();
                maHD.InnerText = hd;

                newChiTiet.AppendChild(maCTHD);
                newChiTiet.AppendChild(maThucUong);
                newChiTiet.AppendChild(soLuong);
                newChiTiet.AppendChild(maHD);

                XDoc.DocumentElement.AppendChild(newChiTiet);
                XmlFile.SaveXmlDocument(XDoc, "ChiTietHoaDon.xml");
                convertData.BackUpData();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi thêm chi tiết hóa đơn: {ex.Message}");
                return false;
            }
        }

        public bool ChinhSua(string maHD, string maCTHD, int soLuong)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("ChiTietHoaDon.xml");
                XmlNode chiTiet = XDoc.SelectSingleNode($"/ChiTietHoaDons/ChiTietHoaDon[maCTHD='{maCTHD}']");

                XmlDocument XDocDH = XmlFile.getXmlDocument("HoaDon.xml");
                XmlNode hoaDonNode = XDocDH.SelectSingleNode($"/HoaDons/HoaDon[maHD='{maHD}']");

                if (chiTiet == null || hoaDonNode == null)
                    return false;

                chiTiet.SelectSingleNode("soluong").InnerText = soLuong.ToString();

                XmlNode nguoiSuaNode = hoaDonNode.SelectSingleNode("nguoiSua");
                XmlNode ngaySuaNode = hoaDonNode.SelectSingleNode("ngaySua");
                if (nguoiSuaNode != null) nguoiSuaNode.InnerText = userName;
                if (ngaySuaNode != null) ngaySuaNode.InnerText = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffK");

                XmlFile.SaveXmlDocument(XDocDH, "HoaDon.xml");
                XmlFile.SaveXmlDocument(XDoc, "ChiTietHoaDon.xml");
                convertData.BackUpData();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi chỉnh sửa chi tiết hóa đơn: {ex.Message}");
                return false;
            }
        }

        public bool Xoa(string maCTHD)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("ChiTietHoaDon.xml");
                XmlNode chiTiet = XDoc.SelectSingleNode($"/ChiTietHoaDons/ChiTietHoaDon[maCTHD='{maCTHD}']");
                if (chiTiet == null)
                    return false;

                XDoc.DocumentElement.RemoveChild(chiTiet);
                XmlFile.SaveXmlDocument(XDoc, "ChiTietHoaDon.xml");
                convertData.BackUpData();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi xóa chi tiết hóa đơn: {ex.Message}");
                return false;
            }
        }

        public int tongtien(int gia, int sl)
        {
            return gia * sl;
        }
    }
}
