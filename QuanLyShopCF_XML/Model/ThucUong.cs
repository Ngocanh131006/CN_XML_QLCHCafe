using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace QuanLyShopCF_XML.Model
{
    internal class ThucUong
    {
        public const string TrangThaiConHang = "Còn hàng";
        public const string TrangThaiHetNguyenLieu = "Hết nguyên liệu";

        private readonly string userName = Application.UserAppDataRegistry.GetValue("UserName")?.ToString() ?? "Đỗ Thị Thùy Trang";
        private readonly string maUsers = Application.UserAppDataRegistry.GetValue("UserId")?.ToString() ?? "AD001";
        private readonly ConvertData convertData = new ConvertData();
        private readonly XMLFile XmlFile = new XMLFile();

        public static string NormalizeStatus(string raw)
        {
            return string.Equals(raw?.Trim(), TrangThaiHetNguyenLieu, StringComparison.OrdinalIgnoreCase)
                ? TrangThaiHetNguyenLieu
                : TrangThaiConHang;
        }

        public string GetTrangThai(string maTU)
        {
            XmlDocument XDoc = XmlFile.getXmlDocument("ThucUong.xml");
            XmlNode node = XDoc.SelectSingleNode("/ThucUongs/ThucUong[maTU='" + maTU + "']");
            return NormalizeStatus(node?["trangThai"]?.InnerText);
        }

        public bool IsLocked(string maTU)
        {
            return string.Equals(GetTrangThai(maTU), TrangThaiHetNguyenLieu, StringComparison.OrdinalIgnoreCase);
        }

        public bool CapNhatTrangThai(string maTU, string trangThaiMoi)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("ThucUong.xml");
                XmlNode node = XDoc.SelectSingleNode("/ThucUongs/ThucUong[maTU='" + maTU + "']");
                if (node == null) return false;

                string normalized = NormalizeStatus(trangThaiMoi);
                XmlNode statusNode = node["trangThai"];
                if (statusNode == null)
                {
                    XmlElement newEl = XDoc.CreateElement("trangThai");
                    newEl.InnerText = normalized;
                    node.AppendChild(newEl);
                }
                else
                {
                    statusNode.InnerText = normalized;
                }

                if (node["ngaySua"] != null)
                    node["ngaySua"].InnerText = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fff+07:00");
                if (node["nguoiSua"] != null)
                    node["nguoiSua"].InnerText = userName;

                XmlFile.SaveXmlDocument(XDoc, "ThucUong.xml");
                convertData.BackUpData();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
        }

        private string taoMa(XmlDocument XDoc)
        {
            XmlNodeList temp = XDoc.SelectNodes("/ThucUongs/ThucUong");
            List<int> ids = new List<int>();
            if (temp != null)
            {
                foreach (XmlNode n in temp)
                {
                    string code = n["maTU"]?.InnerText ?? "";
                    if (code.StartsWith("TU") && int.TryParse(code.Substring(2), out int num))
                        ids.Add(num);
                }
            }
            int newNumber = ids.Count > 0 ? ids.Max() + 1 : 1;
            return "TU" + newNumber.ToString("D3");
        }

        public bool them(string ten, double giama, string madm, string trangThai = TrangThaiConHang)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("ThucUong.xml");
                XmlElement node = XDoc.CreateElement("ThucUong");

                XmlElement maTU = XDoc.CreateElement("maTU");
                XmlElement tenTU = XDoc.CreateElement("tenTU");
                XmlElement gia = XDoc.CreateElement("gia");
                XmlElement maDM = XDoc.CreateElement("maDM");
                XmlElement ngayThem = XDoc.CreateElement("ngayThem");
                XmlElement nguoiThem = XDoc.CreateElement("nguoiThem");
                XmlElement ngaySua = XDoc.CreateElement("ngaySua");
                XmlElement nguoiSua = XDoc.CreateElement("nguoiSua");
                XmlElement elTrangThai = XDoc.CreateElement("trangThai");

                maTU.InnerText = taoMa(XDoc);
                tenTU.InnerText = ten;
                gia.InnerText = giama.ToString(CultureInfo.InvariantCulture);
                maDM.InnerText = madm;
                ngayThem.InnerText = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fff+07:00");
                nguoiThem.InnerText = userName;
                ngaySua.InnerText = "1900-01-01T00:00:00+07:00";
                nguoiSua.InnerText = "";
                elTrangThai.InnerText = NormalizeStatus(trangThai);

                node.AppendChild(maTU);
                node.AppendChild(tenTU);
                node.AppendChild(gia);
                node.AppendChild(maDM);
                node.AppendChild(ngayThem);
                node.AppendChild(nguoiThem);
                node.AppendChild(ngaySua);
                node.AppendChild(nguoiSua);
                node.AppendChild(elTrangThai);

                XDoc.DocumentElement.AppendChild(node);
                XmlFile.SaveXmlDocument(XDoc, "ThucUong.xml");
                convertData.BackUpData();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
        }

        public bool suaThongTin(string maTU, string ten, double giama, string maDM, string trangThai = null)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("ThucUong.xml");
                XmlNode node = XDoc.SelectSingleNode("/ThucUongs/ThucUong[maTU='" + maTU + "']");
                if (node == null) return false;

                node["tenTU"].InnerText = ten;
                node["gia"].InnerText = giama.ToString(CultureInfo.InvariantCulture);
                node["maDM"].InnerText = maDM;
                node["ngaySua"].InnerText = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fff+07:00");
                node["nguoiSua"].InnerText = userName;

                if (!string.IsNullOrEmpty(trangThai))
                {
                    XmlNode stNode = node["trangThai"];
                    if (stNode == null)
                    {
                        XmlElement el = XDoc.CreateElement("trangThai");
                        el.InnerText = NormalizeStatus(trangThai);
                        node.AppendChild(el);
                    }
                    else
                    {
                        stNode.InnerText = NormalizeStatus(trangThai);
                    }
                }

                XmlFile.SaveXmlDocument(XDoc, "ThucUong.xml");
                convertData.BackUpData();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
        }

        public bool xoaThongTin(string maTU)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("ThucUong.xml");
                XmlNode node = XDoc.SelectSingleNode("/ThucUongs/ThucUong[maTU='" + maTU + "']");
                if (node == null) return false;

                XDoc.DocumentElement.RemoveChild(node);
                XmlFile.SaveXmlDocument(XDoc, "ThucUong.xml");
                convertData.BackUpData();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
        }
    }
}
