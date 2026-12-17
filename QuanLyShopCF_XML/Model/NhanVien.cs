using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace QuanLyShopCF_XML.Model
{
    internal class NhanVien
    {
        private readonly string userName = Application.UserAppDataRegistry.GetValue("UserName")?.ToString() ?? "Đỗ Thị Thùy Trang";
        private readonly XMLFile XmlFile = new XMLFile();
        private readonly ConvertData convertData = new ConvertData();

        private string taoMaNhanVien(XmlDocument XDoc, string loaiUser)
        {
            bool isAdmin = string.Equals(loaiUser, "Admin", StringComparison.OrdinalIgnoreCase);
            string prefix = isAdmin ? "AD" : "NV";
            XmlNodeList temp = XDoc.SelectNodes("/Userss/Users");
            List<int> maList = new List<int>();

            if (temp != null)
            {
                foreach (XmlNode userNode in temp)
                {
                    string ma = userNode["maUser"]?.InnerText ?? "";
                    if (ma.StartsWith(prefix) && int.TryParse(ma.Substring(2), out int maSo))
                    {
                        maList.Add(maSo);
                    }
                }
            }

            int maxMa = maList.Count > 0 ? maList.Max() : 0;
            return prefix + (maxMa + 1).ToString().PadLeft(3, '0');
        }

        public bool themNhanVien(
            string ten, string ns, string gt, string dc, string mail, string dt,
            string tenDN, string matkhau, string loaiUser, string nguoiThem)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("Users.xml");

                XmlNode existing = XDoc.SelectSingleNode($"/Userss/Users[tenDN='{tenDN.Replace("'", "")}']");
                if (existing != null)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                XmlElement node = XDoc.CreateElement("Users");
                XmlElement maNV = XDoc.CreateElement("maUser");
                XmlElement tenNV = XDoc.CreateElement("tenUser");
                XmlElement tenDangNhap = XDoc.CreateElement("tenDN");
                XmlElement matKhau = XDoc.CreateElement("matkhau");
                XmlElement loaiNguoiDung = XDoc.CreateElement("LoaiUser");
                XmlElement ngaysinh = XDoc.CreateElement("ngaysinh");
                XmlElement gioitinh = XDoc.CreateElement("gioitinh");
                XmlElement diachi = XDoc.CreateElement("diachi");
                XmlElement email = XDoc.CreateElement("email");
                XmlElement sdt = XDoc.CreateElement("sdt");
                XmlElement ngayThem = XDoc.CreateElement("ngayThem");
                XmlElement nguoiThemNode = XDoc.CreateElement("nguoiThem");
                XmlElement ngaySua = XDoc.CreateElement("ngaySua");
                XmlElement nguoiSua = XDoc.CreateElement("nguoiSua");

                maNV.InnerText = taoMaNhanVien(XDoc, loaiUser);
                tenNV.InnerText = ten;
                tenDangNhap.InnerText = tenDN;
                matKhau.InnerText = matkhau;
                loaiNguoiDung.InnerText = string.IsNullOrWhiteSpace(loaiUser) ? "Nhân viên" : loaiUser;
                ngaysinh.InnerText = ns;
                gioitinh.InnerText = gt;
                diachi.InnerText = dc;
                email.InnerText = mail;
                sdt.InnerText = dt;
                ngayThem.InnerText = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssK");
                nguoiThemNode.InnerText = string.IsNullOrEmpty(userName) ? nguoiThem : userName;
                ngaySua.InnerText = "";
                nguoiSua.InnerText = "";

                node.AppendChild(maNV);
                node.AppendChild(tenNV);
                node.AppendChild(tenDangNhap);
                node.AppendChild(matKhau);
                node.AppendChild(loaiNguoiDung);
                node.AppendChild(ngaysinh);
                node.AppendChild(gioitinh);
                node.AppendChild(diachi);
                node.AppendChild(email);
                node.AppendChild(sdt);
                node.AppendChild(ngayThem);
                node.AppendChild(nguoiThemNode);
                node.AppendChild(ngaySua);
                node.AppendChild(nguoiSua);

                XDoc.DocumentElement.AppendChild(node);
                XmlFile.SaveXmlDocument(XDoc, "Users.xml");
                convertData.BackUpData();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
        }

        public bool xoaThongTin(string maUser)
        {
            try
            {
                XmlDocument Xdoc = XmlFile.getXmlDocument("Users.xml");
                XmlNode node = Xdoc.SelectSingleNode($"/Userss/Users[maUser='{maUser}']");

                if (node != null)
                {
                    Xdoc.DocumentElement.RemoveChild(node);
                    XmlFile.SaveXmlDocument(Xdoc, "Users.xml");
                    convertData.BackUpData();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex.Message);
                return false;
            }
        }

        public bool suaThongTin(string maUser, string tenUser, string tenDN,
            string matkhau, string ngaysinh, string gioitinh, string diachi, string email, string sdt, string loaiUser = null)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("Users.xml");
                XmlNode node = XDoc.SelectSingleNode("/Userss/Users[maUser = '" + maUser + "']");

                if (node != null)
                {
                    node["tenUser"].InnerText = tenUser;
                    node["tenDN"].InnerText = tenDN;
                    node["matkhau"].InnerText = matkhau;
                    if (!string.IsNullOrWhiteSpace(loaiUser))
                        node["LoaiUser"].InnerText = loaiUser;
                    node["ngaysinh"].InnerText = ngaysinh;
                    node["gioitinh"].InnerText = gioitinh;
                    node["diachi"].InnerText = diachi;
                    node["email"].InnerText = email;
                    node["sdt"].InnerText = sdt;
                    node["ngaySua"].InnerText = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssK");
                    node["nguoiSua"].InnerText = userName;

                    XmlFile.SaveXmlDocument(XDoc, "Users.xml");
                    convertData.BackUpData();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
        }

        public XmlNode TimNhanVienTheoMaUser(string maUser)
        {
            try
            {
                XmlDocument XDoc = XmlFile.getXmlDocument("Users.xml");
                return XDoc.SelectSingleNode($"/Userss/Users[maUser='{maUser}']");
            }
            catch
            {
                return null;
            }
        }
    }
}
