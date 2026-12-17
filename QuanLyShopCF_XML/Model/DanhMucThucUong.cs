using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace QuanLyShopCF_XML.Model
{
    internal class DanhMucThucUong
    {
        private readonly string userName = Application.UserAppDataRegistry.GetValue("UserName")?.ToString() ?? "Đỗ Thị Thùy Trang";
        private readonly string maUsers = Application.UserAppDataRegistry.GetValue("UserId")?.ToString() ?? "AD001";
        private readonly XMLFile XmlFile = new XMLFile();
        private readonly ConvertData convertData = new ConvertData();

        public bool ThemDanhMuc(string ten, string mota)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("DanhMucThucUong.xml");
                XmlElement danhMuc = XDoc.CreateElement("DanhMucThucUong");
                XmlElement maDM = XDoc.CreateElement("maDM");
                XmlElement tenDM = XDoc.CreateElement("tenDM");
                XmlElement motaElement = XDoc.CreateElement("mota");
                XmlElement ngayThem = XDoc.CreateElement("ngayThem");
                XmlElement nguoiThemElement = XDoc.CreateElement("nguoiThem");
                XmlElement ngaySua = XDoc.CreateElement("ngaySua");
                XmlElement nguoiSua = XDoc.CreateElement("nguoiSua");

                maDM.InnerText = TaoMaDanhMuc(XDoc);
                tenDM.InnerText = ten;
                motaElement.InnerText = mota;
                ngayThem.InnerText = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz");
                nguoiThemElement.InnerText = userName;
                ngaySua.InnerText = "1900-01-01T00:00:00+07:00";
                nguoiSua.InnerText = "";

                danhMuc.AppendChild(maDM);
                danhMuc.AppendChild(tenDM);
                danhMuc.AppendChild(motaElement);
                danhMuc.AppendChild(ngayThem);
                danhMuc.AppendChild(nguoiThemElement);
                danhMuc.AppendChild(ngaySua);
                danhMuc.AppendChild(nguoiSua);

                XDoc.DocumentElement.AppendChild(danhMuc);
                XmlFile.SaveXmlDocument(XDoc, "DanhMucThucUong.xml");
                convertData.BackUpData();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi thêm danh mục: " + ex.Message);
                return false;
            }
        }

        private string TaoMaDanhMuc(XmlDocument XDoc)
        {
            try
            {
                XmlNodeList nodeList = XDoc.SelectNodes("/DanhMucThucUongs/DanhMucThucUong");
                List<int> ids = new List<int>();
                if (nodeList != null)
                {
                    foreach (XmlNode n in nodeList)
                    {
                        string code = n["maDM"]?.InnerText ?? "";
                        if (code.StartsWith("DM") && int.TryParse(code.Substring(2), out int num))
                            ids.Add(num);
                    }
                }
                int nextId = ids.Count > 0 ? ids.Max() + 1 : 1;
                return "DM" + nextId.ToString("D3");
            }
            catch
            {
                return "DM001";
            }
        }

        public bool XoaThongTin(string maDM)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("DanhMucThucUong.xml");
                XmlNode node = XDoc.SelectSingleNode($"/DanhMucThucUongs/DanhMucThucUong[maDM='{maDM}']");
                if (node != null)
                {
                    XDoc.DocumentElement.RemoveChild(node);
                    XmlFile.SaveXmlDocument(XDoc, "DanhMucThucUong.xml");
                    convertData.BackUpData();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi xóa danh mục: " + ex.Message);
                return false;
            }
        }

        public bool SuaThongTin(string maDM, string ten, string mota)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("DanhMucThucUong.xml");
                XmlNode node = XDoc.SelectSingleNode($"/DanhMucThucUongs/DanhMucThucUong[maDM='{maDM}']");
                if (node != null)
                {
                    node["tenDM"].InnerText = ten;
                    node["mota"].InnerText = mota;
                    node["nguoiSua"].InnerText = userName;
                    node["ngaySua"].InnerText = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz");
                    XmlFile.SaveXmlDocument(XDoc, "DanhMucThucUong.xml");
                    convertData.BackUpData();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi sửa danh mục: " + ex.Message);
                return false;
            }
        }

        public XmlNodeList GetListDM()
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("DanhMucThucUong.xml");
                return XDoc.SelectNodes("/DanhMucThucUongs/DanhMucThucUong");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy danh sách danh mục: " + ex.Message);
                return null;
            }
        }
    }
}
